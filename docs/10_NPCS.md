# Veilward 城镇 NPC 规格

> **2026-12-24 方向调整**：Oath / Sigil / Weave 相关商店与服务已取消；The Weaver 已按当前实现更新为探索提示与基础材料商店，其余 NPC 将在实现前按常规化方向重写。

本文件定义 v1.0 的 5 个城镇 NPC 的入住、商店、对话、任务和解锁规则。

> 原则：NPC 商店不出售唯一主线必需装备；关键推进装备来自探索、Boss 和合成。价格、补货和数值为 v0.1 草案，等待 `17_BALANCE_NUMBERS.md` 验证。

---

## 1. NPC 总表

| ID | 英文名 | 中文名 | 入住条件 | 主要功能 |
|---|---|---|---|---|
| `npc_weaver` | The Weaver | 织者 | 击败 P1 Mothlight Matron，且有空房屋 | Weave 教学、Oath 提示、进度建议、Lore |
| `npc_mothkeeper` | Mothkeeper | 守蛾人 | 击败 P2 The Needlefang，且有空房屋 | Gossamer 材料/种子、早期机动、兑换 |
| `npc_spindlewright` | Spindlewright | 纺锤匠 | 击败 H1 Spindle Wraith，且有空房屋 | Sigil 合成/升级、织机工作站、材料兑换 |
| `npc_archivist` | The Archivist | 记线人 | 击败 H3 The Frayed Choir，且有空房屋 | Lore、隐藏内容线索、Bestiary/进度提示 |
| `npc_returned` | The Returned | 归线者 | 击败 PM5 Echo of the Unraveler，且有空房屋 | 终局 Oath/Sigil 线索、终局材料兑换、剧情 |

---

## 2. The Weaver / 织者

### 基础信息
- ID：`npc_weaver`
- 英文名：The Weaver
- 中文名：织者
- 类型：城镇 NPC / 引导
- 入住：击败 `boss_mothlight_matron`，有空房屋
- 推荐出现阶段：Stage 1（Pre-Hardmode）

### 商店
| 物品 | 价格 | 解锁条件 | 补货 |
|---|---:|---|---|
| `Loom Primer`（Lore/指南物品） | 1 金 | 入住后 | 一次性/可反复阅读 |
| `Weaver's Thread`（基础织线材料，10 个） | 2 银 | 入住后 | 每天补货 |
| `Threadbound Band`（早期小饰品，草案名） | 5 金 | 击败 P1 | 一次性 |
| `Gossamer Torch`（装饰/光源） | 50 铜 | 入住后 | 每天补货 |
| 原版基础药水/火把 | 原版价格 | 入住后 | 每天补货 |

- 不出售 Boss 专属武器/护甲；
- 不卖跳过阶段的材料；
- 当前实现（M7 9F）：商店在售 `Loom Primer / 织机入门`（1 金）、`Weaver's Thread / 织者之线`（2 银）、`Gossamer Cloth / 游丝布`（35 银）、`Gossamer Salve / 游丝药膏`（60 银）、弱效治疗药水、火把。

### 对话主题
- 首次见面：介绍守幕人、命丝与散线；
- 探索提示：介绍游丝原、材料采集与 Boss 准备；
- 进度提示：根据当前世界进度提示下一个 Veilward Boss；
- 装备提示：提示用 Boss 材料合成 P1 装备；
- Boss 战后对话：每个主线 Boss 首次击败后有 1 条新对话；
- 终局后：世界重织后的感谢/总结。

### 任务/解锁
- 给予初始任务提示：寻找/探索 Gossamer Reach；
- 在击败 P1 后引导合成第一套 Gossamer 装备；
- 击败 P3 后提示 Loom Sanctum 与后续区域；
- 不设置必须完成才能继续主线的跑腿任务。

---

## 3. Mothkeeper / 守蛾人

### 基础信息
- ID：`npc_mothkeeper`
- 英文名：Mothkeeper
- 中文名：守蛾人
- 类型：城镇 NPC / 材料与生态
- 入住：击败 `boss_needlefang`，有空房屋
- 推荐出现阶段：Stage 2（Pre-Hardmode）

### 商店
| 物品 | 价格 | 解锁条件 | 补货 |
|---|---:|---|---|
| `Mothwood Seed`（蛾木种子） | 1 银 | 入住后 | 每天补货 |
| `Gossamer Grass Seed`（游丝草种子） | 1 银 | 入住后 | 每天补货 |
| `Mothwing Charm`（早期移动/探索饰品，草案） | 3 金 | 入住后 | 一次性 |
| `Gossamer Silk`（游丝，5 个） | 3 银 | 击败 P2 | 每天补货，限量 |
| `Moth Amber`（蛾珀，3 个） | 5 银 | 击败 P2 | 每天补货，限量 |
| `Moth Lantern`（照明宠物/Lore 装饰） | 2 金 | 击败 P2 | 一次性 |
| 原版绳子/火把/平台 | 原版价格 | 入住后 | 每天补货 |

