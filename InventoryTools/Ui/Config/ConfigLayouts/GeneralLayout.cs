using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class GeneralLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("general", "常规",
            Section("保存",
                Paragraph("亚拉戈工具箱会维护自己的库存记录。以下设置控制该记录写入磁盘的频率。"),
                Setting<AutoSaveSetting>("自动保存"),
                EnabledBy<AutoSaveSetting>(
                    Setting<AutoSaveTimeSetting>("保存间隔")),
                Setting<PersistDataSetting>()),
            Section("集成",
                Paragraph("从插件窗口之外访问亚拉戈工具箱的方式。"),
                Setting<AddTitleMenuButtonSetting>("在标题菜单中添加按钮"),
                Setting<CompendiumWotsitSetting>("在 Wotsit 中列出图鉴窗口")),
            Section("集成",
                Paragraph("从插件窗口之外访问亚拉戈工具箱的方式。"),
                Setting<ActiveCraftListSetting>()),
            Section("制作清单合并",
                Setting<MergeCraftListSameSourceSetting>(),
                EnabledBy<MergeCraftListSameSourceSetting>(
                    Setting<MergeCraftListApplyToCraftWindowSetting>(),
                    Setting<MergeCraftListApplyToItemWindowSetting>(),
                    Setting<MergeCraftListNqHqSetting>(),
                    EnabledBy<MergeCraftListNqHqSetting>(
                        Setting<MergeCraftListNqHqApplyToCraftWindowSetting>(),
                        Setting<MergeCraftListNqHqApplyToItemWindowSetting>())))
        );
    }
}