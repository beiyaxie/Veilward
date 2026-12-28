# Veilward 事件、任务与世界状态

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

> 状态：v0.1 事件/任务框架。所有事件必须可配置、可重复性明确，且不锁死主线。

---

## 1. 事件与挑战总览

| 事件 | ID | 类型 | 解锁 | 重复 | 主要奖励 |
|---|---|---|---|---|---|
| Mothfall / 蛾落之夜 | `event_mothfall` | 环境事件 | 击败 P1 后 | 周期性 | 蛾珀/蛾翼/时装材料 |
| Silkstorm / 丝暴 | `event_silkstorm` | 召唤事件 | 击败 P2 后 | 可重复 | 游丝/针翼材料/早期装备 |
| The Unraveling Tide / 散线潮汐 | `event_unraveling_tide` | HM 波次事件 | 击败 H2 后 | 可重复 | 散线晶/Sigil 材料 |
| Loomquake / 织机震荡 | `event_loomquake` | Post-ML 事件 | 击败 PM3 后 | 可重复 | 星纬/织机核心 |
| Weft Trials / 纬线试炼 | `event_weft_trials` | 可重复挑战 | 击败 PM1 后 | 5 Tier 可重复 | 挑战奖励/时装/记录 |

---

## 2. 事件详细设计

### 2.1 Mothfall / 蛾落之夜
- 触发：击败 P1 后，Gossamer Reach 夜晚有约 12% 概率开始；冷却 ≥ 3 天；
- 持续：3～4 分钟或直到黎明；
- 内容：
  - 增加 `Mothfall Swarm`、`Lantern Moth`、`Night Needlewing` 生成；
  - 环境粒子/音乐切换；
  - 不刷 Boss 级敌人；不影响 Boss 战；
- 奖励：
  - 敌人掉落 `Moth Amber`、`Mothfall Wing`、时装材料；
  - 首次完成事件提示/记录；
  - 首次自然结束（9AJ）：每位在线玩家获得 `5 Mothfall Wing + 3 Mothlight Dust`；在附近地面生成永久、地图可见、发光、可右键的 `MothfallRelicTile / 蛾落信标`（新贴图、无掉落）；聊天栏广播首通奖励；HUD 弹出约 12 秒完成结算面板（解锁内容 + 下一步）；旧存档/首次放置失败进入游丝原自动补建信标（`MothfallRelicPlaced` 存档/网络同步）；
  - 通关后续（9AJ）：夜晚游丝原 `GossamerMoth` 稀有生成权重 0.05，受 `EnableEventAftermath` 控制；
  - 信标光柱（9AK）：`VeilwardWorld` 记录 `MothfallMarkerX/Y` 并随存档/网络同步；2600px 内显示暖金色地面光环与尘柱，靠近 300px 首次发现提示；旧存档/补建信标同样生效；
- 状态提示：
  - 开始：“蛾群正落向游丝原……（Mothfall begins in Gossamer Reach）”
  - 结束：“蛾落之夜平息了。”
- 配置：可禁用/调整概率。

### 2.2 Silkstorm / 丝暴
- 触发：击败 P2 后合成 `Silk Lure`，在 Gossamer Reach 使用；
- 结构：3 波敌人 + 可选 Mini-boss `Needlewing Matriarch`（若首次未击败可高概率出现）；
- 波次：
  1. Silkstorm Needlewing + Silkstorm Weaver；
  2. 加入 Silk Condenser（优先击破降低压力）；
  3. Needlewing Matriarch / 精英混合；
- 参与条件：附近玩家均计入奖励；
- 奖励：
  - 每波保底 `Gossamer Silk` / `Moth Amber`；
  - 最终波奖励 `Silkstorm Spool` 与材料；
  - 首次奖励与重复奖励区分但不影响主线；
- 冷却：1 个游戏日；可配置。