### 对话主题
- Gossamer Reach 的生态与 Mothkin；
- 蛾落之夜（Mothfall）的预兆与奖励；
- 击败 P2 后讲述 Needlefang 与散线侵蚀；
- 击败 PM2 后补充 Mothqueen 的真相；
- 提示 Silkstorm 召唤物和 Gossamer 材料用途。

### 当前实现（M4 第一批原型）
- 击败 `boss_needlefang` 后、有空房屋即可入住，`CanTownNPCSpawn` 检查世界进度 `DownedNeedlefang`；
- 对话围绕 Gossamer Reach 生态、蛾落之夜与狩猎提示；
- 按钮：Shop + “Ecology Tips / 生态提示”；
- 当前商店：`Gossamer Silk`（3 银）、`Moth Amber`（5 银）、`Mothlight Brew / 蛾光药剂`（80 银）、`Silkstep Draught / 丝步药剂`（80 银）、`Weftfeather Potion / 纬羽药剂`（80 银）、火把、绳子；种子/移动饰品/提灯等后续补齐。

### 任务/解锁
- 引导玩家在 Gossamer Reach 收集游丝和蛾珀；
- 首次击败 `mini_needlewing_matriarch` 后获得额外对话/折扣；
- 提供装饰和早期消耗品，不卖主线唯一装备。

---

## 4. Spindlewright / 纺锤匠

### 基础信息
- ID：`npc_spindlewright`
- 英文名：Spindlewright
- 中文名：纺锤匠
- 类型：城镇 NPC / 制作与 Sigil
- 入住：击败 `boss_spindle_wraith`，有空房屋
- 推荐出现阶段：Stage 4（Hardmode 早期）

### 商店与服务
| 物品/服务 | 价格 | 解锁条件 | 补货 |
|---|---:|---|---|
| `Sigil Loom`（可放置合成站） | 2 金 | 入住后 | 一次性 |
| `Spoolstone`（线轴石，5 个） | 3 银 | 入住后 | 每天补货 |
| `Frayed Silk`（散丝，5 个） | 4 银 | 击败 H1 | 每天补货 |
| `Spindle Oil`（短时工作效率/制作增益消耗品） | 1 金 | 入住后 | 每天补货 |
| `Loomwright's Tuning Fork`（Sigil 重铸/调整服务/物品） | 5 金 | 击败 H1 | 一次性 |
| `Sigil Reforge`（调整已制作 Sigil 的次要属性；具体见 `03`） | 50 银/次 | 击败 H1 | 服务 |
| 原版制作站/工具提示类物品 | 原版价格 | 入住后 | 每天补货 |

### 对话主题
- Sigil 的制造与升级；
- Unwoven Depths 的材料；
- 如何组合 Oath + Sigil；
- 每个 HM Boss 后的新材料提示；
- Post-ML 后对 Star Weft / Loom Core 的提示。

### 当前实现（M5 第一批原型）
- 击败 `boss_spindle_wraith` 后、有空房屋即可入住，`CanTownNPCSpawn` 检查世界进度 `DownedSpindleWraith`；
- 对话围绕纺锤、散织深境与重铸材料；
- 按钮：Shop + “Reforging Tips / 重铸提示”；
- 当前商店：`Spoolstone / 线轴石`（1 银）、`FrayedSilk / 散丝`（1 银）、`FrayedCrystal / 散线晶`（2 银）、`Spoolsteel Bar / 线轴钢锭`（1 金）、`Stitchwork Tonic / 缝线补剂`（1 金）、`Frayed Wrath Potion / 散线愤怒药剂`（1 金）、`Loomrage Potion / 织机狂怒药剂`（1 金）、`Prism Mana Tonic / 棱彩魔力补剂`（1 金）、火把、绳子；
- Sigil 制作/升级、织机工作站与重铸服务在移除 Oath/Sigil 后改为常规商店/材料支持，后续可扩展。

### 任务/解锁
- 首个 Sigil 教学配方；
- 击败 H3 后解锁 Sigil Slot 2 的说明/配方；
- 击败 PM4 后解锁 Sigil Slot 3 的提示；
- 不强制玩家购买服务才能打 Boss。

---

## 5. The Archivist / 记线人

### 基础信息
- ID：`npc_archivist`
- 英文名：The Archivist
- 中文名：记线人
- 类型：城镇 NPC / Lore 与探索线索
- 入住：击败 `boss_frayed_choir`，有空房屋
- 推荐出现阶段：Stage 5（Hardmode 中期）

### 商店
| 物品 | 价格 | 解锁条件 | 补货 |
|---|---:|---|---|
| `Loom Codex`（进度/提示阅读物品） | 1 金 | 入住后 | 一次性 |
| `Torn Tapestry Page`（Lore 收集品） | 2 金 | 入住后 | 每天随机 1 份 |
| `Archivist's Lens`（探索/寻找隐藏物提示物品） | 3 金 | 入住后 | 一次性 |
| `Unraveled Crystal`（散线晶，2 个） | 8 银 | 击败 H3 | 每天限量 |
| `Loomquake Detector`（事件提示/预警物品，草案） | 2 金 | 击败 PM3 | 一次性 |
| 原版攻略类/装饰类 | 原版价格 | 入住后 | 每天补货 |

