# Veilward 配方与合成体系

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

> 状态：v0.1 配方框架。具体每件物品的完整配方在实现前逐项补全到本文件；本文件先锁定配方结构、材料预算和防卡关规则。

---

## 1. 核心原则

- Boss 主材料 100% 必掉，核心装备用主材料合成，不靠低概率唯一掉落；
- 所有主线装备配方不依赖其他模组材料；
- 不使用循环配方；
- 所有关键装备提供至少一种明确替代获取方式（除少量终局合成）；
- 配方材料数量按“1 次 Boss 击杀至少能做 1 件当前阶段核心装备”设计；
- 不强制玩家反复刷同一 Boss 超过 2～3 次；
- 不允许出现因稀有材料随机缺失导致无法继续主线。

---

## 2. 制作站

| ID/名称 | 中文名 | 阶段 | 获取 | 用途 |
|---|---|---|---|---|
| `tile_loomwright_bench` | 织机台 | Pre-HM | The Weaver 出售/初始任务 | 早期 Weave 武器、P1/P2 基础装备 |
| `tile_spindle_loom` | 纺锤织机 | Hardmode | Spindlewright 出售 | Sigil 制作/升级、HM+ 装备升级 |
| `tile_tapestry_loom` | 命织织机 | Post-ML | The Tapestry / Loom Sanctum 配方 | Post-ML 终局装备、Oath 相关升级 |
| 原版工作台/熔炉/铁砧/秘银砧/精金熔炉等 | 原版 | 原版 | 原版 | 基础材料与过渡配方 |
| `Loom Altar` | 织机祭坛 | Pre-HM 后 | Loom Sanctum 固定结构 | 交互式 Oath/Sigil 装备面板（不是制作站） |
| `Sigil Loom` | 符印织机 | Pre-HM/HM | Spindlewright 出售/制作 | Sigil 合成/重铸（可放置） |
| `Great Loom Core` | 大织机核心 | Post-ML | Loom Sanctum 深处 | 终局 Boss 召唤 / Weft Trials 入口 |

> 具体贴图、放置尺寸、可破坏性和配方在 `12_WORLDGEN.md` / `06_ITEMS.md` 中补充。

---

## 3. 主材料 → 装备通用配方规则

### 3.1 武器
- 每只主线 Boss 的主材料 → 5 把武器（4 职业 + 共享/Weave）；
- 每把武器基础配方：
  - `Boss 主材料 × 1` + 本阶段群落材料 × 1～3 + 原版/通用材料；
- 同一 Boss 的 5 把武器在材料需求上基本等价，不强迫玩家反复刷；
- 不要求同一把武器使用多个不同 Boss 的稀有材料；
- 具体配方在 `11` 实现前逐项列表。

### 3.2 护甲
- 路线 L1/L2/L4/L5/L8 含双头部：
  - 每个头部：`Boss 主材料 × 1` + 群落材料；
  - 胸甲/腿甲：`Boss 主材料 × 1` + 群落材料；
- 路线 L3/L6/L7/L9/L10 为单套三件：
  - 每件 `Boss 主材料 × 1` + 群落/原版材料；
- 一套三件需要的 Boss 次数：1～2 次击杀；
- 初始阶段可提供低配替代。

### 3.3 饰品
- 每个 Boss 相关饰品：
  - `Boss 主材料 × 1` + 群落材料/原版材料；
- 不使用低于 5% 的稀有掉落作为饰品唯一材料；
- Mini-boss 掉落材料可制作额外饰品/升级，但不是主线必需。

### 3.4 召唤物
- Boss 召唤物由：
  - 群落材料或前一阶段 Boss 材料 + 原版材料；
  - 可在对应群落/织机台/纺锤织机合成；
- 召唤物消耗品，每次 Boss 战消耗 1 个（可按配置减少）；
- 召唤物配方在对应 Boss 文档中明确。

### 3.5 药水/消耗品
- 基础材料：群落资源 + 原版草药/瓶子/食物；
- 一次制作 2～4 瓶，避免单击制作；
- 不依赖 Boss 稀有掉落；
- 战斗药水强度 <= 同级原版药水体系合理范围。

### 3.6 事件召唤物
- 事件触发物品由对应进度的材料合成：
  - `Silk Lure`：P2 材料 + Gossamer 材料；
  - `Tidecaller`：H2 材料 + Unwoven 材料；
  - `Loom Pulse`：PM3 材料 + Tapestry 材料；
  - `Weft Trials`：由 PM1 后解锁的 `Trial Sigil`/界面进入；
- 事件物品可在 NPC/织机台/纺锤织机制作。

### 3.7 Oath / Sigil
- **Oath**：主要来自 Boss 首次击败、Loom Altar 解锁、NPC 任务/世界探索；每个 Oath 有唯一稳定来源；不靠随机掉落；
- **Sigil**：在 `Spindle Loom` / `Sigil Loom` 合成：
  - Pre-HM Sigil：群落材料 + 原版材料；
  - HM Sigil：HM 群落材料 + H1-H5 材料；
  - Post-ML Sigil：Tapestry 材料 + PM Boss 材料；
