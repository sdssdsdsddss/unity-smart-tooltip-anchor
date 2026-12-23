# Quick Start

同一 Screen Space Canvas 下创建目标和提示框，提示框不要由 LayoutGroup 直接控制位置。挂 SmartTooltipAnchor 并配置 canvas、panel；另挂示例并绑定三个引用。Play 后移动目标到边缘，提示框预期自动调整。

Create a target and tooltip under one Screen Space Canvas, with the tooltip position not owned by a LayoutGroup. Configure the component and example references, then move the target near a screen edge. The tooltip should reposition.
