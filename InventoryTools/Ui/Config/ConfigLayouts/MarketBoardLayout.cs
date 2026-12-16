using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class MarketBoardLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("marketboard", "市场布告板",
            Paragraph("市场价格来自 Universalis 而不是游戏本身，因此是获取后缓存而非实时读取。"),
            Section("查询价格的服务器",
                Paragraph("这些服务器会合并为一个列表，下方额外服务器会添加到你的主服务器和当前服务器，而不是替换它们。"),
                Setting<MarketBoardUseHomeWorldSetting>("主服务器"),
                Setting<MarketBoardUseActiveWorldSetting>("当前服务器"),
                Setting<MarketBoardExtraWorldsSetting>("额外服务器")),
            Section("下载",
            Paragraph("是否自动下载价格数据？关闭后，必须按下“刷新市场价格”按钮才能下载物品价格。"),
                Setting<AutomaticallyDownloadPricesSetting>("自动下载价格"),
                Setting<MarketRefreshTimeHoursSetting>("价格保留时间（小时）"),
                Setting<MarketBoardSaleCountLimitSetting>("销售历史窗口（天）"))
        );
    }
}
