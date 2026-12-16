#pragma warning disable PendingExcelSchema
using System;
using System.Collections.Generic;
using System.Linq;
using AllaganLib.GameSheets.Caches;
using AllaganLib.GameSheets.Extensions;
using AllaganLib.GameSheets.ItemSources;
using AllaganLib.GameSheets.Model;
using AllaganLib.Shared.Extensions;
using DalaMock.Host.Mediator;
using Dalamud.Utility;
using InventoryTools.Compendium.Interfaces;
using InventoryTools.Compendium.Models;
using InventoryTools.Compendium.Sections.Options;
using InventoryTools.Compendium.Services;
using InventoryTools.Ui;
using Lumina.Excel;
using Lumina.Excel.Sheets;
using LuminaAction = Lumina.Excel.Sheets.Action;

namespace InventoryTools.Compendium.Types;

public enum XBMPetLocationType
{
    None,
    Zone,
    Duty,
}

public class XBMPetCompendiumType : CompendiumType<AllaganLib.GameSheets.LuminaSheets.XBMPet>
{
    private const int WeaponskillAbilityIndex = 0;
    private const int NatureAbilityIndex = 1;

    private readonly ExcelSheet<AllaganLib.GameSheets.LuminaSheets.XBMPet> _xbmPetSheet;
    private readonly ExcelSheet<Pet> _petSheet;
    private readonly ExcelSheet<LuminaAction> _actionSheet;
    private readonly ExcelSheet<ActionTransient> _actionTransientSheet;
    private readonly ExcelSheet<PlaceName> _placeNameSheet;
    private readonly ExcelSheet<ContentFinderCondition> _contentFinderConditionSheet;
    private readonly ExcelSheet<TerritoryType> _territoryTypeSheet;
    private readonly ItemInfoCache _itemInfoCache;
    private List<AllaganLib.GameSheets.LuminaSheets.XBMPet>? _rows;
    private Dictionary<uint, uint>? _placeNameToTerritoryType;
    private Dictionary<uint, ItemBeastmasterFamiliarUse>? _familiarToUnlockItem;

    public XBMPetCompendiumType(
        ExcelSheet<AllaganLib.GameSheets.LuminaSheets.XBMPet> xbmPetSheet,
        ExcelSheet<Pet> petSheet,
        ExcelSheet<LuminaAction> actionSheet,
        ExcelSheet<ActionTransient> actionTransientSheet,
        ExcelSheet<PlaceName> placeNameSheet,
        ExcelSheet<ContentFinderCondition> contentFinderConditionSheet,
        ExcelSheet<TerritoryType> territoryTypeSheet,
        ItemInfoCache itemInfoCache,
        CompendiumTable<AllaganLib.GameSheets.LuminaSheets.XBMPet>.Factory tableFactory,
        CompendiumColumnBuilder<AllaganLib.GameSheets.LuminaSheets.XBMPet>.Factory columnBuilder,
        CompendiumViewBuilder.Factory viewBuilderFactory) : base(tableFactory, columnBuilder, viewBuilderFactory)
    {
        _xbmPetSheet = xbmPetSheet;
        _petSheet = petSheet;
        _actionSheet = actionSheet;
        _actionTransientSheet = actionTransientSheet;
        _placeNameSheet = placeNameSheet;
        _contentFinderConditionSheet = contentFinderConditionSheet;
        _territoryTypeSheet = territoryTypeSheet;
        _itemInfoCache = itemInfoCache;
    }

    public override List<Type>? RelatedTypes => [typeof(AllaganLib.GameSheets.LuminaSheets.XBMPet)];

    public override ICompendiumTable<WindowState, MessageBase> BuildTable()
    {
        return Factory.Invoke(new CompendiumTableOptions<AllaganLib.GameSheets.LuminaSheets.XBMPet>()
        {
            Name = Plural,
            Columns = BuiltColumns,
            CompendiumType = this,
            Key = Key,
        });
    }

    public override string? GetName(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        return _petSheet.GetRowOrDefault(row.Pet.RowId)?.Name.ToImGuiString().FirstCharToUpper();
    }

    public override string? GetSubtitle(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        return GetFamilyName(row.Classification);
    }

    public override (string?, uint?) GetIcon(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        return (null, row.Icon);
    }

    public override uint GetRowId(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        return row.RowId;
    }

    public override AllaganLib.GameSheets.LuminaSheets.XBMPet GetRow(uint row)
    {
        return _xbmPetSheet.GetRowOrDefault(row) ?? default;
    }

