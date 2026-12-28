# Veilward 问题日志与修复记录（实机测试反馈）

> 适用版本：**0.8.0 Beta**
> 记录范围：2026-12-25 实机测试阶段发现的问题（9K～9O 批次）及全局同类逻辑排查结果。
> 目的：保留问题现象、根因、修复方式与防复发规则；玩家测试进度仍以 [25_TEST_PLAN_zh-CN.md](25_TEST_PLAN_zh-CN.md) 为准。

> **重要提示**：世界生成类修复只在**新建世界**时执行；已有旧世界不会补生成新区域、宝箱或新增矿脉。测试区域生成请务必新建世界。

---

## 1. 问题总览

| 编号 | 现象 | 根因 | 修复 |
|---:|---|---|---|
| 1 | 游丝原世界生成失败，找不到区域 | 生成条件/地表检测过严，地表植被/树木干扰落点 | 放宽地表判定，跳过非固体植被，生成后清理上层 | 
| 2 | 游丝原传送 `/vtest reach` 偶尔“找不到” | 只搜索出生点 ±700 且 x/y 步长 4；游丝草只有 1 格厚，y 步长经常直接跳过 | 改为全图搜索、y 逐格扫描，并检查上方 3 格空气 |
| 3 | 游丝原树木挡路、后续又“砍不动” | `MothwoodTree` 与可放置 `Mothwood` 未拆分；树木标记与斧头判定不匹配 | 拆分为可穿行 `MothwoodTree`（仅斧头砍伐）与实心 `Mothwood`；修正 `tileFrameImportant`、`tileAxe`、`IsATreeTrunk`，移除 `tileCut` |
| 4 | 游丝原金箱看不到 / 宝箱生成位置错误 | `WorldGen.PlaceChest(x, y, ...)` 的 `y` 是箱子**底行**，不是地面行；旧代码偏移 1 格导致 `CanPlace` 失败 | 4 处世界生成宝箱统一按“箱子底行 = 地面行 - 1”放置并校验索引；增加平地兜底 |
| 5 | 散织深境看不到线轴石矿 / 散线晶矿高亮 | 自定义矿石未设置 `Main.tileSpelunker` / `TileID.Sets.Ore`，Spelunker/测试药水不发光 | 3 种自定义矿石全部补上 Spelunker 高亮与矿石标记；增加矿量 |
| 6 | 散织深境可能没有宝箱/无法安全传送 | 原逻辑只在现有洞穴空隙中找 2×2 平地，实心岩层中必然失败；传送搜索也可能落在实心块里 | 每片深境生成保证开挖中央洞室、石质地面、可见双矿露头与宝箱；传送扫描全图并检查上方空气 |
| 7 | `/vtest sanctum` 偶尔找不到祭坛 | `LoomAltar` 只有 2×2，搜索 x/y 步长 4 会直接跳过 | 全图逐格扫描祭坛；落点对齐圣所地面 |
| 8 | `/vtest depths` 找不到 / 传送到实心岩层 | 只在出生点 ±900 搜索，但深境可在全图任意位置；无空气判断 | 全图扫描 `UnwovenStone`，优先上方有空气的暴露面；洞室生成保证可用落点 |
| 9 | `/vtest tapestry` 没看到大织机核心/守卫柱/命织花 | `GreatLoomCore.TryFind` 搜索步长 6 跳过 2×2 核心，回退到浮岛边缘；命织花数量少且暗 | 核心搜索改为逐格；核心优先传送并落到竞技场地面；命织花 26→36 并提高亮度 |
| 10 | 命织天幕星纬矿看不到 | 星纬矿全部埋在椭圆岛内，且簇数量偏少；生成检查步长粗 | 矿簇 12→24；新增 7 处地表星纬矿露头；`IsClearSky` 检查步长 6/4→2/2；前哨宝箱加平地兜底 |
| 11 | 命织天幕/游丝原宝箱可能缺失 | 斜坡/起伏地形找不到天然 2 格同高平面；`PlaceChest` 坐标偏移 | 宝箱候选失败时强制整平两列并铺支撑地面，保证宝箱放置 |
| 12 | `/vtest cheat` 地下视野太暗 | 只有微弱 `AddLight` + Shine，缺少夜视/矿石高亮/挖矿加速 | 持续 `Shine + NightOwl + Spelunker + Mining`，`Lighting.AddLight` 提高至 2.5/2.4/2.0 |
| 13 | 测试完无法快速回出生点 | 缺少返回命令 | 新增 `/vtest spawn` |
| 14 | 难以判断当前世界是否生成齐全 | 原命令不显示区域计数 | 新增 `/vtest worldcheck`，分行统计 4 个区域关键图块/矿/核心/宝箱标识物 |

---

## 2. 关键根因与修复细节

### 2.1 世界生成宝箱坐标（全局 4 处）

Terraria 的 `WorldGen.PlaceChest(int x, int y, ...)` 中 `y` 表示宝箱的**底行**（箱子占据 `y-1` 与 `y` 两行，需要 `y+1` 为实心支撑）。此前代码把地面行或偏移值直接传入，可能少/多 1 格导致 `TileObject.CanPlace` 返回失败，宝箱完全不会生成。

统一修复后：

| 区域 | 宝箱支撑地面 | `PlaceChest` 传入 `y` | 宝箱内容 |
|---|---|---|---|
| 游丝原 | `y`（GossamerGrass） | `y - 1` | 6 游丝、4 蛾珀、4 幕花、3 弱效治疗药水、10 火把 |
| 织机圣所 | `bottom - 1`（圣所地板） | `bottom - 2` | 6 线轴石、4 游丝、织机入门、20 圣所砖、10 火把 |
| 散织深境 | `chamberFloorY`（洞室石地面） | `chamberFloorY - 1` | 5 线轴石、3 散线晶、2 散丝、8 火把 |
| 命织天幕 | `y`（命织浮岛表面） | `y - 1` | 6 命织丝、4 星纬、5 散线晶、3 强效治疗药水 |

同时，游丝原/命织天幕在找不到天然 2 格同高地面时会**强制整平两列**并铺好支撑方块，保证 `PlaceChest` 必成；散织深境直接生成带地板/天花板的中央洞室。

### 2.2 小目标传送搜索步长（全局 4 个区域命令）

- `LoomAltar` 与 `GreatLoomCore` 都是 2×2 物体；以 `x += 4`、`y += 4` 或 `x += 6` 扫描会因奇偶对齐问题直接跳过。
- `GossamerGrass` 只有地表 1 格厚；`y += 4` 扫描 75% 概率漏掉整条草地。
- 散织深境本来允许在全图洞穴层生成，只在出生点 ±900 搜索会误报“不存在”。

修复后所有 `/vtest` 区域传送均使用全图搜索 + 合适步长，并校验落点上方有足够空间；同时新增 `TeleportToGround` 统一定位到地面（而不是把玩家脚部埋进方块）。

### 2.3 自定义矿石高亮

Terraria 的 Spelunker / 洞穴探险发光依赖 `Main.tileSpelunker[type] = true`，而 `Main.tileOreFinderPriority[type]` 只影响部分矿石探测逻辑，不足以驱动发光。`SpoolstoneOre`、`FrayedCrystalOre`、`StarWeftOre` 已补齐：

```csharp
Main.tileSpelunker[Type] = true;
TileID.Sets.Ore[Type] = true;
```

因此 `/vtest cheat`（持续 Spelunker）与玩家自备洞穴探险药水都会高亮这三种矿石。

> 注意：**挖矿药水（Mining Potion）只提高挖掘速度，不会让矿石发光**；负责矿石/宝藏高亮的是 **洞穴探险药水（Spelunker Potion）**。`/vtest cheat` 同时提供两者以及夜视/强光。

### 2.4 散织深境洞室与矿石可见性

- 生成椭圆区域时只转换天然石/土/雪/冰等固体；之后在区域中央强制开挖一个**带锥形两端的水平洞室**（中央平顶/平底，外圈用 UnwovenStone 封顶与铺 2 层地板）。
- 洞室地板左右分别固定嵌入 3×2 的**线轴石矿露头**与**散线晶矿露头**，保证每片深境肉眼可见两种矿石。
- 随机矿簇改为在椭圆内部采样（之前在全矩形范围随机，很多簇落在椭圆外或空气中被浪费），线轴石 40 组、散线晶 26 组。
- 洞室中央放置宝箱；传送命令会优先落到上方有 3 格空气的 UnwovenStone 表面。

### 2.5 命织天幕可见性

- 竞技场中央 `GreatLoomCore` 与两侧 `GreatLoomPillar` 均为 2×2 交互图块；`GreatLoomCore.TryFind` 改为逐格扫描（原 `x += 6` 会跳过核心）。
- 新增 `PlaceArenaObject` 之外的地表 `PlaceStarWeftOutcrops`：7 处（x 偏移 -54/-47/-40/-33/-28/+47/+53）生成 3×3 星纬矿露头；岛内随机矿簇从 12→24 簇。
- `TapestryBloom` 数量 26→36，发光亮度提高至 0.28/0.36/0.50，避开中央竞技场。

### 2.6 `MothwoodTree` 树木行为

- **可穿行**：`Main.tileSolid = false`，不阻挡玩家。
- **斧头砍伐**：保留 `Main.tileAxe = true`、`TileID.Sets.IsATreeTrunk = true`、`Main.tileFrameImportant = true`（与Terraria树一致）。
- **移除 `Main.tileCut`**：之前为修复“挖不动”临时加入的 `tileCut` 会让近战挥砍/部分工具直接把树当草切掉，不符合原版树木行为；现已移除，**只接受斧头**（镐子/剑不能砍树，与原版一致）。
- 砍断任意树干后：`KillTile` 会向上/向下清理同列所有 `MothwoodTree`，清理树冠 `GossamerLeaves`，并一次性掉落等于树干格数的 `MothwoodItem / 蛾木`（可放置为实心 `Mothwood` 木块）。

> 实机说明：如果手持**镐子**点击蛾木树没有反应，这是原版树木预期行为；请换**斧头**（任意斧头可砍，斧力越高越快）。

### 2.7 `/vtest cheat` 视野与 `/vtest spawn`

- `TestCheatPlayer.PostUpdateEquips` 每次刷新：
  - `Shine`（自身发光）
  - `NightOwl`（夜视）
  - `Spelunker`（矿石/宝箱高亮）
  - `Mining`（挖矿速度）
  - `Lighting.AddLight(Player.Center, 2.5f, 2.4f, 2.0f)`
- `/vtest spawn`：使用统一地面落点回到 `Main.spawnTileX / spawnTileY`。

---

## 3. 全局同类逻辑排查

针对上述问题，对全项目做了一次静态排查：

1. **所有 `WorldGen.PlaceChest` 调用**（4 处）逐个核对坐标语义、支撑地面与内容物品；全部用 `chestIndex` 校验，失败时无越界访问。
2. **所有 `WorldGen.PlaceObject` / `PlaceTile` 调用**检查 `InWorld` 与锚点；`MothwoodTree`、`GossamerLeaves`、`TapestryBloom`、`VeilbloomPlant`、`GossamerCocoon`、`MothlightNode` 锚点/碰撞设置复核。
3. **所有自定义矿石图块**（3 种）核对 `tileSpelunker`、`TileID.Sets.Ore`、`tileOreFinderPriority`、`tileSolid`、`tileBlockLight`。
4. **所有 `for` 扫描步长**：
   - 世界生成/传送中残留的大步长扫描已改为逐格/2 格并配合 2×2/3×3 目标尺寸；
   - `GossamerReachGenSystem.IsSuitableSurface` 仍按 6 格采样，但仅用于地表坡度预检，后续 `BuildPatch` 会逐列修正地面并铺设草地，不会漏生成草方块；
   - `UnwovenDepthsGenSystem.IsSafeArea` 保留抽样预检（只用于避开地牢/神庙），不影响实际生成。
