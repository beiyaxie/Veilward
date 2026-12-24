# Veilward 物品总表与预算

> 状态：v0.1 内容框架草案。  
> 目标：v1.0 最终物品数控制在 **345～360** 件；本文件锁定分类、来源和命名骨架，具体数值在 `07_WEAPONS_ARMOR.md` 与 `17_BALANCE_NUMBERS.md` 中确定。

---

## 1. 物品预算总表

| 类别 | 目标数量 | 说明 |
|---|---:|---|
| 武器 / 工具 | 94 | 16 主线 Boss × 5 + 6 Mini × 1 + 探索/起始/事件武器 |
| 护甲 | 35 | 10 条护甲路线（部分含职业头部分支） |
| 饰品 / 移动装备 | 24 | 含早期移动、Boss 饰品、终局饰品、翅膀类 |
| Oath / Sigil | 32 | 12 Oath + 20 Sigil |
| Boss / Mini 材料与召唤物 | 38 | 16 Boss 材料 + 16 召唤物 + 6 Mini 材料 |
| 消耗品 / 药水 / 食物 | 18 | 战斗、探索、制作、事件增益 |
| 事件 / 挑战奖励物品 | 20 | 非武器/防具的时装、材料、装饰、票券类 |
| NPC 商店 / 任务 / 工作站 | 15 | 5 NPC 相关独特物品与工作站 |
| 群落资源 / 矿石 / 种子 / 材料 | 18 | 3 群落核心材料 |
| 放置物 / 奖杯 / 家具 / Lore / 时装 | 56 | 16 Boss 奖杯、16 面具、8 Lore、6 旗帜、10 家具/装饰 |
| **合计** | **350** | 落在 345～360 目标区间内 |

> 完整数值表将在逐项实现前锁定；本表用于防止内容膨胀。

---

## 2. 物品命名与 ID 约定

- 文档 ID 使用 `snake_case`，代码注册名按 `05_CONTENT_STANDARDS.md` 转为 `PascalCase`；
- 以下表格中的“ID 后缀”用于形成完整文档 ID：
  - 材料：`item_material_<snake>`
  - 武器：`item_weapon_<snake>`
  - 护甲：`item_armor_<line>_<piece>`
  - 饰品：`item_accessory_<snake>`
  - Oath/Sigil：`oath_<snake>` / `sigil_<snake>`
  - 召唤物：`item_summon_<snake>`
- 英文名称为工作名，中文名称为工作译名，显示名可以在本地化中微调。

---

## 3. Boss 材料、召唤物与专属武器

### 3.1 Pre-Hardmode

| Boss | 主材料 | 召唤物 | 近战武器 | 远程武器 | 魔法武器 | 召唤武器 | 共享/Weave 武器 | 饰品/特殊 |
|---|---|---|---|---|---|---|---|---|
| P1 Mothlight Matron | `Mothlight Dust` 蛾光粉 | `Gossamer Lure` 游丝诱饵 | `Mothlight Blade` 蛾光刃 | `Matron's Spindle` 母蛾纺锤 | `Luminous Cocoon` 光茧杖 | `Mothling Staff` 小蛾法杖 | `Thread of Dawn` 晨线 | `Mothlight Charm` 蛾光护符 |
| P2 The Needlefang | `Needle Fang` 针牙 | `Serrated Lure` 锯齿诱饵 | `Fangpiercer` 穿牙剑 | `Needlefang Repeater` 针牙连弩 | `Needle Shard Staff` 针晶法杖 | `Burrow Fang Staff` 钻牙法杖 | `Tension Wire` 张力丝 | `Needlefang Pendant` 针牙坠饰 |
| P3 Loomwarden | `Warden's Weft` 守望纬线 | `Loom Seal` 织机印记 | `Warden's Loomblade` 守幕织刃 | `Spindle Volley` 纺锤连射 | `Warden's Warp` 守望经线 | `Loom Sentinel Staff` 织机哨卫杖 | `Loomwarden's Thread` 守望之线 | `Oath Anchor` 誓约锚饰 |
| P4 The Unraveling Hand | `Unraveled Knot` 散线结 | `Frayed Offering` 散线祭品 | `Hand of Severance` 断线之手 | `Frayed Bolt Launcher` 散线弩 | `Unraveling Ray` 散线射线 | `Handshard Summon` 手骸召唤杖 | `Severing Thread` 断线 | `Unraveling Band` 散线指环 |

### 3.2 Hardmode

