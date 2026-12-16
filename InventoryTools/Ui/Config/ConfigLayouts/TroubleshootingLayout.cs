using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class TroubleshootingLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("troubleshooting", "疑难解答",
            Paragraph("只有在遇到特定问题时才需要调整的时间参数。默认值适用于几乎所有人。"),
            Section("获取追踪器",
                Paragraph("获取追踪器会监视你的制作、采集和拾取，以便自动勾选制作清单。两个数值的单位均为秒，调高它们会以响应速度换取在慢速连接或繁忙机器上的可靠性。"),
                Setting<AcquisitionTrackerLoginDelaySetting>("登录后等待多久再开始扫描"),
                Setting<AcquisitionTrackerPersistStateSetting>("停止后继续追踪多久"))
        );
    }
}
