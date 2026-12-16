using InventoryTools.EquipmentSuggest;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class IntroWindowsLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("intro/windows", "其他工具",
            Paragraph("有几个计算器独立于清单、制作和图鉴之外。它们都在任意亚拉戈工具箱窗口底部的菜单按钮中。"),
            Section("陆行鸟颜色计算器",
                Paragraph("选择你想要的陆行鸟颜色，它会计算出应该喂哪些果子以及顺序。锁定该序列后，它会追踪你的进度，并随着你喂养逐一勾选。"),
                OpenWindow<ChocoboColourWindow>("打开陆行鸟颜色计算器")),
            Section("装备推荐",
                Paragraph("选择一个职业，它会检查你所有角色和雇员拥有的全部装备，找出优于当前装备的物品，并综合物品等级与该职业真正关心的属性进行权衡。"),
                OpenWindow<EquipmentSuggestWindow>("打开装备推荐")),
            Section("两点值得了解",
                Paragraph("右键点击物品或表格行几乎总能发现比预想更多的选项，而在插件任意位置点击物品图标都会打开其完整信息页面。"))
        );
    }
}