| Boss | 主材料 | 召唤物 | 近战武器 | 远程武器 | 魔法武器 | 召唤武器 | 共享/Weave 武器 | 饰品/特殊 |
|---|---|---|---|---|---|---|---|---|
| H1 Spindle Wraith | `Spindle Wraith Core` 纺锤幽核 | `Wraith Spindle` 幽影纺锤 | `Wraith Spindleblade` 幽影纺刃 | `Spindle Wraith Bow` 幽影弓 | `Wraith Spindle Staff` 幽影法杖 | `Spindle Wisp Staff` 纺锤灵杖 | `Wraith Thread` 幽丝 | `Wraith's Tension` 幽影张力 |
| H2 The Spoolwyrm | `Spoolwyrm Scale` 线轴蠕鳞 | `Spoolwyrm Bait` 线轴蠕饵 | `Spoolwyrm Fangs` 线轴双牙 | `Spool Cannon` 线轴炮 | `Spoolwyrm Coil Staff` 线轴盘杖 | `Spoolworm Staff` 线虫法杖 | `Spool Chain` 线轴链 | `Spoolwyrm Sash` 线轴腰带 |
| H3 The Frayed Choir | `Choir Shard` 唱诗碎片 | `Hymnal of Fraying` 散线赞美诗 | `Choirbreaker Blade` 破唱之刃 | `Hymnbow` 赞美诗弓 | `Requiem Staff` 安魂法杖 | `Choirling Staff` 唱诗灵杖 | `Dissonant Thread` 不谐之线 | `Frayed Choir Bell` 散线唱铃 |
| H4 Stitchwork Colossus | `Colossus Stitch` 巨像缝线 | `Stitchwork Idol` 缝线神像 | `Colossus Needle` 巨像缝针 | `Stitchwork Cannon` 缝线炮 | `Stitchwork Sigil Staff` 缝线符杖 | `Stitched Guardian Staff` 缝卫法杖 | `Colossus Anchor` 巨像锚线 | `Colossus Carapace` 巨像甲壳 |
| H5 The Unraveling Herald | `Herald's Fray` 先驱散线 | `Herald Token` 先驱信物 | `Herald's Severance` 先驱断裁 | `Herald's Longbow` 先驱长弓 | `Herald's Unraveling` 先驱散线杖 | `Herald's Envoy Staff` 先驱使徒杖 | `Herald's Warp` 先驱经线 | `Herald's Seal` 先驱封印 |

### 3.3 Post-Moon Lord

| Boss | 主材料 | 召唤物 | 近战武器 | 远程武器 | 魔法武器 | 召唤武器 | 共享/Weave 武器 | 饰品/特殊 |
|---|---|---|---|---|---|---|---|---|
| PM1 Loomguard Ascendant | `Ascendant Loomcore` 升格织核 | `Ascendant Sigil` 升格印记 | `Ascendant Loomblade` 升格织刃 | `Loomguard Repeater` 织卫连射 | `Ascendant Warp Staff` 升格经杖 | `Loomguard Sentinel Staff` 织卫法杖 | `Ascendant Thread` 升格之线 | `Loomguard Crest` 织卫纹章 |
| PM2 Mothqueen Ascendant | `Mothqueen Scale` 蛾后鳞粉 | `Mothqueen Crown` 蛾后王冠 | `Mothqueen Talons` 蛾后之爪 | `Mothqueen Needlebow` 蛾后针弓 | `Mothqueen Wing Staff` 蛾后翼杖 | `Mothqueen Brood Staff` 蛾后虫群杖 | `Mothqueen Silk` 蛾后丝 | `Ascendant Mothwing` 升格蛾翼 |
| PM3 The Spindle of Stars | `Star Spindle Core` 星纺核 | `Star Spindle Key` 星纺钥匙 | `Starspindle Blade` 星纺刃 | `Starweft Bow` 星纬弓 | `Starspindle Staff` 星纺法杖 | `Starling Staff` 星灵法杖 | `Star Thread` 星丝 | `Starspindle Charm` 星纺护符 |
| PM4 The Frayed Oracle | `Oracle's Eye` 先知之眼 | `Frayed Eye` 散线之眼 | `Oracle's Severing Edge` 先知断刃 | `Oracle's Gaze` 先知凝视 | `Oracle's Prophecy Staff` 先知预言杖 | `Oracle's Echo Staff` 先知回声杖 | `Oracle's Weave` 先知之织 | `Oracle's Third Eye` 先知第三眼 |
| PM5 Echo of the Unraveler | `Echoing Fray` 回响散线 | `Echo Chime` 回声铃 | `Echoing Severance` 回响断裁 | `Echoing Volley` 回响齐射 | `Echoing Thread Staff` 回响线杖 | `Echoing Summons` 回响召唤杖 | `Echoing Weft` 回响纬线 | `Echoing Heart` 回响之心 |
| PM6 The Unwoven King | `Unwoven Crown Shard` 未织王冠碎片 | `Unwoven Crown` 未织王冠 | `Unwoven King's Edge` 未织王刃 | `Unwoven King's Arbalest` 未织王弩 | `Unwoven Crown Staff` 未织王冠杖 | `Unwoven King's Court` 未织王庭杖 | `Unwoven Thread` 未织之线 | `Unwoven King's Mantle` 未织王披风 |
| PM7 The Unraveler | `The Final Fray` 终末散线 | `Last Spindle` 终焉纺锤 | `Unraveler's End` 终焉断刃 | `Last Thread Bow` 终线弓 | `The Unraveler's Staff` 散线者法杖 | `Final Tapestry Staff` 终织法杖 | `End of the Tapestry` 织末之线 | `Unraveler's Tear` 散线者之泪 |

