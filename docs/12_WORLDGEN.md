# Veilward 世界生成、生物群落与结构

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

> 状态：v0.1 世界生成规格。实现前必须按本文件检查中/小/大世界、多人、配置开关和模组冲突。

---

## 1. 世界生成总则

- 使用 tModLoader `GenPass` 插入生成步骤；
- 所有世界生成必须确定性：同一种子 + 同一配置生成结果一致；
- 每个生成模块有独立配置开关；
- 不修改原版核心地形生成规则（除局部替换目标区域）；
- 不在生成阶段执行无界循环或全图扫描；
- 与常见结构模组尽量错开：生成前检查区域冲突，冲突时偏移或跳过；
- 所有新群落不自然蔓延到其他群落（除明确设计的局部替换）；
- 生成增加的总耗时目标：每世界 ≤ 10 秒（中端机器）。

### 推荐生成 Pass 顺序（草案）
1. 原版地形/群落基础生成完成后；
2. 生成 Gossamer Reach（地表群落）；
3. 生成 Unwoven Depths 休眠核心（洞穴层）；
4. 生成 Loom Sanctum（洞穴层结构）；
5. 生成 The Tapestry 浮空区域/入口结构；
6. 放置群落宝箱、矿石、植物、Lore 物品、传送门；
7. 最后运行安全检查和配置裁剪。

---

## 2. Gossamer Reach / 游丝原

### 2.1 基本参数
| 参数 | 草案值 |
|---|---|
| 类型 | Pre-Hardmode 地表小型群落 |
| 每世界数量 | 1～2 片 |
| 宽度 | 60～100 格 |
| 深度 | 20～35 格 |
| 位置 | 地表，避开海洋/地牢/雪原/丛林核心/出生点 0 格 |
| 至少一片靠近出生点 | 水平距离 120～350 格范围内尽量保证 |
| 蔓延 | 不能自然蔓延 |
| 配置 | 可禁用/降低尺寸/调整数量 |

### 2.2 生成内容
- 表面替换为 `Gossamer Grass` / `Mothwood` 相关物块；
- 生成 `Mothwood Tree` 1～4 棵；
- 丝线垂挂物 `Gossamer Vine`；
- 丝茧/巢穴 2～4 个；
- 1 个 Mothkin 小营地/丝巢箱，有 1 个 `Gossamer Chest`；
- 3～5 个 `Weave Node`（织线节点）供早期教学；
- 小动物刷新点；
- 避免覆盖玩家出生点；至少保留安全地表。

### 2.3 宝箱内容（草案）
- 固定 1 件早期探索装备/材料；
- 2～3 类 `Gossamer Silk` / `Moth Amber` / `Veilbloom`；
- 少量原版药水/火把；
- 不包含唯一主线 Boss 召唤物（避免跳过探索）。

### 2.4 当前实现（v0.8.0，9K～9O 修正后）
- `GossamerReachGenSystem` 默认尝试生成 2 片（配置 `GossamerReachPatchCount` 1～2）；第一片在出生点左右 120～350 格，第二片 460～900 格；
- 地表检测会跳过树木/草/藤蔓/蛛网等非固体植被，只识别天然固体地面；生成时逐列清理地表上方 14 格并把表面统一铺成 `GossamerGrass`，避免斜坡/植被造成空洞；
- 若随机尝试全部失败，会先在全图寻找 64 格宽、无液体、非地牢的可用地表生成兜底片，仍失败时在出生点附近强制生成，保证新世界至少有 1 片；
- 树木为可穿行的 `MothwoodTree`（1～4 棵，树干不阻挡移动，**只能用斧头砍伐**，砍断整棵掉落 `MothwoodItem / 蛾木`）；可放置的实心木块为 `Mothwood`；
- 地表资源：`VeilbloomPlant` 6～10 株（蓝色自发光，采挖掉落 `Veilbloom`）、`MothlightNode` 3～5 个（金色自发光，采挖掉落 1～2 `MothAmber`）、`GossamerCocoon` 4～7 个（采挖掉落 1～2 `GossamerSilk`）、蛛网 3 处；树冠 `GossamerLeaves` 被挥砍时有 25% 概率掉落 1 游丝；
- 金箱 `Gossamer Chest`（金箱样式 style=1）放在中央平地附近，内容 6 游丝、4 蛾珀、4 幕花、3 弱效治疗药水、10 火把；若天然找不到 2 格同高地面，会强制整平两列保证宝箱生成；
- `/vtest reach` 使用全图扫描寻找草地并检查上方 3 格空气；`/vtest worldcheck` 可检查 `GossamerGrass` 与 `MothwoodTree` 数量。

---

## 3. Unwoven Depths / 散织深境

