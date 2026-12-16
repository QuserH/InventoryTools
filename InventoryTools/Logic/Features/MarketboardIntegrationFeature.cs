using System.Collections.Generic;
using InventoryTools.Logic.Settings;
using InventoryTools.Logic.Settings.Abstract;
using InventoryTools.Ui.Config;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Logic.Features;

public class MarketboardIntegrationFeature : Feature
{
    public MarketboardIntegrationFeature(IEnumerable<ISetting> settings) : base(settings)
    {
    }

    public override PageLayout Build()
    {
        return Page("feature/marketboard", "市场布告板",
            Paragraph("价格来自 Universalis，而不是游戏本身。插件会下载价格并保留本地副本。开启后会定期自动下载价格；关闭后每次需要更新价格时都必须点击“刷新市场价格”。"),
            Setting<AutomaticallyDownloadPricesSetting>("自动下载价格"),
            Setting<MarketRefreshTimeHoursSetting>("价格保留小时数"),
            Setting<MarketBoardSaleCountLimitSetting>("包含的销售历史天数")
        );
    }
}
