using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class HistoryLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("history", "历史",
            Paragraph("记录物品进出或在你各库存之间移动的情况，以便你回顾发生了什么变化。历史清单随后会读取这些记录。"),
            Paragraph("未启用此项时，历史类型清单将无法工作。"),
            Section("追踪",
                Setting<HistoryEnabledSetting>("追踪库存变动"),
                EnabledBy<HistoryEnabledSetting>(
                    Setting<HistoryTrackEventsSetting>("需要记录的事件")))
        );
    }
}
