# 智能提示框定位 · API 使用手册

让提示框贴近目标 UI，并在空间不足时自动换向或限制到屏幕内。
## 公共接口

### `Runtime/TooltipPlacement.cs`

`public enum Side`

候选锚点方向。


`public readonly struct Box`

屏幕坐标矩形，以左下和右上界限表示。


`public readonly float MinX;`

矩形左界。


`public readonly float MinY;`

矩形下界。


`public readonly float MaxX;`

矩形右界。


`public readonly float MaxY;`

矩形上界。


`public Box(float minX,float minY,float maxX,float maxY)`

屏幕坐标矩形，以左下和右上界限表示。

- `minX`：左界。
- `minY`：下界。
- `maxX`：右界。
- `maxY`：上界。

`public readonly struct Placement`

定位结果：中心坐标、候选方向和可容纳标记。


`public readonly float X;`

X 分量或中心坐标。


`public readonly float Y;`

Y 分量或中心坐标。


`public readonly Side Side;`

候选锚点方向。


`public readonly bool Fits;`

是否可以容纳提示框。


`public Placement(float x,float y,Side side,bool fits)`

定位结果：中心坐标、候选方向和可容纳标记。

- `x`：中心 X。
- `y`：中心 Y。
- `side`：选中方向。
- `fits`：是否可容纳。

`public static class TooltipPlacement`

纯数学八向定位和边界夹紧。


`public static Placement Solve(Box target,Box bounds,float width,float height,Side preferred,float gap=8,float padding=4,float offsetX=0,float offsetY=0)`

优先尝试首选方向，寻找完全可放入的位置或最小溢出后夹紧。

- `target`：目标矩形。
- `bounds`：可用屏幕矩形。
- `width`：提示框宽度。
- `height`：提示框高度。
- `preferred`：优先方向。
- `gap`：与目标的距离，屏幕像素。
- `padding`：屏幕边缘留白。
- `offsetX`：屏幕 X 偏移。
- `offsetY`：屏幕 Y 偏移。
- 返回：含中心位置、方向、是否可容纳的 Placement。

### `Unity/SmartTooltipAnchor.cs`

`public sealed class SmartTooltipAnchor : MonoBehaviour`

屏幕空间 Canvas 的提示框定位器；不负责显示内容。


`public void Follow(RectTransform anchor)`

设定当前锚点并立即尝试刷新；之后在 LateUpdate 跟随。

- `anchor`：同一根 Canvas 下的目标 RectTransform。

`public void StopFollowing()`

清除当前锚点；不隐藏提示框。


`public bool Refresh()`

立即定位，适用于内容或布局改变后。

- 返回：成功且提示框尺寸可容纳时 true；否则 false。

## 快速集成与预期结果
同一 Screen Space Canvas 下创建目标和提示框，提示框不要由 LayoutGroup 直接控制位置。挂 SmartTooltipAnchor 并配置 canvas、panel；另挂示例并绑定三个引用。Play 后移动目标到边缘，提示框预期自动调整。
## 生命周期与限制
详见主 README 的使用契约、参数单位及验证说明。所有示例预期值尚未在 Unity Editor 实机运行。
