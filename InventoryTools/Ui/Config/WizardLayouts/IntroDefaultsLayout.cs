using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class IntroDefaultsLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("intro/defaults", "默认值",
            Paragraph("默认情况下，插件启用了一组默认功能。"),
            Paragraph("接下来的界面将显示最常用功能的设置。"),
            Paragraph("将鼠标悬停在 ? 图标上可查看每个设置的作用。")
        );
    }
}