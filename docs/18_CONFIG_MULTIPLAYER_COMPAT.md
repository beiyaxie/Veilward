# Veilward 配置、多人同步与兼容性

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

> 状态：v0.2 常规化方向。已移除 Weave/Oath/Sigil 相关的客户端配置与玩家同步数据。

---

## 1. 配置系统

使用 tModLoader `ModConfig`，以服务端配置为主；核心玩法不依赖客户端配置。所有配置项有本地化名称和说明。

### 1.1 客户端配置（ClientSide）
v1.0 当前不需要客户端配置来支持核心玩法；后续如增加视觉/音效/粒子选项，仅影响本地表现，不影响逻辑和服务端结果。

### 1.2 服务器配置（ServerSide）

已实现（`Configs/VeilwardServerConfig.cs`）：

```text
GenerateGossamerReach = true
GossamerReachPatchCount = 2
EnableMothfall = true
MothfallChance = 0.12
GenerateLoomSanctum = true
EnableSilkstorm = true
GenerateUnwovenDepths = true
UnwovenDepthsPatchCount = 2
EnableUnravelingTide = true
GenerateTapestry = true
EnableLoomquake = true
EnableWeftTrials = true
```

规划中（后续阶段扩展）：

```text
BossMaterialDropMultiplier = 1.0
ExtraDropMultiplier = 1.0
SpawnRateMultiplier = 1.0
```

- 世界生成配置在创建世界时确定并保存（后续实现配置快照）；
- 掉落/生成率配置影响服务器权威结果；
- 配置范围有上下限，非法值回退默认；
- 多人服务器配置由主机/服务端控制。

### 1.3 配置交互
- 重要配置在游戏内配置界面显示；
- 修改后聊天栏/UI 提示生效条件；
- 不再提供 ShowWeaveMeter / ReducedWeaveParticles 等已移除系统的配置。

---

## 2. 多人同步架构

### 2.1 权威原则
- 服务器（主机）权威：
  - 世界进度/Boss 击杀；
  - 事件状态/计时/奖励；
  - NPC 入住/商店状态；
  - 掉落/保底记录；
  - Boss 召唤与阶段状态；
  - Weft Trials 记录（后续）；
- 客户端：
  - 输入、视觉、音效、本地 UI；
  - 不决定关键结果；
- 单人模式沿用同一逻辑但无需发包。

### 2.2 同步数据与触发

| 数据 | 方向 | 触发时机 | 实现/备注 |
|---|---|---|---|
| Boss 召唤请求 | 客户端→服务器 | 使用 Gossamer Lure | `ModPacket` → 服务器校验并 `NPC.NewNPC` + SyncNPC |
| Boss 本体/弹幕/小怪 | 服务器→客户端 | 生成/受伤/AI | tModLoader 标准 NPC/Projectile 同步 |
| 世界进度标记 | 服务器→客户端 | Boss 击杀/读档 | `ModSystem.SaveWorldData/NetSend` + `MessageID.WorldData` |
| 事件状态 | 服务器→客户端 | 开始/结束/读档 | `MothfallSystem.NetSend/NetReceive` + 状态消息 |
| NPC 商店/入住 | 服务器→客户端 | 状态变化/打开商店 | tModLoader 标准商店与城镇 NPC 同步 |
| 掉落物 | 服务器→客户端 | 击杀掉落 | 标准 `Item.NewItem` / 掉落规则 |
| 房间/Boss 进度 | 世界存档 | 保存/读取 | `TagCompound` 版本化字段 |

### 2.3 存档字段

世界数据（按世界保存，后续可增加版本号）：
```text
WorldVersion
DownedMothlightMatron
DownedGossamerStalker
DownedNeedlefang
DownedLoomwarden
DownedUnravelingHand
DownedSpindleWraith
DownedSpoolwyrm
DownedFrayedChoir
DownedStitchworkColossus
DownedUnravelingHerald
DownedLoomguardAscendant
DownedMothqueenAscendant
DownedSpindleOfStars
DownedFrayedOracle
DownedEchoOfTheUnraveler
DownedUnwovenKing
DownedUnraveler
MothfallActive / MothfallTimeLeft / MothfallCooldownDays
MothfallCleared / MothfallRelicPlaced / MothfallMarkerX / MothfallMarkerY
SilkstormMarkerX/Y / TideMarkerX/Y / LoomquakeMarkerX/Y / GossamerRelicPlaced / DepthsRelicPlaced / TapestryRelicPlaced（地标坐标随 `NetSend/NetReceive` 传输）
SilkstormActive / SilkstormWave / SilkstormWaveTimeLeft / SilkstormCooldownDays
UnravelingTideActive / UnravelingTideWave / UnravelingTideWaveTimeLeft / UnravelingTideCooldownDays
LoomquakeActive / LoomquakeWave / LoomquakeWaveTimeLeft / LoomquakeCooldownDays
WeftTrialsHighestCleared / WeftTrialsBest1..5
（后续）DefeatedMainBosses / DefeatedMinibosses / UnlockedNPCs / EventCooldowns / SanctumSectionsUnlocked / TapestryUnlocked / WorldGenConfigSnapshot
```

玩家数据：
- 已取消 Oath/Sigil 解锁、装备槽位、Loom Tension 等自定义玩家持久化字段；
- 角色装备、物品栏、Buff/进度按原版方式保存。

### 2.4 性能/安全
- 避免每帧全图/全 NPC/全 Projectile 扫描；
- 使用 `ModPacket` 时限制频率；
- 服务器验证召唤/购买等关键请求；
- 防止客户端伪造 Boss 击杀/掉落；
- 断线重连恢复世界状态；
- 事件中退出重进不应重复发首次奖励。

---

## 3. 多人测试场景

- [ ] 2～4 人主机 + 客户端；
- [ ] 专用服务器（tModLoaderServer）；
- [ ] 客户端中途加入 Boss 战（检查阶段/血量/场地同步）；
- [ ] 使用 Gossamer Lure 召唤 Boss 在多人下正常；
- [ ] 事件波次 2 人/4 人缩放；
- [ ] Boss 宝藏袋/材料多人分配；
- [ ] 服务器重启后世界进度/NPC/商店/事件状态恢复；
- [ ] 高延迟/丢包场景下不崩溃。

---

## 4. 兼容性策略

### 4.1 设计层
- 不依赖其他模组；
- 不修改其他模组内容；
- 不全局改写原版武器/敌人/AI（目前无 GlobalItem/GlobalProjectile 全局修改）；
- 使用公开 tModLoader API；
- 全局钩子只在必要且有明确标记时使用；
- 所有全局效果可配置关闭。

### 4.2 与其他模组
| 模组类型 | 策略 |
|---|---|
| Boss Checklist | 主动集成，注册 Boss/事件顺序与召唤提示（M3 后续实现） |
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