5. **多图块结构尺寸与纹理**核对：`LoomAltar`、`GreatLoomCore`、`GreatLoomPillar` 使用 2×2 `TileObjectData` 且 `Origin=(0,1)`，`PlaceObject` 坐标为底行；圣所祭坛/宝箱/浮岛核心/守卫柱均按此坐标放置。
6. **图块计数生态**：`GossamerReachBiomeSystem` 补入 `MothlightNode`，`TapestryBiomeSystem` 补入 `GreatLoomCore`，避免仅剩核心/节点时群落误判。
7. **测试命令一致性**：`/vtest worldcheck` 同时统计稀有/单格目标时使用合适步长（如 `MothwoodTree` 用 x 步长 1/y 步长 2，`TapestryBloom` 用 1/1），避免采样漏报。
8. **编译与 QA**：每次修复后运行 `dotnet build`（0 错误 0 警告）与 `tools/qa_check.ps1`（本地化键、PNG、装备图集、占位符扫描）。

---

## 4. 防复发规则（后续内容开发遵循）

1. **放置 2×2/多格物体**：`PlaceObject(x, y, type)` 与 `PlaceChest(x, y, ...)` 的 `(x,y)` 必须按 `TileObjectData.Origin` 换算；宝箱 `y` 是底行，支撑在 `y+1`。
2. **搜索小物体**：2×2 目标可以用步长 2 或逐格；1×1/1 格厚的表面目标（草、花、矿露头）必须逐格扫描，不能按大步长跳。
3. **自定义矿石**：必须同时设置 `Main.tileSpelunker[Type] = true` 与 `TileID.Sets.Ore[Type] = true`；否则玩家/测试药水不会高亮。
4. **有世界生成的结构要有兜底**：随机尝试全部失败时仍要保证至少生成 1 个可用区域；宝箱/交互物体必须有强制整形（平地/洞室/支撑）兜底。
5. **不要依赖自然洞穴给宝箱或传送落点**：需要宝箱/落点的结构应主动生成可站立的空地/地板/天花板。
6. **自定义可砍树木**：遵循原版树标记（`tileAxe`、`IsATreeTrunk`、`tileFrameImportant`），不要用 `tileCut` 代替斧头逻辑；如希望镐也有效，需专门设计而不能靠 `tileCut` 副作用。
7. **修复后同步文档与测试清单**：保留玩家在测试清单中已打勾的状态；世界生成修复标注“需新世界”。

---

## 5. 复测建议（新世界）

```text
/vtest cheat
/vtest worldcheck
/vtest reach
/vtest sanctum
/vtest depths
/vtest tapestry
/vtest spawn
```

`/vtest worldcheck` 应显示所有计数均 > 0，至少包括：
- `GossamerGrass / MothwoodTree`
- `LoomSanctumBrick / LoomAltar`
- `UnwovenStone / SpoolstoneOre / FrayedCrystalOre`
- `TapestryStone / StarWeftOre / GreatLoomCore / GreatLoomPillar / TapestryBloom`

重点人工确认：
1. 游丝原金箱是否可见可开；蛾木树用斧头砍时整棵掉落蛾木；幕花/游丝茧/蛾光节点/游丝草均有掉落。
2. `/vtest depths` 落点是否在明亮洞室中；洞室地板左右是否能看到线轴石矿与散线晶矿（Spelunker 下更明显）；洞室中央是否有宝箱。
3. `/vtest tapestry` 是否直接落在大织机核心旁；中央竞技场、两侧守卫柱、核心、命织花、前哨宝箱、地表星纬矿露头是否可见。
4. `/vtest spawn` 是否回到出生点；`/vtest sanctum` 是否稳定找到织机祭坛。

---

## 6. 追加反馈修复（9P，2026-12-25 第二轮）

玩家继续反馈：旧版本矿石看不见、蛾木树仍砍不动、命织天幕有东西挖掉无掉落直接消失。排查确认包含两部分：**客户端仍在运行 15:25 的旧 `.tmod`**（9N/9O 未安装），以及几处真实逻辑/美术问题，本轮继续修复：

### 6.1 矿石辨识度与掉落
- 旧矿图块背景为平铺暗紫色（几乎无矿石高光），辨识度差；重绘三种矿石为“散织石/命织石砖底 + 大面积高对比亮色矿块 + 深色描边 + 高光”：
  - `SpoolstoneOre / 线轴石矿`：冰蓝/银白矿块，采挖掉落 `Spoolstone / 线轴石`；
  - `FrayedCrystalOre / 散线晶矿`：亮洋红晶簇，采挖掉落 `FrayedCrystal / 散线晶`；
  - `StarWeftOre / 星纬矿`：亮青蓝晶簇 + 金色星点，采挖掉落 `StarWeft / 星纬`。
- 说明：**矿图块名与掉落材料名不同是刻意对应关系**（如“线轴石矿”块 → 掉落“线轴石”物品）；散织深境洞室左侧固定是线轴石矿，右侧固定是散线晶矿。
- 所有可开采建筑图块补齐明确 `GetItemDrops`，避免默认映射失败导致“挖掉无掉落”：
  - `TapestryStone` → `TapestryStoneItem`；`UnwovenStone` → `UnwovenStoneItem`；`LoomSanctumBrick` → `LoomSanctumBrickItem`；`Mothwood` → `MothwoodItem`；`LoomAltar` → `LoomAltarItem`。
- `TapestryBloom / 命织花`：新增采挖掉落 1～2 `TapestryThread / 命织丝`；`GossamerLeaves / 游丝叶`：被挥砍时 25% 概率掉落 1 `GossamerSilk / 游丝`。
- `GreatLoomCore` 与 `GreatLoomPillar` 设为不可破坏（`CanKillTile=false`），避免误挖后无掉落直接永久消失。

### 6.2 实际发光修复
- 排查发现 `TapestryBloom`、`MothlightNode`、`VeilbloomPlant` 虽然有的写了 `ModifyLight`，但**未设置 `Main.tileLighted[Type] = true`**，实际不发光；现已全部补齐：
  - `TapestryBloom`：0.28 / 0.36 / 0.50（蓝白）；
  - `MothlightNode`：0.45 / 0.35 / 0.16（暖金）；
  - `VeilbloomPlant`：0.20 / 0.28 / 0.46（淡蓝）。

### 6.3 蛾木树砍伐
- 确认前一次反馈时客户端仍在运行旧 `.tmod`；9O 已改为原版树标记（`tileFrameImportant=true`、`tileAxe=true`、`IsATreeTrunk=true`、移除 `tileCut`、放置时 frameX/Y=0）。
- 9P 追加 `Main.tileNoFail[Type] = true`：**任意斧头一次即可砍断整棵树**并掉落整棵树数量的 `MothwoodItem / 蛾木`；镐子/剑仍不能砍伐（原版规则）。
- 再次强调：**必须使用斧头，不是镐子**；若斧头仍无效请反馈所用斧头与截图。

### 6.4 复测与安装提醒
- 再次确认：tModLoader 运行时锁定 `Mods\Veilward.tmod`，必须完全关闭游戏后重新构建/覆盖；旧 `.tmod` 不包含 9N/9O/9P 修复。
- 新世界生成后：`/vtest depths` 看亮色双矿与洞室宝箱；`/vtest tapestry` 看核心旁竞技场、命织花/星纬矿露头与宝箱；用斧头砍蛾木树；采挖命织花/命织石确认有掉落。

---

## 7. 追加反馈修复（9Q：Spelunker 近距离失效、矿石物品命名与核心保护）

（后接 9R 崩溃修复与测试武器，见第 8 节。）

玩家在 9P 版本继续反馈：远处能看到 Spelunker 宝藏高亮，但一靠近高亮消失、矿石像和石块融为一体；挖出来的矿石物品名字没有“矿”字；能挖出命织丝但疑惑命织花和命织丝的关系；大织机核心/守卫柱挖掉仍消失且不掉落自身。

### 7.1 Spelunker 靠近后高亮消失（真实原因）
- Terraria 的 Spelunker 高亮实现（`TileDrawing`）是对可勘探图块设置 `tileLight.R >= 200`、`tileLight.G >= 170`，形成淡金色高亮；它只是**给图块光照设颜色下限**。
- `/vtest cheat` 之前每帧执行 `Lighting.AddLight(Player.Center, 2.5f, 2.4f, 2.0f)` 并持续挂 `Shine`，靠近玩家时把周围所有图块光照直接推到接近白色 `(255,255,255)`，Spelunker 的黄光下限被淹没，于是“一到跟前宝藏效果就消失”。
- 修复：
  - `TestCheatPlayer` 移除 `Shine`，把玩家自发光从 `2.5/2.4/2.0` 降到 `0.45/0.42/0.38`（低于 200/170 的高亮下限，近距离仍能保留明显金色高亮）；
  - 保留 `NightOwl + Spelunker + Mining`：夜视负责整体视野、Spelunker 负责矿石高亮、Mining 只加挖矿速度；
  - 三种矿石追加 `Main.tileLighted = true` 与微弱自发光（线轴石矿 0.06/0.10/0.16、散线晶矿 0.14/0.05/0.13、星纬矿 0.08/0.14/0.20），即使不喝药水在暗处也能凭矿块颜色/微光辨认。

### 7.2 矿石物品名称统一带“矿”
- 图块地图名原本已经是 `线轴石矿 / 散线晶矿 / 星纬矿`，但材料物品显示名却是 `线轴石 / 散线晶 / 星纬`，导致玩家挖出来看到名字没有“矿”字、怀疑挖错。
- 9Q 将物品显示名中英文统一为：
  - `Spoolstone` → **线轴石矿 / Spoolstone Ore**（由 `SpoolstoneOre` 采挖掉落）
  - `FrayedCrystal` → **散线晶矿 / Frayed Crystal Ore**（由 `FrayedCrystalOre` 采挖掉落）
  - `StarWeft` → **星纬矿 / Star Weft Ore**（由 `StarWeftOre` 采挖掉落）
- 物品内部类名/配方/掉落逻辑不变，仅显示名与说明同步；挖矿后背包名称现在与图块名一致（类似“铁矿石”）。
- 说明：`命织花 TapestryBloom` 是图块/植物，采挖掉落的是材料 **命织丝 `TapestryThread`**（1～2 个），两者不是同一个物品；`命织丝` 的说明已更新为“采挖命织花或击败命织天幕敌人获得，也可由归线者出售”。

### 7.3 大织机核心 / 守卫柱保护（初版方案，已由 9R 纠正）
- 9Q 曾追加 `KillTile` 钩子强制 `fail = true; noItem = true;`；后续实机挖掘时触发**栈溢出崩溃**（tModLoader 多格图块 `TileLoader.CheckModTile ↔ WorldGen.TileFrame` 递归），详见第 8 节。9R 已移除该 `KillTile` 钩子，改用不会触发递归的 `CanKillTile=false + MinPick=9999 + CanExplode=false` 组合保护；
- 二者属于不可破坏地标，不应掉落自身；请勿挖/炸核心与守卫柱。

---

## 8. 追加修复（9R：核心/守卫柱挖掘崩溃与 Boss 测试武器）

### 8.1 挖掘核心/守卫柱导致卡死/进程关闭（栈溢出）
- 现象：开启 `/vtest cheat` 后巡航挖掘 `GreatLoomCore` / `GreatLoomPillar`，游戏卡死然后进程退出。
- 系统事件日志确认异常码 `0xc00000fd`（`STATUS_STACK_OVERFLOW`），位于 `coreclr.dll`；触发时间为 9Q 安装后的测试窗口。
- 根因：9Q 在 `GreatLoomCore / GreatLoomPillar` 上新增的 `KillTile` 钩子无条件设置 `fail = true`。对 2×2 多格图块，tModLoader 的 `TileLoader.CheckModTile` 会调用 `WorldGen.KillTile(..., false, false, false)` 尝试移除图块；当 `KillTile` 钩子取消击杀、图块仍处于激活状态时，`TileFrame` 再次进入 `CheckModTile`，形成 `CheckModTile ↔ TileFrame` 递归直至栈溢出（与 tModLoader #5483 同类机制）。9P 的 `CanKillTile=false` 本身不会导致该递归。
- 修复（9R）：
  - **移除两个图块的 `KillTile` 覆写**，不再用“取消击杀”方式保护多格图块；
  - 保留 `CanKillTile=false` 阻止镐类命中；
  - 追加 `MinPick = 9999`（远超所有镐力，使普通镐/钻类无法造成有效挖掘伤害）；
  - 追加 `CanExplode(i, j) => false` 阻止炸弹/爆炸物调用 `WorldGen.KillTile` 直接破坏；
  - 文档/测试清单标注：核心与守卫柱应完全无法挖/炸破坏，也不会产生空掉落；右键交互不受影响。