### 3.1 基本参数
| 参数 | 草案值 |
|---|---|
| 类型 | 洞穴层群落，Hardmode 激活 |
| 每世界数量 | 2～3 片 |
| 区域范围 | 宽度 80～120 格，高度 35～60 格 |
| 深度 | 洞穴层中部（约世界深度 45%～75%） |
| 初始状态 | 世界创建时生成休眠区域，Pre-HM 可见但不激活；WoF 后激活 |
| 配置 | 可禁用/缩小/调整数量 |

### 3.2 生成内容
- 用 `Unwoven Stone` / `Frayed Stone` 替换目标区域部分物块，保留洞穴自然形状；
- 悬挂丝线、线轴、断裂织机残骸；
- `Frayed Crystal` / `Spoolstone` 矿脉（3～5 处）；
- `Spoolstone Chest` 2～3 个；
- 1 个 `Frayed Nest` 小结构 / 精英刷新点；
- 连通 Loom Sanctum 深层/裂隙的线索（如丝线引导）；
- 激活后 spawn 池切换为 Unwoven 敌人。

### 3.4 当前实现（M5 原型，9M～9O 修正后）
- `UnwovenDepthsGenSystem` 在洞穴层约 45%～75% 深度生成 1～3 片椭圆区域（默认 2 片；全图 X 任意位置，避开出生点 180 格和地牢/神庙）；
- 将区域内石头/泥土/雪/冰/泥沙等天然固体替换为 `UnwovenStone / 散织石`；
- **保证中央洞室**：每片椭圆中心开挖带锥形两端的水平洞室（中央 21 格平坦、净高 9 格），并用 UnwovenStone 封顶与铺设 2 层地板，保证可站立、可传送、可放宝箱；
- **保证双矿可见**：洞室地板左侧固定生成 3×2 线轴石矿露头（采挖掉落 `Spoolstone Ore / 线轴石矿`），右侧固定生成 3×2 散线晶矿露头（采挖掉落 `Frayed Crystal Ore / 散线晶矿`）；并在椭圆内部采样额外生成 40 组线轴石矿簇与 26 组散线晶矿簇；矿石贴图采用“散织石砖底 + 高对比亮色矿块”以接近原版矿石辨识度；三种矿石自带微弱光芒；
- `SpoolstoneOre / 线轴石矿`、`FrayedCrystalOre / 散线晶矿`、`StarWeftOre / 星纬矿` 均已启用 `Main.tileSpelunker` 与 `TileID.Sets.Ore`，在 Spelunker / 洞穴探险 / `/vtest cheat` 下会发光高亮；
- `UnwovenStone` 挖掘掉落可放置的 `UnwovenStoneItem`；
- 洞室中央放置宝箱（5 线轴石、3 散线晶、2 散丝、8 火把），按 `PlaceChest(x, floorY - 1)` 正确坐标放置；
- 配置项：`GenerateUnwovenDepths`、`UnwovenDepthsPatchCount`；
- `UnwovenDepthsBiome`（图块计数 ≥ 60 且进入 Hardmode 后激活）与区域敌人 `FrayedCrawler / 散线爬虫`；`/vtest depths` 全图扫描并优先落到上方有空气的 UnwovenStone 地面；
- 后续再补充 Loom Sanctum 深层连接与更多区域敌人。

### 3.3 保护与冲突
- 不覆盖地狱、地牢、丛林神庙、大型岩浆池；
- 不覆盖已有模组大型结构（若可检测）；
- 保留至少 1 条自然通道，避免生成封闭洞穴导致卡住；
- 可配置禁用但不影响主线其他阶段（禁用时提供替代材料来源提醒）。

---

## 4. Loom Sanctum / 织机圣所

### 4.1 基本参数
| 参数 | 草案值 |
|---|---|
| 类型 | 每世界 1 座核心古代结构 |
| 位置 | 洞穴层，距地表约 35%～55% 深度 |
| 尺寸 | 约 90×70 格（草案） |
| 入口 | 地表裂口/地下通道 + 织线光引导 |
| 配置 | 可禁用/移动到安全位置 |
| 程序保护 | 生成前检查冲突，必要时偏移 |

### 4.2 内部结构
- **入口大厅**：Lore、早期宝箱、织机台/提示；
- **主厅**：Loomwarden 战斗场地，左右各 3 个织线节点；
- **祭坛厅**：`Loom Altar`（Oath/Sigil 面板）；
- **深层通道**：解锁后通往深层房间（Mini-boss M6 / H5 区域）；
- **Great Loom 核心室**：Post-ML 传送门，通向 The Tapestry / Great Loom；
- **安全房**：可再生资源/存档安全点（可选）。

