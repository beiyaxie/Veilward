# Veilward 推进与内容总表

本文件定义 v1.0 的完整通关时间线、Boss 槽位、Mini/精英、NPC、区域、事件、解锁关系和内容预算。

> 所有 BOSS / 物品 / 事件名称为工作名称，内部 ID 从这里开始稳定；后续内容文档可以调整显示名，但不能随意改内部 ID。

---

## 1. 阶段总览

| 阶段 | 原版参考锚点 | Veilward 主线 Boss | Mini/精英 | 主要解锁 |
|---|---|---|---|---|
| Stage 0 开局 | 新世界开始 | 无 | 无 | Gossamer Reach 可探索，第一件 Weave 武器 |
| Stage 1 早期 Pre-HM | King Slime / Eye of Cthulhu 前后 | P1 Mothlight Matron | M1 Gossamer Stalker | The Weaver、Mothfall、Gossamer 装备 |
| Stage 2 中期 Pre-HM | Eater of Worlds / Brain of Cthulhu 前后 | P2 The Needlefang | M2 Spool Mimic | Loom Sanctum 发现、Needlefang 装备 |
| Stage 3 后期 Pre-HM | Skeletron / Queen Bee 前后 | P3 Loomwarden、P4 The Unraveling Hand | — | Oath Slot 1、Loom Altar、Oath/Sigil 系统 |
| Stage 4 早期 HM | Wall of Flesh 后 | H1 Spindle Wraith | — | Unwoven Depths 激活、Oath Slot 2、Spindlewright |
| Stage 5 中期 HM | 机械三王期间 | H2 The Spoolwyrm、H3 The Frayed Choir | M3 Stitchbound Knight | Unraveling Tide、Archivist、Sigil Slot 2 |
| Stage 6 后期 HM | Plantera / Golem 期间 | H4 Stitchwork Colossus、H5 The Unraveling Herald | M4 Needlewing Matriarch | 深层 Unwoven、月后准备 |
| Stage 7 月后起点 | Moon Lord 后 | PM1 Loomguard Ascendant、PM2 Mothqueen Ascendant | — | The Tapestry / Great Loom、Weft Trials |
| Stage 8 月后中期 | 月后 | PM3 Spindle of Stars、PM4 Frayed Oracle | M5 Frayed Echo | Loomquake、Sigil Slot 3 |
| Stage 9 终局 | 月后终盘 | PM5 Echo of the Unraveler、PM6 Unwoven King、PM7 The Unraveler | M6 Loomguard Prime | 归线者 NPC、完整 Weft Trials、终局 Lore |

说明：
- “原版参考锚点”只代表推荐挑战时点，不阻止提前挑战；
- 原版 Boss 仍是原版世界进度的硬门槛（WoF、Moon Lord 等），Veilward Boss 不替代它们；
- 主线 Veilward Boss 是 Veilward 自身进度门槛，最终 Boss 需要击败前 15 个主线 Boss；
- Mini/精英和事件不是最终 Boss 的硬前置，但提供装备、Sigil 材料和额外内容。

---

## 2. 主线 Boss 名单（16）

### 2.1 Pre-Hardmode（4）

| 顺序 | 内部 ID | 英文工作名 | 中文工作名 | 推荐时点 | 核心定位 |
|---:|---|---|---|---|---|
| P1 | `boss_mothlight_matron` | Mothlight Matron | 蛾光之母 | 早期 Pre-HM | 教学 Boss：织痕、命丝、基础 Weave |
| P2 | `boss_needlefang` | The Needlefang | 针牙 | 中期 Pre-HM | 地下/洞穴：Pull、Sever、地面约束 |
| P3 | `boss_loomwarden` | Loomwarden | 织机守望者 | 后期 Pre-HM | Loom Sanctum 守卫；解锁 Oath 槽与祭坛 |
| P4 | `boss_unraveling_hand` | The Unraveling Hand | 散线之手 | 后期 Pre-HM（WoF 前） | 散线侵蚀入门；Pre-HM 终点 |

### 2.2 Hardmode（5）