### 3.4 起始/探索/事件/Miniboss 武器

| 来源 | 类型 | 英文工作名 | 中文工作名 |
|---|---|---|---|
| 起始/探索 | 共享 Weave 工具/武器 | `Loomneedle` | 织针 |
| Gossamer Reach 探索 | 魔法 | `Gossamer Wand` | 游丝法杖 |
| Gossamer Reach 探索 | 近战 | `Silkblade` | 游丝刃 |
| Loom Sanctum 宝箱 | 召唤 | `Loomling Call` | 织灵召唤 |
| M1 Gossamer Stalker | 武器/饰品材料 | `Stalker's Thread` | 猎行者之丝 |
| M2 Spool Mimic | 武器/材料 | `Mimic Spool` | 拟怪线轴 |
| M3 Stitchbound Knight | 近战 | `Stitchbound Edge` | 缚线刃 |
| M4 Needlewing Matriarch | 远程 | `Needlewing Fan` | 针翼扇 |
| M5 Frayed Echo | 魔法/召喚材料 | `Echo Fragment` | 残响碎片 |
| M6 Loomguard Prime | 武器/饰品材料 | `Prime Loomcore` | 原型织核 |
| E1 Mothfall | 时装/材料 | `Mothfall Wing` | 蛾落之翼 |
| E2 Silkstorm | 召唤/武器材料 | `Silkstorm Spool` | 丝暴线轴 |
| E3 Unraveling Tide | 武器材料 | `Tidebound Weft` | 潮缚纬线 |
| E4 Loomquake | 武器材料 | `Quake Thread` | 震荡线 |
| E5 Weft Trials | 终局武器奖励 | `Trial of the Weft` | 纬线试炼之证 |

> 说明：表中已列出 16×5 + 14 件核心武器/工具；剩余武器/工具数量由 Boss 变体/事件奖励/NPC 商店补齐，最终在 `07_WEAPONS_ARMOR.md` 逐项确认。

---

## 4. 护甲路线（10 条 / 约 35 件）

| 阶段 | 路线 | 英文名 | 中文名 | 职业覆盖 | 来源 |
|---:|---|---|---|---|---|
| Pre-HM | Armor-L1 | Gossamer Armor | 游丝套 | 魔法/召唤（双头部） | P1 / Gossamer 材料 |
| Pre-HM | Armor-L2 | Needlefang Armor | 针牙套 | 近战/远程（双头部） | P2 材料 |
| Pre-HM | Armor-L3 | Loomwarden Armor | 守幕套 | 坦克/近战 | P3 材料 / Loom Sanctum |
| HM | Armor-L4 | Spindle Wraith Armor | 纺锤幽影套 | 近战/远程（双头部） | H1 材料 |
| HM | Armor-L5 | Frayed Armor | 散线套 | 魔法/召唤（双头部） | H3 材料 |
| HM | Armor-L6 | Herald Armor | 先驱套 | 全职业/Weave | H5 材料 |
| Post-ML | Armor-L7 | Loomguard Ascendant Armor | 升格织卫套 | 近战 | PM1 材料 |
| Post-ML | Armor-L8 | Mothqueen Ascendant Armor | 升格蛾后套 | 远程/召唤（双头部） | PM2 材料 |
| Post-ML | Armor-L9 | Starweave Armor | 星织套 | 魔法 | PM3 材料 |
| Post-ML | Armor-L10 | Unraveler Armor | 散线者套 | 全职业/高风险 | PM7 / 终局材料 |