### 8.2 Boss 测试武器命令 `/vtest testblade`
- 新增测试命令：`/vtest testblade`；
- 发放一把 **超充能终焉断刃（Unraveler's End，PM7 近战毕业武器外观/行为）**：
  - 基础伤害 8000、使用时间 8 ticks、50% 暴击、100 护甲穿透、击退 10、攻击范围 ×2、弹幕速度 20；
  - 保留原版武器 `Shoot`（0.7 倍剑气弹幕）与自动连击，适合快速击杀 16 个主线 Boss 验证阶段/掉落/进度；
  - 发放方式 `Player.QuickSpawnItem(source, Item)`，保留实例上的自定义数值；
- 如需观察原版数值战斗，仍使用 `/vtest gear16`（正常 PM7 毕业套 + 武器）或各阶段 `gearN`；`testblade` 仅用于加速 Boss 验收；
- 已同步 `README.md`、`docs/24_PLAYER_GUIDE_zh-CN.md`、`docs/25_TEST_PLAN_zh-CN.md` 的测试命令说明。

---

## 9. 追加修复（9S：核心丢失根因修复、竞技场修复命令与 NPC 豪宅命令）

### 9.1 大织机核心仍会被“挖没”的真正原因
- 9R 的 `CanKillTile=false + MinPick=9999 + CanExplode=false` 对**直接挖掘核心/守卫柱本体**有效，但 tModLoader `TileLoader.CheckModTile` 还会在**多格图块锚点失效或任一部分缺失**时自动销毁整座多格结构（见 tModLoader `TileLoader.CheckModTile`：`partiallyDestroyed || !TileObject.CanPlace(..., checkStay: true)` → 逐个 `KillTile` + `KillMultiTile`）。
- 大织机核心/守卫柱原本使用 `AnchorBottom = SolidTile`；玩家只要挖掉/炸掉它们**脚下那 2 格命织石地板**，`checkStay` 失败，核心/守卫柱就会被 `CheckModTile` 自动清除且不会掉落自身——这就是“没挖核心却把核心弄没了”的原因。
- 修复（9S）：
  1. `GreatLoomCore / GreatLoomPillar` 的 `TileObjectData.AnchorBottom = default`（不依赖底部锚点），即使地板暂时缺失也不会被 `CheckModTile` 自毁；
  2. `TapestryStone` 增加 `CanKillTile` / `CanExplode`：当正上方是 `GreatLoomCore` 或 `GreatLoomPillar` 时返回 `false`，禁止挖/炸核心与守卫柱脚下的地板；
  3. 保留 `CanKillTile=false`、`MinPick=9999`、`CanExplode=false`，不恢复会导致栈溢出的 `KillTile` 覆写；
  4. 新增 `/vtest fixarena`：扫描命织天幕浮岛，计算竞技场中心与地面高度，自动补回缺失的命织石地板、大织机核心与两侧守卫柱（用于修复已经丢失核心的现有世界）。

### 9.2 新增 `/vtest house` NPC 豪宅命令
- 在出生点上方天空自动建造一座 **8 层 × 8 间 = 64 间** 的标准 NPC 房屋豪宅：
  - 每间室内 8×8 格（64 格 ≥ 原版 60 格最小房屋要求），独立木墙背景、木块地板/天花板/隔墙、封闭木门；
  - 每间配备 **桌子 + 椅子 + 火把**（满足原版 NPC 入住四要素：门、桌椅、光源、背景墙/封闭空间）；
  - 房间数 64，足以容纳原版 25 个城镇 NPC + Veilward 5 个城镇 NPC 以及其他常见模组城镇 NPC；
  - 自动清理建造区域并传送玩家到第一间房内，便于直接查看；
  - 重复执行会在同一位置重建，不会越建越多。

### 9.3 测试清单保护
- 编辑 `docs/25_TEST_PLAN_zh-CN.md` 时只**追加新的未勾选复测项**，不修改任何已有行（包括所有已打勾 `[x]` 内容）。

---

## 10. 追加修复（9T：召唤师召唤物无伤害修复；`/vtest extra` 说明）

### 10.1 召唤物攻击没有伤害的两个根因
1. **召唤武器没有重写 `Shoot`，导致 `originalDamage = 0`**
   - 16 把召唤法杖（P1 小蛾法杖、P2 钻牙法杖、P3 织机哨卫杖、P4 手骸召唤杖、H1 纺锤灵杖、H2 线虫法杖、H3 唱诗灵杖、H4 缝卫法杖、H5 先驱使徒杖、PM1 织卫法杖、PM2 蛾后虫群杖、PM3 星灵法杖、PM4 先知回声杖、PM5 回响召唤杖、PM6 未织王庭杖、PM7 终织法杖）只设置了 `Item.buffType` 与 `Item.shoot`，没有设置 `Projectile.originalDamage`；
   - 原版 `Projectile.Update` 对 minion 会执行 `damage = (int)(originalDamage * player.minionDamage)`；`originalDamage` 默认 0，因此召唤物生成后 `Projectile.damage` 被直接算成 **0**；
   - 修复：新增公共基类 `VeilwardSummonWeapon`（`Content/Items/Weapons/SummonWeaponBase.cs`），统一重写 `Shoot`：施加 `Item.buffType`、生成召唤物并设置 `minion.originalDamage = Item.damage`；全部 16 把召唤法杖改为继承该基类。

2. **16 个召唤物 AI 只有环绕/追击，没有任何攻击逻辑**
   - 所有 `*MinionProjectile` 都没有 `NewProjectile`、没有接触伤害设置、没有特殊攻击，只是跟随目标移动；即使伤害不为 0 也不会主动造成有效输出；
   - 修复：新增：
     - `MinionCombatHelper`（`Content/Projectiles/MinionCombatHelper.cs`）：召唤物有目标时按间隔（约 16～35 ticks，随体型/阶级变化）发射追踪弹，伤害为召唤物当前 `damage` 的 65%；
     - `MinionBoltProjectile`（`Content/Projectiles/MinionBoltProjectile.cs` + 16×16 `MinionBoltProjectile.png`）：友方召唤伤害弹，`ProjectileID.Sets.MinionShot[Type] = true`，伤害类型 `DamageClass.Summon`，带追踪与命中/消失粒子；
   - 全部 16 个召唤物 AI 在 `if (target != null)` 分支调用 `MinionCombatHelper.Attack(Projectile, target);`；
   - 召唤物本体伤害也随 `originalDamage` 正常生效（接触/本体伤害不再为 0），召唤伤害加成会正确缩放本体与弹幕伤害。

### 10.2 `/vtest extra` 的用途说明
- `/vtest extra` 是**开发者测试命令**，设计目的就是一次发放 **9C 的 64 件新物品**（新材料、新武器、新饰品、新药水、新工具等）；
- 它通过 `QuickSpawnItem` 在玩家位置快速生成一批物品；如果背包空间不足会掉落在脚边、需要分批拾取，这是预期行为，不是正常游戏获取方式；
- 正常游玩这些物品通过配方、Boss 掉落、商店获得；不会自动发放；
- 如后续希望测试时更整齐，可再改成按分类分批发或直接塞入背包（目前未改动命令行为）。

### 10.3 凋落物“捡起来背包没有”的逻辑核查
- 审计 `MothlightMatron`（P1）与全部 Boss 的掉落逻辑：
  - 主材料由 `OnKill` 使用 `Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), itemType, amount)` 生成（P1：`MothlightDust` 4/6+人数加成）；
  - 奖杯/面具由 `ModifyNPCLoot` 使用标准 `ItemDropRule.Common` 生成（P1：奖杯 10%、面具 1/7 ≈ 14.3%）；
  - 物品类（`MothlightDust` 等）没有自定义拾取钩子、没有 `Item.ammo/questItem` 特殊设置；模组内没有 `GlobalItem`/`ModPlayer` 修改拾取或删除背包物品的代码。
- 最可能原因：**主背包 50 格被测试物品占满**（`/vtest kit`、`/vtest extra`、`/vtest armor`、`/vtest gear*` 等会快速塞满背包；`/vtest extra` 的 64 件物品放不下会掉在脚边）；原版背包满时新拾取物无法进入背包，只能留在地上或合并到已有同物品堆叠；如果物品消失，通常是合并进了现有堆叠（数量增加）而非新格子。
- 9U 已在 `/vtest kit`、`/vtest extra`、`/vtest armor` 执行后检测主背包并提示：
  `Main inventory (50 slots) appears full: excess items were dropped at your feet and cannot be picked up until you free a slot...`
- 测试建议：拾取 Boss 掉落前先丢弃/分解/腾出至少 1～2 个空槽，或把测试物品放到箱子/空地；若空槽充足仍出现“拾取后不在背包”，请记录物品名、命令与截图继续排查。

---

## 11. 追加改造（9V：16 个主线 Boss 改为掉落礼盒，右键打开）

### 11.1 改动内容
- 新增 16 个 Boss 礼盒 ModItem（`Content/Items/Consumables/BossBags.cs` + 每件 24×24 贴图 + 中英文本地化）：
  - `MothlightMatronBag`、`TheNeedlefangBag`、`LoomwardenBag`、`TheUnravelingHandBag`；
  - `SpindleWraithBag`、`TheSpoolwyrmBag`、`TheFrayedChoirBag`、`StitchworkColossusBag`、`TheUnravelingHeraldBag`；
  - `LoomguardAscendantBag`、`MothqueenAscendantBag`、`TheSpindleOfStarsBag`、`TheFrayedOracleBag`、`EchoOfTheUnravelerBag`、`TheUnwovenKingBag`、`TheUnravelerBag`。
- 每个礼盒设置 `ItemID.Sets.BossBag[Type] = true`（前四个额外设置 `PreHardmodeLikeBossBag`）、`Item.expert = true`、`CanRightClick() => true`、`ModifyItemLoot`：
  - 右键打开后必得 Boss 主材料：普通模式 4 个 / 专家 6 个（PM7 为 6 / 8）；
  - 10% 概率奖杯、1/7（约 14.3%）概率面具（均移入礼盒内）；
  - 奖杯/面具不再作为独立掉落散落；主材料也不再由 `OnKill` 直接 `Item.NewItem`。
- 16 个主线 Boss 的 `ModifyNPCLoot` 改为掉落对应礼盒：`ItemDropRule.BossBag(bag)`（专家/大师模式原版每名玩家本地掉落 1 个）+ `NotExpert` 条件规则（普通模式掉落 1 个共享礼盒），`OnKill` 仅保留进度标记/首杀广播/清小怪逻辑；
- 试炼回响与 `SuppressLoot` 仍受原逻辑保护：试炼期间不掉礼盒；
- 因打开礼盒时战利品通过 `QuickSpawnItem` 进入玩家/生成，避免了地面多件掉落拾取困难的问题；
- 新增测试命令 `/vtest bags`：一次发放全部 16 个 Boss 礼盒，右键即可逐个打开验证。
- 说明：6 个 Mini-boss 仍按原方式直接掉落对应材料；如需要也可后续再做 Mini 礼盒。

### 11.2 与之前“掉落无法拾取”的关系
- 将 Boss 全部战利品合并为**单个礼盒**，地面上只会掉 1 件可拾取物，大幅减少多件掉落 + 满背包造成的拾取问题；
- 礼物盒右键打开必得材料，奖杯/面具按概率在打开时生成；
- 打开礼盒时若背包已满，溢出物品仍按原版 `QuickSpawnItem` 规则生成/掉落，建议打开前保留空位。

---

## 13. 追加核查（9X：礼盒只开出主材料+奖杯的反馈）

### 13.1 核查结论
- 16 个 Boss 礼盒的 `ModifyItemLoot` 只注册 4 条规则：
  - 主材料：`NotExpert` / `IsExpert` 条件二选一，必得（普通 4 / 专家 6；PM7 为 6/8）；
  - 奖杯：`ItemDropRule.Common(trophy, 10)`，10% 概率；
  - 面具：`ItemDropRule.Common(mask, 7)`，1/7（约 14.3%）概率；