| 顺序 | 内部 ID | 英文工作名 | 中文工作名 | 推荐时点 | 核心定位 |
|---:|---|---|---|---|---|
| H1 | `boss_spindle_wraith` | Spindle Wraith | 纺锤幽影 | 刚进入 HM | Unwoven Depths 入门；Oath Slot 2 |
| H2 | `boss_spoolwyrm` | The Spoolwyrm | 线轴蠕蛇 | 至少击败 1 个机械 Boss | 大型蠕虫/线轴轨道；中段 HM |
| H3 | `boss_frayed_choir` | The Frayed Choir | 散线唱诗班 | 击败机械三王后 | 多声部/多目标机制；Sigil Slot 2 |
| H4 | `boss_stitchwork_colossus` | Stitchwork Colossus | 缝线巨像 | Plantera 后 | 大型构装体、场地锚点 |
| H5 | `boss_unraveling_herald` | The Unraveling Herald | 散线先驱 | Golem 后、Moon Lord 前 | HM 终点；月后剧情衔接 |

### 2.3 Post-Moon Lord（7）

| 顺序 | 内部 ID | 英文工作名 | 中文工作名 | 推荐时点 | 核心定位 |
|---:|---|---|---|---|---|
| PM1 | `boss_loomguard_ascendant` | Loomguard Ascendant | 升格织机守卫 | Moon Lord 后 | Great Loom 入口守卫；Weft Trials 解锁 |
| PM2 | `boss_mothqueen_ascendant` | Mothqueen Ascendant | 升格蛾后 | PM1 后 | 空中/机动战；Mothkin 真相 |
| PM3 | `boss_spindle_of_stars` | The Spindle of Stars | 星纺锤 | PM2 后 | 星织机制、Loomquake 前置 |
| PM4 | `boss_frayed_oracle` | The Frayed Oracle | 散线先知 | PM3 后 | 预判/镜像/多层场地；Sigil Slot 3 |
| PM5 | `boss_echo_of_unraveler` | Echo of the Unraveler | 散线者回声 | PM4 后 | 散线者镜像/残响；解锁归线者 |
| PM6 | `boss_unwoven_king` | The Unwoven King | 未织之王 | PM5 后 | 终局前最强守门 Boss |
| PM7 | `boss_unraveler` | The Unraveler, End of the Tapestry | 散线者·织末 | PM6 后 | 最终 Boss；多阶段终局 |

---

## 3. Mini-boss / 精英（6）

| 阶段 | 内部 ID | 英文工作名 | 中文工作名 | 出现/召唤 | 作用 |
|---|---|---|---|---|---|
| Pre-HM M1 | `mini_gossamer_stalker` | Gossamer Stalker | 游丝猎行者 | Gossamer Reach 夜晚/事件 | 早期织线材料、机动装备 |
| Pre-HM M2 | `mini_spool_mimic` | Spool Mimic | 线轴拟怪 | 地下宝箱/线轴箱 | Sigil 材料、惊喜掉落 |
| HM M3 | `mini_stitchbound_knight` | Stitchbound Knight | 缚线骑士 | Unwoven Depths 特定房间/事件 | HM 织线材料 |
| HM M4 | `mini_needlewing_matriarch` | Needlewing Matriarch | 针翼主母 | Gossamer Reach / Silkstorm | 飞行/远程材料 |
| Post-ML M5 | `mini_frayed_echo` | Frayed Echo | 散线残响 | The Tapestry 探索 | 高阶 Sigil 材料 |
| Post-ML M6 | `mini_loomguard_prime` | Loomguard Prime | 织机守卫原型 | Loom Sanctum 深层 | 终局装备材料 |

Mini/精英默认不是主线必经，允许跳过；其掉落不应包含唯一必需的主线道具。

---

## 4. 城镇 NPC（5）

| 顺序 | 内部 ID | 英文工作名 | 中文工作名 | 入住条件 | 主要功能 |
|---:|---|---|---|---|---|
| 1 | `npc_weaver` | The Weaver | 织者 | 击败 P1 Mothlight Matron | Weave 入门、Oath 提示、进度建议 |
| 2 | `npc_mothkeeper` | Mothkeeper | 守蛾人 | 击败 P2 The Needlefang，且有空房屋 | 早期装备、Gossamer 种子/装饰、材料兑换 |
| 3 | `npc_spindlewright` | Spindlewright | 纺锤匠 | 击败 H1 Spindle Wraith，且有空房屋 | Sigil 制作/升级、织机合成站、材料兑换 |
| 4 | `npc_archivist` | The Archivist | 记线人 | 击败 H3 The Frayed Choir，且有空房屋 | Lore、Bestiary/提示、隐藏 Boss/事件线索 |
| 5 | `npc_returned` | The Returned | 归线者 | 击败 PM5 Echo of the Unraveler，且有空房屋 | 终局 Oath/Sigil、剧情补充、终局准备建议 |

