using InventoryTools.Compendium.Windows;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class IntroCompendiumLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("intro/compendium", "图鉴",
            Paragraph("图鉴是游戏内容的可浏览参考资料，使用插件其他位置相同的数据构建。如果你想知道某样东西是什么、来自哪里或由什么掉落，可以在这里查看。"),
            Section("包含内容",
                Bullet("物品、任务和成就。"),
                Bullet("坐骑、宠物和幻化套装。"),
                Bullet("副本、理符、蛮族和自定义交货。"),
                Bullet("古武/魂武等 relic 武器与工具、大师配方书、传承录和灵魂水晶。"),
                Bullet("NPC、区域，以及飞空艇和潜水艇航线。"),
                Bullet("职业、套装、陆行鸟物品等等。")),
            Section("看一看",
                Paragraph("每个条目都会链接到与之相关的一切，因此你可以沿着物品 → 掉落它的副本 → 出售其余物品的 NPC 这样的链条一路查看。"),
                OpenWindow<CompendiumTypesWindow>("打开图鉴"),
                Paragraph("它也可以从物品窗口和制作窗口的“图鉴”菜单，或通过 /compendium 命令打开。"))
        );
    }
}
