using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class ListBasicsHelpLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("help/list-basics", "清单基础",
            Paragraph("清单是插件让你查看正在寻找或尝试整理的物品的核心方式。目前可以创建 3 种类型的清单。"),
            Section("搜索列表",
                Paragraph("允许你在所有库存中搜索特定物品。如果你只需要找到物品而不需要整理帮助，这就是你需要的清单类型。"),
                Paragraph("示例用途："),
                Bullet("查找制作所需的素材。"),
                Bullet("查找你放置在某处的房屋物品。"),
                Bullet("查看刚拾取物品的价值。"),
                Bullet("查看特定物品是否已在幻化柜或收藏柜中。"),
                Bullet("无需前往传唤铃即可查看雇员的装备。"),
                Bullet("检查你拥有的物品是否可放入收藏柜。")),
            Section("排序列表",
                Paragraph("在搜索清单的基础上增加了选择物品整理目标位置的功能。它会尝试为你展示将物品存放到所选目的地的最优方案。"),
                Paragraph("示例用途："),
                Bullet("制作后收纳材料，避免重复堆叠。"),
                Bullet("将超过一定物品等级的装备存入陆行鸟鞍囊备用。"),
                Bullet("找出仅属于部队储物柜的物品并将其存放进去。")),
            Section("游戏物品列表",
                Paragraph("让你搜索游戏目录中存在的所有物品。"),
                Paragraph("示例用途："),
                Bullet("搜索幻化外观。"),
                Bullet("查看你尚未获得的坐骑和宠物。"),
                Bullet("追踪游戏中所有物品的价格。"))
        );
    }
}
