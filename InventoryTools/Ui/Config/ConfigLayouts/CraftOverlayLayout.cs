using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class CraftOverlayLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("craft-overlay", "制作进度悬浮窗",
            Paragraph("一个紧凑面板，在游戏中跟随你的当前制作清单，无需打开窗口即可查看仍需收集的内容。"),
            Section("显示",
                Setting<CraftOverlayMaxExpandedItemsSetting>("展开时显示的项目数"),
                Setting<CraftOverlayHideSetting>("在副本和过场动画中隐藏")),
            Section("行为",
                Setting<CraftOverlayRememberStateSetting>("重新加载后保持打开"))
        );
    }
}
