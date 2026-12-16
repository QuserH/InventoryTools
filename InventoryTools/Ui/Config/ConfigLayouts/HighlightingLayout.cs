using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class HighlightingLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("highlighting", "高亮显示",
            Paragraph("当清单匹配背包中的物品时，高亮会为背包格和背包标签着色。以下是默认值，单个清单可覆盖其中大部分设置。"),
            Section("活动清单",
                Paragraph("高亮通常通过各窗口中的“高亮”按钮和斜杠命令控制，你也可以在这里开启或关闭高亮。"),
                Setting<WindowFilterSetting>(),
                Setting<BackgroundFilterSetting>(),
                Setting<SaveBackgroundFilterSetting>("在会话之间记住选择")
            ),
            Section("何时高亮",
                Setting<HighlightWhenSetting>(),
                Setting<InvertHighlightingSetting>(),
                Setting<InvertTabHighlightingSetting>()),
            Section("颜色",
                Setting<HighlightColourSetting>("匹配物品颜色"),
                Setting<TabHighlightColourSetting>("匹配标签颜色")),
            Section("目标",
                Paragraph("整理清单知道物品应放置到哪里。目标背包可以与来源一起高亮，让你同时看到移动的起点和终点。"),
                Setting<HighlightDestinationSetting>(),
                EnabledBy<HighlightDestinationSetting>(
                    Setting<HighlightDestinationEmptySetting>(),
                    Setting<InvertDestinationHighlightingSetting>(),
                    Setting<HighlightDestinationColourSetting>("目标颜色"))),
            Section("雇员列表",
                Paragraph("当某个雇员持有你清单关注的物品时，传唤铃列表会进行标注，让你无需逐个检查就能知道该打开哪个雇员。"),
                Setting<ColourRetainerListSetting>("为雇员名称着色"),
                EnabledBy<ColourRetainerListSetting>(
                    Setting<RetainerListColourSetting>("名称颜色")),
                Setting<ShowItemNumberRetainerListSetting>("显示物品数量")),
            Section("商店高亮",
                Paragraph("打开商人窗口时，可高亮清单匹配的商店物品，并可在世界中标记出售这些物品的商人。"),
                Setting<ShopHighlightingDisableItemsSetting>("使不匹配的物品变暗"),
                Setting<ShopHighlightingNpcSetting>("在世界中高亮商人 NPC"),
                EnabledBy<ShopHighlightingNpcSetting>(
                    Setting<ShopHighlightingNpcColorSetting>("高亮颜色"),
                    Setting<ShopHighlightingNpcNameplateIconSetting>("在其名牌上显示图标")))
        );
    }
}