- 每条路线至少包含 Chest + Legs + 对应头部，双头部路线为 4 件；
- 每条路线将有明确的套装效果和职业定位，具体数值在 `07_WEAPONS_ARMOR.md` 中定义；
- 护甲件数合计约 35 件。

---

## 5. 饰品与移动装备（24 件草案）

### Pre-Hardmode
- `Mothlight Charm` 蛾光护符 — 基础 Weave 辅助；
- `Needlefang Pendant` 针牙坠饰 — 远程/暴击；
- `Loomstep Boots` 织步靴 — 早期移动；
- `Oath Anchor` 誓约锚饰 — 切换/保存 Oath 辅助；
- `Gossamer Wings` 游丝翼 — 早期飞行/缓降（或 Pre-HM 后段）；
- `Threadbound Band` 缚线指环 — 织痕持续/张力。

### Hardmode / Post-ML
- `Wraith's Tension` 幽影张力；
- `Spoolwyrm Sash` 线轴腰带；
- `Frayed Choir Bell` 散线唱铃；
- `Colossus Carapace` 巨像甲壳；
- `Herald's Seal` 先驱封印；
- `Loomguard Crest` 织卫纹章；
- `Ascendant Mothwing` 升格蛾翼；
- `Starspindle Charm` 星纺护符；
- `Oracle's Third Eye` 先知第三眼；
- `Echoing Heart` 回响之心；
- `Unwoven King's Mantle` 未织王披风；
- `Unraveler's Tear` 散线者之泪；
- `Weaver's Stitch` 织者缝线（Oath/Sigil 辅助）；
- `Warden's Warp Cloak` 守幕经线披风；
- `Mothkeeper's Charm` 守蛾人护符；
- `Spindlewright's Loupe` 纺锤匠放大镜；
- `Archivist's Lens` 记线人透镜；
- `Returned's Charm` 归线者护符。

具体数值、堆叠和获取方式在 `07_WEAPONS_ARMOR.md` 中完成。

---

## 6. Oath（12 个草案）

| ID | 英文名 | 中文名 | 定位 |
|---|---|---|---|
| `oath_loom` | Oath of the Loom | 织机誓约 | 平衡/织线通用 |
| `oath_moth` | Oath of the Moth | 飞蛾誓约 | 机动/闪避 |
| `oath_spindle` | Oath of the Spindle | 纺锤誓约 | 攻速/节奏 |
| `oath_warden` | Oath of the Warden | 守望誓约 | 防御/团队 |
| `oath_unraveler` | Oath of the Unraveler | 散线誓约 | 爆发/风险 |
| `oath_mothkeeper` | Oath of the Mothkeeper | 守蛾誓约 | 召唤/辅助 |
| `oath_weaver` | Oath of the Weaver | 织命誓约 | 技能循环 |
| `oath_frayed` | Oath of the Frayed | 散线之誓 | 持续/异常 |
| `oath_needle` | Oath of the Needle | 针誓约 | 暴击/单体 |
| `oath_warp` | Oath of the Warp | 经线誓约 | 控场/位置 |
| `oath_weft` | Oath of the Weft | 纬线誓约 | 连携/多目标 |
| `oath_last_thread` | Oath of the Last Thread | 终线誓约 | 终局/高风险 |

---

## 7. Sigil（20 个草案）

| 阶段 | ID | 英文名 | 中文名 | 方向 |
|---:|---|---|---|---|
| Pre-HM | `sigil_gossamer` | Sigil of Gossamer | 游丝符印 | 织痕/织线 |
| Pre-HM | `sigil_needle` | Sigil of the Needle | 针符印 | 暴击/穿甲 |
| Pre-HM | `sigil_cocoon` | Sigil of the Cocoon | 茧符印 | 防御/恢复 |
| Pre-HM | `sigil_loomstep` | Sigil of Loomstep | 织步符印 | 移动 |
| HM | `sigil_spindle` | Sigil of the Spindle | 纺锤符印 | 攻速/张力 |
| HM | `sigil_frayed` | Sigil of the Frayed | 散线符印 | 持续伤害 |
| HM | `sigil_choir` | Sigil of the Choir | 唱诗符印 | 多目标/辅助 |
| HM | `sigil_stitch` | Sigil of Stitching | 缝线符印 | 减伤/修复 |
| HM | `sigil_herald` | Sigil of the Herald | 先驱符印 | Weave 触发 |
| HM | `sigil_spool` | Sigil of the Spool | 线轴符印 | 召唤/弹幕 |
| HM | `sigil_warden` | Sigil of the Warden | 守望符印 | 团队/防御 |
| Post-ML | `sigil_ascendant` | Sigil of the Ascendant | 升格符印 | 综合强化 |
| Post-ML | `sigil_mothqueen` | Sigil of the Mothqueen | 蛾后符印 | 飞行/机动 |
| Post-ML | `sigil_starweft` | Sigil of Starweft | 星纬符印 | 魔法/星织 |
| Post-ML | `sigil_oracle` | Sigil of the Oracle | 先知符印 | 预判/闪避 |
| Post-ML | `sigil_echo` | Sigil of the Echo | 残响符印 | 复现/残影 |
| Post-ML | `sigil_unwoven` | Sigil of the Unwoven | 未织符印 | 高风险爆发 |
| Post-ML | `sigil_tapestry` | Sigil of the Tapestry | 命织符印 | 终局综合 |
| Post-ML | `sigil_trials` | Sigil of Trials | 试炼符印 | Weft Trials 挑战 |
| Post-ML | `sigil_last_thread` | Sigil of the Last Thread | 终线符印 | 终局防御/复活 |

