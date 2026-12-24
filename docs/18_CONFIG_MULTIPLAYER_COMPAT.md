# Veilward 配置、多人同步与兼容性

> 状态：v0.1 技术规格草案。实现时必须遵守服务端权威与不破坏原版/其他模组的原则。

---

## 1. 配置系统

使用 tModLoader `ModConfig`，区分客户端和服务器配置；所有配置项有本地化名称和说明。

### 1.1 客户端配置（ClientSide）
```text
ShowWeaveMeter = true
WeaveMeterStyle = Standard / Minimal / Off
ThreadDisplayMode = All / OwnOnly / Off
ThreadVisualOpacity = 0.65 (0.1~1.0)
ReducedWeaveParticles = false
ShowBossTitleCards = true
BossHealthBarStyle = Vanilla / Veilward
ShowWovenStacks = true
ScreenShakeScale = 1.0 (0~1.0)
```
- 仅影响视觉/音频表现，不影响逻辑；
- 避免强制开启造成性能问题或遮挡。

### 1.2 服务器配置（ServerSide）
```text
GenerateGossamerReach = true
GossamerReachPatchCount = 2
GenerateUnwovenDepths = true
UnwovenDepthsPatchCount = 2
GenerateLoomSanctum = true
GenerateTapestry = true
WorldGenConflictPolicy = Offset / Skip
BossMaterialDropMultiplier = 1.0
ExtraDropMultiplier = 1.0
SpawnRateMultiplier = 1.0
ReduceGrindMode = false
AllowOathSwapOutsideBoss = true
EnableMothfall = true
MothfallChance = 0.12
EnableSilkstorm = true
EnableUnravelingTide = true
EnableLoomquake = true
EnableWeftTrials = true
```
- 世界生成配置必须在创建世界时确定并保存；进入已有世界时按保存值；
- 掉落/生成率配置影响服务器权威结果；
- 配置范围有上下限，非法值回退默认。

### 1.3 配置交互
- 重要配置在 `config.json` / 游戏内配置界面显示；
- 修改后聊天栏/UI 提示生效条件；
- 多人服务器配置由主机/服务端控制，客户端只读同步值。

---

## 2. 多人同步架构

### 2.1 权威原则
- 服务器（主机）权威：
  - 世界进度/Boss 击杀；
  - 事件波次/计时/奖励；
  - 玩家 Oath/Sigil 解锁与装备限制；
  - Weave 织痕/命丝/张力结算关键结果；
  - NPC 入住/商店状态；
  - 掉落/保底记录；
  - Weft Trials 记录；
- 客户端：
  - 输入、视觉、音效、本地 UI；
  - 对表现层预测，不决定关键结果；
- 单人模式沿用同一逻辑但无需发包。

### 2.2 同步数据与触发

| 数据 | 方向 | 触发时机 | 备注 |
|---|---|---|---|
| Weave 织痕/命丝 | 服务器→客户端（必要时客户端请求→服务器确认） | 施加/移除/引爆 | 批量/节流，避免每帧发包 |
| Loom Tension | 服务器→所有者客户端 | 变化超过阈值/周期 | 或由客户端本地计算+服务器校验 |
| Oath/Sigil 装备 | 客户端→服务器→回广播 | 切换/登录/重生 | 战外/安全区才允许 |
| Boss 阶段/节点 | 服务器→客户端 | 阶段转换/节点状态变化 | Boss 本体使用 `ModNPC` 同步 |
| 事件状态 | 服务器→客户端 | 开始/波次/结束 | 含进度、倒计时 |
| NPC 商店/入住 | 服务器→客户端 | 状态变化/打开商店 | 服务器校验购买 |
| 世界进度标记 | 服务器权威保存 | Boss 击杀/解锁 | 写入世界存档 |
| Weft Trials 记录 | 服务器→客户端 | 完成/失败 | 保存最佳记录 |

### 2.3 存档字段

世界数据（按世界保存，带版本号）：
```text
WorldVersion
DefeatedMainBosses
DefeatedMinibosses
UnlockedNPCs
EventCounts / EventCooldowns
SanctumSectionsUnlocked
LoomAltarUnlocked
TapestryUnlocked
WeftTrialsRecords
MothfallState
PityCounters
WorldGenConfigSnapshot
```
玩家数据（按角色保存）：
```text
PlayerVersion
UnlockedOaths
UnlockedSigils
EquippedOathSlots
EquippedSigilSlots
LoomTensionState (不需要持久化/可选)
PersonalBossFirstKills (如需要)
```
- 数据版本号必须写入；
- 读档缺少字段时使用安全默认值；
- 改名/迁移需提供兼容处理。

### 2.4 性能/安全
- 避免每帧全图/全 NPC/全 Projectile 扫描；
- 使用 `ModPacket` 时限制频率；
- 服务器验证客户端购买/装备合法性；
- 防止客户端伪造解锁/掉落；
- 断线重连恢复状态；
- 事件中退出重进不应重复发首次奖励。

---

## 3. 多人测试场景

- [ ] 2～4 人主机 + 客户端；
- [ ] 专用服务器（tModLoaderServer）；
- [ ] 客户端中途加入 Boss 战（检查阶段/血量/场地同步）；
- [ ] 所有玩家同时触发 Oath/Sigil 切换限制；
- [ ] 事件波次 2 人/4 人缩放；
- [ ] Boss 宝藏袋/材料多人分配；
- [ ] 服务器重启后世界进度/NPC/商店/事件状态恢复；
- [ ] 玩家退出重进后个人 Oath/Sigil 解锁保留；
- [ ] 高延迟/丢包场景下 UI 不崩溃。

---

## 4. 兼容性策略

### 4.1 设计层
- 不依赖其他模组；
- 不修改其他模组内容；
- 不全局改写原版武器/敌人/AI；
- 使用公开 tModLoader API；
- 全局钩子只在必要且有明确标记时使用；
- 所有全局效果可配置关闭。

### 4.2 与其他模组
| 模组类型 | 策略 |
|---|---|
| Boss Checklist | 主动集成，注册 Boss/事件顺序与召唤提示 |
| Recipe Browser | 标准配方自动兼容 |
| Magic Storage | 标准物品/配方自动兼容 |
| Quality of Terraria / QoL | 不冲突大量 QoL；避免全局钩子 |
| Calamity / Thorium / Spirit / Mod of Redemption / Starlight River | 不强制兼容；优先不崩溃、不互相破坏进度；不做跨模组硬依赖 |
| 结构/世界生成模组 | 提供关闭世界生成配置、尽量偏移/检查冲突 |
| 多人/QoL 模组 | 遵循标准同步；避免客户端单方面修改关键状态 |

### 4.3 可选跨模组支持
- 可作为后续版本/弱引用支持，不进入 v1.0 必需范围；
- 任何跨模组内容需要独立开关和文档；
- 不引入必需依赖库，除非明确批准。

---

## 5. 发布前兼容性检查

- [ ] 仅启用 Veilward + 必要依赖，完整通关；
- [ ] 启用 Boss Checklist / Recipe Browser / Magic Storage 测试；
- [ ] 启用常见 QoL 模组测试；
- [ ] 与大型内容模组同时启用不崩溃（不保证进度平衡）；
- [ ] 关闭世界生成配置后世界正常创建；
- [ ] 旧版本存档升级不崩溃；
- [ ] 专用服务器 + 多人基础测试通过。
