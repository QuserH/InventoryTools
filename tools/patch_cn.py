# -*- coding: utf-8 -*-
"""
InventoryTools 汉化结构性补丁（AutoRetainer-zh 同款流程）

localize.py 只能处理「UI 调用参数 / 文本属性 / HelpMessage」这些上下文。
有些展示文本位于 return、switch、字典初始化等位置，用本脚本按英文原文重放。

上游同步后顺序执行：
    python tools/localize.py
    python tools/patch_cn.py

匹配原则：
- `old` 为英文原文（或 localize 之后的中文），`new` 为替换结果。
- 已经包含 `new` 视为已应用（幂等）。
- 两边都找不到 → 报错并以非零退出（说明上游改动过此处，需要人工处理）。
"""
import io
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

# (相对路径, 原文, 译文)
PATCHES = [
    # 空物品在提示里显示为「空」
    ("InventoryTools/Localizers/ItemLocalizer.cs",
     'return "Empty";',
     'return "空";'),
    # 15.1.x 新图鉴/工具提示的结构性文本
    ("InventoryTools/Compendium/Types/BNpcCompendiumType.cs",
     'private const string OpenWorldZoneType = "Open World";',
     'private const string OpenWorldZoneType = "野外";'),
    ("InventoryTools/Compendium/Types/BNpcCompendiumType.cs",
     'private const string OtherZoneType = "Other";',
     'private const string OtherZoneType = "其他";'),
    ("InventoryTools/Compendium/Types/BNpcCompendiumType.cs",
     'private const string NotAHuntMark = "Not a Hunt Mark";',
     'private const string NotAHuntMark = "非狩猎目标";'),
    ("InventoryTools/Compendium/Types/BNpcCompendiumType.cs",
     '?? "Unknown"',
     '?? "未知"'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.WeaponCoffers => "Weapon Coffers",',
     'CofferCategory.WeaponCoffers => "武器宝箱",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.JobArms => "Job Arms",',
     'CofferCategory.JobArms => "职业武器",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.ArmourCoffers => "Armour Coffers",',
     'CofferCategory.ArmourCoffers => "防具宝箱",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.AccessoryCoffers => "Accessory Coffers",',
     'CofferCategory.AccessoryCoffers => "饰品宝箱",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.GearSets => "Gear Sets",',
     'CofferCategory.GearSets => "套装",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.TreasureMaps => "Treasure Maps",',
     'CofferCategory.TreasureMaps => "藏宝图",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.TalesOfAdventure => "Tales of Adventure",',
     'CofferCategory.TalesOfAdventure => "冒险故事",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.Miscellaneous => "Miscellaneous",',
     'CofferCategory.Miscellaneous => "杂项",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.Coffers => "Coffers",',
     'CofferCategory.Coffers => "宝箱",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.CardPacks => "Card Packs",',
     'CofferCategory.CardPacks => "卡包",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.Logograms => "Logograms",',
     'CofferCategory.Logograms => "战技魔典",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'CofferCategory.AncientRecords => "Ancient Records",',
     'CofferCategory.AncientRecords => "古代记录",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'ItemInfoType.Loot => "Loot Container",',
     'ItemInfoType.Loot => "战利品容器",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'ItemInfoType.Coffer => "Coffer",',
     'ItemInfoType.Coffer => "宝箱",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'ItemInfoType.CardPack => "Card Pack",',
     'ItemInfoType.CardPack => "卡包",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'ItemInfoType.Logogram => "Logogram",',
     'ItemInfoType.Logogram => "战技魔典",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'ItemInfoType.Oizys => "Ancient Record (Oizys)",',
     'ItemInfoType.Oizys => "古代记录（奥伊兹）",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     'ItemInfoType.Auxesia => "Ancient Record (Auxesia)",',
     'ItemInfoType.Auxesia => "古代记录（奥克赛斯）",'),
    ("InventoryTools/Compendium/Types/CofferCompendiumType.cs",
     '_ => "Unknown",',
     '_ => "未知",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     'SectionName = locationType == XBMPetLocationType.Duty ? "Related Duty" : "Related Zone",',
     'SectionName = locationType == XBMPetLocationType.Duty ? "相关副本" : "相关区域",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     'return "Unknown";',
     'return "未知";'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     'return action.Value.Range > 5 ? "Ranged" : "Melee";',
     'return action.Value.Range > 5 ? "远程" : "近战";'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '1 => "Beastkin",',
     '1 => "兽类",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '2 => "Vilekin",',
     '2 => "虫类",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '3 => "Cloudkin",',
     '3 => "鸟类",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '4 => "Seedkin",',
     '4 => "植物类",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '5 => "Wavekin",',
     '5 => "水栖类",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '6 => "Scalekin",',
     '6 => "爬虫类",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '7 => "Soulkin",',
     '7 => "妖灵类",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '8 => "Ashkin",',
     '8 => "不死类",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     'XBMPetLocationType.Zone => "Zone",',
     'XBMPetLocationType.Zone => "区域",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     'XBMPetLocationType.Duty => "Duty",',
     'XBMPetLocationType.Duty => "副本",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '_ => "Unknown",',
     '_ => "未知",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     '_ => "None",',
     '_ => "无",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     'Label = weaponskill?.Name.ToImGuiString() ?? "Weaponskill",',
     'Label = weaponskill?.Name.ToImGuiString() ?? "战技",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     'Label = natureAbility?.Name.ToImGuiString() ?? "Ability",',
     'Label = natureAbility?.Name.ToImGuiString() ?? "能力",'),
    ("InventoryTools/Compendium/Types/XBMPetCompendiumType.cs",
     'return string.IsNullOrEmpty(locationName) ? "Unknown" : locationName;',
     'return string.IsNullOrEmpty(locationName) ? "未知" : locationName;'),
    ("InventoryTools/Compendium/Windows/CompendiumListWindow.cs",
     'var label = grouping.CurrentGroupLabel ?? "Current " + grouping.Name;',
     'var label = grouping.CurrentGroupLabel ?? "当前" + grouping.Name;'),
    ("InventoryTools/Compendium/Windows/CompendiumListWindow.cs",
     'public override string GenericName => CompendiumType.Plural + " Window";',
     'public override string GenericName => CompendiumType.Plural + " 窗口";'),
    ("InventoryTools/Compendium/Windows/CompendiumMapFeaturesWindow.cs",
     'WindowName = _territoryName + " - " + "POIs";',
     'WindowName = _territoryName + " - " + "兴趣点";'),
    ("InventoryTools/Compendium/Windows/CompendiumMapFeaturesWindow.cs",
     '?? "Unknown"',
     '?? "未知"'),
    ("InventoryTools/Compendium/Services/CompendiumMenuBuilder.cs",
     'string text = "All Items"',
     'string text = "全部物品"'),
    ("InventoryTools/Compendium/Services/CompendiumMenuBuilder.cs",
     'string text = "Try On"',
     'string text = "试穿"'),
    ("InventoryTools/Compendium/Services/CompendiumViewBuilder.cs",
     '?? "Unknown"',
     '?? "未知"'),
    ("InventoryTools/Logic/ItemRenderers/ItemFieldOpCofferSourceRenderer.cs",
     'return asSource.CofferType + " coffer";',
     'return asSource.CofferType + " 宝匣";'),
    ("InventoryTools/Logic/ItemRenderers/ItemBeastmasterFamiliarUseRenderer.cs",
     'return "Unlocks the " + GetFamiliarName(asSource) + " familiar for beastmasters";',
     'return "解锁 " + GetFamiliarName(asSource) + " 使魔（驯兽师）";'),
    ("InventoryTools/Logic/ItemRenderers/ItemBeastmasterFamiliarUseRenderer.cs",
     'return string.IsNullOrEmpty(name) ? "Unknown" : name.FirstCharToUpper();',
     'return string.IsNullOrEmpty(name) ? "未知" : name.FirstCharToUpper();'),
    ("InventoryTools/Logic/Settings/Abstract/MultipleListChoiceSetting.cs",
     'return items.Count == 0 ? "All lists" : $"{items.Count} lists selected";',
     'return items.Count == 0 ? "全部清单" : $"已选择 {items.Count} 个清单";'),
    ("InventoryTools/Tooltips/CuratedListTooltip.cs",
     'var newText = "\\nCurated Lists: " + string.Join(", ", matchedLists);',
     'var newText = "\\n精选清单：" + string.Join(", ", matchedLists);'),
    ("InventoryTools/Logic/Settings/TooltipCuratedListsSetting.cs",
     '"Which curated lists should be checked? If no lists are picked, every curated list is checked.";',
     '"应检查哪些精选清单？如果未选择任何清单，则检查全部精选清单。";'),
]


def apply(patch, dry=False):
    rel, old, new = patch
    path = os.path.join(ROOT, rel.replace("/", os.sep))
    if not os.path.exists(path):
        return "missing-file", None
    with io.open(path, encoding="utf-8-sig", errors="replace", newline="") as f:
        text = f.read()
    if new in text:
        return "already", None
    if old not in text:
        return "no-match", None
    if not dry:
        bom = open(path, "rb").read(3) == b"\xef\xbb\xbf"
        text = text.replace(old, new)
        data = text.encode("utf-8")
        if bom:
            data = b"\xef\xbb\xbf" + data
        open(path, "wb").write(data)
    return "applied", None


def main():
    dry = "--check" in sys.argv
    ok = 0
    failed = []
    for patch in PATCHES:
        status, _ = apply(patch, dry=dry)
        if status in ("applied", "already"):
            ok += 1
        else:
            failed.append((patch, status))
    print(f"patch_cn: {ok}/{len(PATCHES)} applied or already present")
    if failed:
        print("以下补丁需要人工处理：")
        for patch, status in failed:
            print(f"  - {patch[0]}: {status} ({patch[1]!r})")
        sys.exit(1)


if __name__ == "__main__":
    main()