注意事项：
- 所有 NPC 入住条件必须在 `10_NPCS.md` 里写完整；
- 不强制玩家购买唯一主线装备；
- 商店物品、价格、补货条件、对话主题在 `10_NPCS.md` 定义；
- 城镇 NPC 必须支持多人/专用服务器基础行为。

---

## 5. 区域与结构（3 群落 + 1 结构）

| 类型 | 内部 ID | 英文名 | 中文名 | 阶段 | 主要作用 |
|---|---|---|---|---|---|
| 群落 | `biome_gossamer_reach` | Gossamer Reach | 游丝原 | Pre-HM | 早期探索、Weave 起点、Mothkin、Mothlight Matron |
| 群落 | `biome_unwoven_depths` | Unwoven Depths | 散织深境 | Hardmode | HM 主线区域、散线敌人、HM Boss |
| 群落/终局区域 | `biome_tapestry` | The Tapestry | 命织天幕 | Post-Moon Lord | 月后主线区域、终局 Boss、高阶资源 |
| 结构 | `structure_loom_sanctum` | Loom Sanctum | 织机圣所 | 全阶段 | Oath 祭坛、Lore、传送门、深层秘境 |

终局区域 `The Great Loom / 大织机` 作为 Loom Sanctum/Tapestry 的核心舞台实现，不单独计算为第 5 个群落。

世界生成细节、尺寸、深度、结构组成和冲突规则在 `12_WORLDGEN.md` 中锁定。

---

## 6. 事件与挑战（5）

| 顺序 | 内部 ID | 英文工作名 | 中文工作名 | 类型 | 触发/解锁 | 主要奖励 |
|---:|---|---|---|---|---|---|
| E1 | `event_mothfall` | Mothfall | 蛾落之夜 | 环境事件 | 击败 P1 后，Gossamer Reach 夜晚概率触发 | 蛾翼、蛾珀、时装材料 |
| E2 | `event_silkstorm` | Silkstorm | 丝暴 | 可召唤事件 | 击败 P2 后，使用 Silk Lure（暂名） | 游丝、针翼材料、装备 |
| E3 | `event_unraveling_tide` | The Unraveling Tide | 散线潮汐 | HM 波次事件 | 击败 H2 后，使用 Tidecaller（暂名）或自然触发 | 散线晶、Sigil 材料 |
| E4 | `event_loomquake` | Loomquake | 织机震荡 | Post-ML 世界事件 | 击败 PM3 后，使用 Loom Pulse（暂名） | 星纬、织机核心 |
| E5 | `event_weft_trials` | Weft Trials | 纬线试炼 | 可重复挑战 | 击败 PM1 后解锁，设 5 个 Tier | 时装、称号、终局材料、记录 |

说明：
- 事件不是主线最终 Boss 的唯一前置；
- E3/E4/E5 允许重复挑战；
- E5 不提供唯一主线必需装备，只提供额外奖励和高难挑战；
- 事件细节在 `14_EVENTS_QUESTS.md` 定义。

---

## 7. 阶段解锁与世界状态

### 7.1 按 Boss 解锁

| 击败 | 解锁/变化 |
|---|---|
| P1 Mothlight Matron | 解锁 The Weaver；Gossamer Reach 恢复/生态变化；开启 Mothfall；后续 Weave 装备配方 |
| P2 The Needlefang | 解锁 Mothkeeper；开启 Loom Sanctum 探索；Silkstorm 召唤物 |
| P3 Loomwarden | 解锁 Oath Slot 1、Loom Altar；开放 Oath/Sigil 面板；Loom Sanctum 主厅 |
| P4 The Unraveling Hand | Pre-HM 织线装备终阶；开启 WoF 后 Unwoven Depths 预兆 |
| 进入 Hardmode / WoF | Unwoven Depths 激活；H1 召唤物可制作 |
| H1 Spindle Wraith | 解锁 Oath Slot 2；Spindlewright 入住；Unwoven Depths 一层开放 |
| H2 The Spoolwyrm | 解锁 Unraveling Tide 触发物；Unwoven Depths 二层开放 |
| H3 The Frayed Choir | 解锁 Archivist；Sigil Slot 2；部分 HM 事件/装备 |
| H4 Stitchwork Colossus | Unwoven Depths 深层开放；终局 Sigil 配方 |
| H5 The Unraveling Herald | 月后前置/Great Loom 线索；开启 Post-ML 准备 |
| Moon Lord | Loom Sanctum 传送门可开启（需完成 H5）；Tapestry 开放 |
| PM1 Loomguard Ascendant | 解锁 The Tapestry 探索与 Weft Trials |
| PM2 Mothqueen Ascendant | 开放 Tapestry 中层与星织材料 |
| PM3 Spindle of Stars | 解锁 Loomquake；开放 Tapestry 深层材料 |
| PM4 Frayed Oracle | 解锁 Sigil Slot 3；开放终局装备配方 |
| PM5 Echo of the Unraveler | 解锁归线者 NPC；终局 Oath 线索 |
| PM6 Unwoven King | 解锁最终 Boss 召唤物/Great Loom 核心 |
| PM7 The Unraveler | 终局完成；解锁全部 Weft Trials Tier、终局 Lore；世界进入重织状态 |

