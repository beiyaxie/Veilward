# Veilward 敌人与 Mini-boss / 精英

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

本文件定义 v1.0 的 6 个 Mini-boss / 精英和三个区域/事件中的普通敌人框架。具体数值与掉落概率在 `17_BALANCE_NUMBERS.md` / `13_DROPS_SPAWN_RATES.md` 中锁定。

---

## 1. Mini-boss / 精英（6）

| 顺序 | ID | 英文名 | 中文名 | 阶段 | 出现/召唤 | 定位 |
|---:|---|---|---|---|---|---|
| M1 | `mini_gossamer_stalker` | Gossamer Stalker | 游丝猎行者 | Pre-HM | Gossamer Reach 夜晚/在丝巢使用诱饵 | 早期地面/墙面追击，教学 Pull/线节点 |
| M2 | `mini_spool_mimic` | Spool Mimic | 线轴拟怪 | Pre-HM | 地下线轴箱/Unwoven 入口宝箱 | 拟态宝箱怪，教学 Sever 爆发 |
| M3 | `mini_stitchbound_knight` | Stitchbound Knight | 缚线骑士 | HM | Unwoven Depths 特定房间/使用缝线徽记 | 中距离冲撞/盾牌，教学打断与拉倒 |
| M4 | `mini_needlewing_matriarch` | Needlewing Matriarch | 针翼主母 | HM | Gossamer Reach 夜晚 / Silkstorm 事件 | 飞行弹幕，教学多目标织线 |
| M5 | `mini_frayed_echo` | Frayed Echo | 散线残响 | Post-ML | The Tapestry 探索遭遇 | 镜像玩家动作，终局 Sigil 材料 |
| M6 | `mini_loomguard_prime` | Loomguard Prime | 织机守卫原型 | Post-ML | Loom Sanctum 深层 | 高防构装体，终局装备材料 |

### 1.1 Mini-boss 通用规则
- 都不是主线必经；
- 可重复挑战（或提供可重复召唤物），但首次击杀有固定关键奖励；
- 关键掉落材料有保底/首次必掉；
- 不包含最终 Boss 必需的唯一道具；
- 在 Boss Checklist 中列为可选条目；
- 至少有一个明确弱点或可交互场地机制；
- 同屏敌人/弹幕数量受性能预算约束。

### 1.2 各 Mini-boss 详细草案

#### M1 Gossamer Stalker / 游丝猎行者
- 生命值：Pre-HM Mini 级，约 Boss 的 50%～70%；
- 攻击：丝线吐息（减速）、突进、墙面跳跃、吐丝固定；
- 机制：场地中有 2～3 个织线节点，连接/切断可使其短暂失足；
- 掉落：`Gossamer Silk`（必掉）、早期机动饰品/材料、Mothfall 线索；
- 备注：允许不依赖 Weave 直接击杀。

#### M2 Spool Mimic / 线轴拟怪
- 出现：地下/Unwoven 入口的线轴箱，由玩家开启触发；
- 攻击：弹跳、线轴碾压、喷出散线飞弹、短时间伪装；
- 机制：被 Sever 引爆织痕时会吐出额外战利品或短暂破防；
- 掉落：`Spoolstone`、Sigil 初期材料、`Spool Mimic Trophy`（可选）。

#### M3 Stitchbound Knight / 缚线骑士
- 出现：在 Unwoven Depths 使用 `Stitchbound Sigil` 召唤；
- 生命 14,000（随专家/大师缩放）、防御 24、接触 38；
- 攻击：盾牌冲撞（前摇后直线冲锋）、缝线扇形扫射（5 道缚线刃）、短距离瞬移斩（瞬移到玩家侧后方并发出 3 道刃弹）；
- 机制：常规前摇 + 粉尘/音效提示，无 Weave / Pull 依赖，任何构筑均可直接击杀；
- 掉落：`Stitchbound Plate`（必掉 1）、`Frayed Silk`（2～4）、`Frayed Crystal`（50%，1～2）、`Spoolstone`（3～5）；
- 当前实现（M5 收尾批次）：`StitchboundKnight` + `StitchboundBladeProjectile` + `Stitchbound Sigil` 召唤物；`Stitchbound Plate` 可制作 `Stitchbound Buckler / 缚线圆盾`（防御 +6，全职业伤害 +4%）。

#### M4 Needlewing Matriarch / 针翼主母
- 出现：Hardmode 夜晚的 Gossamer Reach 稀有的自然生成（约 2.5% 生成权重），或 `/vtest matriarch` 生成；Silkstorm 事件期间也可出现；
- 生命值：9,000（随专家/大师缩放）、防御 16、接触 32；
- 攻击：针翼风暴（10 枚 / 半血后 12 枚环形针羽）、俯冲冲刺（前摇后朝玩家直线冲刺）、召唤 2 只 Silkstorm Needlewing（同屏上限 4）；
- 机制：常规前摇 + 粉尘/音效提示，无 Weave 依赖；半血后针羽环数量提升；
- 掉落：`Matriarch Plume / 针翼主母翎羽`（必掉 1，饰品：远程伤害 +10%、远程暴击 +6%、移速 +8%）、`Moth Amber`（2～4）、`Gossamer Silk`（4～6）、`Frayed Crystal`（50%，1～2）；
- 当前实现（M5 收尾批次）：`NeedlewingMatriarch` + `NeedlewingFeatherProjectile` + `MatriarchPlume`。

