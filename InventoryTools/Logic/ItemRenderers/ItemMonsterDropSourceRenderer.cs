using System;
using System.Collections.Generic;
using System.Linq;
using AllaganLib.GameSheets.Caches;
using AllaganLib.GameSheets.Extensions;
using AllaganLib.GameSheets.ItemSources;
using AllaganLib.GameSheets.Sheets;
using CriticalCommonLib.Models;
using CriticalCommonLib.Services.Mediator;
using DalaMock.Host.Mediator;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Bindings.ImGui;
using InventoryTools.Mediator;
using InventoryTools.Ui;
using LuminaSupplemental.Excel.Model;
using OtterGui.Raii;
using InventoryTools.Localization;

namespace InventoryTools.Logic.ItemRenderers;

public class ItemMonsterDropSourceRenderer : ItemInfoRenderer<ItemMonsterDropSource>
{
    private readonly TerritoryTypeSheet _territoryTypeSheet;
    private readonly MapSheet _mapSheet;
    private readonly BNpcNameSheet _bnpcNameSheet;

    public ItemMonsterDropSourceRenderer(TerritoryTypeSheet territoryTypeSheet, ItemSheet itemSheet, MapSheet mapSheet,
        BNpcNameSheet bnpcNameSheet, ITextureProvider textureProvider, IDalamudPluginInterface dalamudPluginInterface) : base(textureProvider, dalamudPluginInterface, itemSheet, mapSheet)
    {
        _territoryTypeSheet = territoryTypeSheet;
        _mapSheet = mapSheet;
        _bnpcNameSheet = bnpcNameSheet;
    }

    public override RendererType RendererType => RendererType.Source;
    public override ItemInfoType Type => ItemInfoType.Monster;
    public override string SingularName => "怪物掉落";
    public override string PluralName => "怪物掉落";
    public override string HelpText => "该物品由怪物掉落？";
    public override bool ShouldGroup => true;

    public override Action<ItemSource> DrawTooltip => source =>
    {
        var asSource = AsSource(source);
        ImGui.Text("怪物：" + asSource.MobDrop.BNpcName.Value.Singular.ExtractText().ToTitleCase());

        ImGui.Text("位置：");
        using (ImRaii.PushIndent())
        {
            foreach (var groupedSpawns in asSource.BNpcName.MobSpawnPositions.GroupBy(c => c.TerritoryTypeId))
            {
                var map = _territoryTypeSheet.GetRowOrDefault(groupedSpawns.Key)?.Map;
                if (map != null)
                {
                    var spawns = string.Join(", ", groupedSpawns.Select(spawnPosition => $"{spawnPosition.Position.X}/{spawnPosition.Position.Y}"));
                    ImGui.Text(string.Format("{0}", map.FormattedName));
                    using (ImRaii.PushIndent())
                    {
                        ImGui.PushTextWrapPos();
                        ImGui.TextUnformatted(spawns);
                        ImGui.PopTextWrapPos();
                    }
                }
            }
        }
    };

    public override Func<ItemSource, string> GetName => source =>
    {
        var asSource = AsSource(source);

        return asSource.MobDrop.BNpcName.Value.Singular.ExtractText().ToTitleCase();
    };


    public override Func<ItemSource, int> GetIcon => _ => Icons.MobIcon;

    public override Func<ItemSource, List<MessageBase>?>? OnClick => source =>
    {
        var asSource = AsSource(source);

        return new List<MessageBase>()
            { new OpenCompendiumViewByTypeMessage(typeof(InventoryTools.Compendium.Types.BNpcCompendiumType), asSource.BNpcName.RowId) };
    };

    public override Func<ItemSource, string> GetDescription => source =>
    {
        var asSource = AsSource(source);
        return asSource.MobDrop.BNpcName.Value.Singular.ExtractText().ToTitleCase();
    };
}