### 7.2 可跳阶段规则
- 原版 WoF/Moon Lord 节奏不可被 Veilward 替换；Veilward 只在自己的装备/召唤链上设置门槛；
- 允许提前挑战低阶段 Veilward Boss（如果玩家能拿到召唤物并生存）；
- 最终 Boss 需要击败全部 15 个前置主线 Boss；
- Mini/精英、事件、可选装备允许跳过；
- 不设置“必须击败某个 Mini 才能打主线”的硬锁。

---

## 8. 装备与数值阶段目标

具体数值在 `07_WEAPONS_ARMOR.md` 和 `17_BALANCE_NUMBERS.md` 中确定，这里只给阶段预算。

| 阶段 | 目标物品数 | 主要装备内容 |
|---|---:|---|
| Pre-Hardmode | 60～70 | 起始 Weave 武器、P1-P4 武器/护甲/饰品、2 Mini、Oath 1-2、Sigil 1-4 |
| Hardmode | 110～135 | H1-H5 装备、2 Mini、Oath 3-4、Sigil 5-7、事件奖励 |
| Post-Moon Lord | 160～195 | PM1-PM7 装备、2 Mini、Oath 5、Sigil 8-9、终局/挑战奖励 |
| 合计 | 330～400（目标 345～365） | 4 职业均有阶段装备，共享 Oath/Sigil |

### Oath / Sigil 数量目标（草案）
- Oath：12 个；Pre-HM 3，HM 4，Post-ML 5；
- Sigil：20 个；Pre-HM 4，HM 7，Post-ML 9；
- 所有 Oath/Sigil 计入物品总数，最终在 `06_ITEMS.md` 锁定。

### 四职业覆盖
- 不新增独立职业；
- 每个阶段至少保证近战、远程、魔法、召唤各有可用武器/护甲/饰品；
- Weave 内容可以是职业专属，也可以是跨职业共享工具/饰品；
- Oath/Sigil 主要作为跨职业构筑层，但要避免只服务单一职业。

---

## 9. 参考通关顺序（Boss Checklist 用）

```text
Pre-Hardmode:
  [探索] Gossamer Reach
  → P1 Mothlight Matron
  → P2 The Needlefang
  → Mini: Spool Mimic / Gossamer Stalker
  → P3 Loomwarden
  → P4 The Unraveling Hand

Hardmode:
  → H1 Spindle Wraith
  → H2 The Spoolwyrm
  → H3 The Frayed Choir
  → Mini: Stitchbound Knight / Needlewing Matriarch
  → H4 Stitchwork Colossus
  → H5 The Unraveling Herald

Post-Moon Lord:
  → PM1 Loomguard Ascendant
  → PM2 Mothqueen Ascendant
  → PM3 Spindle of Stars
  → PM4 Frayed Oracle
  → Mini: Frayed Echo / Loomguard Prime
  → PM5 Echo of the Unraveler
  → PM6 Unwoven King
  → PM7 The Unraveler
```

Vanilla Boss 仍按原版推进；Boss Checklist 中 Veilward 条目按上表阶段归类，同时标注原版参考锚点。

---

## 10. 待后续文档填写的条目

- [ ] 每个 Boss 的召唤物、完整招式、血量、掉落和音乐；
- [ ] 每个 Mini/精英的生成条件与掉落；
- [ ] 每个 NPC 的商店、对话、任务和入住细节；
- [ ] 每个区域的敌人列表、资源和世界生成规则；
- [ ] 每个事件的波次、触发、奖励和重复规则；
- [ ] 所有物品的 ID、名称、数值和来源；
- [ ] Weft Trials 的 Tier 划分和奖励；
- [ ] 最终 Boss 的完整阶段和 Lore 文本。