    public override List<AllaganLib.GameSheets.LuminaSheets.XBMPet> GetRows()
    {
        return _rows ??= _xbmPetSheet.Where(c => c.Pet.RowId != 0).ToList();
    }

    public override bool HasRow(uint rowId)
    {
        if (rowId == 0)
        {
            return false;
        }

        var row = _xbmPetSheet.GetRowOrDefault(rowId);
        return row != null && row.Value.Pet.RowId != 0;
    }

    public override List<ICompendiumGrouping>? GetGroupings()
    {
        return
        [
            new CompendiumGrouping<AllaganLib.GameSheets.LuminaSheets.XBMPet>()
            {
                Key = "family",
                Name = "种族",
                GroupFunc = row => row.Classification,
                GroupMapping = family => GetFamilyName((byte)family),
            },
            new CompendiumGrouping<AllaganLib.GameSheets.LuminaSheets.XBMPet>()
            {
                Key = "location_type",
                Name = "位置类型",
                GroupFunc = row => GetLocationType(row),
                GroupMapping = locationType => GetLocationTypeName((XBMPetLocationType)locationType),
            },
        ];
    }

    public override void BuildColumns(CompendiumColumnBuilder<AllaganLib.GameSheets.LuminaSheets.XBMPet> builder)
    {
        builder.AddCompendiumOpenViewColumn(new()
        {
            Key = "icon",
            Name = "##Icon",
            HelpText = "使魔图标",
            Version = "15.0.14",
            ValueSelector = GetIcon,
            CompendiumType = this,
            RowIdSelector = row => row.RowId,
        });
        builder.AddStringColumn(new()
        {
            Key = "name",
            Name = "名称",
            HelpText = "使魔名称",
            Version = "15.0.14",
            ValueSelector = GetName,
        });

        var grouping = builder.CompendiumGrouping?.Key;
        if (grouping != "family")
        {
            builder.AddStringColumn(new()
            {
                Key = "family",
                Name = "种族",
                HelpText = "使魔所属的怪物种族",
                Version = "15.0.14",
                ValueSelector = row => GetFamilyName(row.Classification),
            });
        }

        builder.AddCompendiumLinkColumn(new()
        {
            Key = "location",
            Name = "位置",
            HelpText = "使魔所在的区域或副本。点击可打开对应区域或副本。",
            Version = "15.0.14",
            ValueSelector = GetLocationName,
            RowRefSelector = GetLocationRowRef,
        });

        if (grouping != "location_type")
        {
            builder.AddStringColumn(new()
            {
                Key = "location_type",
                Name = "位置类型",
                HelpText = "使魔是在区域中还是在副本中出现？",
                Version = "15.0.14",
                ValueSelector = row => GetLocationTypeName(GetLocationType(row)),
            });
        }

        builder.AddStringColumn(new()
        {
            Key = "weaponskill",
            Name = "战技",
            HelpText = "可命令使魔使用的战技",
            Version = "15.0.14",
            ValueSelector = row => FormatSkillSummary(GetAbility(row, WeaponskillAbilityIndex), row.Description.ToImGuiString()),
        });
        builder.AddStringColumn(new()
        {
            Key = "ability",
            Name = "能力",
            HelpText = "使魔在“与自然合一”效果下可使用的能力",
            Version = "15.0.14",
            ValueSelector = row => FormatSkillSummary(GetAbility(row, NatureAbilityIndex), row.TrickDescription.ToImGuiString()),
        });
        builder.AddStringColumn(new()
        {
            Key = "auto_attack",
            Name = "自动攻击",
            HelpText = "使魔的自动攻击是近战还是远程？",
            Version = "15.0.14",
            ValueSelector = GetAutoAttackType,
        });
        builder.AddItemColumn(new()
        {
            Key = "unlock_item",
            Name = "解锁物品",
            HelpText = "解锁该使魔的物品（如果有）",
            Version = "15.0.14",
            ValueSelector = row => GetUnlockItem(row)?.Item.RowId,
        });
        builder.AddItemSourcesColumn(new()
        {
            Key = "unlock_item_sources",
            Name = "解锁物品来源",
            HelpText = "解锁使魔所需物品的来源",
            Version = "15.0.14",
            ValueSelector = GetUnlockItemSources,
        });
    }

