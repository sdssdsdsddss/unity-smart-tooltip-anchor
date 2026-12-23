# Smart Tooltip Anchor / 智能提示框定位

Eight-way tooltip placement with viewport-aware fallback and clamping.

让提示框贴近目标 UI，并在空间不足时自动换向或限制到屏幕内。

**Unity target:** 2022.3 LTS / Unity 6 · **C#** · **MIT**

## Quick start / 快速开始

1. In Unity, open Window → Package Manager → + → Install package from git URL. Paste:

   `https://github.com/sdssdsdsddss/unity-smart-tooltip-anchor.git#v0.1.0`

   或下载 Release ZIP 后解压，选择 Add package from disk，选择根目录的 package.json。
2. Select the package → Samples → Import **Quick Start**. 选择包，导入 Quick Start 示例。
3. Create a target and tooltip under one Screen Space Canvas, with the tooltip position not owned by a LayoutGroup. Configure the component and example references, then move the target near a screen edge. The tooltip should reposition.

同一 Screen Space Canvas 下创建目标和提示框，提示框不要由 LayoutGroup 直接控制位置。挂 SmartTooltipAnchor 并配置 canvas、panel；另挂示例并绑定三个引用。Play 后移动目标到边缘，提示框预期自动调整。

完整示例脚本：

```csharp
using UnityEngine;
using Reusable.TooltipAnchor;
public class TooltipAnchorExample : MonoBehaviour
{
    [SerializeField] SmartTooltipAnchor anchor;
    [SerializeField] RectTransform target;
    [SerializeField] RectTransform panel;
    void Start()
    {
        panel.gameObject.SetActive(true);
        Canvas.ForceUpdateCanvases();
        anchor.Follow(target);
    }
    [ContextMenu("Hide tooltip")]
    void Hide()
    {
        anchor.StopFollowing();
        panel.gameObject.SetActive(false);
    }
}
```

[API 使用手册（中文）](Documentation~/API.zh-CN.md) · [版本记录](CHANGELOG.md) · [MIT License](LICENSE)

> Validation status: standalone C# core tests passed; Unity Editor, rendering and sample Play mode have not yet been run. 以下为预期效果，不是 Unity 实机验证结果。

支持物品提示框八方向候选位置、屏幕边界翻转及夹紧。无具体物品或文本依赖；可用于背包、商店、技能说明和通用浮层。
## 安装/接入
Unity Package Manager → + → Add package from disk → package.json。适用于 Unity 2022.3 / Unity 6 Screen Space Overlay/Camera Canvas。挂 SmartTooltipAnchor，指定 Canvas 和提示框 RectTransform（不受 LayoutGroup 控制位置；使用正交、未透视变形的 UI）。先更新并显示提示内容、完成布局，再 Follow(目标 RectTransform)。组件每帧只在有目标时重算；离开时 StopFollowing()，由调用者控制隐藏。若改内容，确保布局完成再刷新。参数 gap、padding、offset 为屏幕像素；适配非中心 pivot。World Space 和不同 Canvas 不支持。 
## 规则
首选方向可配置，优先完全放得下的位置；放不下则选择总溢出较少者并夹紧。可容纳的轴一定限制在边界内；超过可用范围的轴居中且返回 false，调用方可改尺寸或滚动。夹紧可能覆盖目标，不保证无重叠。核心不依赖 UnityEngine，可以直接供其他 UI 使用。
## 对比
[Unity-UI-Tooltip](https://github.com/LachlanWoods/Unity-UI-Tooltip) 同样限制提示框出屏；本模块专注以目标矩形为锚点、八方向及超大提示框处理，不宣称新颖算法。
## 验证
独立 .NET 核心测试和 netstandard2.1 编译；Unity 场景内实际布局未运行。。

已实际执行：独立 .NET 8 测试 7/7 通过，netstandard2.1 编译 0 错误、0 警告。Unity 引擎相关 Editor/组件未编译或实际运行。

## License

MIT. See [LICENSE](LICENSE).

## Run Unity EditMode tests / Unity 测试

在目标 Unity 工程的 Packages/manifest.json 的根级别加入或扩展 `"testables": ["com.sdasd.smart-tooltip-anchor"]`，然后打开 Window → General → Test Runner，切换 EditMode 并运行对应测试。需要安装 Unity Test Framework。