#### M5 Frayed Echo / 散线残响
- 出现：在命织天幕使用 `Echo Shard` 召唤（`/vtest echo` 可直接生成）；
- 生命 15,000、防御 30、接触 45，随专家/大师缩放；
- 攻击：回响冲撞（前摇后直线冲刺）、回响环爆（10 发环形弹）、镜像闪现（瞬移到玩家侧方后发射 3 发扇形弹）；
- 机制：常规前摇/粉尘/音效，无 Weave 识别或复制玩家系统；
- 掉落：`Frayed Echo Core`（必掉 1）、`Tapestry Thread`（2～4）、`Star Weft`（1～2）、`Frayed Crystal`（50%，2～4）；
- 当前实现（M6 收尾批次）：`FrayedEcho` + `EchoShard` + `EchoCoreBand`（1 残响核心 + 4 命织丝 + 4 星纬，全职业伤害 +8%、防御 +4、移速 +8%）。

#### M6 Loomguard Prime / 织机守卫原型
- 出现：在织机圣所祭坛附近使用 `Prime Loom Key` 唤醒（`/vtest prime` 可直接生成）；
- 生命 24,000、防御 35、接触 50，随专家/大师缩放；50% 生命进入过载破绽；
- 攻击：齿轮震击（12/16 发环形弹）、三臂旋转激光（约 2.2 秒）、原型冲撞（高速直线冲刺）；
- 机制：常规前摇 + 过载破绽，任何构筑均可直接击杀；
- 掉落：`Loom Core`（必掉 1）、`Star Weft`（2～4）、`Tapestry Thread`（3～5）、`Loomguard Prime Relic`（25%）；
- 当前实现（M6 收尾批次）：`LoomguardPrime` + `PrimeLoomKey` + `LoomCore` + `LoomguardPrimeRelic`。

---

## 2. 普通敌人：Gossamer Reach / 游丝原

| ID/工作名 | 中文名 | 类型 | 行为/定位 | 主要掉落 |
|---|---|---|---|---|
| `enemy_gossamer_moth` | 游丝蛾 | 飞行 | 缓慢接近、洒落鳞粉减速 | 游丝、蛾翼 |
| `enemy_thread_spider` | 丝线蜘蛛 | 地面/墙面 | 墙面移动、吐丝远程 | 游丝、蜘蛛丝 |
| `enemy_cocoon_crawler` | 茧行虫 | 地面 | 蜷缩防御后冲撞 | 茧壳、游丝 |
| `enemy_loomling_wisp` | 织灵光点 | 漂浮 | 远程光弹、可被织线牵引 | 幕花、微光粉 |
| `enemy_needlewing` | 针翼蛾 | 飞行 | 快速俯冲/射针 | 针翼、蛾珀碎片 |
| `enemy_mothwood_dryad` | 蛾木林精 | 地面/远程 | 治疗其他敌人、藤蔓束缚 | 蛾木、游丝草种子 |
| `enemy_gossamer_slime` | 游丝史莱姆 | 地面 | 跳跃、留下粘性丝线 | 凝胶、游丝 |
| `critter_mothling` | 小飞蛾 | 小动物 | 环境生物，可捕捉 | 小飞蛾/装饰 |
| `critter_silk_rabbit` | 丝兔 | 小动物 | 环境生物 | 丝兔/装饰 |

### 生成规则（草案）
- 白天：Gossamer Moth、Thread Spider、Cocoon Crawler、Gossamer Slime；
- 夜晚/蛾落之夜：Needlewing、Loomling Wisp、Mothwood Dryad 增加；
- 击败 P1 后，Gossamer Reach 恢复明亮生态：敌对生成降低，小动物增加；
- 生成数量受 `13_DROPS_SPAWN_RATES.md` 约束，禁止在 Boss 战中大量生成。

---

## 3. 普通敌人：Unwoven Depths / 散织深境

| ID/工作名 | 中文名 | 类型 | 行为/定位 | 主要掉落 |
|---|---|---|---|---|
| `enemy_frayed_crawler` | 散线爬虫 | 地面 | 爬行/扑咬，低血量群居 | 散丝、碎布 |
| `enemy_spool_slug` | 线轴蛞蝓 | 地面 | 留下减速痕迹、发射线团 | 线轴石、散丝 |
| `enemy_stitch_hound` | 缝线猎犬 | 地面快速 | 追踪冲刺、跳跃扑咬 | 缝线、散丝 |
| `enemy_frayed_wisp` | 散线幽光 | 漂浮 | 远程追踪弹、受击分裂 | 散线晶碎片 |
| `enemy_thread_revenant` | 线魂亡者 | 地面/漂浮 | 中距离镰刀、短距离传送 | 散丝、少量散线晶 |
| `enemy_frayed_bat` | 散线蝠 | 飞行 | 群体俯冲、短暂致盲 | 蛾翼/散丝 |
| `enemy_needle_construct` | 针构装体 | 构装 | 远程针雨、近距离弹开 | 线轴石、金属线 |
| `enemy_null_weaver` | 空织者 | 支援 | 干扰 UI/减速，优先击杀目标 | 散线晶、Sigil 材料 |
| `critter_loose_thread` | 游散线头 | 小动物/环境 | 提供氛围与少量材料 | 游丝/装饰 |

