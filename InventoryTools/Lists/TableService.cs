using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AllaganLib.Shared.Interfaces;
using AllaganLib.Shared.Services;
using CriticalCommonLib.Crafting;
using CriticalCommonLib.Interfaces;
using CriticalCommonLib.Services.Mediator;
using DalaMock.Host.Mediator;
using Dalamud.Plugin.Services;
using Dalamud.Bindings.ImGui;
using InventoryTools.Logic;
using InventoryTools.Logic.Filters;
using InventoryTools.Logic.Settings;
using InventoryTools.Mediator;
using InventoryTools.Services.Interfaces;
using Microsoft.Extensions.Logging;
using InventoryTools.Localization;

namespace InventoryTools.Lists;

public class TableService : DisposableMediatorBackgroundService
{
    private readonly IListService _listService;
    private readonly IFramework _framework;
    private readonly Func<FilterConfiguration, CraftItemTable> _craftItemTableFactory;
    private readonly Func<FilterConfiguration, FilterTable> _filterTableFactory;
    private readonly CraftReverseListDisplayFilter _craftReverseListDisplayFilter;
    private readonly InventoryToolsConfiguration _configuration;
    private ConcurrentDictionary<string, FilterTable> _itemListTables;
    private ConcurrentDictionary<string, CraftItemTable> _craftItemTables;

    public delegate void TableRefreshedDelegate(RenderTableBase table);
    public event TableRefreshedDelegate TableRefreshed;
    public BackgroundTaskQueue TableQueue { get; }

    public TableService(ILogger<TableService> logger, MediatorService mediatorService, IListService listService, BackgroundTaskQueue.Factory taskQueueFactory, IFramework framework, Func<FilterConfiguration, CraftItemTable> craftItemTableFactory, Func<FilterConfiguration, FilterTable> filterTableFactory, CraftReverseListDisplayFilter craftReverseListDisplayFilter, InventoryToolsConfiguration configuration) : base(logger, mediatorService)
    {
        _listService = listService;
        _framework = framework;
        _craftItemTableFactory = craftItemTableFactory;
        _filterTableFactory = filterTableFactory;
        _craftReverseListDisplayFilter = craftReverseListDisplayFilter;
        _configuration = configuration;
        _listService.ListConfigurationChanged += ListConfigurationChanged;
        _listService.ListTableConfigurationChanged += ListTableConfigurationChanged;
        _listService.ListRefreshed += ListRefreshed;
        _itemListTables = new ConcurrentDictionary<string, FilterTable>();
        _craftItemTables = new ConcurrentDictionary<string, CraftItemTable>();
        TableQueue = taskQueueFactory.Invoke("表格队列", 3);
        _framework.Update += OnUpdate;
        MediatorService.Subscribe<RequestTableUpdateMessage>(this, message => this.InvalidateTables(message.FilterConfiguration));
    }

    private void ListRefreshed(FilterConfiguration configuration)
    {
        RefreshTables(configuration);
    }

    private void OnUpdate(IFramework framework)
    {
        foreach (var filter in _itemListTables)
        {
            if (!filter.Value.InitialColumnSetupDone)
            {
                filter.Value.RefreshColumns();
                filter.Value.InitialColumnSetupDone = true;
            }
            if (filter.Value is { NeedsRefresh: true, Refreshing: false, FilterConfiguration.AllowRefresh: true })
            {
                RequestRefresh(filter.Value);
            }
        }
        foreach (var filter in _craftItemTables)
        {
            if (!filter.Value.InitialColumnSetupDone)
            {
                filter.Value.RefreshColumns();
                filter.Value.InitialColumnSetupDone = true;
            }
            if (filter.Value is { NeedsRefresh: true, Refreshing: false, FilterConfiguration.AllowRefresh: true })
            {
                RequestRefresh(filter.Value);
            }
        }
    }

    private void ListTableConfigurationChanged(FilterConfiguration configuration)
    {
        InvalidateTables(configuration);
    }

    private void ListConfigurationChanged(FilterConfiguration configuration)
    {
        InvalidateTables(configuration);
    }

    public void RefreshColumns(RenderTableBase renderTableBase, CancellationToken cancellationToken)
    {
        var filterConfiguration = renderTableBase.FilterConfiguration;
        renderTableBase.FreezeCols = filterConfiguration.FreezeColumns;
        if (filterConfiguration.Columns != null)
        {
            renderTableBase.Columns = filterConfiguration.Columns.ToList();
        }
    }