- 奖杯与面具是**互相独立**的概率判定，且不保证同时出现；单个礼盒实测出现“主材料 + 奖杯、无面具”的概率约为 `10% × (6/7) ≈ 8.6%`，属于正常结果；
- 礼盒内**没有**武器、护甲、饰品等其他掉落（这些装备用主材料合成）。未判定出的物品不会生成，更不会掉在脚边；只有判定成功且主背包已满时才会溢出到脚边；
- 冒烟的服务器/加载无法、也没有任何代码删除背包物品或屏蔽礼盒规则（规则与 tModLoader ExampleMod 的标准 BossBag 写法一致）。

### 13.2 同步修正
- 将全部 16 个礼盒的中英文 Tooltip 明确为“必得主材料（普通 4/专家 6，PM7 6/8）+ 10% 奖杯 + 1/7（约 14.3%）面具 + 预留背包空位”；
- 修正 `docs/24_PLAYER_GUIDE_zh-CN.md`、`docs/20_ROADMAP_RELEASE.md`、`docs/22_DEV_STATUS.md` 等误写的“7% 面具”为“1/7（约 14.3%）”，并说明礼盒不含装备、不出面具属正常；
- 核对 `docs/bosses/BOSS_*.md` 已正确写明“约 14.29% / 1/7”，与代码一致；
- `docs/25_TEST_PLAN_zh-CN.md` 仅追加 1.9 未勾选复测说明，不改既有已勾选行。

---

## 14. 追加改造（9Y：事件进度 HUD 与波次提示）

### 14.1 新增右下角事件进度面板
- 新增 `Systems/Events/EventProgressHudSystem.cs`（`ModSystem.ModifyInterfaceLayers` + `LegacyGameInterfaceLayer`，`InterfaceScaleType.UI`），插入在 `Vanilla: Invasion Progress Bars` 之后；
- 使用原版风格 `Utils.DrawInvBG` 背景 + `MagicPixel` 进度条，右下角固定宽度 330、每个事件高 58；多事件同时激活时按 `slot` 向上堆叠 8px 间距；
- 支持事件：
  - **Mothfall**：`蛾落之夜 · 剩余 m:ss`，进度为已持续时间 / `MothfallSystem.DurationTicks`（3 分钟）；
  - **Silkstorm**：`丝暴 · 第 X/3 波 · 剩余 m:ss`，整场进度 = `((Wave-1) + 当前波已过比例) / 3`；新增 `SilkstormSystem.WaveCount = 3` 并替换硬编码 `3`；
  - **Unraveling Tide**：`散线潮汐 · 第 X/5 波 · 剩余 m:ss`，整场进度按 5 波计算；
  - **Loomquake**：`织机震荡 · 第 X/4 波 · 剩余 m:ss`，整场进度按 4 波计算；
  - **Weft Trials**：`纬线试炼 · 第 N 阶 · 回响 X/3`，进度 = 已击败回响数 / 3（使用 `GetTierBosses(Tier).Length`，实际为 3）。

### 14.2 波次提示与状态命令
- Silkstorm / Unraveling Tide / Loomquake 的 `Notify` 改为支持 `params object[] args`，服务器 `NetworkText.FromKey(key, args)`、客户端 `Language.GetTextValue(key, args)`；
- `WaveStart` 中英文文案加入 `{0}/{1}` 波次编号；
- `/vtest status`：
  - `Weft Trials: active=... tier=... step=x/y highestCleared=.../5`；
  - `Events: Mothfall=... Silkstorm=... Tide=... Loomquake=...`，激活时显示 `True(wave=x/Y timeLeft=m:ss)`，Mothfall 为 `True(timeLeft=m:ss)`，未激活为 `False`。

### 14.3 本地化与文档
- 中英文新增 `Events.EventHud` 8 个键（Mothfall / Silkstorm / UnravelingTide / Loomquake / WeftTrials / Wave / Remaining / TrialStep），键数 1111 → 1119；
- 同步 `README.md`、`docs/19_QA_ACCEPTANCE.md`、`docs/20_ROADMAP_RELEASE.md`、`docs/22_DEV_STATUS.md`、`docs/24_PLAYER_GUIDE_zh-CN.md`、`docs/25_TEST_PLAN_zh-CN.md`（仅追加 1.10 未勾选复测项，不改既有已勾选行）。

---

## 12. 追加改造（9W：合成材料箱 + Boss 召唤地点传送）

### 12.1 `/vtest craft`
- 在玩家脚下附近清理 11×5 区域并搭建 11 格木质平台，放置 2 个金宝箱；
- 箱内包含全部 **43 种**配方材料（999 堆叠；水瓶按自身最大堆叠自动截断）：左箱 23 种（基础/Pre-HM/事件材料 + 蜘蛛网/骨头/水瓶），右箱 20 种（H1–H5、PM1–PM7、事件材料）；
- 同时发放 8 种合成站物品：工作台、铁砧、秘银砧、熔炉、织机、工匠作坊、炼药桌（计入水瓶配方站）、远古操纵器；放置后即可直接合成全部模组配方；
- 若宝箱因世界状态无法放置，对应箱子材料直接回退发放到玩家；背包满时提示。

### 12.2 `/vtest site <1-16>` 与 `siteN`
- 复用现有区域传送，按 `/vtest boss` / `bossN` 编号传送到正确召唤地点：
  - `1` / `4`：游丝原（P1 / P4）；
  - `2` / `5`：散织深境（地下/洞穴层，满足 P2 / H1 层高条件）；
  - `3` / `9`：织机圣所织机祭坛旁（P3 / H5）；
  - `6`–`8`：散织深境（H2–H4 群落）；
  - `10`–`16`：命织天幕大织机核心旁（PM1–PM7）；
- 支持 `/vtest site5` 写法；无参数或越界显示用法与地点对照；PM 地点在未击败月之主时提示 `/vtest allprogress`。

### 12.3 PM1 升格印记地点一致性修复
- `AscendantSigil` 原先只检查 `IsNearLoomAltar`，与 PM2–PM7、玩家指南的“织机祭坛或大织机核心附近”不一致；现已增加 `GreatLoomCore.IsNear(player)` 判定；
- 中英文提示同步更新为“织机祭坛或大织机核心附近”。

### 12.4 测试计划与文档
- `docs/25_TEST_PLAN_zh-CN.md` 追加 1.8 未勾选复测项，不修改既有已勾选行；
- README、玩家指南、路线图、开发状态同步。

---

## 15. 追加归档（9Z：玩家完成全部实机验收）

- 2026-12-27 玩家按 `docs/25_TEST_PLAN_zh-CN.md` 完成全部 **185/185** 项实机测试并全部勾选：P1–PM7 主线、6 Mini-boss、5 城镇 NPC、3 区域/结构、5 事件/试炼、Boss 礼盒、事件进度 HUD 与全部测试命令/合成流程均正常；
- 同步归档：
  - `docs/19_QA_ACCEPTANCE.md`：新增实机验收记录，更新自动化数据（543 内容类、1119 本地化键、628 PNG），保留自然通关/多人/兼容/性能等待办；
  - `docs/23_WORKSHOP_PAGE.md`：QA 数据更新为 1119/1119 与 628 PNG，标记 0.8.0 Beta 单机实机验收通过，并补充 9K–9Z 更新日志；
  - `docs/22_DEV_STATUS.md`：更新里程碑状态、9Z 记录、已知限制与下一步；
  - `docs/20_ROADMAP_RELEASE.md`：新增 9.25 M7 归档；
  - `README.md`：增加实机验收状态；
- 当前剩余发布前项：多人/专用服务器完整实机、常用模组客户端交互抽测、正式美术/音效打磨、自然通关与性能验证、Workshop 上传。

---

## 16. 追加打磨（9AA：Mothfall 强制白天持续与事件 HUD 美化）

### 16.1 Mothfall 强制开启修复
- 原问题：`/vtest mothfall` 在白天执行时，`MothfallSystem` 的 `if (Main.dayTime || TimeLeft <= 0)` 会在下一 tick 立即结束事件，无法完整测试 3 分钟；
- 修复：新增 `Forced` 状态（`SaveWorldData` 保存 `mothfallForced`，`NetSend/NetReceive` 追加 1 字节同步）；`ForceStart()` 调用 `StartMothfall(forced: true)`；
- 行为：`Forced=true` 时仅按 `TimeLeft <= 0` 结束（无视白天），持续 3 分钟；自然触发 `Forced=false`，保持夜晚触发与天亮结束；结束/重载时清空 `Forced`；
- `/vtest status` 的 Mothfall 输出在强制状态下显示 `True(timeLeft=m:ss forced)`。

### 16.2 事件 HUD 美化与避让
- `EventProgressHudSystem.DrawProgressBar` 改为 356×62 面板：
  - 左侧显示事件对应物品图标（MothfallWing / SilkstormSpool / TideboundWeft / LoomPulse / TrialThread，24×24）；
  - 面板左侧 3px 彩色侧边条；
  - 进度条增加顶部高光、底部暗边和边框线；
  - 原版 `Main.invasionProgress` 显示中（`invasionProgressAlpha > 0.05`）时底部偏移从 26 提升到 96，避免与原生入侵进度条重叠；
- 多事件仍按 slot 纵向排列，底部偏移与图标不改变原有波数/时间/进度逻辑。

### 16.3 文档
- 同步 `docs/20_ROADMAP_RELEASE.md`、`docs/22_DEV_STATUS.md`、`docs/23_WORKSHOP_PAGE.md`、`docs/24_PLAYER_GUIDE_zh-CN.md`；
- `docs/25_TEST_PLAN_zh-CN.md` 仅追加 1.11 未勾选复测项，保留既有全部勾选记录不变。
---

## 17. 追加优化（9AB：内容差异化打磨：Boss / 武器 / 商店 / 礼盒 / 饰品 / 药水）

### 17.1 Boss 战表现
- 新增 `BossSpectacleGlobalNPC`（全部 16 个主线 Boss 生效）：
  - 体积按 Boss 序号放大到 1.2～1.47 倍（同步放大受击框并保持中心），进入 60% / 30% 血量阶段时视觉继续增大；
  - 每个 Boss 对应色系的光环粒子；阶段切换时播放尘环与音效，并释放一圈缓慢螺旋弹；
  - 在原有招式之外循环追加 4 类补充攻击：螺旋环、追踪光蛾扇、蛇形弹波、丝线地雷（延迟环形爆发）；
  - 弹速与数量保持可读、留出反应空间。
- 新增敌对投射物：`VeilSpiralBolt`、`VeilHomingMote`、`VeilSnakeBolt`、`VeilThreadMine`（含贴图）。

### 17.2 武器差异化
- 新增 `WeaponPolishGlobalProjectile` 与 `VeilPolishCrescent` 等友好投射物：
  - `MothlightBlade` / `Fangpiercer` / `WardensLoomblade` / `WraithSpindleblade` 挥砍放出月牙剑气；
  - `MatronSpindleProjectile` 回旋返回持有者；`ThreadOfDawnProjectile` 延时分裂 2 枚追踪弹；`NeedleShardProjectile` 可弹射地形 2 次；`WardensWarpProjectile` 飞行中分裂追踪弹；`FrayedBoltProjectile` 命中连锁；`UnravelingRayProjectile` 消散引发回响爆裂；`WraithArrowProjectile` 追踪并穿透；`LoomThreadProjectile` 旋转丝线追踪；
- 更新上述武器中英文 Tooltip。

### 17.3 NPC 商店与特色药水
- 5 个城镇 NPC 商店新增工具/时装/装饰/信息/彩蛋与阶段解锁商品（`VeilwardShopConditions` 基于世界 Boss 进度条件），并新增 2 个自定义效果药水与 Buff：
  - `MothswarmElixir / 蛾群药剂`：每第 3 次武器命中放出 2 枚追踪蛾光弹；
  - `LoomResonanceTonic / 织机共鸣药剂`：+20 最大魔力、+1 魔力再生，每第 4 次武器命中引发回响爆裂；
- `/vtest kit` 追加发放 2 种新药水；配方所需材料均已在 `/vtest craft` 材料箱中。