- 每个 Sigil 有明确的配方和升级路线；
- 不允许 Sigil 成为跨阶段唯一必需门槛。

---

## 4. 主要召唤物配方（草案）

| 召唤物 | 目标 Boss | 基础配方（草案） | 制作站 | 备注 |
|---|---|---|---|---|
| `Gossamer Lure` | P1 | 3 Gossamer Silk + 1 Moth Amber + 1 蛛丝/藤蔓 | Loomwright Bench | Gossamer Reach 使用 |
| `Serrated Lure` | P2 | 1 Mothlight Dust + 5 Spoolstone/骨/牙类材料 | Loomwright Bench | 地下/洞穴使用 |
| `Loom Seal` | P3 | 1 Needle Fang + 3 Gossamer Silk + 3 Spoolstone | Loomwright Bench | Loom Sanctum 祭坛使用 |
| `Frayed Offering` | P4 | 1 Warden's Weft + 5 Unwoven Crystal/Unraveled 碎片 | Loomwright Bench | Gossamer 裂隙使用 |
| `Wraith Spindle` | H1 | 1 Unraveled Knot + 5 Frayed Silk + 1 暗影之魂/光明之魂类 | Spindle Loom | Unwoven Depths 使用 |
| `Spoolwyrm Bait` | H2 | 1 Spindle Wraith Core + 5 Spoolstone + 1 蠕虫诱饵材料 | Spindle Loom | Unwoven Depths 使用 |
| `Hymnal of Fraying` | H3 | 1 Spoolwyrm Scale + 5 Frayed Silk + 3 Unraveled Crystal | Spindle Loom | Unwoven Depths 深层 |
| `Stitchwork Idol` | H4 | 1 Choir Shard + 8 Frayed Silk + 5 Spoolstone | Spindle Loom | Unwoven Depths 大厅 |
| `Herald Token` | H5 | 1 Colossus Stitch + 5 Unraveled Crystal + 1 神圣/暗影材料 | Spindle Loom | Loom Sanctum 深层 |
| `Ascendant Sigil` | PM1 | 1 Herald's Fray + 5 Tapestry Thread + 5 Star Weft | Tapestry Loom | Great Loom 入口 |
| `Mothqueen Crown` | PM2 | 1 Ascendant Loomcore + 5 Star Weft + 5 Tapestry Thread | Tapestry Loom | The Tapestry |
| `Star Spindle Key` | PM3 | 1 Mothqueen Scale + 8 Star Weft + 3 Loom Core | Tapestry Loom | The Tapestry |
| `Frayed Eye` | PM4 | 1 Star Spindle Core + 5 Loom Core + 5 Tapestry Thread | Tapestry Loom | The Tapestry |
| `Echo Chime` | PM5 | 1 Oracle's Eye + 8 Star Weft + 8 Loom Core | Tapestry Loom | Great Loom |
| `Unwoven Crown` | PM6 | 1 Echoing Fray + 10 Tapestry Thread + 10 Star Weft | Tapestry Loom | Great Loom |
| `Last Spindle` | PM7 | 1 Unwoven Crown Shard + 10 Loom Core + 1 全部前置主线 Boss 通关记录 | Tapestry Loom | Great Loom 核心 |

> 具体材料种类/数量为 v0.1 草案，在物品逐项实现时调整，但必须遵守“不使用极低概率唯一掉落”的原则。

---

## 5. 事件物品配方（草案）

| 物品 | 用途 | 配方方向 | 制作站 |
|---|---|---|---|
| `Silk Lure` | 召唤 Silkstorm | 1 Needle Fang + 5 Gossamer Silk + 3 Moth Amber | Loomwright Bench |
| `Tidecaller` | 召唤 Unraveling Tide | 1 Spoolwyrm Scale + 8 Frayed Silk + 5 Unraveled Crystal | Spindle Loom |
| `Loom Pulse` | 召唤 Loomquake | 1 Star Spindle Core + 5 Star Weft + 3 Loom Core | Tapestry Loom |
| `Trial Sigil` | 进入 Weft Trials | 1 Ascendant Loomcore + 5 Tapestry Thread | Tapestry Loom |

---

## 6. 装备/材料消耗预算

- 1 次主线 Boss 击杀的主材料数量至少支持：
  - 1 把当前阶段武器；或
  - 1～2 件护甲；或
  - 1 个饰品 + 1 个召唤物；
- 完整收集一个阶段的 5 把武器 + 1 套护甲预计需要 6～10 次 Boss 击杀（可通过提升材料掉落和保底降低）；
- 不应要求玩家为了推进主线刷同一 Boss 超过 3 次；
- 所有配方在 `17_BALANCE_NUMBERS.md` 有成本记录，防止数值和材料膨胀。

---

## 7. 待补全项

- [ ] 每件物品的具体配方 ID、材料种类、数量和制作站；
- [ ] 家具/方块/墙/召唤物/药水的批量配方模板；
- [ ] Sigil 升级配方；
- [ ] 事件物品和 Boss 召唤物最终数值；
- [ ] 与 `06_ITEMS.md` 物品总数的一致性检查。