---

## 8. 材料、消耗品与群落资源

### 8.1 群落资源
| 群落 | 资源 |
|---|---|
| Gossamer Reach | `Gossamer Silk` 游丝、`Moth Amber` 蛾珀、`Veilbloom` 幕花、`Mothwood` 蛾木、`Gossamer Grass Seeds` 游丝草种子、`Mothwood Seeds` 蛾木种子 |
| Unwoven Depths | `Frayed Silk` 散丝、`Spoolstone` 线轴石、`Unraveled Crystal` 散线晶、`Frayed Core` 散线核、`Spoolstone Brick` 线轴石砖、`Unwoven Seeds` 未织种子 |
| The Tapestry | `Tapestry Thread` 命织丝、`Star Weft` 星纬、`Loom Core` 织机核心、`Tapestry Fabric` 命织布、`Star Moth Scale` 星蛾鳞、`Loomstone` 织机石 |

### 8.2 消耗品/药水（草案 18 件）
- `Gossamer Tonic` 游丝补剂 — 短时生命恢复；
- `Moth Amber Potion` 蛾珀药水 — 夜视/照明；
- `Loom Tension Draught` 张力药剂 — 织机张力获取提升；
- `Frayed Ward Potion` 散线防护药水 — 减伤；
- `Spindle Oil` 纺锤油 — 攻击/制作速度；
- `Woven Meal` 织纹料理 — 食物增益；
- `Tapestry Elixir` 命织药剂 — Post-ML 综合增益；
- `Threadbound Flash` 缚线闪光 — 照明/揭示节点；
- `Warp Step Tonic` 经步药水 — 移动/闪避；
- `Weft Sight Potion` 纬视药水 — 看见隐藏节点；
- `Star Weft Draught` 星纬药剂 — 魔力/星织；
- `Loomguard Tonic` 织卫药剂 — 防御；
- `Unwoven Bait` 未织饵 — 特殊钓鱼/探索；
- `Mothfall Nectar` 蛾落花蜜 — 事件/Lore 增益；
- `Silkstorm Flask` 丝暴药瓶 — 远程速度；
- `Unraveled Resin` 散线树脂 — 制作材料/消耗；
- `Frayed Nullifier` 散线清除剂 — 清除散线 debuff；
- `Final Thread Tonic` 终线补剂 — 终局恢复。

---

## 9. 放置物 / 装饰 / Lore / 奖杯预算（56 件）

- 16 Boss 奖杯（Trophy）；
- 16 Boss 面具（Mask）；
- 8 Lore 物品（对应区域与终局）；
- 6 事件/群落旗帜（Banner）；
- 10 家具/装饰/展示物品（如 `Loom Altar` 可放置物、`Tapestry Painting` 等）；
- 以上名称在后续 `06_ITEMS` 详细条目中逐项补齐；不改变总数预算。

---

## 10. 待后续文档锁定

- [ ] 逐项物品完整 ID 与显示名；
- [ ] 每件武器的数值、弹幕 ID、使用时间；
- [ ] 护甲每条路线的单件属性与套装效果；
- [ ] 饰品与 Oath/Sigil 精确效果；
- [ ] 配方与获取条件（写入 `11_RECIPES.md`）；
- [ ] 掉落与生成率（写入 `13_DROPS_SPAWN_RATES.md`）；
- [ ] 事件奖励和终局挑战奖励的完整映射。
