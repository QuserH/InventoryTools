# Allagan Tools
卫月插件，Fork自上游。因为原版作者没有适配国服，所以做了一个汉化+适配国服卫月的版本
解决的问题：
雇员背包，房屋、部队仓库等无法读取到道具数量的问题
还加入了一些特色小功能，自行探索

## 安装

在 Dalamud 的「设置 → 实验性 → 自定义插件仓库」中添加以下链接启用后直接搜索插件下载即可：

```
https://raw.githubusercontent.com/QuserH/zh-repo/main/pluginmaster.json
```

为了照顾蓝卫月玩家，第三方版本无法直接通过库链安装官库有的插件。
将Allagan Tools的标识由InventoryTools更改为了InventoryToolsZh。
所以，本地有Allagan Tools的库存数据，会自动迁移到本插件中复用。

同时，有一些插件是根据标识去寻找InventoryTools标识从而产生联动效果的
比如：Artisan 使用我的库链的版本
或者自己手动将识别标识符更改成InventoryToolsZh即可
