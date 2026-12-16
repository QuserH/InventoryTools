using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class IntroListsLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("intro/lists", "列表",
            Paragraph("插件中几乎所有功能都围绕清单展开。清单是对物品的已保存搜索，创建后你可以在游戏中高亮其结果、整理它们或追踪它们。"),
            Section("三种类型",
                Bullet("搜索清单：在你的所有库存中查找物品。"),
                Bullet("整理清单：查找物品并计算它们应该移到哪里。"),
                Bullet("游戏物品清单：搜索游戏中的所有物品，而不仅是你拥有的物品。")),
            Section("看一看",
                Paragraph("物品窗口是清单所在之处。你也可以安装示例清单。"),
                OpenWindow<FiltersWindow>("打开物品窗口"))
        );
    }
}
