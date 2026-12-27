# Bearing mount modeling example / 轴承座建模案例

The actual C# example [Program.cs](Program.cs) uses the repository's public strongly typed API: primitive construction, twelve-edge plate fillet, mounting-pad chamfers, booleans, drilled features, STEP exchange, topology counts and headless HLR.

C# 样例使用真实公开 API：基元、底板圆角、安装脚倒角、布尔运算、中心孔与螺栓孔、STEP 导入导出、拓扑检查和消隐投影。

## Compile verification / 编译验证

- Main source `b86b8093ec19ef45f5706df2bb5efd9612fd7f4c` with .NET SDK 10.0.100: `OcctNet` net10.0 and the example (HLR enabled) built successfully, 0 warnings / 0 errors.
- Public Windows SDK 3.0.0-preview.1: example builds successfully with `EnableHlr=false`, 0 warnings / 0 errors. The released managed DLL predates `ProjectHlr` and `OcctHlrProjection`.
- The native Windows SDK cannot execute in this Linux test environment; the exact OCCT 7.9.0 Linux SDK required by the current native bridge was not present. **Neither C# configuration was executed through the native bridge here.**

主分支托管程序集和开启 HLR 的示例均真实编译通过；公开 Windows 预览 SDK 缺少新 HLR 接口，关闭 HLR 后示例编译通过。本环境没有匹配的 Linux OCCT 7.9.0 SDK，未运行原生 C# 桥接建模，不能将参考图视为桥接运行结果。

To run on a configured supported machine with a matching native SDK built from current main:

```bash
dotnet run --project docs/showcase/FlangedBearingMount.csproj -p:OcctBridgeSdkRoot=/path/to/SDK -- bearing-mount.step
```

For the published preview SDK, disable HLR:

```bash
dotnet build docs/showcase/FlangedBearingMount.csproj -p:EnableHlr=false
```

## Independent geometry reference / 独立几何参考

[reference_geometry.py](reference_geometry.py) independently reproduces the same illustrative geometry and operation sequence using CadQuery 2.7.0 / OCP 7.8.1.1. STEP export and readback yielded one valid solid with 113 faces and matching volume. HLR was generated using the independent OCCT exporter; the shaded reference is rendered from the read-back STEP mesh. These are **reference results, not output from the C# bridge**.

[Reference STEP](bearing-mount-reference.step) · [HLR SVG](bearing-mount-reference-hlr.svg) · [validation JSON](reference-verification.json).

参考结果使用独立 CadQuery/OCP 内核复现，STEP 回读得到 1 个有效实体和 113 个面；与原始体积一致。图片是实际几何参考，非当前 C# 桥接运行结果。