### 2.3 The Unraveling Tide / 散线潮汐
- 触发：击败 H2 后，在 Unwoven Depths 使用 `Tidecaller`（或自然触发，极低概率/仅未完成时）；
- 结构：5 波敌人，每波 45 秒；波次间有状态提示；
- 敌人：`Tide Frayed`、`Tide Spool`、`Tide Weaver`，第 5 波出现 `Tide Herald` 精英；
- 机制：常规波次推进，无 Weave 节点依赖；波次敌人数量随波次提高，同屏有上限；
- 奖励：
  - 敌人掉落 `Frayed Crystal` / `Frayed Silk` / `Spoolstone`；
  - `Tide Herald` 必掉 `Tidebound Weft / 潮缚纬线`（1 个）与额外材料；
- 冷却：1 个游戏日；服务器权威触发；
- 当前实现（M5 收尾批次）：`UnravelingTideSystem`（5 波、状态存档/同步、`EnableUnravelingTide` 配置）+ `Tidecaller`（`1 线轴蠕鳞 + 5 散丝 + 3 散线晶`，秘银砧制作，散织深境使用，多人包 `PacketStartUnravelingTide`）+ 4 种潮汐敌人 + `TideBoltProjectile`，`/vtest tide` 可强制开始；
- 失败/退出：事件超时或配置关闭时结束并清除事件敌人，不惩罚存档。

### 2.4 Loomquake / 织机震荡
- 触发：击败 PM3 `The Spindle of Stars` 后，在 **The Tapestry** 使用 `Loom Pulse / 织机脉冲`；
- 结构：4 波，每波 45 秒，波次间有状态提示；
- 敌人：`Quake Shard / 震击碎片`、`Quake Wraith / 震线幻影`，第 3～4 波加入 `Loom Echo Construct / 织机回响构装`；
- 机制：常规高机动波次生存；旧草案中的“移动安全区提示 / 复制玩家弹幕”改为常规追击与扇形弹幕，无 Weft/Weave 依赖；
- 奖励：
  - 敌人掉落 `Tapestry Thread`、`Star Weft`、`Quake Thread`；
  - `Loom Echo Construct` 额外概率掉落 `Loom Core`（25%，1 个）；
- 冷却：1 个游戏日；服务器权威触发；
- 当前实现（M6 收尾批次）：`LoomquakeSystem`（4 波、状态存档/同步、`EnableLoomquake` 配置）+ `LoomPulse`（`1 星纺核 + 5 命织丝 + 5 星纬`，远古操纵机制作，需先击败 PM3，多人包 `PacketStartLoomquake`）+ 3 种震荡敌人，`/vtest loomquake` 可强制开始；
- 失败/退出：事件超时或配置关闭时结束并清除事件敌人，不惩罚存档。

### 2.5 Weft Trials / 纬线试炼
- 解锁：击败 PM1 `Loomguard Ascendant` 后开启；在大织机核心或织机祭坛附近使用对应阶级 `Trial Sigil`，或右键 `GreatLoomCore` 开启下一阶；
- 结构：5 个 Tier，每 Tier 为 3 个主线 Boss 回响的连续战：
  - Tier 1：P1 Mothlight Matron → P2 The Needlefang → P3 Loomwarden；
  - Tier 2：H1 Spindle Wraith → H2 The Spoolwyrm → H3 The Frayed Choir；
  - Tier 3：H4 Stitchwork Colossus → H5 The Unraveling Herald → PM1 Loomguard Ascendant；
  - Tier 4：PM2 Mothqueen Ascendant → PM3 The Spindle of Stars → PM4 The Frayed Oracle；
  - Tier 5：PM5 Echo of the Unraveler → PM6 The Unwoven King → PM7 The Unraveler；
- 规则：
  - 试炼回响由 `TrialEchoGlobalNPC` 标记，击杀不推进主线 `VeilwardWorld` 进度、不掉落主线材料/奖杯/面具；
  - 回响生命按阶级缩放（55% / 50% / 45% / 40% / 30%）；
  - 离开试炼场地（距起点 > 4200 像素）或全员死亡视为失败并清理回响，无持久惩罚；
  - 每阶独立进入、可重复；解锁下一阶需先通关上一阶；
  - 服务器权威生成与推进，`EnableWeftTrials` 可关闭；