### 17.4 Boss 礼盒与配饰
- `BossBagHelper.AddStandardLoot` 新增 `ItemDropRule.OneFromOptions(1, weaponA, weaponB)`：16 个礼盒必得 1 把当期随机武器（二选一），其余装备仍用主材料合成；礼盒 Tooltip 同步。
- 7 件代表性配饰增加独特机制（`AccessoryPolishPlayer`）：`MothlightCharm` 低血防御/再生 + 自动追踪弹；`NeedlefangPendant` 每 4 次近战/远程命中射 3 针；`WraithsTension` 每 4 次命中放出 2 追踪弹；`EchoCoreBand` 每 5 次命中引发回响爆裂；`ColossusCarapace` 免疫击退 + 低血减伤/防御；`UnravelersTear` 每 90 秒抵挡一次致命伤害；`WeftboundEmblem` 事件/试炼期间额外伤害与防御；Tooltip 同步。

### 17.5 数据与文档
- 内容类 543 → 555；本地化键 1119 → 1145（新增 8 投射物名、2 药水、2 Buff、10 商店条件描述等）；PNG 628 → 640；ModItem 321 → 323；
- 同步 `docs/19_QA_ACCEPTANCE.md`、`docs/20_ROADMAP_RELEASE.md`、`docs/21_CREDITS_LICENSES.md`（若需）、`docs/22_DEV_STATUS.md`、`docs/23_WORKSHOP_PAGE.md`、`docs/24_PLAYER_GUIDE_zh-CN.md`、`docs/25_TEST_PLAN_zh-CN.md`（仅追加 1.12 未勾选复测项，不改既有已勾选记录）；
- 已知限制：Boss 追加弹幕为通用 4 类模式（各 Boss 原专属招式仍保留），美术/音效仍为程序化/占位素材；多人实机与客户端模组交互仍待验证。
---

## 18. 追加优化（9AC：战斗手感、内容节奏与构筑深度）

### 18.1 Boss 体积、受击框与转场
- `BossSpectacleGlobalNPC` 将视觉体积与受击框彻底分离：视觉仍为 1.2～1.47 倍随阶段增大；受击框使用独立系数（P1 0.96、P3 0.98、PM1 1.02、PM7 1.06 手工调整，其余 0.88～1.03），比视觉小约 20%–30%，阶段不再扩大受击框；
- 60% / 30% 血量转场：`PreAI` 返回 false 暂停 Boss AI 1.3–1.5 秒并收束速度，`dontTakeDamage` 无敌；服务端清理 1700 像素内敌方弹幕；客户端尘环 + `Roar` 音效 + `PunchCameraModifier` 震屏；结束后立即由 `FirePhaseOpening` 释放专属开场或环形弹，并将通用补弹池切换为阶段组，避免旧招与新招叠加。

### 18.2 专属记忆点招式与通用弹幕配色
- 6 个 Boss 专属招（1 秒预警尘环 + 音效）：P1 蛾落风暴、P3 经线封锁、H5 潮汐裂隙、PM1 升格裁决、PM4 镜面回廊、PM7 织幕收缩；
- 4 个通用弹（`VeilSpiralBolt` / `VeilHomingMote` / `VeilSnakeBolt` / `VeilThreadMine`）改用中性贴图 + `VeilBossPalette` 按 Boss 色板着色与尘粒染色；
- `CountHostileProjectiles` 检测目标周围 1500 像素内敌方弹幕 ≥60 时，不再追加普通补弹，改为 1 枚高伤害压缩追踪弹。

### 18.3 武器、召唤物
- 新增 `WeaponRoleGlobalItem`：为 Veilward 武器在名称下添加定位标签（单体/清群/追踪/控制/召唤辅助），4 把月牙近战剑气缩放为 68% 伤害；
- `MinionCombatHelper` 为 P1 小蛾（近战冲撞）、H1 纺锤灵（扇形 3 连发）、PM2 蛾后幼虫（环形 4 弹追踪）、PM7 终织守卫（蓄力重炮）加入独立攻击形态与可见蓄力气势。

### 18.4 礼盒、世界状态、事件、配饰、药水、引导、试炼
- 礼盒随机武器从 `OneFromOptions(1, ...)` 改为 `OneFromOptions(3, ...)`（33% 概率），Tooltip 同步；
- 新增 `WorldShiftSystem`：P4/H5/PM3 后对应群落光照偏色与漂浮微粒；大织机核心根据最高通关阶数显示记录光环；
- `VeilwardWorld` 新增 `SilkstormCleared` / `UnravelingTideCleared` / `LoomquakeCleared`（存档 + Net 位）；三事件首次自然结束分别发放 `MatriarchPlume` / `StitchboundBuckler` / `EchoCoreBand` 并广播解锁信息；
- `AccessoryPolishPlayer` 新增：`ArchivistLens` +1 召唤栏、`MatriarchPlume` 羽落+二段跳、`ReturnedsCharm` ≤30% 生命自动治疗 80（45 秒冷却）；
- 新增 3 种特色药水/Buff：`LastStandTonic`、`ResonantCallTonic`、`EventFocusTonic`（含配方、商店条件、`/vtest kit`）；
- `VeilwardGuide.GetPreparationHintKey` 与 `Guide.Prep.*`：织机入门/抄本界面追加第三行准备清单（与 `/vtest gearN` 阶段对应）；
- `WeftTrialSystem.GetHealthMultiplier` 调整为 0.55 / 0.56 / 0.58 / 0.62 / 0.68，Tier 5 保留完整阶段与专属招式，核心记录光环作为永久标记。

### 18.5 数据与限制
- QA：561 内容类 / 1184 本地化键 / 646 PNG / 326 物品；
- 仍为程序化贴图、无原创 BGM/音效；新增专属招式为 6 个代表 Boss 的弹幕组合，其余 Boss 仍以原有专属招式 + 4 类通用补弹为主；多人实机与客户端兼容仍待验证。

---

## 19. 追加优化（9AD：Boss 终盘高潮、四职业流派感与可感知世界状态）

### 19.1 结构自查与修正
- **受击框语义显式化**：`BossSpectacleGlobalNPC` 改为 `hitbox = original * BaseScale * GetHitboxRatio(slot)`，`GetHitboxRatio` 全部落在 0.70–0.80（P1 0.80 / P3 0.79 / PM1 0.75 / PM7 0.72 手工锚点），阶段只调 `npc.scale` 不改 `width/height`；
- **转场一致性**：16 个主线 Boss 均走 `GetBossSlot > 0` 的 `OnPhaseChanged` 路径；转场期间 `PreAI` 强制保持 `dontTakeDamage`、暂停 AI、收束速度，`TransitionClearRadius = 1700` 统一清弹，结束后 `PatternIndex/PatternTimer` 切换阶段池；
- **专属招式反制性**：`SignatureWindupTicks = 66`（1.1 秒）、尘环收缩+音效预警；`SignatureState 0→1→2→0` 后进入冷却，不会连续释放；`ExecuteSignature` 伤害上限改为目标最大生命 40%；逐招补充安全区注释并修正 H5 潮墙至 112px 间距（约 56px 安全通道）、PM4 光束 115px 间距、PM7 回响 70px 网格（约 52px 缝隙）；
- **弹幕上限显式参数**：`HostileProjectileSoftCap=60`、`HostileProjectileCapRadius=1500`、`CompressedBoltSpeed=3.0`、`CompressedBoltDamageMultiplier=1.5`、`CompressedBoltScale=1.65`、`CompressedBoltHitbox=26`，不再使用原硬编码速度 2.4 / 伤害 ×2。

### 19.2 Boss 终盘高潮（30% 以下，全部主线 Boss）
- 普通攻击间隔基数由 128 改为 `162 × 0.80 = 129`（整体约 -20%），专属招冷却 `350 × 0.82 ≈ 287`（约 -18%）；无锁血、无额外无敌；
- 30% 转场结束后 `FirePhaseOpening` 对专属 Boss 必定先进入 1.1 秒预警并释放一次专属招；非专属 Boss 释放压缩环形开场；
- 进入 30% 时追加 `SoundID.Item14`、60 粒尘环、12 力度震屏与 90 tick 屏幕边缘尘粒脉冲；`VeilBossPalette.EncodeSlot(slot, true)` 将通用补弹染成更深颜色；`VeilBossPalette` 支持 `slot + 100` 编码并在解码时还原 Boss 色板。

### 19.3 四职业流派与四件操作型配饰
- 新增 `Systems/Progression/VeilwardSchools.cs` 定义织幕守卫（Guard）/ 针翼游猎（Hunt）/ 星织共鸣（Resonance）/ 蛾群织令（Command）与对应核心防具/饰品/药水集合；
- `WeaponRoleGlobalItem` 在定位标签下追加推荐流派；新增 `SchoolIdentityGlobalItem` 为核心防具/饰品/药水上追加流派与核心装备说明；`Guide.Prep.*` 19 阶段改为“推荐流派｜装备｜药水（点名 9AC 新药水）｜功能饰品｜Boss 注意点/专属招安全缝隙”；
- 新增 `LoomguardCounter`（织卫反击扣）、`HuntersSigil`（游猎印记）、`ManaOverflowMantle`（溢魔披肩）、`WeaversCommandWhistle`（织令哨）四件配饰与 `HuntMarkBuff`、配方、图标、`/vtest extra` 发放；`AccessoryPolishPlayer` 实现格挡反击、标记暴击追踪弹、魔力溢出护盾与集火齐射（`Veilward.FocusCommandKeybind` 默认 G）；
- `VeilPolishBolt` 支持 `ai[0] = 目标 NPC 索引 + 1` 的强制锁定，用于游猎印记暴击派生弹与织令哨集火弹。

### 19.4 事件后续影响、HUD 结算与世界状态
- `EventAftermathGlobalNPC`：丝暴针翼额外 25% / 夜间蛾类额外 4% 掉 `SilkstormSpool`；H5 后散织深境 `FrayedCrawler/TideFrayed/TideSpool/TideWeaver` 对玩家伤害 ×1.10（仅伤害、不增数量）并带紫色微尘；
- `GossamerMoth`：P4 后夜间生成率 +0.12；`TideFrayed/TideSpool`：潮汐首通后自然生成权重 0.08/0.05（事件进行中不生成）；`QuakeLoomEcho`：织机震荡首通后天幕自然生成权重 0.05，且 `LoomquakeSystem` 第 3–4 波回响构装比例 1/3 → 1/2；
- `EventProgressHudSystem`：监听三事件激活→结束，显示 12 秒完成结算面板（标题 + 两行“解锁/下一步”），事件 `FirstClearReward` 聊天消息同步改为完整奖励 + 后续影响 + 下一步；
- `WorldShiftSystem` 重写：P4 靛色光照/丝线尘粒/夜间蛾 + H5 裂缝光斑/敌人强化/紫色微尘 + PM3 织机裂纹/核心基础光环与阶数光环；进入群落首次显示一次性聊天提示；新增 `EnableWorldStateChanges` 与 `EnableEventAftermath` 开关。

### 19.5 礼盒、引导、试炼与数据
- 16 个 Boss 礼盒 Tooltip 在 1/3 概率说明后追加“其余武器、护甲与饰品需用 Boss 主材料在对应制作站合成（获得主材料后配方自动可用）”；
- `WeftTrialSystem` 标记 `GetHealthMultiplier` 为阶梯压力说明并保持 55/56/58/62/68%；`SpawnStepBoss` 明确使用真实 Boss 类以继承阶段/终盘/专属招；
- QA：566 内容类 / 1231 本地化键 / 651 PNG / 330 物品；新增 `docs/28_9AD_PLAYER_MOMENTS_zh-CN.md`；`docs/25` 仅追加 1.14 未勾选复测项（既有 185 项已勾选与 1.13 未勾选未修改）。

---

## 20. 追加优化（9AE/9AF：可学习循环、阶段规则质变、流派反馈与可见世界标记）

### 20.1 Wiki 学习与设计判断
- 新增 `docs/29_WIKI_DESIGN_STUDY_zh-CN.md`：归纳原版光之女皇固定循环、月之主分部位独立循环与白天狂暴规则，以及灾厄利维坦/阿纳希塔双目标与盾、至尊灾厄跟随物减伤、痴愚金龙光束/空间压缩、武器操作分化、击败后世界永久改变等设计；记录本轮采纳与刻意不做的部分（不新增职业/资源条/盗贼体系，不为全部 16 个 Boss 堆新招）。