    public void RefreshCraftColumns(RenderTableBase renderTableBase, CancellationToken cancellationToken)
    {
        var filterConfiguration = renderTableBase.FilterConfiguration;
        renderTableBase.FreezeCols = filterConfiguration.FreezeColumns;
        if (filterConfiguration.CraftColumns != null)
        {
            renderTableBase.Columns = filterConfiguration.CraftColumns.ToList();
        }
    }

    public async Task RefreshTable(CraftItemTable craftItemTable, CancellationToken cancellationToken)
    {
        var filterConfiguration = craftItemTable.FilterConfiguration;

        RefreshCraftColumns(craftItemTable, cancellationToken);

        if (filterConfiguration.SearchResults != null && filterConfiguration.CraftList.BeenGenerated && filterConfiguration.CraftList.BeenUpdated)
        {
            Logger.LogTrace("制作表格：正在刷新");
            craftItemTable.CraftItems = filterConfiguration.CraftList.GetFlattenedMergedMaterials().Select(c => new SearchResult(c)).ToList();
            filterConfiguration.CraftList.ClearGroupCache();
            var outputList = filterConfiguration.CraftList.GetOutputList();
            craftItemTable.CraftGroups = outputList.Select(c => (c, GetCraftItems(c))).ToList();
            if (_craftReverseListDisplayFilter.CurrentValue(filterConfiguration) == true)
            {
                craftItemTable.CraftGroups.Reverse();
            }

            craftItemTable.IsSearching = false;
            craftItemTable.NeedsRefresh = false;
            craftItemTable.Refreshing = false;
            TableRefreshed?.Invoke(craftItemTable);
        }
        else
        {
            craftItemTable.NeedsRefresh = false;
            craftItemTable.Refreshing = false;
        }

        List<SearchResult> GetCraftItems(CraftGrouping c)
        {
            if (_craftReverseListDisplayFilter.CurrentValue(filterConfiguration) == true)
            {
                return c.CraftItems.Select(d => new SearchResult(d)).Reverse().ToList();
            }
            return c.CraftItems.Select(d => new SearchResult(d)).ToList();
        }
    }

