using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.WizardLayouts;

public class AboutHelpLayout : ContentLayout
{
    public override PageLayout Build()
    {
        return Page("help/about", "关于",
            Paragraph("本插件是利用我的部分业余时间编写的。这是出于热爱的作品，希望我能持续发布更新一段时间。"),
            Paragraph("如果遇到任何问题，请通过插件安装器的反馈按钮提交反馈。"),
            Section("链接",
                Link("打开 Wiki", "https://github.com/Critical-Impact/InventoryTools/wiki/1.-Overview"),
                Link("报告问题", "https://github.com/Critical-Impact/InventoryTools/issues"))
        );
    }
}