### 20.2 固定可学习循环
- `BossSpectacleGlobalNPC.BossPatternCycles` 为 16 个 Boss 各定义 4 段固定循环（0 螺旋 / 1 追踪 / 2 蛇波 / 3 地雷）；`GetPatternForPhase` 决定一阶段取前两位、二阶段按偏移混合、30% 后完整循环；
- `FireSpiralRing` / `FireThreadMines` 的初始旋转角改为由 `PatternStep`、阶段与 Boss 槽位确定性生成，去掉随机起始角，便于玩家背板。

### 20.3 Boss 阶段规则质变（`BossRuleGlobalNPC`）
- **H2 线轴蠕蛇 50% 分裂**：新增 `SpoolwyrmTwin`（独立血条/攻击：线轴弹 + 扇面鳞片），`BossRuleGlobalNPC` 在 50% 时生成；分裂体死亡时让本体失去 20% 最大生命（下限 1）并显示战斗数字；本体死亡分裂体消失；试炼中无掉落；
- **PM5 散线者回声 55%/30% 回音分身**：新增 `EchoMirage`，55% 召唤；30% 若场上无分身再召唤；分身存活时 `ModifyHitByItem/Projectile` 使本体受伤 ×0.5；分身带连线尘粒、独立飞弹并随本体死亡消失；
- **PM7 散线者·织末 30% 收拢织幕**：新增 `TapestryClosingField` 投射物，45 秒内半径 900→420；紫色尘环 + 光照；环外玩家被拉回并每 30 tick 受 25/45/70（经典/专家/大师）伤害；`BossSpectacleGlobalNPC.GetFinaleAttackIntervalMultiplier(16)` 与 `GetFinaleSignatureCooldownMultiplier(16)` 返回 1，确保 PM7 终盘不加速，压力完全来自空间；试炼中以 `WeftTrialSystem.ArenaCenter` 为圆心；Boss 死亡场地消失。

### 20.4 四流派主动反馈
- 织幕守卫：格挡成功给予 4 秒 `GuardOpeningBuff`；`ModifyHitNPCWithItem/Proj` 为下一刀近战调用 `SetCrit()`，反击弹穿透 +1；
- 针翼游猎：`EventAftermathGlobalNPC.OnKill` 检测带 `HuntMarkBuff` 的敌人死亡，为附近持有游猎印记的玩家刷新 5 秒 `HuntMomentumBuff`（移速 +10%、远程暴击 +8%）；
- 星织共鸣：满盾（40）受击额外在最近敌人处触发一次免费 `VeilPolishEchoBurst`（基础 30 魔法伤害）；
- 蛾群织令：集火成功给予 3 秒 `CommandersOrdersBuff`，`MinionCombatHelper` 对持有该 Buff 的召唤主将攻击间隔 ×0.80。

### 20.5 事件首通可见世界标记
- `VeilwardWorld` 增加三组标记坐标（保存 + NetSend/NetReceive + 默认 -1）；三事件首通在 Mark 时记录最后战斗玩家所在瓦片；
- `WorldShiftSystem.UpdateEventMarker` 在 2600px 内绘制 280px 尘柱、地面光环与 `Lighting.AddLight` 光源；靠近 300px 首次弹出发现提示；受 `EnableWorldStateChanges` 总开关控制。

### 20.6 工具提示、引导与数据
- 四件 9AD 配饰 Tooltip、H2/PM5/PM7 准备行与新增 `BossMechanics` / `DeathMessages` / `WorldShift.*Marker` / 3 个 Buff / 2 个 NPC 名称均同步中英文；新增 `SpoolwyrmTwin.png`、`EchoMirage.png`、`TapestryClosingField.png` 与 3 张 Buff 图标；
- QA：572 内容类 / 1247 本地化键 / 657 PNG / 330 物品；`docs/25` 仅追加 1.15 的 10 条未勾选复测项（既有 185 勾选与 1.11–1.14 未勾选全部保留）。

---

## 21. 追加优化（9AG：Boss 完整分层、流派深度、真实世界地标与第二操作）

### 21.1 Boss 终盘分层与可学习性
- **循环预告**：`BossSpectacleGlobalNPC.PatternTelegraphTicks = 30`；`DrawPatternTelegraph` 在补弹前 0.5 秒播放 `SoundID.Item8` 并按模式生成形状尘粒（螺旋环围绕 Boss、追踪扇朝目标成锥、蛇波波浪线、地雷在目标四周成点）；
- **10 个新增终盘专属招**：`ExecuteFinaleSignature` 为剩余 10 个 Boss 提供独立几何（P2 针雨十字、P4 断线牢笼、H1 幽影钳击、H2 双牙夹击、H3 不谐和环、H4 震击雷环、PM2 蛾翼风暴、PM3 星轨风车、PM5 回声三叠、PM6 未织裁决）；`HasSignature` 与 `HasFinaleSignature` 分工：后者只在 30% 后激活，转场结束由 `FirePhaseOpening` 进入 1.1 秒预警并保证释放；
- **H2 真正共享血量**：`BossRuleGlobalNPC.OnHitByItem/OnHitByProjectile` 通过 `TransferSplitDamage` 用 `SimpleStrikeNPC(..., ignoreArmor: true)` 把分裂体所受伤害转给本体，`PostAI` 每 tick 同步血量与消隐；`SpoolwyrmTwin` 移除 20% 击杀重创逻辑；
- **PM7 清晰说明**：`BossRuleGlobalNPC` 追加 `UnravelerClosingClarity` 提示，明确 PM7 30% 后不加速；`GetFinaleAttackIntervalMultiplier(16)` / `GetFinaleSignatureCooldownMultiplier(16)` 保持 1.0。

### 21.2 流派构筑深度
- **武器定位注册表**：新增 `Systems/Progression/VeilwardWeaponRoles.cs`，明确映射 + DamageClass 兜底；`WeaponRoleGlobalItem` 只负责渲染；
- **流派护甲 3 件套效果**：`VeilwardSchools` 新增 `HasGuardSet/HasHuntSet/HasResonanceSet/HasCommandSet`；`AccessoryPolishPlayer` 实现守卫自动破绽（12s）、游猎自动标记（8s/4s）、共鸣自动护盾（20 上限，披肩 40 + 免费回响）、织令 +1 召唤栏；`SchoolIdentityGlobalItem` 为护甲基追加 `SetBonus` 行；
- **9C 代表配饰机制升级**：`SpoolstoneGuard`（静止 60 tick 获得 +6 防御/击退免疫）、`ChoirHarmonic`（每 5 次召唤命中回响）、`MothqueenVeil`（每 5 次远程/召唤命中追踪蛾弹）、`StarspindleFocus`（每 6 次魔法命中回 10 魔力 + 星弹）；对应 `AccessoryPolishPlayer` 字段与计数器，Tooltip 同步；
- **武器右键第二操作**：`WeaponSecondaryPlayer` 管理冷却；`TensionWire` 右键引爆已布置丝线（3s，0.90 倍回响爆裂）、`WardensWarp` 右键引爆飞行折跃射线（4s，0.85 倍）、`SpindleVolley` 右键 3 发集中穿透集束（+25% 伤害、穿透 3、45 tick 冷却）；均通过 `AltFunctionUse`/`CanUseItem`/`UseItem`/`Shoot` 实现；无可引爆目标时不触发也不消耗冷却。

### 21.3 真实世界地标与旧存档迁移
- 新增 `Content/Tiles/EventMarkerTiles.cs`：抽象 `VeilwardRelicTile : ModTile`（1×1、锚定实心地面、发光、地图条目、不可破坏、不可爆炸、无掉落、右键显示本地化说明并播放音效/尘粒）与 6 个派生地块：三事件地标 `SilkstormWreckTile`/`TideRiftTile`/`LoomEmberPillarTile`，三世界状态地标 `GossamerShiftRelic`/`DepthsShiftRelic`/`TapestryShiftRelic`；
- 新增 `Systems/Events/EventWorldMarkers.cs`：`TryPlaceNear` 按列向外/向下搜索可放置的实地并 `WorldGen.PlaceTile` + `NetMessage.SendTileSquare`；`MarkerExistsNear` 供迁移查重；
- `VeilwardWorld` 增加 `GossamerRelicPlaced/DepthsRelicPlaced/TapestryRelicPlaced` 存档与网络位（1048576/2097152/4194304）；
- 三事件首通先 `TryPlaceNear` 再 `MarkXCleared(placedX, placedY)`；`WorldShiftSystem.EnsureWorldMarkersServerSide` 在服务端/单机补建旧存档缺失地标（按坐标附近或玩家附近放置并更新坐标）与 P4/H5/PM3 首次进群落生成永久残碑/晶碑/裂纹碑；`PostUpdateEverything` 早期仅 `Main.gameMenu` 返回，使服务端也能执行迁移；
- P4/H5/PM3 光效加强：增加随机 `Lighting.AddLight` 与更密尘粒/裂纹线条。

### 21.4 文档与数据
- 修复 `docs/24` 物品总数 326→330；新增 1.16 未勾选复测项 10 条；`docs/28` 追加 9AG 玩家时刻；`docs/29` 追加落地说明；
- QA：572 内容类 / 1260 本地化键 / 663 PNG / 330 物品（新增 6 张地标 PNG、11 个地标/套装等本地化键）；构建 0 错 0 警。

---

## 22. 追加优化（9AH：稳定性收尾、商店专属与引导排版）

### 22.1 稳定性修复
- **PM7 场地生命周期**：`TapestryClosingField.SetDefaults` 将 `Projectile.timeLeft` 设为 `60 * 60 * 20` 并移除 AI 中每 tick 的 `Projectile.timeLeft = 5`；仍然只在 Boss 不存在时 `Projectile.Kill()`，避免多人同步下生命周期抖動/消失；
- **H2 分裂体死亡保护**：`SpoolwyrmTwin.CheckDead` 在本体存活时把 `NPC.life` 拉回 `max(1, main.life)` 并返回 `false`，防止客户端/服务器时序导致分裂体被单独击杀。

### 22.2 引导与商店专属
- **准备清单分页**：`VeilwardGuide.SendPreparationHint` 按 `|` 与 `｜` 拆分本地化字符串，标题行金色、各要点一行、含 `注意`/`Note` 的行用 `⚠` 与琥珀色；`LoomCodex`/`LoomPrimer` 改用它，英文/中文均适配；
- **4 件商店专属消耗品**：`ShopExclusiveConsumables.cs` 新增 `WeaversTraceChalk`（织者）、`MothkeepersLantern`（守蛾人）、`SpindlewrightsWhetstone`（纺锤匠）、`ArchivistsFieldLens`（记线人）；各自 2 个 4 分钟原版 Buff、独立图标与专属 Tooltip，仅对应 NPC 商店有售（无配方），并加入 `/vtest extra` 各 5 个。

### 22.3 数据
- QA：576 内容类 / 1268 本地化键 / 667 PNG / 334 物品；`docs/25` 仅追加 1.17 的 5 条未勾选复测项；`docs/00/17/19/20/22/23/24/27/28/29` 同步 9AH。

---

## 23. 追加优化（9AI：9C 配饰继续机制化、测试命令与 QA 自检升级）

### 23.1 3 件 9C 配饰继续机制化
- `FrayedCrystalRing`：受击时（`ResolveIncomingHit`）若 6 秒冷却就绪，向攻击方向扇形放出 3 枚 `VeilPolishBolt`（基础 18 通用伤害），带尘粒反馈；
- `NeedlefangBand`：`OnHitNPCWithProj` 记录远程命中次数，每第 5 次在目标处生成 `VeilPolishEchoBurst`（基础 16 远程伤害）；
- `SpindleWraithCharm`：`PostUpdateEquips` 每 4 秒检测 620px 最近敌人并放出 2 枚锁定目标的追踪幽影弹（基础 16 魔法伤害），无敌人不进入冷却；
- 三件物品 `UpdateAccessory` 设置对应 `AccessoryPolishPlayer` 标记，Tooltip 中英文同步；`NeedlefangBand` 归入 Hunt、`SpindleWraithCharm` 归入 Resonance。