    public async Task RefreshTable(FilterTable filterTable, CancellationToken cancellationToken)
    {
        RefreshColumns(filterTable, cancellationToken);

        var filterConfiguration = filterTable.FilterConfiguration;

        if (filterConfiguration.SearchResults != null)
        {
            if (filterConfiguration.FilterType == FilterType.SearchFilter
                || filterConfiguration.FilterType == FilterType.SortingFilter
                || filterConfiguration.FilterType == FilterType.CraftFilter)
            {
                var items = filterConfiguration.SearchResults.AsEnumerable();
                filterTable.IsSearching = false;
                var columns = filterTable.Columns;
                for (var index = 0; index < columns.Count; index++)
                {
                    var column = columns[index];
                    if (column.FilterText != "")
                    {
                        filterTable.IsSearching = true;
                    }
                    column.Column.InvalidateSearchCache();
                    items = column.Column.Filter(column, items);
                    if (filterTable.SortColumn != null && index == filterTable.SortColumn)
                    {
                        items = column.Column.Sort(column, filterTable.SortDirection ?? ImGuiSortDirection.None, items);
                    }
                }

                filterTable.SearchResults = items.ToList();
                filterTable.RenderSearchResults = filterTable.SearchResults.Where(item => !item.InventoryItem?.IsEmpty ?? false).ToList();
                filterTable.NeedsRefresh = false;
                TableRefreshed?.Invoke(filterTable);
            }
            else if(filterConfiguration.FilterType == FilterType.GameItemFilter)
            {
                var items = filterConfiguration.SearchResults.AsEnumerable();
                filterTable.IsSearching = false;
                var columns = filterTable.Columns;
                for (var index = 0; index < columns.Count; index++)
                {
                    var column = columns[index];
                    if (column.FilterText != "")
                    {
                        filterTable.IsSearching = true;
                    }
                    column.Column.InvalidateSearchCache();
                    items = column.Column.Filter(column, (IEnumerable<SearchResult>)items);
                    if (filterTable.SortColumn != null && index == filterTable.SortColumn)
                    {
                        items = column.Column.Sort(column, filterTable.SortDirection ?? ImGuiSortDirection.None, (IEnumerable<SearchResult>)items);
                    }
                }

                filterTable.SearchResults = items.Where(c => c.Item.NameString.ToString() != "").ToList();
                filterTable.RenderSearchResults = filterTable.SearchResults.ToList();
                filterTable.NeedsRefresh = false;
                TableRefreshed?.Invoke(filterTable);
            }
            else if(filterConfiguration.FilterType == FilterType.CuratedList)
            {
                var items = filterConfiguration.SearchResults.AsEnumerable();
                filterTable.IsSearching = false;
                var columns = filterTable.Columns;
                for (var index = 0; index < columns.Count; index++)
                {
                    var column = columns[index];
                    if (column.FilterText != "")
                    {
                        filterTable.IsSearching = true;
                    }

                    items = column.Column.Filter(column, items);
                    if (filterTable.SortColumn != null && index == filterTable.SortColumn)
                    {
                        items = column.Column.Sort(column, filterTable.SortDirection ?? ImGuiSortDirection.None, items);
                    }
                }
                filterTable.SearchResults = items.ToList();
                filterTable.RenderSearchResults = filterTable.SearchResults.ToList();
                filterTable.NeedsRefresh = false;
                TableRefreshed?.Invoke(filterTable);
            }
            else
            {
                var items = filterConfiguration.SearchResults.AsEnumerable();
                filterTable.IsSearching = false;
                var columns = filterTable.Columns;
                for (var index = 0; index < columns.Count; index++)
                {
                    var column = columns[index];
                    if (column.FilterText != "")
                    {
                        filterTable.IsSearching = true;
                    }
                    column.Column.InvalidateSearchCache();
                    items = column.Column.Filter(column, items);
                    if (filterTable.SortColumn != null && index == filterTable.SortColumn)
                    {
                        items = column.Column.Sort(column, filterTable.SortDirection ?? ImGuiSortDirection.None, items);
                    }
                }
                filterTable.SearchResults = items.Where(c => (c.InventoryItem?.FormattedName ?? "") != "").ToList();
                filterTable.RenderSearchResults = filterTable.SearchResults.ToList();
                filterTable.NeedsRefresh = false;
                TableRefreshed?.Invoke(filterTable);
            }
        }
        filterTable.MergedDisplayResults = BuildMergedDisplay(filterTable);
        filterTable.NeedsRefresh = false;
        filterTable.Refreshing = false;
    }



    public CraftItemTable GetCraftTable(FilterConfiguration configuration)
    {

        var filterKey = configuration.Key;
        if (!_craftItemTables.ContainsKey(filterKey))
        {
            CraftItemTable newTable = _craftItemTableFactory.Invoke(configuration);
            newTable.NeedsRefresh = true;
            _craftItemTables[filterKey] = newTable;
        }
        return _craftItemTables[filterKey];
    }

    public FilterTable GetListTable(FilterConfiguration configuration)
    {
        var filterKey = configuration.Key;
        if (!_itemListTables.ContainsKey(filterKey))
        {
            FilterTable newTable = _filterTableFactory.Invoke(configuration);
            newTable.NeedsRefresh = true;
            _itemListTables[filterKey] = newTable;
        }
        return _itemListTables[filterKey];
    }

    public bool HasCraftTable(FilterConfiguration configuration)
    {
        return _craftItemTables.ContainsKey(configuration.Key);
    }

