using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class GeneralHelpLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("help/general", "常规",
            Paragraph("亚拉戈工具箱是一个多功能插件，提供三大主要功能：追踪并显示库存数据、帮助规划制作，以及提供物品信息。"),
            Paragraph("如果你用过 Teamcraft 或 Garland Tools，它从两者中汲取了一些灵感。"),
            Section("库存追踪",
                Paragraph("插件会尽力追踪你的库存。部分库存只有在首次打开后才会被缓存。如果你看不到雇员、部队储物柜、幻化衣柜等，请先打开它们一次，否则插件无法缓存。"),
                Paragraph("一旦插件了解了你的物品，你就可以创建清单来缩小特定物品的搜索范围、帮助整理物品，以及做许多其他事情。")),
            Section("制作规划",
                Paragraph("插件有专门的制作窗口，可以创建你想制作的物品清单。它会生成计划，将每个物品拆解为各个部件，并告诉你缺少什么、所需物品在哪里，以及在哪里找到或购买缺少的物品。"),
                Paragraph("如果你用过 Teamcraft，你会很快上手。")),
            Section("物品信息",
                Paragraph("插件拥有相当全面的物品信息数据库。如果你用过 Garland Tools，这里提供的信息非常相似。点击插件内的物品图标总是会打开该物品的信息窗口。")),
            Section("高亮显示",
                Paragraph("使用物品清单或制作清单时，可以切换高亮。高亮会在游戏中标记物品，让你准确看到它们的位置。插件窗口处于活动状态时，勾选“高亮”复选框即可为该清单开启高亮。如需通过宏触发，请查看帮助中的命令部分并切换“后台”高亮。")),
            Section("更多",
                Paragraph("这是一份非常基础的指南。更多信息请查看 Wiki。"),
                Link("打开 Wiki", "https://github.com/Critical-Impact/InventoryTools/wiki/1.-Overview"))
        );
    }
}
