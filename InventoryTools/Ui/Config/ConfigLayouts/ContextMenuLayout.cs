using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class ContextMenuLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("context-menu", "快捷菜单",
            Paragraph("亚拉戈工具箱添加到游戏自带右键菜单的条目。每项都会占用你现有菜单中的一行，因此可单独开关。"),
            Section("列表",
                Setting<ContextMenuAddToCraftListSetting>("添加到制作清单"),
                Setting<ContextMenuAddToActiveCraftListSetting>("添加到当前制作清单"),
                Setting<ContextMenuAddToCuratedListSetting>("添加到精选清单"),
                Setting<ContextMenuAddToFavouritesSetting>("添加到收藏或从收藏移除")),
            Section("更多信息",
                Paragraph("为右键点击的对象打开亚拉戈工具箱信息窗口。"),
                Setting<ContextMenuMoreInformationSetting>("物品"),
                Setting<ContextMenuMoreInformationNpcsSetting>("NPCs"),
                Setting<ContextMenuMoreInformationMonstersSetting>("怪物")),
            Section("在游戏内打开",
                Paragraph("打开游戏内各种日志的快捷方式。"),
                Setting<ContextMenuOpenCraftingLogSetting>("制作日志"),
                Setting<ContextMenuOpenGatheringLogSetting>("采集日志"),
                Setting<ContextMenuOpenFishingLogSetting>("钓鱼日志")),
            Section("搜索",
                Paragraph("搜索位置同样适用于从亚拉戈工具箱自身菜单发起的搜索，而不仅是此右键菜单项。"),
                Paragraph("此搜索比游戏自带的搜索功能更广泛，会搜索插件已知的所有角色。"),
                Setting<ContextMenuItemSearchSetting>("搜索此物品"),
                Paragraph("如需限制搜索位置，请配置下方的搜索范围。"),
                Setting<ContextMenuItemSearchScopeSetting>("搜索这些位置")),
            Section("其他",
                Setting<ContextMenuCopyNameSetting>("复制物品名称"),
                Setting<ShowForeignWikiLinksSetting>())
        );
    }
}