### 4.4 当前实现（M4 原型，9M～9O 修正后）
- `LoomSanctumGenSystem` 在洞穴层生成约 72×40 的砖石大厅（`LoomSanctumBrick` + 普通石墙背景），带两侧入口、内部立柱/平台、中央 `LoomAltar`（2×2，底行落在圣所地板上）、宝箱（6 线轴石/4 游丝/织机入门/20 圣所砖/10 火把）与 4 个 `MothlightNode`（位置已避开宝箱，不会覆盖）；
- `/vtest sanctum` 对 2×2 祭坛使用全图逐格扫描；`/vtest worldcheck` 检查 `LoomSanctumBrick` 与 `LoomAltar` 计数；
- 配置项：`GenerateLoomSanctum`；
- 后续再补充真正连接地表的入口、主厅/祭坛厅分区与深层通道。

### 4.3 进度门
- 初始可进入入口/主厅；
- 击败 P3 解锁祭坛厅/Oath Slot 1；
- 击败 H5 后（配合 Moon Lord）激活 Great Loom 核心室；
- 深层门需要击败特定 Boss/持有对应物品；
- 门应有明确提示，不出现无提示空气墙。

---

## 5. The Tapestry / 命织天幕 与 Great Loom

### 5.1 方案选择（v1.0）
v1.0 采用 **预生成浮空区域 + 传送门访问** 的简化方案，不强制依赖 Subworld Library：

- 世界创建时在天空层生成 1 组 **Tapestry Strands / 命织浮岛**；
- 位置尽量避开世界中心常规空岛高度带，偏移到一侧/较高层；
- 每个世界只生成 1 组，包含：
  - 主岛：传送门到达点、安全点；
  - 战斗平台 1～2 个；
  - `Star Weft` 矿脉/方块；
  - 小前哨/宝箱；
- Post-ML 前由保护屏障/不可进入状态锁定；
- 击败 Moon Lord + H5 后，通过 Loom Sanctum 的 Great Loom 核心室传送门传送到主岛；
- 若配置禁用 Tapestry 世界生成：在 Loom Sanctum 深处生成/使用备用战斗平台，且给出配置警告。

### 5.2 Great Loom 终局竞技场
- 位于 Tapestry 主岛深处或 Loom Sanctum 深层扩展区；
- 作为 `PM7 The Unraveler` 的战斗场地；
- 具有 5 个可交互织线节点、中央织机核心；
- 战斗开始后锁定入口/防脱离；
- 击败最终 Boss 后恢复为可返回安全区。

### 5.3 冲突策略
- 浮空岛生成前检查原版空岛/已有结构位置，避开建筑；
- 允许通过配置关闭浮空岛生成并改为 Loom Sanctum 内部通道；
- 不生成在海洋/世界边界/地牢上方关键区域；
- 所有新结构可被玩家用配置或兼容性补丁禁用。

