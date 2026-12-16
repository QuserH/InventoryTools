using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class IntroInventoriesLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("intro/inventories", "你的物品",
            Paragraph("游戏至少向插件展示过一次某个库存后，插件才能看到它。这是游戏数据发送方式的限制，而不是某个可以开启的设置。"),
            Section("如果有内容缺失",
                Paragraph("在游戏中打开一次，之后就会被记住。最常见的情况包括："),
                Bullet("雇员：与传唤铃对话并打开每个雇员的库存。"),
                Bullet("部队储物柜：打开你关心的每一个标签页。"),
                Bullet("幻化衣柜和收藏柜。"),
                Bullet("陆行鸟鞍囊。")),
            Section("之后",
                Paragraph("插件会保留自己的副本，因此你可以在任何地方搜索雇员的内容，而无需回到传唤铃旁。"))
        );
    }
}
