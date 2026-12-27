"""Optional reference geometry, not a run of OcctCSharpBridge.
Requires CadQuery; generates independently checked OCCT STEP and HLR reference
from the same illustrative dimensions and operation sequence as Program.cs.
"""
import math, json
from pathlib import Path
import cadquery as cq
from cadquery.occ_impl.exporters.svg import getSVG
import OCP
out=Path(__file__).resolve().parent
# Centered box, base spans the same coordinates as C# MakeBox.
plate=cq.Workplane("XY").box(160,120,20,centered=(True,True,False)).edges().fillet(3)
boss=cq.Workplane("XY").workplane(offset=18).circle(42).extrude(36)
housing=plate.union(boss)
for x in (-58.,58.):
    for y in (-39.,39.):
        pad=cq.Workplane("XY").workplane(offset=18).center(x,y).box(24,24,12,centered=(True,True,False)).edges().chamfer(1)
        housing=housing.union(pad)
        housing=housing.cut(cq.Workplane("XY").workplane(offset=-2).center(x,y).circle(5).extrude(36))
housing=housing.cut(cq.Workplane("XY").workplane(offset=-2).circle(25).extrude(60))
for i in range(6):
    a=2*math.pi*i/6
    housing=housing.cut(cq.Workplane("XY").workplane(offset=17).center(34*math.cos(a),34*math.sin(a)).circle(3.2).extrude(40))
shape=housing.val()
assert shape.isValid() and len(shape.Solids())==1
cq.exporters.export(shape,str(out/"bearing-mount-reference.step"))
readback=cq.importers.importStep(str(out/"bearing-mount-reference.step")).val()
assert readback.isValid() and len(readback.Solids())==1
assert abs(shape.Volume()-readback.Volume())<0.01
(out/"bearing-mount-reference-hlr.svg").write_text(getSVG(readback,{"width":950,"height":630,"marginLeft":20,"marginTop":20,"projectionDir":(1,-1,1),"showAxes":False,"showHidden":True}))
(out/"reference-verification.json").write_text(json.dumps({"note":"Independent CadQuery/OCP reference, not executed via C# Bridge","cadquery":cq.__version__,"ocp":OCP.__version__,"valid":readback.isValid(),"solids":len(readback.Solids()),"faces":len(readback.Faces()),"volume_mm3":readback.Volume(),"source_volume_mm3":shape.Volume()},indent=2)+"\n")
