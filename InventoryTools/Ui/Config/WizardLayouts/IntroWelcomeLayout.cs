using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class IntroWelcomeLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("intro/welcome", "概览",
            Paragraph("亚拉戈工具箱主要有三大功能。接下来几页会简要介绍每一项，大约一分钟即可看完；之后也可以随时在帮助窗口中查看更多细节。"),
            Section("追踪你的背包",
                Paragraph("你所有角色、雇员、部队、鞍囊和幻化衣柜中的每件物品，都可以在一个地方搜索。")),
            Section("规划你的制作",
                Paragraph("将制作拆解为每个子物品，查看你已拥有什么，并找出其余物品在哪里购买或采集。")),
            Section("查询信息",
                Paragraph("涵盖物品、怪物、副本、NPC、飞空艇等的数据库，告诉你物品来自哪里以及有什么用途。"))
        );
    }
}
