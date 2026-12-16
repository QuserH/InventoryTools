using InventoryTools.EquipmentSuggest;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class EquipmentRecommendationLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("equipment-recommendation", "装备推荐",
            Paragraph("比较你当前装备与可装备的物品并推荐升级。这些是推荐界面打开时的默认设置。"),
            Section("默认值",
                Setting<EquipmentSuggestModeSetting>("推荐依据"),
                Setting<EquipmentSuggestViewModeSetting>("布局"))
        );
    }
}
