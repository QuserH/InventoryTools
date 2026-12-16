using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class FilteringHelpLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("help/filtering", "筛选",
            Section("高级搜索语法",
                Paragraph("创建清单或搜索清单结果时，可以使用一系列运算符来细化搜索。可用运算符取决于搜索对象。"),
                Bullet("!  - 不包含输入内容的结果 - 文本和数字。"),
                Bullet("<  - 数值小于输入内容的结果 - 数字。"),
                Bullet(">  - 数值大于输入内容的结果 - 数字。"),
                Bullet(">= - 数值大于或等于输入内容的结果 - 数字。"),
                Bullet("<= - 数值小于或等于输入内容的结果 - 数字。"),
                Bullet("=  - 数值或文本与输入内容完全相等的结果 - 文本和数字。"),
                Bullet("&& 和 || - 分别表示 AND 和 OR，用于组合多个运算符。"))
        );
    }
}
