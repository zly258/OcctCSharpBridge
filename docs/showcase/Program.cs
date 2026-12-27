using OcctNet;

// A headless, illustrative bearing mount. All shapes are owned by the same session.
OcctRuntime.Configure();
using var model = new OcctModelingSession();

OcctModelShape Checked(OcctModelAlgorithmResult result, string operation)
{
    if (!result.Succeeded || result.HasErrors || !model.IsShapeValid(result.Shape))
        throw new InvalidOperationException($"{operation}: {result.Report}");
    return result.Shape;
}

var plate = model.MakeBox(160, 120, 20, -80, -60, 0);
var plateEdges = Enumerable.Range(1, model.GetTopologyCount(plate, OcctShapeType.Edge));
var housing = Checked(model.FilletEdges(plate, plateEdges, 3), "Plate fillet");

var boss = model.MakeCylinder(new OcctPoint3d(0, 0, 18), OcctVector3d.UnitZ, 42, 36);
housing = Checked(model.Fuse(housing, boss), "Fuse bearing boss");

// Four chamfered mounting pads, each overlapping the base by 2 mm.
foreach (var x in new[] { -58.0, 58.0 })
foreach (var y in new[] { -39.0, 39.0 })
{
    var pad = model.MakeBox(24, 24, 12, x - 12, y - 12, 18);
    var padEdges = Enumerable.Range(1, model.GetTopologyCount(pad, OcctShapeType.Edge));
    pad = Checked(model.ChamferEdges(pad, padEdges, 1), "Pad chamfer");
    housing = Checked(model.Fuse(housing, pad), "Fuse mounting pad");
    var drill = model.MakeCylinder(new OcctPoint3d(x, y, -2), OcctVector3d.UnitZ, 5, 36);
    housing = Checked(model.Cut(housing, drill), "Mounting hole");
}

// True central bore and six holes around the bearing flange.
var bore = model.MakeCylinder(new OcctPoint3d(0, 0, -2), OcctVector3d.UnitZ, 25, 60);
housing = Checked(model.Cut(housing, bore), "Central bore");
for (var i = 0; i < 6; i++)
{
    var a = 2 * Math.PI * i / 6;
    var tool = model.MakeCylinder(new OcctPoint3d(34 * Math.Cos(a), 34 * Math.Sin(a), 17),
        OcctVector3d.UnitZ, 3.2, 40);
    housing = Checked(model.Cut(housing, tool), "Flange hole");
}

var stepPath = args.Length > 0 ? args[0] : "bearing-mount.step";
model.ExportStep(housing, stepPath);
var imported = model.ImportStep(stepPath);
if (!model.IsShapeValid(imported))
    throw new InvalidOperationException("STEP readback is invalid.");
var solidCount = model.GetTopologyCount(imported, OcctShapeType.Solid);
if (solidCount != 1)
    throw new InvalidOperationException($"Expected one solid, got {solidCount}.");
#if OCCTBRIDGE_HLR
var hlr = model.ProjectHlr(imported, OcctHlrProjection.Isometric);
if (hlr.VisibleLines is { } visible)
    model.ExportBrep(visible, Path.ChangeExtension(stepPath, ".hlr-visible.brep"));
#endif
Console.WriteLine($"Read back {solidCount} solid(s), {model.GetTopologyCount(imported, OcctShapeType.Face)} face(s).");