    public override void BuildViewFields(CompendiumViewBuilder viewBuilder, AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        viewBuilder.SetupDefaults(this, row);
        viewBuilder.Description = row.Description.ToImGuiString();

        var locationType = GetLocationType(row);
        viewBuilder.AddTag(() => GetFamilyName(row.Classification), () => "使魔所属的怪物种族。");
        viewBuilder.AddTag(() => "自动攻击：" + GetAutoAttackType(row), () => "使魔自动攻击的射程类型。");

        viewBuilder.AddMetadataSection(new MetadataSectionOptions()
        {
            SectionKey = "details",
            SectionName = "详情",
            Rows =
            [
                new MetadataSectionOptions.Row { Label = "种族", Value = () => GetFamilyName(row.Classification) },
                new MetadataSectionOptions.Row { Label = "位置", Value = () => GetLocationName(row) },
                new MetadataSectionOptions.Row { Label = "位置类型", Value = () => GetLocationTypeName(locationType) },
                new MetadataSectionOptions.Row { Label = "自动攻击", Value = () => GetAutoAttackType(row) },
            ],
        });

        var weaponskill = GetAbility(row, WeaponskillAbilityIndex);
        var natureAbility = GetAbility(row, NatureAbilityIndex);
        viewBuilder.AddMetadataSection(new MetadataSectionOptions()
        {
            SectionKey = "skills",
            SectionName = "技能",
            Rows =
            [
                new MetadataSectionOptions.Row
                {
                    Label = weaponskill?.Name.ToImGuiString() ?? "战技",
                    Value = () => GetSkillDescription(weaponskill, row.TrickDescription.ToImGuiString()),
                },
                new MetadataSectionOptions.Row
                {
                    Label = natureAbility?.Name.ToImGuiString() ?? "能力",
                    Value = () => GetSkillDescription(natureAbility, row.TemperedDescription.ToImGuiString()),
                },
            ],
        });

        var locationRef = GetLocationRowRef(row);
        if (locationRef != null)
        {
            viewBuilder.AddSingleRowRefSection(new SingleRowRefSectionOptions()
            {
                SectionKey = "location",
                SectionName = locationType == XBMPetLocationType.Duty ? "相关副本" : "相关区域",
                RelatedRef = locationRef.Value,
            });
        }

        var unlockItem = GetUnlockItem(row);
        if (unlockItem != null)
        {
            viewBuilder.AddSingleRowRefSection(new SingleRowRefSectionOptions()
            {
                SectionKey = "unlock_item",
                SectionName = "解锁物品",
                RelatedRef = unlockItem.Item.Base.AsUntypedRowRef(),
            });
            viewBuilder.AddItemSourcesSection(new ItemSourcesSectionOptions()
            {
                SectionKey = "unlock_item_sources",
                SectionName = "解锁物品来源",
                Sources = GetUnlockItemSources(row),
                SourceType = SourceType.Source,
            });
        }
    }

    public ItemBeastmasterFamiliarUse? GetUnlockItem(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        _familiarToUnlockItem ??= _itemInfoCache
            .GetItemUsesByType<ItemBeastmasterFamiliarUse>(ItemInfoType.BeastmasterFamiliar)
            .GroupBy(c => c.Familiar.RowId)
            .ToDictionary(c => c.Key, c => c.First());
        return _familiarToUnlockItem.GetValueOrDefault(row.RowId);
    }

    private List<ItemSource> GetUnlockItemSources(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        var unlockItem = GetUnlockItem(row);
        if (unlockItem == null)
        {
            return [];
        }

        return _itemInfoCache.GetItemSources(unlockItem.Item.RowId) ?? [];
    }

    public override bool HasLocation => true;

    public override ILocation? GetLocation(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        var territoryType = GetTerritoryType(row);
        if (territoryType == null)
        {
            return null;
        }

        return new TerritoryLocation(territoryType.Value);
    }

    public XBMPetLocationType GetLocationType(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        if (row.Location.RowId == 0)
        {
            return XBMPetLocationType.None;
        }

        return row.LocationKey switch
        {
            1 => XBMPetLocationType.Zone,
            2 => XBMPetLocationType.Duty,
            _ => XBMPetLocationType.None,
        };
    }

    public string GetLocationName(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        var locationName = GetLocationType(row) switch
        {
            XBMPetLocationType.Zone => _placeNameSheet.GetRowOrDefault(row.Location.RowId)?.Name.ToImGuiString(),
            XBMPetLocationType.Duty => _contentFinderConditionSheet.GetRowOrDefault(row.Location.RowId)?.Name.ToImGuiString().FirstCharToUpper(),
            _ => null,
        };

        return string.IsNullOrEmpty(locationName) ? "未知" : locationName;
    }

