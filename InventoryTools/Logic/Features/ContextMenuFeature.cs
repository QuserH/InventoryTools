using System.Collections.Generic;
using InventoryTools.Logic.Settings;
using InventoryTools.Logic.Settings.Abstract;
using InventoryTools.Ui.Config;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Logic.Features;

public class ContextMenuFeature : Feature
{
    public ContextMenuFeature(IEnumerable<ISetting> settings) : base(settings)
    {
    }

    public override PageLayout Build()
    {
        return Page("feature/context-menu", "快捷菜单",
            Paragraph("插件可以将这些条目添加到物品右键菜单中。"),
            Section("更多信息",
                Setting<ContextMenuMoreInformationSetting>("物品"),
                Setting<ContextMenuMoreInformationNpcsSetting>("NPCs"),
                Setting<ContextMenuMoreInformationMonstersSetting>("怪物")),
            Section("打开游戏日志",
                Setting<ContextMenuOpenCraftingLogSetting>("制作日志"),
                Setting<ContextMenuOpenGatheringLogSetting>("采集日志"),
                Setting<ContextMenuOpenFishingLogSetting>("钓鱼日志")),
            Section("列表",
                Setting<ContextMenuAddToCraftListSetting>("添加到制作清单"),
                Setting<ContextMenuAddToActiveCraftListSetting>("添加到当前制作清单"),
                Setting<ContextMenuAddToCuratedListSetting>("添加到精选清单"),
                Setting<ContextMenuAddToFavouritesSetting>("添加到收藏或从收藏移除")),
            Section("其他",
                Setting<ContextMenuCopyNameSetting>("复制物品名称"))
        );
    }
}