    public bool HasListTable(FilterConfiguration configuration)
    {
        return _itemListTables.ContainsKey(configuration.Key);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await BackgroundProcessing(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {

        }
    }

    public void RefreshTables(FilterConfiguration filterConfiguration)
    {
        var filterTable = GetListTable(filterConfiguration);
        if (filterTable is { FilterConfiguration.AllowRefresh: true })
        {
            filterTable.NeedsRefresh = true;
            if (filterConfiguration.FilterType == FilterType.CraftFilter)
            {
                var craftItemTable = GetCraftTable(filterConfiguration);
                craftItemTable.NeedsRefresh = true;
            }
        }
    }

    public void InvalidateTables(FilterConfiguration filterConfiguration)
    {
        var filterTable = GetListTable(filterConfiguration);
        if (filterTable is { FilterConfiguration.AllowRefresh: true })
        {
            filterTable.NeedsRefresh = true;
            filterTable.InitialColumnSetupDone = false;
            if (filterConfiguration.FilterType == FilterType.CraftFilter)
            {
                var craftItemTable = GetCraftTable(filterConfiguration);
                craftItemTable.NeedsRefresh = true;
                craftItemTable.InitialColumnSetupDone = false;
            }
        }
    }

    private List<SearchResult>? BuildMergedDisplay(FilterTable filterTable)
    {
        var mergeSameSource = _configuration.MergeCraftListSameSource &&
                              (_configuration.MergeCraftListApplyToCraftWindow ||
                               _configuration.MergeCraftListApplyToItemWindow);
        if (!mergeSameSource)
        {
            return null;
        }

        var mergeNqHq = _configuration.MergeCraftListNqHq &&
                        (_configuration.MergeCraftListNqHqApplyToCraftWindow ||
                         _configuration.MergeCraftListNqHqApplyToItemWindow);
        var source = filterTable.SearchResults;
        var signature = ComputeMergedSignature(source, filterTable.SortColumn, filterTable.SortDirection, mergeNqHq);
        if (signature == filterTable.MergedDisplaySignature && filterTable.MergedDisplayResults != null)
        {
            return filterTable.MergedDisplayResults;
        }

        var merged = MergedSearchResults.Apply(source, mergeSameSource, mergeNqHq);
        if (filterTable.SortColumn is int sortIndex && sortIndex >= 0 &&
            sortIndex < filterTable.Columns.Count && filterTable.SortDirection != null)
        {
            var sortColumn = filterTable.Columns[sortIndex];
            merged = sortColumn.Column.Sort(sortColumn, filterTable.SortDirection.Value, merged).ToList();
        }

        filterTable.MergedDisplaySignature = signature;
        filterTable.MergedDisplayResults = merged;
        return merged;
    }

    private static long ComputeMergedSignature(List<SearchResult> source, int? sortColumn,
        ImGuiSortDirection? sortDirection, bool mergeNqHq)
    {
        unchecked
        {
            var hash = 17L;
            hash = hash * 31 + source.Count;
            hash = hash * 31 + (sortColumn ?? -1);
            hash = hash * 31 + (sortDirection == null ? -1 : (int)sortDirection.Value);
            hash = hash * 31 + (mergeNqHq ? 1 : 0);
            foreach (var result in source)
            {
                hash = hash * 31 + result.ItemId;
                hash = hash * 31 + (int)result.Flags;
                if (result.InventoryItem != null)
                {
                    hash = hash * 31 + (long)result.InventoryItem.RetainerId;
                    hash = hash * 31 + result.InventoryItem.Quantity;
                }
            }

            return hash;
        }
    }

    public Task RequestRefresh(FilterTable filterTable)
    {
        if (filterTable is { NeedsRefresh: true, Refreshing: false, FilterConfiguration.AllowRefresh: true })
        {
            filterTable.Refreshing = true;
            return TableQueue.QueueBackgroundWorkItemAsync(token => Task.Run(() => RefreshTable(filterTable, token), token));
        }

        return Task.CompletedTask;
    }

    public Task RequestRefresh(CraftItemTable craftItemTable)
    {
        if (craftItemTable is { NeedsRefresh: true, Refreshing: false, FilterConfiguration.AllowRefresh: true })
        {
            craftItemTable.Refreshing = true;
            return TableQueue.QueueBackgroundWorkItemAsync(token => Task.Run(() => RefreshTable(craftItemTable, token), token));
        }

        return Task.CompletedTask;
    }

    private async Task BackgroundProcessing(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var workItem =
                await TableQueue.DequeueAsync(stoppingToken);

            try
            {
                await workItem(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                Logger.LogError(ex,
                    "执行{WorkItem}时出错。", nameof(workItem));
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        Logger.LogTrace("正在停止服务{Type}（{This}）", GetType().Name, this);
        await base.StopAsync(cancellationToken);
        _framework.Update -= OnUpdate;
        _listService.ListConfigurationChanged -= ListConfigurationChanged;
        _listService.ListTableConfigurationChanged -= ListTableConfigurationChanged;
        _listService.ListRefreshed -= ListRefreshed;
        Logger.LogTrace("服务{Type}（{This}）已停止", GetType().Name, this);
    }
}