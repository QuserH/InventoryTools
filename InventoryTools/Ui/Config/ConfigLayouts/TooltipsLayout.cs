using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class TooltipsLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return PageGroup("tooltips", "悬浮提示",
            Page("tooltips/general", "常规",
                Paragraph("亚拉戈工具箱可以为游戏内物品悬浮提示添加额外信息行。除非启用悬浮提示增强，否则本节所有功能均不生效。"),
                Setting<ShowTooltipsSetting>("启用悬浮提示增强"),
                EnabledBy<ShowTooltipsSetting>(
                    Setting<ImGuiTooltipModeSetting>("在亚拉戈工具箱自身窗口中显示"),
                    Setting<TooltipDisplayHeaderSetting>("为新增信息行添加插件名称标签"),
                    Setting<TooltipCategoryWhitelistSetting>("限制为这些物品分类"),
                    Setting<TooltipCategoryBlacklistSetting>("将上方列表视为排除项"))),
            Page("tooltips/appearance", "外观",
                Paragraph("亚拉戈工具箱新增信息行的默认设置。每个功能都可覆盖颜色。"),
                Setting<TooltipColorSetting>("默认文字颜色"),
                Setting<TooltipHeaderLinesSetting>("上方空行数"),
                Setting<TooltipFooterLinesSetting>("下方空行数")),
            Page("tooltips/locations", "物品位置",
                Paragraph("你已拥有该物品的位置及数量。"),
                Setting<TooltipDisplayAmountOwnedSetting>("显示我拥有此物品的位置"),
                EnabledBy<TooltipDisplayAmountOwnedSetting>(
                    Setting<TooltipLocationScopeLimitSetting>("搜索这些位置"),
                    Setting<TooltipLocationDisplayModeSetting>("显示模式"),
                    Setting<TooltipAmountOwnedSortSetting>("排序"),
                    Setting<ToolTipLocationLimitSetting>("最大结果数"),
                    Setting<TooltipCurrentCharacterSetting>("仅当前角色"),
                    Setting<TooltipAddCharacterNameSetting>("附加角色名称"),
                    Setting<TooltipAmountOwnedColorSetting>("文字颜色"))),
            Page("tooltips/retrieve", "待取回数量",
                Paragraph("当前清单（整理清单或制作清单）还需要你取回多少个该物品。"),
                Setting<TooltipDisplayRetrieveAmountSetting>("显示待取回数量"),
                EnabledBy<TooltipDisplayRetrieveAmountSetting>(
                    Setting<TooltipAmountToRetrieveColorSetting>("文字颜色"))),
            Page("tooltips/market", "市场价格",
                Paragraph("该物品的 Universalis 价格。两行可以单独显示。"),
                Setting<TooltipAverageMarketPriceSetting>("显示 NQ/HQ 平均价格"),
                Setting<TooltipMinimumMarketPriceSetting>("显示 NQ/HQ 最低价格"),
                Setting<TooltipMarketPricingColorSetting>("文字颜色")),
            Page("tooltips/unlock", "物品解锁状态",
                Paragraph("该物品是否已被学会，以及由谁学会。"),
                Setting<TooltipDisplayUnlockSetting>("显示解锁状态"),
                EnabledBy<TooltipDisplayUnlockSetting>(
                    Setting<TooltipDisplayUnlockCharacterSetting>("要检查的角色"),
                    Setting<TooltipDisplayUnlockDisplayModeSetting>("显示模式"),
                    Setting<TooltipDisplayUnlockHideUnlockedSetting>("隐藏已拥有该物品的角色"),
                    Setting<TooltipItemUnlockStatusColorSetting>("文字颜色"))),
            Page("tooltips/coffer", "宝箱战利品",
                Paragraph("显示宝箱和容器可能包含的内容。"),
                Setting<TooltipDisplayCofferLootSetting>("显示宝箱内容物"),
                EnabledBy<TooltipDisplayCofferLootSetting>(
                    Setting<TooltipCofferLootScopeSetting>("搜索这些位置"),
                    Setting<TooltipCofferLootColorSetting>("文字颜色"))),
            Page("tooltips/curated", "精选清单",
                Paragraph("你的哪些精选清单已包含该物品。"),
                Setting<TooltipDisplayCuratedListsSetting>("显示精选清单"),
                EnabledBy<TooltipDisplayCuratedListsSetting>(
                    Setting<TooltipCuratedListsSetting>("限制为这些清单"),
                    Setting<TooltipCuratedListsMatchQualitySetting>("匹配物品品质"),
                    Setting<TooltipCuratedListsColorSetting>("文字颜色"))),
            Page("tooltips/glamour", "套装幻化",
                Paragraph("该物品是否能完成你正在收集的套装。"),
                Setting<TooltipDisplayGlamourReadySetSetting>("显示套装幻化信息"),
                EnabledBy<TooltipDisplayGlamourReadySetSetting>(
                    Setting<TooltipGlamourReadySetScopeSetting>("搜索这些位置"),
                    Setting<TooltipGlamourReadySetDisplayModeSetting>("显示模式"),
                    Setting<TooltipGlamourReadySetColorSetting>("文字颜色"),
                    Setting<TooltipGlamourReadySetAcquiredColorSetting>("已获得物品颜色"),
                    Setting<TooltipGlamourReadySetNotAcquiredColorSetting>("未获得物品颜色"))),
            Page("tooltips/patch", "材料版本",
                Paragraph("制作材料是在哪个版本加入的。"),
                Setting<TooltipDisplayIngredientPatchSetting>("显示材料版本"),
                EnabledBy<TooltipDisplayIngredientPatchSetting>(
                    Setting<TooltipIngredientPatchTooltipColorSetting>("文字颜色"))),
            Page("tooltips/sources", "来源信息",
                Paragraph("物品的获取方式。"),
                Setting<TooltipSourceInformationEnabledSetting>("显示来源信息"),
                EnabledBy<TooltipSourceInformationEnabledSetting>(
                    Setting<TooltipSourceInformationModifierSetting>("按住此键显示"),
                    Setting<TooltipSourceInformationColorSetting>("文字颜色"),
                    Scrollable("sourceInformation", 260,
                        Setting<TooltipSourceInformationSetting>()))),
            Page("tooltips/uses", "用途信息",
                Paragraph("物品可以制作成什么或用于兑换什么。"),
                Setting<TooltipUseInformationEnabledSetting>("显示用途信息"),
                EnabledBy<TooltipUseInformationEnabledSetting>(
                    Setting<TooltipUseInformationModifierSetting>("按住此键显示"),
                    Setting<TooltipUseInformationColorSetting>("文字颜色"),
                    Scrollable("useInformation", 260,
                        Setting<TooltipUseInformationSetting>())))
        );
    }
}