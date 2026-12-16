using System.Collections.Generic;
using InventoryTools.Logic.Settings;
using InventoryTools.Logic.Settings.Abstract;
using InventoryTools.Ui.Config;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Logic.Features;

public class HotkeysFeature : Feature
{
    public HotkeysFeature(IEnumerable<ISetting> settings) : base(settings)
    {
    }

    public override PageLayout Build()
    {
        return Page("feature/hotkeys", "快捷键",
            Paragraph("这些快捷键是可选的。留空则表示该操作没有快捷键。"),
            Section("显示或隐藏窗口",
                Setting<HotKeyListsWindowSetting>("列表"),
                Setting<HotkeyCraftWindowSetting>("制作"),
                Setting<HotkeyConfigWindowSetting>("设置"),
                Setting<HotkeyMobWindowSetting>("怪物"),
                Setting<HotkeyDutiesWindowSetting>("副本"),
                Setting<HotkeyAirshipWindowSetting>("飞空艇"),
                Setting<HotkeySubmarinesWindowSetting>("潜水艇"),
                Setting<HotkeyRetainerTasksWindowSetting>("雇员探险")),
            Section("当光标悬停在物品上时",
                Paragraph("这些快捷键作用于光标下的物品。如果光标下没有物品，则不会生效。"),
                Setting<HotkeyMoreInfoSetting>("更多信息"),
                Setting<HotkeyOpenItemLogSetting>("适用于该物品的日志"),
                Setting<HotkeyOpenCraftingLogSetting>("制作日志"),
                Setting<HotkeyOpenGatheringLogSetting>("采集日志"),
                Setting<HotkeyOpenFishingLogSetting>("钓鱼日志"))
        );
    }
}