### 对话主题
- 守幕人历史与 Loomwrights；
- 散线之灾的三种解释；
- 每个 Boss 后的 Lore 延伸；
- 提示 Mini-boss / 隐藏房间 / 事件触发条件；
- 终局 Boss 前置条件（已击败 15 个主线 Boss）。

### 当前实现（M5 收尾批次）
- 击败 `boss_frayed_choir` 后、有空房屋即可入住，`CanTownNPCSpawn` 检查世界进度 `DownedFrayedChoir`；
- 对话围绕守幕人历史、散线潮汐与缚线骑士线索；
- 按钮：Shop + “Archivist's Notes / 记线人的笔记”；
- 当前商店：`Loom Codex / 织机抄本`（1 金）、`Torn Tapestry Page / 命织残页`（2 金）、`Archivist's Lens / 记线人透镜`（3 金）、`Frayed Crystal / 散线晶`（4 银）、`Frayed Silk / 散丝`（2 银）、`Starfinder Draught / 寻星药剂`（1 金）、`Summoner's Draught / 召唤师补剂`（1 金）、`Ammo Reserve Tonic / 弹药储备补剂`（1 金）、书、火把；
- `Loom Codex` 可阅读当前探索提示；`Archivist's Lens` 为饰品（最大魔力 +20、魔法暴击 +4%、防御 +2）。

### 任务/解锁
- 记录已发现的 Lore 条目；
- 击败特定 Mini-boss 后给予额外线索/折扣；
- 不承担主线必须任务。

---

## 6. The Returned / 归线者

### 基础信息
- ID：`npc_returned`
- 英文名：The Returned
- 中文名：归线者
- 类型：城镇 NPC / 终局
- 入住：击败 `boss_echo_of_unraveler`，有空房屋
- 推荐出现阶段：Stage 9（Post-Moon Lord）

### 商店
| 物品 | 价格 | 解锁条件 | 补货 |
|---|---:|---|---|
| `Tapestry Thread`（命织丝，5 个） | 10 银 | 入住后 | 每天补货 |
| `Star Weft`（星纬，3 个） | 15 银 | 击败 PM6 | 每天补货 |
| `Returned's Charm`（终局辅助饰品/消耗品，草案） | 5 金 | 入住后 | 一次性 |
| `Last Thread Tonic`（终局消耗品，暂不锁唯一装备） | 2 金 | 入住后 | 每天补货 |
| `Weft Trials Sigil`（Weft Trials 挑战装饰/记录物品） | 3 金 | 解锁 Weft Trials | 一次性 |

### 对话主题
- 作为前守幕人/散线归来者的经历；
- The Unraveler 的真相（终局前暗示，终局后完整说明）；
- 如何准备最终 Boss；
- Weft Trials 的 Tier 规则和挑战建议；
- 终局后世界重织的变化。

### 任务/解锁
- 提供终局 Lore 和挑战提示；
- 不阻止或强制玩家完成 Weft Trials 才能打最终 Boss。

### 当前实现（M6 收尾批次）
- 击败 `boss_echo_of_unraveler` 后、有空房屋即可入住，`CanTownNPCSpawn` 检查世界进度 `DownedEchoOfTheUnraveler`；
- 对话围绕归线者经历、散线者真相与 Weft Trials 预告；
- 按钮：Shop + “Returned's Guidance / 归线指引”；
- 当前商店：`Tapestry Thread / 命织丝`（2 银）、`Star Weft / 星纬`（5 银）、`Starwoven Cloth / 星织布`（1 金）、`Returned's Charm / 归线者护符`（5 金，全职业伤害 +6%、防御 +6、最大生命 +20、生命再生 +2）、`Last Thread Tonic / 终线药剂`（2 金，恢复 150 生命 / 100 魔力，触发药水疾病）、`Tapestry Elixir / 命织灵药`（3 金，恢复 180 生命）、`Starweave Elixir / 星织奥术药剂`（2 金）、`Quakeguard Tonic / 抗震补剂`（2 金）、`Star Weft Lure / 星纬鱼饵`（1 金）、强效治疗药水、火把；
- Weft Trials 与 9C 终局消耗品已接入商店，后续可继续扩展对话主题。

---

## 7. 通用 NPC 规则

- 所有 NPC 都需要有效房屋和对应世界进度；
- 多人模式下每个客户端都能看到相同商店/入住状态；
- 商店价格和补货按世界保存，服务器权威；
- 对话文本全部本地化；
- NPC 不售卖唯一主线必需装备；
- 价格/补货数值为 v0.1 草案，在 `17_BALANCE_NUMBERS.md` 中校准；
- 不应与其他模组的城镇 NPC 产生硬冲突；
- NPC 入住失败时提供明确提示，而不是静默失败。