### 5.4 当前实现（M6 收尾，9M～9O 修正后）
- `TheTapestryGenSystem` 在天空层（约 y=110～200，中心 y 100～210）随机一侧生成 1 座命织浮岛（约 120×38 椭圆）；`IsClearSky` 以 2 格步长检查无方块/无墙/无液体，随机尝试 200 次，全部失败时在出生点侧上方强制生成兜底岛；
- 浮岛由 `TapestryStone / 命织石` 构成，内部生成 24 簇 `StarWeftOre / 星纬矿`（掉落 `Star Weft / 星纬`），并在地表 7 处（x 偏移 -54/-47/-40/-33/-28/+47/+53）生成 3×3 星纬矿露头，肉眼可见；
- **Great Loom 正式竞技场**：在浮岛顶部中央整平 53 格宽（±26）的平坦 `TapestryStone` 战斗平台，中央放置 2×2 `GreatLoomCore / 大织机核心`，两侧各放置 1 座 2×2 发光 `GreatLoomPillar / 大织机守卫柱`；`GreatLoomCore.TryFind` 逐格扫描核心；
- 前哨宝箱位于核心右侧约 36 格（6 命织丝/4 星纬/5 散线晶/3 强效治疗药水）；若天然无 2 格同高地面会强制整平两列保证生成；
- **命织天幕植被**：岛表生成 3 棵可穿行 `MothwoodTree + GossamerLeaves` 树（用斧头一次砍断并掉落整棵树数量的蛾木；树冠有 25% 概率掉 1 游丝）、最多 36 株发光 `TapestryBloom / 命织花`（`tileLighted=true`，亮度 0.28/0.36/0.50，采挖掉落 1～2 `TapestryThread / 命织丝`）与最多 10 个 `MothlightNode` 光源（`tileLighted=true`，采挖掉落 1～2 蛾珀），避开中央竞技场；
- `TapestryStone / 命织石` 挖掘掉落可放置的 `TapestryStoneItem`；`GreatLoomCore` 与 `GreatLoomPillar` 设置 `CanKillTile=false`、`MinPick=9999` 与 `CanExplode=false` 保护（不使用会触发 tModLoader 多格递归的 `KillTile` 覆写），并移除底部锚点要求，防止脚下地板被挖/炸时由 `CheckModTile` 自毁；`TapestryStone` 在核心/守卫柱正下方时禁止挖掘与爆炸；`LoomAltar` 挖掘回收 `LoomAltarItem`；`/vtest fixarena` 可修复缺失的核心/守卫柱/地板；
- 新增 `TapestryBiome`（图块计数 ≥ 60 激活，计数包含命织石/星纬矿/守卫柱/大织机核心/命织花）与 `TapestryStoneItem / 命织石` 可放置物品；
- 新增命织天幕自然敌人：`Tapestry Wisp`、`Tapestry Mirror Moth`、`Tapestry Loom Sentinel`（详见 `09_ENEMIES.md`）；
- `LoomAltar.RightClick`：击败 Moon Lord 与 H5 后右键可将玩家传送至命织浮岛（优先传送到 `GreatLoomCore` 附近并落到竞技场地面，否则回退到浮岛地表）；未解锁或无浮岛时显示明确本地化提示；
- `WeftTrialSystem` 开启试炼时会优先将场地中心解析到附近 `GreatLoomCore`，使试炼以正式竞技场为中心；
- 配置项：`GenerateTapestry`（默认开启）；`/vtest tapestry` 优先定位并传送大织机核心，`/vtest worldcheck` 检查命织石/星纬矿/核心/守卫柱/命织花计数；
- PM2–PM7 召唤物（`Mothqueen Crown`、`Star Spindle Key`、`Frayed Eye`、`Echo Chime`、`Unwoven Crown`、`Last Spindle`）已同时支持在 `LoomAltar` 或 `GreatLoomCore` 附近使用；
- 后续仅需在 M7 做正式美术与平衡验收。

---

## 6. 群落资源与生成表

| 资源 | 所在区域 | 生成方式 | 备注 |
|---|---|---|---|
| Gossamer Silk / 游丝 | Gossamer Reach | 草丛/丝茧/敌人掉落 | 基础材料 |
| Moth Amber / 蛾珀 | Gossamer Reach | 丝茧/蛾类敌人/宝箱 | 早期材料 |
| Veilbloom / 幕花 | Gossamer Reach | 地表植物 | 药水/织线材料 |
| Mothwood / 蛾木 | Gossamer Reach | 树木 | 家具/制作 |
| Spoolstone / 线轴石 | Unwoven Depths | 岩层/矿脉 | HM 基础材料 |
| Frayed Crystal / 散线晶 | Unwoven Depths | 矿脉/敌人 | HM 进阶材料 |
| Frayed Silk / 散丝 | Unwoven Depths | 敌人/采集 | 装备/Sigil |
| Tapestry Thread / 命织丝 | The Tapestry | 植被/敌人生成/宝箱 | Post-ML 基础材料 |
| Star Weft / 星纬 | The Tapestry | 浮岛矿脉 | Post-ML 进阶材料 |
| Loom Core / 织机核心 | Boss/Mini/结构 | 掉落/宝箱 | 终局材料 |

---

## 7. 世界生成配置项

服务器配置建议：

```text
GenerateGossamerReach = true
GossamerReachPatchCount = 2
GenerateUnwovenDepths = true
UnwovenDepthsPatchCount = 2
GenerateLoomSanctum = true
GenerateTapestry = true
ProtectVanillaStructures = true
WorldGenConflictPolicy = Offset / Skip / Disabled
```

- 配置变化需在新世界生效并写入说明；
- 禁用后提供替代获取途径或在 Wiki/README 说明；
- 多人服务器由服务端配置为准；
- 配置应保存在世界创建时对应的 `Config` 中，防止重进后生成状态不一致。

---

## 8. 测试与验收

- [ ] 小/中/大世界各生成至少 20 个随机种子测试；
- [ ] 验证生成不覆盖出生点、地牢、丛林神庙、海洋核心；
- [ ] 验证禁用配置关闭全部相关生成且不崩溃；
- [ ] 验证 Tapestry 世界生成与常见空岛结构模组可共存/偏移；
- [ ] 验证多人客户端对世界生成的同步一致；
- [ ] 验证存档重进后结构/门/传送门状态正确；
- [ ] 生成耗时增加 ≤ 10 秒（中端机器）。