### 生成规则（草案）
- 仅 Hardmode 激活后的 Unwoven Depths；
- 地表明亮区域不刷；洞穴/块内刷；
- 房间/结构内有固定放置敌人生成点；
- 高威胁敌人（Null Weaver、Thread Revenant）生成率受限制；
- 击败 H1 后一层开放，H2/H3/H4 逐层扩展敌人池。

---

## 4. 普通敌人：The Tapestry / 命织天幕

### 当前实现（M6 收尾批次，第十四批）
| 敌人 | 类型 | 生命 / 伤害 / 防御 | 行为 | 主要掉落 |
|---|---|---|---|---|
| `Tapestry Wisp / 命织灵光` | 飞行 | 900 / 55 / 15 | 保持距离盘旋，约 2.3 秒发射一枚追踪弹 | `Tapestry Thread` 1～2、`Star Weft` 50%、`Frayed Crystal` 50% |
| `Tapestry Mirror Moth / 命织镜蛾` | 飞行 | 1100 / 60 / 20 | 盘旋后冲刺，冲刺瞬间发射两发扇形弹 | `Tapestry Thread` 1～2、`Star Weft` 50%、`Frayed Crystal` 25% |
| `Tapestry Loom Sentinel / 命织织机哨兵` | 地面 | 1500 / 75 / 30 | 地面追击，蓄力后跳跃冲撞 | `Tapestry Thread` 1～3、`Star Weft` 50%、`Frayed Crystal` 50%、`Loom Core` 10% |

### 生成规则
- 仅在 Post-Moon Lord（`NPC.downedMoonlord`）且玩家处于 `TapestryBiome / 命织天幕` 时通过 `SpawnModBiomes` 自然生成；
- 生成权重约 0.08～0.12，三种敌人可同时出现在浮岛地表与上空；
- 全部标记 `MPAllowedEnemies`，支持多人自然生成与掉落同步。

---

## 5. 事件限定敌人

### 5.1 Mothfall / 蛾落之夜
- `enemy_mothfall_swarm`：蛾群，成群移动；
- `enemy_lantern_moth`：携带光源的飞行敌人，击败给额外蛾珀；
- `enemy_night_needlewing`：夜间针翼变体；
- 规则：不刷 Boss 级敌人；环境事件，不覆盖 Boss 战。

### 5.2 Silkstorm / 丝暴
- `enemy_silkstorm_weaver`：吐丝远程敌人；
- `enemy_silkstorm_needlewing`：高速飞行编队；
- `enemy_silk_condenser`：固定丝茧，击破后减少波次压力；
- 规则：事件波次可重复；奖励游丝/针翼材料。

### 5.3 The Unraveling Tide / 散线潮汐
- `enemy_tide_frayed`：近战浪潮；
- `enemy_tide_spool`：滚动线轴；
- `enemy_tide_weaver`：召唤/修复其他敌人；
- `enemy_tide_herald_mini`：事件精英；
- 规则：Hardmode 波次事件；服务器权威控制波次和计数；结束后关闭刷怪。

### 5.4 Loomquake / 织机震荡
- `enemy_quake_shard`：漂浮碎片；
- `enemy_weft_wraith`：高速幻影；
- `enemy_loom_echo`：复制玩家弹幕的构装体；
- 规则：Post-ML 波次事件；场上有清晰安全区提示；奖励星纬/织机核心。

### 5.5 Weft Trials / 纬线试炼
- 不新增专属普通敌人为主；
- 使用现有 Boss/Mini 的强化回响作为 5 个 Tier 的挑战对象；
- 每 Tier 有固定主题和规则修正（例如：更快弹幕、额外织线节点、限时）；
- 奖励非唯一主线必需，用于终局挑战和收藏。

---

## 6. 通用 AI / 性能 / 多人约束

- 所有敌人必须实现服务器权威的 AI 状态和受击逻辑；
- 生成、死亡、掉落同步使用 tModLoader 标准 NPC 同步；
- 同屏数量上限、生成频率、弹幕密度写入 `13_DROPS_SPAWN_RATES.md`；
- 普通敌人不能无限穿墙追踪玩家；
- 远程敌人需要弹道可见/可预判；
- 事件敌人必须在事件结束后清理或停止生成；
- 不允许在玩家离开区域后继续消耗 AI 更新；
- 对每类敌人至少测试：白天/夜晚、事件中、多人、Boss 战期间。