    public TerritoryType? GetTerritoryType(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        switch (GetLocationType(row))
        {
            case XBMPetLocationType.Zone:
                _placeNameToTerritoryType ??= BuildPlaceNameToTerritoryType();
                if (_placeNameToTerritoryType.TryGetValue(row.Location.RowId, out var territoryTypeId))
                {
                    return _territoryTypeSheet.GetRowOrDefault(territoryTypeId);
                }

                return null;
            case XBMPetLocationType.Duty:
                var contentFinderCondition = _contentFinderConditionSheet.GetRowOrDefault(row.Location.RowId);
                if (contentFinderCondition == null || contentFinderCondition.Value.TerritoryType.RowId == 0)
                {
                    return null;
                }

                return contentFinderCondition.Value.TerritoryType.ValueNullable;
            default:
                return null;
        }
    }

    public RowRef? GetLocationRowRef(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        switch (GetLocationType(row))
        {
            case XBMPetLocationType.Zone:
                return GetTerritoryType(row)?.AsUntypedRowRef();
            case XBMPetLocationType.Duty:
                var contentFinderCondition = _contentFinderConditionSheet.GetRowOrDefault(row.Location.RowId);
                if (contentFinderCondition == null || !contentFinderCondition.Value.Content.Is<InstanceContent>())
                {
                    return null;
                }

                return contentFinderCondition.Value.Content;
            default:
                return null;
        }
    }

    private Dictionary<uint, uint> BuildPlaceNameToTerritoryType()
    {
        var placeNameToTerritoryType = new Dictionary<uint, uint>();
        foreach (var territoryType in _territoryTypeSheet)
        {
            if (territoryType.Map.RowId == 0 || territoryType.ContentFinderCondition.RowId != 0 || territoryType.TerritoryIntendedUse.RowId != 1)
            {
                continue;
            }

            placeNameToTerritoryType.TryAdd(territoryType.PlaceName.RowId, territoryType.RowId);
        }

        return placeNameToTerritoryType;
    }

    private LuminaAction? GetAbility(AllaganLib.GameSheets.LuminaSheets.XBMPet row, int abilityIndex)
    {
        var pet = _petSheet.GetRowOrDefault(row.Pet.RowId);
        if (pet == null)
        {
            return null;
        }

        var abilityId = pet.Value.Abilities[abilityIndex].RowId;
        if (abilityId == 0)
        {
            return null;
        }

        return _actionSheet.GetRowOrDefault(abilityId);
    }

    private string GetSkillDescription(LuminaAction? action, string summary)
    {
        if (action != null)
        {
            var description = _actionTransientSheet.GetRowOrDefault(action.Value.RowId)?.Description.ToImGuiString();
            if (!string.IsNullOrEmpty(description))
            {
                return description;
            }
        }

        return summary;
    }

    private string FormatSkillSummary(LuminaAction? action, string summary)
    {
        var name = action?.Name.ToImGuiString();
        if (string.IsNullOrEmpty(name))
        {
            return summary;
        }

        if (string.IsNullOrEmpty(summary))
        {
            return name;
        }

        return name + ": " + summary;
    }

    private string GetAutoAttackType(AllaganLib.GameSheets.LuminaSheets.XBMPet row)
    {
        var action = _actionSheet.GetRowOrDefault(row.Action.RowId);
        if (action == null || row.Action.RowId == 0)
        {
            return "未知";
        }

        return action.Value.Range > 5 ? "远程" : "近战";
    }

    private string GetFamilyName(byte family)
    {
        return family switch
        {
            1 => "兽类",
            2 => "虫类",
            3 => "鸟类",
            4 => "植物类",
            5 => "水栖类",
            6 => "爬虫类",
            7 => "妖灵类",
            8 => "不死类",
            _ => "未知",
        };
    }

    private string GetLocationTypeName(XBMPetLocationType locationType)
    {
        return locationType switch
        {
            XBMPetLocationType.Zone => "区域",
            XBMPetLocationType.Duty => "副本",
            _ => "无",
        };
    }

    public override string Singular => "使魔";
    public override string Plural => "使魔";
    public override string Description => "可被驯兽师驯服的使魔。";
    public override string Key => "familiars";
    public override (string?, uint?) Icon => (null, 242001);
}