### 23.2 测试命令
- `/vtest markers`：在玩家左右附近调用 `EventWorldMarkers.TryPlaceNear` 尝试放置 6 个地标（三事件 + 三世界状态），返回放置数量；
- `/vtest rules`：遍历活跃 NPC，把 `TheSpoolwyrm`、`EchoOfTheUnraveler`、`TheUnraveler` 血量分别设为最大生命 49% / 54% / 29%，同步后由对应 `BossRuleGlobalNPC` 下一 tick 触发；无匹配 Boss 时给出提示；Usage 字符串已同步；
- 两者都可与 `docs/25` 1.15–1.18 配合快速验证。

### 23.3 QA 自检升级
- `tools/qa_check.ps1` 的 `$classRegex` 加入 `VeilwardRelicTile` 并在 kind 中映射为 `ModTile`，使 6 个派生地标被纳入内容类（582）、本地化覆盖与贴图检查；
- 新增“文档物品数一致性”检查：从 `docs/24_PLAYER_GUIDE_zh-CN.md` 与 `docs/00_INDEX.md` 用 Unicode 转义正则提取物品总数并比较（当前 334），防止再次出现 326/330 漂移；
- 校验通过：QA 582 内容类 / 1268 本地化键 / 667 PNG / 334 物品；`docs/25` 仅追加 1.18 的 6 条未勾选复测项。

---

## 24. 追加优化（9AJ：礼盒保底、全员 9C 配饰、武器第二操作、Mothfall 完成与测试命令）

### 24.1 礼盒保底
- 新增 `BagPityPlayer`（`SaveData`/`LoadData` 字段 `veilwardBagMissStreak`）与 `PityWeaponDropRule`（`TryDroppingItem` / `ReportDroprates`）；
- 每个礼盒仍按 1/3 概率随机掉落 1 把当期武器（二选一）；连续 2 次未出后下一次必出保底；掉落成功重置计数；多人/非模拟 `DropAttemptInfo.player` 才累计；
- `BossBags.cs` 的 `AddStandardLoot` 将 `ItemDropRule.OneFromOptions(3, ...)` 替换为 `new PityWeaponDropRule(weaponA, weaponB)`；16 个礼盒中英文 Tooltip 与 `/vtest bags` 提示同步说明保底。

### 24.2 剩余 6 件 9C 配饰机制化
- `ColossusBelt`：`ResolveIncomingHit` 累计有效受击，3 次后 `VeilPolishEchoBurst`（基础 24 近战）+ 4 秒 +6 防御，10 秒冷却；
- `HeraldsEmblem`：`HandleHit` 接收 `crit`，每第 4 次暴击向目标追加 2 枚 `VeilPolishBolt`（18 通用，锁定目标）；
- `AscendantAegis`：`PrepareIncomingHit` 在 18 秒冷却就绪时减伤 30%，`ResolveIncomingHit` 消耗壁垒并放出 24 魔法升格反击弹；
- `OracleSight`：每第 5 次暴击追加 20 魔法先知裁决并回复 5 魔力（`ManaEffect` 本地反馈）；
- `UnwovenCrownBand`：每第 6 次命中在目标处生成 26 通用 `VeilPolishEchoBurst`；
- `FinalFrayCharm`：每第 8 次命中回复 6 生命（不超过最大生命）并追加 28 通用 `VeilPolishEchoBurst`；
- 六件物品 `UpdateAccessory` 设置标记，中英文 Tooltip 同步；`OnHitNPCWithItem/Proj` 将 `hit.Crit` 传入 `HandleHit`，所有新生成弹幕均为 `IsPolishProjectile` 排除递归触发。

### 24.3 武器第二操作（9AJ）
- `WardensLoomblade`：右键生成 `VeilPolishCrescent`（`ai[0]=1` 标记重斩，跳过 68% 缩放，1.5 倍伤害、穿透 5、体型 1.65、1.5 秒冷却）；
- `NeedlefangRepeater`：右键 `NeedleBoltProjectile`（1.35 倍伤害、穿透 3、速度 ×1.2、体型 1.4、0.75 秒冷却）；
- `StarspindleStaff`：右键 3 枚 `VeilPolishBolt`（每枚 55% 伤害、魔法伤害、扇形 0.16 rad、1 秒冷却）；
- `VeilwardSummonWeapon` 基类：所有 13 把召唤法杖继承右键集火指令，最多 8 个召唤物/召唤物弹各发 1 枚锁定目标的 `VeilPolishBolt`（12 基础召唤伤害、4 秒冷却）；`CanUseItem` 先检查冷却/敌人/活跃召唤物，避免无目标时耗蓝；`WeaponRoleGlobalItem` 统一追加 `WeaponRoles.SummonCommandTip` Tooltip 行。

### 24.4 Mothfall 完成
- `MothfallSystem.EndMothfall` 首次自然结束时（服务端/单机）标记 `VeilwardWorld.MothfallCleared`，向每位在线玩家发放 5 `MothfallWing` + 3 `MothlightDust`，尝试在锚点附近放置 `MothfallRelicTile` 并广播 `Events.Mothfall.FirstClearReward`；
- 新增第 7 个 `VeilwardRelicTile` 派生地标 `MothfallRelicTile` 及 `MothfallRelicTile.png`（暖金/提灯外观、发光、右键文本）；
- `VeilwardWorld` 新增 `MothfallRelicPlaced`（Tag `mothfallRelicPlaced`、网络位 `16777216`）；`WorldShiftSystem` 对只有通关记录或首次放置失败的存档在游丝原自动补建信标；
- `EventProgressHudSystem` 新增 Mothfall 12 秒结算面板；`GossamerMoth.SpawnChance` 在通关后游丝原夜晚额外返回 0.05（受 `EnableEventAftermath` 控制）。

### 24.5 测试命令与 QA
- `/vtest markers` 改为 7 种地标并回复 `/7`；新增 `/vtest cycle` 显示活跃 Veilward Boss 的槽位、阶段、循环索引、下一招与倒计时、完整循环表（`BossSpectacleGlobalNPC.GetBossPatternCycleLength/Entry` 公共只读接口）；新增 `/vtest pity [0-2]` 查看/设置保底未中次数；Usage 与 `/vtest help` 同步；
- 修正 9AJ 本地化：补齐 `en-US` 的 `Events.Mothfall.FirstClearReward/HudSummary`、`WeaponRoles.SummonCommandTip` 与 `BossPatterns` 4 键，礼盒/配饰/武器 Tooltip 同步；
- 校验通过：QA 583 内容类 / 1277 本地化键 / 668 PNG / 334 物品；`docs/25` 仅追加 1.19 的 12 条未勾选复测项（既有 185 条勾选与 1.11–1.18 未勾选未改）。

---

## 25. 追加优化（9AK：归线者专属、9C 配饰补完、后期武器右键、循环小抄、光柱与重置命令）

### 25.1 归线者专属消耗品
- 新增 `ReturnedsWaylight`（归线者引路烛）于 `ShopExclusiveConsumables.cs`：堆叠 30，4 分钟 `BuffID.Endurance` + `BuffID.Lifeforce`，售价 1 金 50 银，独立 20×20 PNG；
- `Returned.AddShops` 上架；`/vtest kit` 与 `/vtest extra` 各发放 5 个；中英文 `DisplayName/Tooltip` 同步（“仅在归线者商店出售”）。

### 25.2 9C 配饰补完（15/15）
- `VeilbloomCharm`：新增 `VeilbloomCharmAccessory` 标记；`PostUpdateEquips` 在生命 ≤60% 且冷却就绪时每 12 秒回复 10 生命并放出 2 枚追踪 `VeilPolishBolt`（基础 12 通用伤害），带金色/粉色粒子与音效；
- `DowsingLens`：新增 `DowsingLensAccessory` 标记；每 15 秒向 700px 内最多 3 个敌人各发射 1 枚锁定目标的追踪寻脉弹（基础 14 通用伤害），无敌人时不进入冷却；保留 `findTreasure`/`detectCreature` 与 +2 防御。

### 25.3 4 把后期武器右键
- `WeaponSecondaryPlayer` 新增并递减 4 个冷却字段；
- `UnravelersEnd`：右键终末断界斩（`ai` 无依赖，1.45 倍伤害、穿透 8、scale 1.55、timeLeft 26、90 tick 冷却）；
- `LastThreadBow`：右键终末三线（3 枚 `LastThreadArrowProjectile` 各 65% 伤害、穿透 5、scale 1.15、速度 ×1.1、72 tick 冷却）；左键保留原本直接发射；
- `UnwovenKingsArbalest`：右键王冠长矛（1.5 倍伤害、穿透 5、scale 1.3、速度 ×1.25、60 tick 冷却）；左键保留；
- `UnwovenCrownStaff`：右键未织星环（4 枚 `VeilPolishBolt` 各 55% 伤害、魔法伤害、扇形 0.26 rad、84 tick 冷却）；左键保留原有 3 枚追踪王冠弹；
- 四把武器中英文 Tooltip 均写入右键说明。

### 25.4 Boss 循环小抄与 BossChecklist 规则摘要
- `VeilwardGuide.SendBossLoopHint()`：扫描活跃 Veilward Boss，输出槽位、阶段、循环索引、下一招与倒计时、完整固定循环和规则提示；无活跃 Boss 时按世界进度给出下一主线 Boss 的循环与规则，P4 后未进困难模式提示先打血肉墙；`LoomPrimer`/`LoomCodex` 使用时调用；
- `BossSpectacleGlobalNPC.GetBossNpcType(int slot)` 提供槽位到 NPC 类型映射；
- `BossChecklist` 16 个 Boss 的 `SpawnInfo` 中英文均追加规则摘要：固定 4 段循环/0.5 秒预告、60%/30% 转场与 30% 专属招；H2 追加共享血量双蛇、PM5 追加回声分身 50% 减伤、PM7 追加 30% 收拢织幕且不加速；
- 新增 `Guide.BossLoop.*` 12 个本地化键（Header/ActiveBoss/NextMove/Loop/NextBoss/Endgame/HardmodeNote/PhaseNote/RuleGeneral/RuleH2/RulePM5/RulePM7）。

### 25.5 Mothfall 信标坐标与光柱
- `VeilwardWorld` 新增 `MothfallMarkerX/Y`（默认 -1），完整接入 `SaveWorldData/LoadWorldData`、`NetSend/NetReceive`（在 LoomquakeMarkerY 后追加两个 int32）、`OnWorldUnload` 与 `MarkMothfallRelicPlaced(tileX, tileY)`；
- `MothfallSystem` 首通放置与 `WorldShiftSystem.EnsureShiftRelic` 补建均回填坐标；
- `WorldShiftSystem.UpdateEventMarkers` 增加 Mothfall 光柱（`GemTopaz` + `Torch` 尘粒、暖金颜色/光照、`Mods.Veilward.WorldShift.MothfallMarker` 首次发现提示），新增 `_markerHintMothfall` 与 `ResetEventTrackingForTesting()`；
- 新增 `WorldShift.MothfallMarker` 中英文键。

### 25.6 `/vtest resetevents` 与 QA 扩展
- 四个事件系统新增 `ResetForTesting()`：静默结束当前事件、清空冷却/波次/计时与日计数并同步；`WeftTrialSystem.ResetForTesting()` 结束当前试炼并清空最高通关记录与最佳用时；`EventProgressHudSystem.ResetForTesting()` 清空摘要与追踪；`VeilwardWorld.ResetEventProgressForTesting()` 清空事件首通/地标标志与坐标；`WorldShiftSystem.ResetEventTrackingForTesting()` 清空提示/检查标记；命令在多人客户端拒绝执行；Usage 与玩家指南同步；
- `qa_check.ps1` 新增 5 类检查：`BossPatternCycles` 16 条、`EventMarkerKind` 7 项、`BossChecklist` SpawnInfo 中英文各 16 条含规则摘要、`Guide.BossLoop` 12 键齐全、`docs/25` 已勾选 ≥185 + 1.x 标题不重复 + 含 1.20；
- 9AK 本地化补齐后 QA 通过：584 内容类 / 1292 本地化键 / 669 PNG / 335 物品；`docs/25` 仅追加 1.20 的 11 条未勾选复测条目（既有 185 条已勾选与 1.11–1.19 未勾选未改）。

