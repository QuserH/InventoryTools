using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class IntroCraftingLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("intro/crafting", "制作",
            Paragraph("制作清单会把你想要制作的东西拆解为所有中间产物和原材料，然后与您已拥有的物品进行比对。"),
            Section("你将获得",
                Bullet("完整的材料树，而不仅仅是直接材料。"),
                Bullet("你已拥有的材料，以及它们由哪个角色或雇员持有。"),
                Bullet("在哪里购买或采集缺少的材料。"),
                Bullet("随着你获得物品而逐步减少的进度。")),
            Section("看一看",
                OpenWindow<CraftsWindow>("打开制作窗口"))
        );
    }
}