- 奖励：
  - 首次通关每阶给予 `Trial Thread / 试炼纬线`（2+阶数）、`Star Weft` ×2、`Quake Thread` ×1；重复通关给予 `Trial Thread` ×1、`Star Weft` ×1；
  - 首次通关 Tier 5 额外给予 `Weftbound Emblem / 纬缚徽记`（全职业伤害 +12%、防御 +6、移速 +10%）；
  - 记录最高通关阶数与每阶最佳用时（存档并同步）；
- 当前实现（M6 收尾批次）：`WeftTrialSystem` + `TrialSigil1..5`（五阶试炼印记，配方见 `06_ITEMS.md`）+ `TrialThread` + `WeftboundEmblem` + `PacketStartWeftTrial`；`/vtest weft|weft2|weft3|weft4|weft5` 可强制开启对应阶级。

---

## 3. 世界状态变化（Status Messages）

每个关键解锁用本地化状态消息通知玩家：

```text
击败 P1：游丝原的命丝重新流动起来…… → 解锁 Mothfall/后续材料
击败 P2：地下的织机低鸣…… → Loom Sanctum 可探索
击败 P3：织机祭坛苏醒…… → Oath Slot 1
击败 P4：散线正向深处蔓延…… → 准备进入 Hardmode
进入 HM：散织深境开始活跃……
击败 H1：纺锤匠注意到了你……
击败 H2：潮汐的线头浮出水面…… → Tidecaller 可用
击败 H3：记线人带着旧档案出现……
击败 H4：深层织机的封印松动……
击败 H5：大织机核心等待月光…… → 月后解锁 Tapestry
Moon Lord + H5：大织机核心重新启动……
击败 PM1：纬线试炼开启……
击败 PM3：织机震荡的预兆出现……
击败 PM4：第三符印槽位解锁……
击败 PM5：一位归线者愿意入住……
击败 PM7：命织重新合拢…… 世界进入重织状态
```

- 所有提示有中英文；
- Boss Checklist 同步更新；
- 关键解锁同时写入世界数据，重进保持。

---

## 4. NPC 任务/引导系统

不设计冗长跑腿或低概率任务；任务以“里程碑 + 简短交互”为主：

- The Weaver：
  - 目标：击败 P1；了解 Weave；前往 Loom Sanctum；
  - 奖励：早期材料/说明，不锁主线。
- Mothkeeper：
  - 目标：收集 Gossamer 材料/完成一次 Mothfall/Silkstorm；
  - 奖励：商店解锁/折扣/装饰。
- Spindlewright：
  - 目标：制作第一个 Sigil/升级 Sigil；
  - 奖励：解锁制作站/服务。
- Archivist：
  - 目标：发现/击败 Mini-boss、阅读 Lore；
  - 奖励：隐藏线索/商店解锁/装饰。
- Returned：
  - 目标：完成特定 Weft Trials Tier/终局挑战；
  - 奖励：终局时装/记录/额外对话。

---

## 5. 任务/事件技术要求

- 所有事件波次、计时、计数、奖励发放由服务器权威处理；
- 客户端显示事件 UI/进度/状态消息；
- 事件开始/结束/波次切换有明确音效与提示；
- 防止玩家在事件中利用退出重进重复领取首次奖励；
- 事件结束后清理事件专属敌人、投射物和场地临时物体；
- 配置允许禁用每个事件；禁用后不影响其他主线内容。

---

## 6. 待后续文档补全

- [ ] 每个事件波次的敌人数量、生命/伤害倍率、奖励数量；
- [ ] Weft Trials 每 Tier 完整 Boss 顺序/规则/奖励表；
- [ ] 所有事件/任务的中英文文本；
- [ ] 任务奖励与商店折扣具体数值；
- [ ] 事件 UI/音乐/音效细节（写入 `15`）。