---

## 26. 追加优化（9AL：礼盒三选一、H4/P4/H3 规则质变与 4 个召唤物新形态）

### 26.1 礼盒三选一
- 新增 `BossWeaponChoiceSystem.cs`：
  - `BossWeaponChoices.GetOptions(slot)`：16 个 Boss 槽位各给出 3 件武器（原二选一礼盒武器 + 同阶段召唤法杖）；`GetBossSlotForMaterial` 由礼盒主材料反查槽位，避免改动 16 个 `AddStandardLoot` 调用点；`GetBossName` 复用 `BossSpectacleGlobalNPC.GetBossNpcType` 与 NPC 名称；
  - `BossWeaponToken`：新增 ModItem（1 个通用物品，`BossSlot` 通过 `SaveData/LoadData` 与 `NetSend/NetReceive` 按实例保存/同步；`maxStack=1`、`consumable=false`，`ConsumeItem` 覆写返回 false 防止右键打开界面时自动消耗；`CanRightClick` 仅槽位 1–16 为 true；右键调用 UI 系统）；
  - `BossChoiceUISystem`：`ModSystem` 持有 `UserInterface`，`Load/Unload/UpdateUI/ModifyInterfaceLayers` 插入 `Veilward: Boss Weapon Choice` UI 层；`Open` 防 dedicated server；
  - `BossChoiceUIState`：全屏半透明背景（点击外部关闭）+ 居中面板 + 标题/提示/底栏/关闭按钮 + 3 张武器卡片（`TextureAssets.Item` 图标、本地化物品名、点击选择）；选择时扫描背包消耗匹配 `BossSlot` 的织样并 `QuickSpawnItem` 发放所选武器；无织样提示并取消；关闭不消耗织样；
- `PityWeaponDropRule`：改为 `PityWeaponDropRule(bossSlot)`，从三选一表取 `_dropIds` 用于掉率预览；`TryDroppingItem` 成功时不再随机直接掉武器，而是在非模拟模式下生成带槽位的 `BossWeaponToken`（`Item.NewItem` + 多人 `MessageID.SyncItem`），计数清零；`AddStandardLoot` 仍保持原签名、用材料反查槽位；
- 礼盒 16 个 Tooltip 中英文全部改为“1/3 概率掉落 Boss 武器织样（右键三选一：原二选一武器 + 对应召唤法杖）+ 2 次未中保底”；`/vtest bags` 提示与新增 `/vtest token [1-16]` 同步；新增 `BossWeaponToken` 26×26 图标。

### 26.2 H4/P4/H3 三个规则质变
- `BossRuleGlobalNPC` 扩展：
  - 新增字段 `H4CoresSpawned/H4CoresBroken/H4BrokenWindow/HandWeakActive/HandWeakSide/HandWeakTimer/ChoirNotesSpawned/ChoirNotesDone/ChoirWeakWindow/ChoirNoteTimer`，完整加入 `Clone`；新增 `SendExtraAI/ReceiveExtraAI` 用 `BitWriter/BitReader` 同步 8 个布尔/侧向位（服务端更新 `netUpdate`）；
  - **H4**：≤50% 生成 3 枚 `StitchCore`（`max(700, boss.lifeMax*0.05)`）；任一核心存活时 `ModifyHitByItem/Projectile` 使 Boss 受伤 ×0.5；全破后 `H4CoresBroken/H4BrokenWindow`，Boss `ai[0]=7, ai[1]=0` 进入原 150 tick 破防停顿，停顿期间受伤 ×1.5；停顿结束清窗口；
  - **P4**：≤50% 激活 `HandWeakActive`，随机初始左/右侧，每 8 秒（480 tick）左右互换并 `netUpdate`；`ModifyHit` 以玩家/弹幕中心 X 相对 Boss 中心判断来源侧，弱点侧 ×1.3、另一侧 ×0.75；单机弱点侧生成金色尘粒提示；
  - **H3**：≤50% 生成 3 枚 `ChoirNote`（`max(650, boss.lifeMax*0.045)`）并开始 12 秒倒计时；倒计时内全部击破 → `ChoirWeakWindow` + Boss 破防停顿（停顿期间受伤 ×1.5）；超时 → 12 枚 `ChoirNoteProjectile` 环形爆发（Boss 接触伤害 ×0.75）并清除剩余音符；
  - 新增 `RuleMechanicNPCs.cs`：`StitchCore`（30×30 金线核心，环绕 Boss 半径 138px、微光/尘粒）与 `ChoirNote`（26×26 紫色音符，环绕半径 160px、微光/尘粒）；Boss 死亡时在 `PostAI` 自动清理；
- `/vtest rules` 新增 H4/P4/H3 压到 49% 触发；提示文本更新为 H4/P4/H3/H2/PM5/PM7；`VeilwardGuide` 的 `BossLoop` 规则映射新增 4/7/8 槽位；`BossChecklist` P4/H3/H4 `SpawnInfo` 中英文追加对应规则说明。

### 26.3 4 个召唤物新攻击形态
- `MinionCombatHelper` 特殊列表扩展为 8 个：
  - H2 `SpoolwormMinionProjectile`：双发窄叉弹，每发 48% 基础伤害、穿透 2、scale 1.1、前摇 8 tick；
  - PM1 `LoomguardSentinelMinionProjectile`：单发重型穿透光矛，95% 基础伤害、scale 1.4、穿透 4、timeLeft 70、前摇 16 tick；
  - PM3 `StarlingMinionProjectile`：五连扇形星弹，每发 30% 基础伤害、±0.36 rad、前摇 8 tick；
  - PM6 `UnwovenCourtMinionProjectile`：双发重弹，每发 58% 基础伤害、scale 1.35、穿透 3、前摇 12 tick；
- 前摇和发射均带对应色尘粒（高斯蓝/钻石/紫晶/琥珀）；原有 4 个特殊召唤物（P1 小蛾、H1 纺锤灵、PM2 蛾后幼虫、PM7 终织守卫）与其余通用召唤物保持不变。

### 26.4 本地化、QA 与文档
- 本地化新增 18 键：`BossWeaponToken` 2、`BossChoice` 5、`StitchCore/ChoirNote` 2、`BossMechanics` 6、`Guide.BossLoop.RuleP4/H3/H4` 3；礼盒 16 Tooltip 与 BossChecklist 规则同步；
- `qa_check.ps1`：`Guide.BossLoop` 必需键扩为 15，新增 `BossChoice` 5 键校验，测试清单完整性改为必须含 1.21；
- QA 通过：**587 内容类 / 1310 本地化键 / 672 PNG / 336 物品**；`docs/25` 仅追加 1.21 的 9 条未勾选复测项（既有 185 条已勾选与 1.11–1.20 未勾选未改）；同步 `docs/00/17/19/20/22/23/24/27/28`。

---

## 27. 追加优化（9AM：4 个召唤物新形态、PM1/PM4/H5 规则质变、4 把武器右键与工程收口）

### 27.1 4 个召唤物新形态（特殊总数 12/16）
- `MinionCombatHelper` 特殊列表扩展：
  - P2 `BurrowFangMinionProjectile`：双发弧形咬击，每发 44% 基础、scale 1.15、±0.20 rad 分叉，前摇 10 tick；
  - H3 `ChoirlingMinionProjectile`：单发穿透音波，85% 基础、scale 1.18、穿透 4、timeLeft 70，前摇 10 tick；
  - H5 `HeraldEnvoyMinionProjectile`：两侧裂隙双弹，每发 46% 基础、从左右 26px 处各自瞄准目标，前摇 14 tick；
  - PM5 `EchoSummonMinionProjectile`：高速弹 50% 基础（scale 0.95）+ 更慢大号回声弹 56% 基础（scale 1.3、穿透 2、速度 8.2），前摇 16 tick；
- 前摇/发射均带对应色尘粒；原有 8 个特殊与 4 个通用召唤物保持。

### 27.2 PM1/PM4/H5 三个规则质变
- `BossRuleGlobalNPC` 新增字段 `Pm1RuleActive/Pm1RuleTimer/Pm4RuleActive/Pm4RuleTimer/H5RuleActive/H5RuleTimer`，加入 `Clone` 与 `SendExtraAI/ReceiveExtraAI`（+3 位）；新增 `ScaleRuleDamage`（Expert ×2 / Master ×3）与生成器：
  - **PM1**：≤50% 激活，每 9 秒（540 tick）在目标当前位置与预测位置落下 2 道 `RuleStrikeProjectile`（style 0 金色光柱，1 秒预警、半径 78px、基础伤害 58）；若两点过近第二点偏移 150px；
  - **PM4**：≤50% 激活，每 10 秒在目标预测位置落下 1 道 `RuleStrikeProjectile`（style 1 粉色镜爆，1.2 秒预警、半径 96px、基础伤害 50，预测位移上限 220px）；
  - **H5**：≤50% 激活，每 10 秒从目标左右 560px 各发射一道 `HeraldTideProjectile` 相向 8.2 速度潮汐墙（基础伤害 42）；
- 新增 `Content/Projectiles/RuleStrikeProjectile.cs` 与 32×32 图标：`ai[0]` 预警 tick、`ai[1]` 半径、`ai[2]` 样式（0 光柱垂直尘柱/1 镜爆环形尘粒），结束时对范围内未无敌玩家调用 `Player.Hurt(PlayerDeathReason.ByProjectile(...), damage, 0)`，并播放音效/爆发尘粒；
- `/vtest rules` 将 PM1/PM4/H5 也压到 49%；`VeilwardGuide` 的 `BossLoop` 规则映射新增 9/10/13 槽位；BossChecklist 对应三项追加规则。

### 27.3 4 把武器右键（9AM）
- `WeaponSecondaryPlayer` 新增并递减 4 个冷却字段；
- `ChoirbreakerBlade`：右键和声震爆（1.4× 伤害、穿透 7、scale 1.5、timeLeft 22、72 tick 冷却）；
- `StitchworkCannon`：右键缝合重炮（1.65× 伤害、穿透 4、scale 1.45、速度 ×0.9、78 tick 冷却）；左键保留原直接发射；
- `OraclesSeveringEdge`：右键预知斩（1.55× 伤害、穿透 10、scale 1.6、timeLeft 24、84 tick 冷却）；
- `EchoingVolley`：右键回声扇射（5 枚 ×0.46 伤害、穿透 4、scale 1.25、±0.28 rad、72 tick 冷却）；左键保留 3 枚原扇面；
- 四把武器中英文 Tooltip 同步。

### 27.4 测试命令、QA 精确统计与清理
- 新增 `/vtest bossphase [30]`：把所有活跃 Veilward Boss 压到 59% 生命（传 `30` 时 29%）并同步 NPC；新增 `/vtest eventwave [wave]`：对当前激活的 Silkstorm / Unraveling Tide / Loomquake 调用新增 `SetWaveForTesting(wave)` 设置波次并重置波计时；Usage 与玩家指南同步；
- `qa_check.ps1`：`$classRegex` 加入 `TrialSigilBase` 并映射为 `ModItem`（5 个试炼印记计入内容类，内容类 593 / 实际 ModItem 337）；文档物品数检查改为同时比对 `docs/24`、`docs/00` 与实际 `ModItem` 数量；`Guide.BossLoop` 必需键扩至 18（新增 RulePM1/RulePM4/RuleH5）；测试清单完整性改为必须含 1.22；
- 清理死键 `BossMechanics.SpoolwyrmTwinBreak`（中英文各删除 1 行）；新增 7 个本地化键（BossMechanics 3 + Guide 3 + `Projectiles.RuleStrikeProjectile.DisplayName` 1，后者由 ModProjectile 自动键补齐中文），净增 6 键至 1316；
- QA 通过：**593 内容类 / 1316 本地化键 / 673 PNG / 337 物品**；`docs/25` 仅追加 1.22 的 9 条未勾选复测项（既有 185 条已勾选与 1.11–1.21 未勾选未改）；同步 `docs/00/17/19/20/22/23/24/27/28`。
