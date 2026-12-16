using System.Collections.Generic;
using InventoryTools.Logic.Settings;
using InventoryTools.Logic.Settings.Abstract;
using InventoryTools.Ui.Config;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Logic.Features;

public class TooltipsFeature : Feature
{
    public TooltipsFeature(IEnumerable<ISetting> settings) : base(settings)
    {
    }

    public override PageLayout Build()
    {
        return Page("feature/tooltips", "悬浮提示",
            Paragraph("亚拉戈工具箱可以为游戏内的物品悬浮提示添加额外信息行。"),
            Setting<TooltipDisplayAmountOwnedSetting>("你拥有该物品的位置"),
            Setting<TooltipDisplayRetrieveAmountSetting>("当前制作清单还需要多少"),
            Setting<TooltipMinimumMarketPriceSetting>("市场价格"),
            Setting<TooltipDisplayUnlockSetting>("你是否已学会/解锁该物品"),
            Setting<TooltipSourceInformationEnabledSetting>("物品来源"),
            Setting<TooltipUseInformationEnabledSetting>("物品用途"),
            Setting<TooltipDisplayIngredientPatchSetting>("材料所属的版本"),
            Setting<TooltipDisplayCofferLootSetting>("宝箱可能包含的内容"),
            Setting<TooltipDisplayCuratedListsSetting>("物品是否在你的某个精选清单中"),
            Setting<TooltipDisplayGlamourReadySetSetting>("该物品是否可完成一套外观套装"),
            Paragraph("每一行在设置窗口的“悬浮提示”下还有更多选项，包括颜色、搜索位置和显示模式。")
        );
    }
}
