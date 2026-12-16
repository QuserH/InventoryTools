using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class HotkeysLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("hotkeys", "快捷键",
            Section("切换窗口显示",
                Paragraph("在任意位置生效，无论是否悬停在某物上。"),
                Setting<HotKeyListsWindowSetting>("列表"),
                Setting<HotkeyCraftWindowSetting>("制作"),
                Setting<HotkeyConfigWindowSetting>("设置"),
                Setting<HotkeyMobWindowSetting>("怪物"),
                Setting<HotkeyDutiesWindowSetting>("副本"),
                Setting<HotkeyAirshipWindowSetting>("飞空艇"),
                Setting<HotkeySubmarinesWindowSetting>("潜水艇"),
                Setting<HotkeyRetainerTasksWindowSetting>("雇员探险")),
            Section("悬停在物品上时",
                Paragraph("这些快捷键作用于光标下的物品，因此仅在悬停物品时生效。"),
                Setting<HotkeyMoreInfoSetting>("更多信息"),
                Setting<HotkeyOpenItemLogSetting>("适用哪个日志就打开哪个"),
                Setting<HotkeyOpenCraftingLogSetting>("制作日志"),
                Setting<HotkeyOpenGatheringLogSetting>("采集日志"),
                Setting<HotkeyOpenFishingLogSetting>("钓鱼日志"))
        );
    }
}
