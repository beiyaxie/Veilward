# Veilward 开发路线图与发布计划

> 状态：v0.1 规划。每一阶段必须满足编译通过 + 最小测试后再进入下一阶段。

---

## 1. 版本与里程碑概览

| 里程碑 | 目标版本 | 目标 | 状态 |
|---|---|---|---|
| M0 | 0.1.x | 完整设计文档 + 模板 + 项目基础结构 | 完成 |
| M1 | 0.1.x | 技术冒烟测试：最小内容可构建、加载、本地化、多人 | 完成 |
| M2 | 0.2.x | ~~核心机制原型：Weave + Oath/Sigil~~ | 已取消（2026-12-24 常规化决策，代码已移除） |
| M3 | 0.3.x | 垂直切片：Gossamer Reach + P1 + 首个 NPC + 装备闭环 | 进行中 |
| M4 | 0.4.x | Pre-Hardmode 完整内容（P1–P4、2 Mini、1 NPC 等） | 进行中（主线 P1–P4 与装备闭环已实现） |
| M5 | 0.5.x | Hardmode 完整内容（H1–H5、2 Mini、NPC、事件） | 接近完成（H1–H5、2 Mini、Archivist、Silkstorm/Unraveling Tide 已实现；余常规敌人与美术/平衡） |
| M6 | 0.6.x | Post-Moon Lord 内容（PM1–PM7、2 Mini、终局） | 主线 + NPC + Tapestry + 6 Mini + GreatLoomCore + Loomquake + Weft Trials + 正式竞技场/浮岛敌人与植被完成（余 M7 美术/平衡/验收收尾） |
| M7 | 0.8.x | 内容齐全 beta：世界生成、事件/试炼、平衡、本地化、多人 | 进行中（v0.8.0 Beta：发布元数据/图标/自动化 QA 已落地，余实机验收、正式美术/音效与平衡微调） |
| M8 | 1.0.0 | 完整基础版发布 Steam 创意工坊 | 未开始 |

---

## 2. M0：文档与基础结构

包含：
- 00–05 基础设计文档（已完成首版）；
- 06–21 内容/技术/QA/发布文档（进行中）；
- 16 个 Boss 详细文档（待补）；
- 项目目录结构、模板、README/描述文档。

完成条件：
- 所有文档无关键 `TBD` 冲突；
- 物品/配方/掉落数量与预算一致；
- 文档提交并推送（网络允许时）。

---

## 3. M1：技术冒烟测试

目标：验证 tModLoader 工程链路完整。

实现最小内容：
- 1 个测试物品（带中英文名/Tooltip/贴图）；
- 1 个测试 Buff；
- 1 个测试 Projectile；
- 1 个测试普通 NPC；
- 1 个简单配置项；
- 构建 `.tmod` 并进入游戏测试。

验收：
- [ ] Release/Debug 构建无错误；
- [ ] 客户端加载无缺资源；
- [ ] 中英文切换正常；
- [ ] 单人可生成/获得测试内容；
- [ ] 多人最小同步正常；
- [ ] 保存重进不崩溃。

> 此阶段测试内容可以标注为开发测试，不进入最终发布内容。

---

## 4. M2：核心机制原型（已取消）

> 2026-12-24 决策：彻底常规化，取消 Weave / Oath / Sigil 独立系统。原 M2 原型代码与测试内容已从仓库删除，不再维护。

- ~~Weave 织痕 / 命丝 / 织机张力~~
- ~~Oath / Sigil 面板与槽位~~
- ~~Pull / Sever 原型与测试物品~~
- ~~玩家 Oath/Sigil 同步与客户端配置~~

---

## 5. M3：垂直切片

目标：证明完整小循环。

包含：
- Gossamer Reach 群落生成基础；
- P1 Mothlight Matron 完整 Boss；
- M1 Gossamer Stalker（可选）；
- The Weaver NPC（基础商店/对话）；
- P1 材料 → 5 武器 + 护甲 + 饰品 + 召唤物闭环；
- Mothfall 环境事件基础；
- Boss Checklist 注册；
- 中英文本地化；
- 初始调试命令/获取路径（仅开发）。

验收：
- [ ] 新世界玩家可自然发现 Gossamer Reach；
- [ ] 可击败 P1 并获得制作链；
- [ ] Boss 前摇清晰、可读、可公平击败；
- [ ] 退出重进进度保持；
- [ ] 2 人多人可完成该循环。

### 5.1 当前实现进度（M3 第一批）
- [x] `VeilwardServerConfig`：世界生成/蛾落之夜开关与概率；
- [x] Gossamer Reach 基础 GenPass（近出生点 1～2 片，游丝草、蛾木树、游丝叶、蛾光节点、蛛网丝茧、宝箱）；
- [x] 游丝原 ModBiome 与图块计数；
- [x] P1 `Mothlight Matron` 原型（P1/P2 阶段、蛾鳞扇、追踪光点、丝巢俯冲、小飞蛾召唤、蛾光弱点节点、必掉蛾光粉）；
- [x] M1 `Gossamer Stalker` 夜间生成与掉落；
- [x] 普通敌人 `Gossamer Moth` / 事件敌人 `Lantern Moth`；
- [x] `The Weaver` 城镇 NPC（P1 后入住、商店、对话、引导按钮）；
- [x] P1 装备闭环：5 武器 + Gossamer 护甲 4 件 + Mothlight Charm + Mothling Staff 召唤物；
- [x] Mothfall 事件状态（概率/冷却/存档/状态提示）与事件掉落；
- [x] `/vtest boss|stalker|weaver|mothfall|gear|progress|reach` 调试命令；
- [x] 新增内容中英文本地化；
- [x] 按常规化方向移除 Weave / Oath / Sigil 原型、UI、配置与测试物品，P1 武器/护甲/饰品改为常规效果；
- [x] Boss Checklist 注册（`LogBoss`，含召唤物 Gossamer Lure、召唤提示、奖杯/面具收藏品）；
- [x] 奖杯（10%）与面具（1/7 ≈ 14.29%）掉落与放置/时装物品；
- [ ] 完整平衡/多人验收；
- [ ] 正式美术资源替换（当前为占位像素图）。

---

## 6. M4：Pre-Hardmode 完整内容

实现：
- P2、P3、P4；
- M2 Spool Mimic；
- Loom Sanctum 结构与 Loom Altar；
- Mothkeeper NPC；
- Loom Sanctum 探索与 Pre-HM 装备；
- Silkstorm 事件；
- Gossamer/Unwoven 早期资源与配方；
- Pre-HM 物品/装备补齐。

验收：Pre-HM 物品预算 60～75 件，四个职业可用，完整测试通过。

### 6.1 当前实现进度（M4 第一批）
- [x] P2 `The Needlefang / 针牙` 原型（阶段转换、针雨、直线冲撞、钻地突进、针虫召唤、必掉针牙）；
- [x] `Serrated Lure / 锯齿诱饵` 与多人召唤包；
- [x] P2 装备闭环：5 武器（穿牙剑/针牙连弩/针晶法杖/钻牙法杖/张力丝）+ 针牙 4 件护甲 + 针牙坠饰；
- [x] `Mothkeeper / 守蛾人` 城镇 NPC（P2 后入住、商店、对话、提示按钮）；
- [x] Boss Checklist 注册 The Needlefang；
- [x] `/vtest boss2|gear2|mothkeeper|progress2` 与本地化；
- [x] `Spool Mimic / 线轴拟怪`（洞穴稀有生成、跳动冲撞、掉落线轴石/拟怪线轴/游丝）+ `Spoolstone / 线轴石`、`MimicSpool / 拟怪线轴`；
- [x] `Loom Sanctum / 织机圣所` 基础结构生成（洞穴层砖石大厅、入口、平台、织机祭坛、宝箱、蛾光节点）+ `LoomAltar / 织机祭坛`（右键显示低语）+ 配置开关；
- [x] `Silkstorm / 丝暴` 事件基础（`Silk Lure` 触发、3 波倒计时、丝暴针翼生成、状态提示、世界存档/同步、配置开关）；
- [x] 针牙奖杯/面具（可放置奖杯 + 时装面具 + Boss Checklist 收藏品）；
- [x] P3 `Loomwarden / 织机守望者` 原型（阶段破绽、盾冲、织机射线、环形纺锤、落点震击、必掉守望纬线）；
- [x] P3 装备闭环：`Warden's Weft`、`Loom Seal`、5 武器（守幕织刃/纺锤连射/守望经线/织机哨卫杖/守望之线）+ 守幕 3 件护甲 + 誓约锚饰；
- [x] P3 Boss Checklist 注册与 `/vtest boss3|gear3|progress3`；
- [x] P4 `The Unraveling Hand / 散线之手` 原型（阶段破绽、巨掌拍击、横扫、散线雨、手骸召唤、必掉散线结）；
- [x] P4 装备闭环：`Frayed Offering`、5 武器（断线之手/散线弩/散线射线/手骸召唤杖/断线）+ 散线指环；
- [x] P4 Boss Checklist 注册与 `/vtest boss4|gear4|progress4`；
- [x] P3/P4 奖杯与面具（可放置奖杯 + 时装面具 + Boss Checklist 收藏品）；
- [ ] 织机圣所入口与深层结构细化、Pre-HM 平衡验收与正式美术。

---

## 6A. M5 当前实现进度（第一批）
- [x] H1 `Spindle Wraith / 纺锤幽影` 原型（阶段破绽、瞬移斩、追踪纺锤、交叉分身、追踪幽影弹、必掉纺锤幽核）；
- [x] `Wraith Spindle / 幽影纺锤` 与多人召唤包；
- [x] H1 装备闭环：5 武器（幽影纺刃/幽影弓/幽影法杖/纺锤灵杖/幽丝）+ 纺锤幽影 4 件护甲 + 幽影张力；
- [x] H1 Boss Checklist 注册与 `/vtest boss5|gear5|progress5`；
- [x] `UnwovenDepthsGenSystem` 散织深境区域生成（散织石、线轴石矿、散线晶矿、宝箱）+ `UnwovenDepthsBiome` + 区域敌人 `FrayedCrawler`；
- [x] `Spindlewright / 纺锤匠` 城镇 NPC（H1 后入住、材料商店、对话、重铸提示）；
- [x] `/vtest spindlewright|depths` 与中英文本地化；
- [x] H1 奖杯/面具（`Spindle Wraith Trophy` + `Spindle Wraith Mask` + Boss Checklist 收藏品）；
- [ ] Loom Sanctum 深层连接与更多 Unwoven Depths 敌人。

## 6B. M5 当前实现进度（第二批）
- [x] H2 `The Spoolwyrm / 线轴蠕蛇` 原型（阶段破绽、线轴弹幕、鳞片环爆、钻地突袭、必掉线轴蠕鳞）；
- [x] `Spoolwyrm Bait / 线轴蠕饵`（散织深境使用）与多人召唤包 `PacketSpawnSpoolwyrm`；
- [x] H2 装备闭环：5 武器（线轴双牙/线轴炮/线轴盘杖/线虫法杖/线轴链）+ 线轴腰带；
- [x] H2 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss6|gear6|progress6` 与中英文本地化。

## 6C. M5 当前实现进度（第三批）
- [x] H3 `The Frayed Choir / 散线唱诗班` 原型（两阶段破绽、声波环、追踪音符、收束弦、唱诗灵召唤、三阶段圣咏新星、必掉唱诗碎片）；
- [x] `Hymnal of Fraying / 散线赞美诗`（散织深境使用）与多人召唤包 `PacketSpawnFrayedChoir`；
- [x] H3 装备闭环：5 武器（破唱之刃/赞美诗弓/安魂法杖/唱诗灵杖/不谐之线）+ 散线套 4 件护甲 + 散线唱铃；
- [x] H3 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss7|gear7|progress7` 与中英文本地化。

## 6D. M5 当前实现进度（第四批）
- [x] H4 `Stitchwork Colossus / 缝线巨像` 原型（阶段破绽、巨拳砸地 + 震地波、缝线扇形扫射、核心射线、修补体召唤、必掉巨像缝线）；
- [x] `Stitchwork Idol / 缝线神像`（散织深境使用）与多人召唤包 `PacketSpawnStitchworkColossus`；
- [x] H4 装备闭环：5 武器（巨像缝针/缝线炮/缝线符杖/缝卫法杖/巨像锚线）+ 巨像甲壳；
- [x] H4 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss8|gear8|progress8` 与中英文本地化。

## 6E. M5 当前实现进度（第五批，Hardmode 主线完成）
- [x] H5 `The Unraveling Herald / 散线先驱` 原型（两阶段破绽、散线贯穿、空间裂缝、潮汐波、审判收束、必掉先驱散线）；
- [x] `Herald Token / 先驱信物`（织机圣所祭坛附近使用）与多人召唤包 `PacketSpawnUnravelingHerald`；
- [x] H5 装备闭环：5 武器（先驱断裁/先驱长弓/先驱散线杖/先驱使徒杖/先驱经线）+ 先驱套 3 件护甲 + 先驱封印；
- [x] H5 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss9|gear9|progress9` 与中英文本地化；
- [x] Hardmode 主线 Boss H1–H5 垂直切片全部完成；
- [ ] Hardmode 收尾：Mini Boss、Archivist NPC、Unraveling Tide 事件、更多区域敌人与平衡/美术。

## 6F. M5 当前实现进度（Hardmode 收尾第一批）
- [x] `The Archivist / 记线人` 城镇 NPC（H3 后入住、Lore 对话、Archivist's Notes、材料/抄本商店）；
- [x] 新物品：`Loom Codex / 织机抄本`、`Torn Tapestry Page / 命织残页`、`Archivist's Lens / 记线人透镜`；
- [x] M3 `Stitchbound Knight / 缚线骑士` Mini-boss（盾牌冲撞、缝线扫射、瞬移斩、`Stitchbound Sigil` 召唤）；
- [x] M3 奖励：`Stitchbound Plate / 缚线甲片` 与 `Stitchbound Buckler / 缚线圆盾`；
- [x] `/vtest knight|archivist` 与中英文本地化；
- [x] M4 `Needlewing Matriarch / 针翼主母`（见 6G）；
- [x] `The Unraveling Tide / 散线潮汐` 事件（`Tidecaller` 召唤物、5 波、事件敌人/精英，见 6G）；
- [ ] 更多 Unwoven Depths 常规敌人与平衡/美术。

## 6G. M5 当前实现进度（Hardmode 收尾第二批）
- [x] M4 `Needlewing Matriarch / 针翼主母` Mini-boss（Hardmode 夜晚 Gossamer Reach 稀有生成、针翼风暴、俯冲、召唤 Silkstorm Needlewing、必掉 `Matriarch Plume`）；
- [x] `Matriarch Plume / 针翼主母翎羽` 饰品（远程伤害 +10%、远程暴击 +6%、移速 +8%）；
- [x] `The Unraveling Tide / 散线潮汐` 事件系统（5 波、状态存档/同步、`EnableUnravelingTide` 配置、`Tidecaller` 召唤物与多人召唤包）；
- [x] 潮汐敌人 `Tide Frayed`、`Tide Spool`、`Tide Weaver` 与第 5 波精英 `Tide Herald`；`Tidebound Weft / 潮缚纬线`；
- [x] `/vtest matriarch|tide` 与中英文本地化；
- [x] 更多 Unwoven Depths 常规敌人（Tide/Null Weaver 等）与平衡/美术。

---

## 8A. M6 当前实现进度（第一批）
- [x] PM1 `Loomguard Ascendant / 升格织机守卫` 原型（两阶段破绽、弧形漩涡弹幕、四角节点激光、高速冲撞、三阶段全屏扫射、必掉升格织核）；
- [x] `Ascendant Sigil / 升格印记`（需击败 Moon Lord + 织机圣所祭坛附近使用，远古操纵机制作）与多人召唤包 `PacketSpawnLoomguardAscendant`；
- [x] PM1 装备闭环：5 武器（升格织刃/织卫连射/升格经杖/织卫法杖/升格之线）+ 升格织机守卫套 3 件护甲 + 织卫纹章；
- [x] PM1 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss10|gear10|progress10` 与中英文本地化；
- [ ] PM2 `Mothqueen Ascendant / 升格蛾后`；
- [ ] The Great Loom / The Tapestry 入口与探索内容。

## 8B. M6 当前实现进度（第二批）
- [x] PM2 `Mothqueen Ascendant / 升格蛾后` 原型（两阶段破绽、针翼风暴、鳞粉领域、俯冲、蛾群召唤、三阶段追踪针雨、必掉蛾后鳞粉）；
- [x] `Mothqueen Crown / 蛾后王冠`（需击败 PM1 + 织机祭坛附近使用，远古操纵机制作）与多人召唤包 `PacketSpawnMothqueenAscendant`；
- [x] PM2 装备闭环：5 武器（蛾后之爪/蛾后针弓/蛾后翼杖/蛾后虫群杖/蛾后丝）+ 升格蛾后套 4 件护甲 + 升格蛾翼；
- [x] PM2 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss11|gear11|progress11` 与中英文本地化；
- [x] PM3 `The Spindle of Stars / 星纺锤` 原型（见 8C）。
- [ ] The Great Loom / The Tapestry 入口与探索内容。

## 8C. M6 当前实现进度（第三批）
- [x] PM3 `The Spindle of Stars / 星纺锤` 原型（两阶段破绽、四臂旋转星束、星丝双环轨道、追踪星点、三阶段星图收束、必掉星纺核）；
- [x] `Star Spindle Key / 星纺钥匙`（需击败 PM2 + 织机祭坛附近使用，远古操纵机制作）与多人召唤包 `PacketSpawnSpindleOfStars`；
- [x] PM3 装备闭环：5 武器（星纺刃/星纬弓/星纺法杖/星灵法杖/星丝）+ 星织套 3 件护甲 + 星纺护符；
- [x] PM3 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss12|gear12|progress12` 与中英文本地化；
- [x] PM4 `The Frayed Oracle / 散线先知` 原型（见 8D）。
- [ ] PM5 `Echo of the Unraveler / 散线者回响`。

## 8D. M6 当前实现进度（第四批）
- [x] PM4 `The Frayed Oracle / 散线先知` 原型（两阶段破绽、预判圈、视线激光扫射、镜像分身、三阶段命运环爆、必掉先知之眼）；
- [x] `Frayed Eye / 散线之眼`（需击败 PM3 + 织机祭坛附近使用，远古操纵机制作）与多人召唤包 `PacketSpawnFrayedOracle`；
- [x] PM4 装备闭环：5 武器（先知断刃/先知凝视/先知预言杖/先知回声杖/先知之织）+ 先知第三眼；
- [x] PM4 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss13|gear13|progress13` 与中英文本地化；
- [x] PM5 `Echo of the Unraveler / 散线者回声` 原型（见 8E）。

## 8E. M6 当前实现进度（第五批）
- [x] PM5 `Echo of the Unraveler / 散线者回声` 原型（单阶段破绽、动作回响轨迹、二连回响齐射、残影交叉、延迟爆炸、二阶段空间收缩、必掉回响散线）；
- [x] `Echo Chime / 回声铃`（需击败 PM4 + 织机祭坛附近使用，远古操纵机制作）与多人召唤包 `PacketSpawnEchoOfTheUnraveler`；
- [x] PM5 装备闭环：5 武器（回响断裁/回响齐射/回响线杖/回响召唤杖/回响纬线）+ 回响之心；
- [x] PM5 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss14|gear14|progress14` 与中英文本地化；
- [x] PM6 `The Unwoven King / 未织之王` 原型（见 8F）。

## 8F. M6 当前实现进度（第六批）
- [x] PM6 `The Unwoven King / 未织之王` 原型（两阶段破绽、三轴断线斩、王权领域、追踪王冠射线 + 散射、未织骑士召唤、三阶段王座凋零、必掉未织王冠碎片）；
- [x] `Unwoven Crown / 未织王冠`（需击败 PM5 + 织机祭坛附近使用，远古操纵机制作）与多人召唤包 `PacketSpawnUnwovenKing`；
- [x] PM6 装备闭环：5 武器（未织王刃/未织王弩/未织王冠杖/未织王庭杖/未织之线）+ 未织王披风；
- [x] PM6 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss15|gear15|progress15` 与中英文本地化；
- [x] PM7 `The Unraveler / 散线者` 原型（见 8G）。

## 8G. M6 当前实现进度（第七批，主线 Boss 全闭环）
- [x] PM7 `The Unraveler / 散线者` 最终 Boss 原型（四阶段破绽、四条剪切命线、6 枚命运回响、四臂核心旋转、四阶段终末散线安全扇区、必掉终末散线）；
- [x] `Last Spindle / 终焉纺锤`（需击败 PM6 + 织机祭坛附近使用，远古操纵机制作）与多人召唤包 `PacketSpawnUnraveler`；
- [x] PM7 装备闭环：5 武器（终焉断刃/终线弓/散线者法杖/终织法杖/织末之线）+ 散线者套 3 件护甲 + 散线者之泪；
- [x] PM7 奖杯/面具与 Boss Checklist 注册；
- [x] `/vtest boss16|gear16|progress16` 与中英文本地化；
- [x] **16 / 16 主线 Boss 原型全部完成**；
- [x] `The Returned / 归线者` 城镇 NPC（见 8H）；
- [ ] The Tapestry / Great Loom 世界内容、M5/M6 Post-ML Mini、Loomquake、Weft Trials 与平衡/美术收尾。

## 8H. M6 当前实现进度（第八批）
- [x] `The Returned / 归线者` 城镇 NPC（击败 PM5 后入住、终局 Lore 对话、Returned's Guidance、终局补给商店）；
- [x] 新物品：`Tapestry Thread / 命织丝`、`Star Weft / 星纬`、`Returned's Charm / 归线者护符`、`Last Thread Tonic / 终线药剂`；
- [x] `/vtest returned` 与中英文本地化；
- [x] 5 / 5 城镇 NPC 全部实现；
- [x] The Tapestry 浮岛世界生成、命织石/星纬矿、命织天幕群落与织机祭坛传送（见 8I）；
- [x] M5 `Frayed Echo / 散线残响` 与 M6 `Loomguard Prime / 织机守卫原型` 完成（见 8J）；
- [ ] Great Loom 核心竞技场与 PM2–PM7 召唤点迁移；
- [ ] Loomquake、Weft Trials。

## 8J. M6 当前实现进度（第十批，Mini 全收集）
- [x] M5 `Frayed Echo / 散线残响` Mini-boss（回响冲撞、回响环爆、镜像闪现，必掉 `Frayed Echo Core`）；
- [x] `Echo Shard / 回声碎片`（命织天幕使用，远古操纵机制作）与多人召唤包 `PacketSpawnFrayedEcho`；
- [x] `Echo Core Band / 残响核心指环`（全职业伤害 +8%、防御 +4、移速 +8%）；
- [x] M6 `Loomguard Prime / 织机守卫原型` Mini-boss（齿轮震击、三臂旋转激光、原型冲撞、50% 过载破绽，必掉 `Loom Core`）；
- [x] `Prime Loom Key / 原型织机钥`（织机祭坛附近使用，远古操纵机制作）与多人召唤包 `PacketSpawnLoomguardPrime`；
- [x] `Loomguard Prime Relic / 织机守卫原型遗物` 稀有掉落；
- [x] `/vtest echo|prime` 与中英文本地化；
- [x] **6 / 6 Mini / 精英全部实现**。
- [x] `GreatLoomCore / 大织机核心` 与 PM2–PM7 召唤点双地点支持（见 8K）。

## 8K. M6 当前实现进度（第十一批）
- [x] 命织浮岛顶部中央生成 `GreatLoomCore / 大织机核心`（2×2 交互图块）；
- [x] `LoomAltar` 传送优先落点改为 `GreatLoomCore` 附近；
- [x] PM2–PM7 召唤物支持在 `LoomAltar` 或 `GreatLoomCore` 附近使用，并同步更新中英文提示；
- [x] `docs/12_WORLDGEN.md`、`docs/22_DEV_STATUS.md` 同步；
- [x] `Loomquake / 织机震荡` 事件（`Loom Pulse`、4 波、3 种震荡敌人、`Quake Thread`）已完成（见 8L）；
- [x] `Weft Trials / 纬线试炼` 5 Tier 挑战、记录与奖励已完成（见 8M）；
- [x] Great Loom 正式竞技场、浮岛敌人与植被已完成（见 8N）。

## 8L. M6 当前实现进度（第十二批）
- [x] `LoomquakeSystem` 织机震荡事件（4 波、状态存档/同步、`EnableLoomquake` 配置）；
- [x] `Loom Pulse / 织机脉冲`（需击败 PM3 + 命织天幕使用，远古操纵机制作）与多人包 `PacketStartLoomquake`；
- [x] 事件敌人：`Quake Shard / 震击碎片`、`Quake Wraith / 震线幻影`、`Loom Echo Construct / 织机回响构装`；
- [x] 奖励材料 `Quake Thread / 震线`，回响构装概率掉落 `Loom Core`；
- [x] `/vtest loomquake` 与中英文本地化；
- [x] Weft Trials 5 Tier 挑战与终局记录（见 8M）。

## 8M. M6 当前实现进度（第十三批，Weft Trials）
- [x] `WeftTrialSystem`：5 Tier 连续 Boss 回响挑战、服务器权威推进、状态存档/同步、`EnableWeftTrials` 配置；
- [x] `TrialEchoGlobalNPC`：试炼回响标记与同步，击杀不推进主线进度、不掉落主线材料/奖杯/面具（16 个主线 Boss 的 `OnKill`/`ModifyNPCLoot` 已加试炼保护）；
- [x] 5 个 Tier 回响序列：T1 P1/P2/P3、T2 H1/H2/H3、T3 H4/H5/PM1、T4 PM2/PM3/PM4、T5 PM5/PM6/PM7；生命按 Tier 缩放 55%～30%；
- [x] `Trial Sigil 1..5 / 一至五阶试炼印记`（可重复使用，大织机核心/织机祭坛附近使用；`PacketStartWeftTrial` 多人同步）；
- [x] `GreatLoomCore` 右键开启下一阶并显示最高通关记录；离开场地或全员死亡自动失败清理；
- [x] 奖励：`Trial Thread / 试炼纬线`、`Star Weft`、`Quake Thread`，Tier 5 首通额外 `Weftbound Emblem / 纬缚徽记`；
- [x] 记录最高通关阶数与各阶最佳用时（`WeftTrialsHighestCleared`、`WeftTrialsBest1..5`）；
- [x] `/vtest weft|weft2|weft3|weft4|weft5`、`/vtest kit` 补充与中英文本地化。

## 8N. M6 当前实现进度（第十四批，竞技场与浮岛生态）
- [x] 命织浮岛顶部中央整平 53 格宽 `TapestryStone` 正式竞技场平台，核心居中，两侧生成 2×2 `GreatLoomPillar / 大织机守卫柱`；
- [x] 前哨宝箱移至核心右侧约 36 格，避免与竞技场重叠；
- [x] 浮岛植被：3 棵 `Mothwood + GossamerLeaves` 树、最多约 26 株 `TapestryBloom / 命织花`、约 10 个 `MothlightNode` 光源；
- [x] `TapestryBiomeSystem` 计数纳入 `GreatLoomPillar` 与 `TapestryBloom`；
- [x] 命织天幕自然敌人：`Tapestry Wisp / 命织灵光`、`Tapestry Mirror Moth / 命织镜蛾`、`Tapestry Loom Sentinel / 命织织机哨兵`（Post-ML + `TapestryBiome` 生成，支持多人）；
- [x] `WeftTrialSystem` 开启试炼时优先将场地中心解析到附近 `GreatLoomCore`；
- [x] 中英文本地化、`09_ENEMIES.md`、`12_WORLDGEN.md` 与状态文档同步。

## 8I. M6 当前实现进度（第九批）
- [x] `TheTapestryGenSystem` 命织浮岛生成（椭圆主岛、星纬矿簇、前哨宝箱）；
- [x] 新图块/物品：`TapestryStone / 命织石`、`StarWeftOre / 星纬矿`、`TapestryStoneItem`；
- [x] `TapestryBiome` 命织天幕群落计数；
- [x] `LoomAltar` 解锁传送（Moon Lord + H5 后右键前往命织浮岛）；
- [x] 配置 `GenerateTapestry`、`/vtest tapestry` 与中英文本地化；
- [ ] Great Loom 核心竞技场、命织浮岛敌人/植被与 PM2–PM7 召唤点迁移。

---

## 7. M5：Hardmode 完整内容

实现：
- H1–H5；
- M3、M4；
- Unwoven Depths 世界生成激活与敌人；
- Spindlewright、Archivist NPC；
- HM 装备与饰品扩展；
- Unraveling Tide 事件；
- HM 装备/配方/掉落；
- 月后入口准备（H5 + Moon Lord）。

验收：HM 物品预算 110～140 件，全流程、多人、事件测试通过。

---

## 8. M6：Post-Moon Lord 完整内容

实现：
- PM1–PM7；
- M5、M6；
- The Tapestry / Great Loom；
- Returned NPC；
- 终局装备与挑战奖励；
- Loomquake 事件；
- Weft Trials 5 个 Tier；
- 终局装备/掉落/结局状态。

验收：Post-ML 物品预算 160～195 件；最终 Boss 完整阶段；Weft Trials 可重复；全流程通关。

---

## 9. M7：Beta 整合与打磨

任务：
- 世界生成多尺寸/多样子测试与冲突处理；
- 全量本地化 QA（en-US / zh-Hans）；
- 性能优化：弹幕/粒子/扫描；
- 平衡调整：DPS/TTK/装备曲线；
- 多人/专用服务器全流程测试；
- Boss Checklist/Recipe Browser/Magic Storage/QoL 兼容测试；
- 占位资源替换计划；
- 正式图标/宣传图/描述/更新日志；
- 创意工坊页面准备。

发布版本：0.8.x Beta（Workshop 可先发布测试版/私密测试）。

### 9.1 M7 第一批（9A，v0.8.0 Beta 发布准备）
- [x] `build.txt` 升级到 `0.8.0`，补齐 `description.txt` 与 `description_workshop.txt`；
- [x] 生成正式 `icon.png`（80×80）与 `icon_small.png`（30×30）；
- [x] 新增 `README.md`、`docs/23_WORKSHOP_PAGE.md`（Workshop 页面与更新日志/发布清单）；
- [x] 新增 `tools/qa_check.ps1` 自动化静态 QA 并通过；
- [x] 重写 `docs/19_QA_ACCEPTANCE.md` 为常规化验收清单与自动化结果；
- [x] 重写 `docs/17_BALANCE_NUMBERS.md` 移除历史 Weave/Oath/Sigil 描述并对齐当前 Boss/Mini 数值；
- [x] 中英文本地化 926 键对齐、内容类本地化覆盖、贴图/Boss 头部图标、无占位符检查全部通过；
- [ ] M7 后续：数值实机验证与微调、正式美术/音效、多人/专用服务器全流程验收、Workshop 上传。

### 9.2 M7 第二批（9B，试炼收尾与静态审计）
- [x] `TrialEchoGlobalNPC` 在试炼期间标记敌对 NPC `SuppressLoot`、清零金币并在 `ModifyNPCLoot` 清除掉落规则，试炼回响的小怪不再掉落普通物品；
- [x] 新增 `/vtest status`：输出现有主线进度、Weft Trials 当前/最高阶与各阶最佳时间、4 个事件激活状态；
- [x] 全量静态审计：80 个武器类（四职业）、35 件护甲、22 件饰品、126 个弹幕类、50 个 NPC 类；Boss 生命/防御/接触伤害与 `17_BALANCE_NUMBERS.md` 一致；
- [x] 记录内容预算缺口：当前约 241 件 ModItem，距 300～400 件目标仍需在 M7 补充约 60 件常规物品；
- [x] 试炼小怪掉落限制从“已知限制”中移除并同步文档。

### 9.3 M7 第三批（9C，内容预算补全与护甲修复）
- [x] 新增 64 件常规物品，ModItem 总量从 241 提升至 **305 件**（达成 300～400 件预算下限）：
  - 4 件制作材料：`Spoolsteel Bar`、`Gossamer Cloth`、`Starwoven Cloth`、`Prism Thread`；
  - 15 件饰品：覆盖 Pre-HM 到 PM7 的防御/输出/功能饰品；
  - 16 把额外武器：每个主线 Boss 追加 1 把额外武器（近战/远程/魔法）；
  - 14 种药水：治疗药水与 12 种原版 Buff 药水；
  - 12 件时装：4 套完整时装（每套头/身/腿）；
  - 3 件工具/鱼饵：`Star Weft Lure`、`Starforged Pickaxe`、`Starforged Hammer`。
- [x] **修复护甲不可装备问题**：为全部 35 件现有护甲补上 `[AutoloadEquip(EquipType.Head/Body/Legs)]` 与对应 `_Head/_Body/_Legs` 装备贴图；
- [x] 修正 16 个 Boss 面具 `_Head.png` 为标准 40×1120 装备图集尺寸；
- [x] `tools/qa_check.ps1` 增加装备标记与装备贴图检查；
- [x] 中英文本地化同步更新（1054 键对齐）；构建 0/0、QA PASS、服务器 + BossChecklist 冒烟通过。

### 9.4 M7 第四批（9D，测试命令与兼容性冒烟）
- [x] `/vtest extra`：一次发放 9C 全部新增 64 件物品，便于验收新内容；
- [x] `/vtest armor`：一次发放全部 35 件护甲，便于验证穿戴、套装效果与贴图；
- [x] 多模组专用服务器兼容冒烟通过（Veilward v0.8.0 + BossChecklist 2.2.4 + RecipeBrowser 0.12.0.3 + MagicStorage 0.7.0.11 + ImproveGame/QoT 1.8.3 + OreExcavator 0.8.8 + SilkyUI 0.3.0 + SerousCommonLib 1.0.7），无加载异常；OreExcavator 自动识别并白名单 Veilward 三种矿石；
- [x] `README.md`、`docs/19_QA_ACCEPTANCE.md`、`docs/22_DEV_STATUS.md` 同步。

### 9.5 M7 第五批（9E，资产校验与平衡微调）
- [x] `tools/qa_check.ps1` 增加全量 PNG 签名校验与护甲/时装装备图集尺寸校验（Head/Legs 40×1120，Body 360×224）；
- [x] 9C 新物品平衡微调：`FinalFrayCharm` 与 `UnravelersTear` 去重（改为攻速/移速/防御向）、`MothqueenVeil` 提升至 +10% 远程/召唤与 +6% 移速、`EchoingLongbow` 降至 145 伤害/20 使用时间、`HeraldsRiftStaff` 88 伤害、`StarspindleWand` 140 伤害；
- [x] 资源/授权文档更新：`docs/21_CREDITS_LICENSES.md` 登记当前全部原创程序化美术、原版音乐/音效引用与许可状态，无第三方提取资源；
- [x] 中英文本地化 Tooltip 同步；构建 0/0、QA PASS、HJSON 1054/1054 对齐。

### 9.6 M7 第六批（9F，NPC 商店整合、群落音乐与本地化格式校验）
- [x] 5 个城镇 NPC 商店接入 9C 新增消耗品/材料/工具（共 18 个新商品槽位）：The Weaver 售游丝布/游丝药膏；Mothkeeper 售三种前期药剂；Spindlewright 售线轴钢锭与四种战斗药剂；Archivist 售三种探索/职业药剂；The Returned 售星织布、命织灵药、星织奥术药剂、抗震补剂、星纬鱼饵；
- [x] 群落音乐不再为 -1：Gossamer Reach 使用 `MusicID.OverworldDay`、Unwoven Depths 使用 `MusicID.Underground`、The Tapestry 使用 `MusicID.Space`（仍为原版音乐引用）；
- [x] 护甲套装审计：10 套护甲（Gossamer/Needlefang/Loomwarden/Frayed/Spindle Wraith/Herald/Loomguard Ascendant/Mothqueen/Starweave/Unraveler）均有 `IsArmorSet` + `UpdateArmorSet` + 本地化 SetBonus；
- [x] `tools/qa_check.ps1` 增加本地化格式参数 `{0}`/`{1}` 中英文一致性校验（1054 键全部匹配）；
- [x] `docs/10_NPCS.md` 更新各 NPC 当前商店；构建 0/0、QA PASS、服务器 + BossChecklist 冒烟通过。

### 9.7 M7 第七批（9G，玩家引导优化与玩家指南文档）
- [x] `LoomPrimer / 织机入门` 与 `LoomCodex / 织机抄本` 使用后新增“根据当前世界进度的下一步提示”（19 个阶段提示键：P1～PM7、困难模式、月之主、终局），中英文同步；
- [x] 消除未使用材料：`猎行者之丝` 接入 `幕花护符`、`拟怪线轴` 接入 `线轴钢锭`、`丝暴线轴` 接入 `针牙指环`、`潮缚纬线` 接入 `先驱徽章`、`蛾落之翼` 接入 `纬羽药剂`；
- [x] `tools/qa_check.ps1` 本地化键总数 1073，格式参数与键一致性保持 PASS；
- [x] 新增 `docs/24_PLAYER_GUIDE_zh-CN.md`：面向玩家的完整中文指南（剧情、快速上手、核心玩法、护甲/饰品/药水、区域、16 主线 Boss 召唤与掉落、6 Mini-boss、5 NPC 商店与特性、5 事件/试炼、9C 内容、合成速查、FAQ）；
- [x] `docs/00_INDEX.md`、`README.md` 增加玩家指南入口。

### 9.8 M7 第八批（9H，美术精修、旧文档清理与发布前预检）
- [x] 代表美术精修（保持原尺寸与透明背景）：
  - Boss：P1 蛾光之母、P3 织机守望者、PM1 升格织机守卫、PM7 散线者·织末（本体 + `_Head_Boss` 图标）；
  - 代表武器：`Unraveler's End / 终焉断刃`、`Tapestry Breaker / 裂幕巨刃`；
- [x] 旧设计文档清理：为 `01/02/03/04/05/06/07/08/09/11/12/13/14/15/16/18` 添加 v0.8.0 Beta 状态横幅，指向玩家指南与当前实现；修正 `02_WORLD_LORE.md` 中已取消的 Weave/Oath/Sigil 机制描述（圣所功能、术语表、故事推进）；
- [x] Workshop 测试版发布前预检：`build.txt` 0.8.0、描述/图标/1073 本地化键/607 PNG/装备图集/兼容加载/构建/服务器冒烟全部核对，`docs/23_WORKSHOP_PAGE.md` 检查清单更新（仅剩用户实机测试与上传）。

### 9.9 M7 第九批（9I，完整实机测试支持）
- [x] `/vtest` 新增 `hardmode`（开启困难模式标志）、`moonlord`（困难模式 + 标记月之主）、`allprogress`（标记全部主线 Boss + 困难模式 + 月之主）三个快速测试命令；
- [x] `/vtest status` 增加 `hardMode` / `downedMoonlord` 显示；
- [x] 新增 `docs/25_TEST_PLAN_zh-CN.md`：面面俱到的实机测试流程（世界生成、P1–P4、H1–H5、PM1–PM7、6 Mini、5 事件/试炼、9C 内容、NPC 商店、护甲、存档/语言、反馈模板与最小必测 12 项）；
- [x] `README.md`、`docs/00_INDEX.md`、`docs/24_PLAYER_GUIDE_zh-CN.md` 同步测试命令与测试清单入口。

### 9.10 M7 第十批（9J，测试加速模式）
- [x] 新增 `TestCheatPlayer`（`Systems/Testing/TestCheatPlayer.cs`）与 `/vtest cheat` 开关：
  - 移速约 5 倍（`moveSpeed +4`，跳跃加成 `+4`）；
  - 挖矿速度约 6.7 倍（`pickSpeed` 上限 0.15），放置/墙体速度 +2；
  - 最大生命 +5000；启用时立即补满至新上限；
  - 死亡后复活计时缩短至约 0.5 秒（`respawnTimer <= 30`）；
  - 无摔落伤害；
- [x] `/vtest status` 增加 `cheat=True/False` 显示；README / 玩家指南 / 测试清单同步；
- [x] 重新构建最新 `Mods\Veilward.tmod`（含 9I 测试命令与 9J 加速模式）。

### 9.11 M7 修正（9K，游丝原世界生成修复与作弊发光）
- [x] 修复 `GossamerReachGenSystem` 生成失败：
  - 根因：`FindSurfaceY` 要求地表上方 12 格完全无方块，自然地表的草/花/树/藤蔓/蛛网导致采样列全部被跳过；
  - `FindSurfaceY` 改为跳过植被图块后直接返回首个实心地表（不再要求上方空旷）；
  - `IsSuitableSurface` 高度容差 14 → 20，并要求地表为可转换的自然土/草/石/黏土；尝试次数从 `片数×6` 提升到 `片数×30`；
  - `BuildPatch` 清理地表上方 14 格内所有前景图块（含树叶/树冠），再生成游丝草、蛾木、节点、蛛网与宝箱；
- [x] `TestCheatPlayer` 增加自身发光：持续添加 `BuffID.Shine` 并在玩家位置 `Lighting.AddLight`，跳转地下/洞穴后也有明亮视野；
- [x] 需用包含此修复的新构建重新创建世界（旧世界不会自动补生成游丝原）。

### 9.12 M7 修正（9L，游丝原植被、掉落与蛾木树交互修复）
- [x] 拆分 `MothwoodTree` 与可放置的 `Mothwood`：
  - 生成的蛾木树使用不可阻挡、可用斧头砍伐的 `MothwoodTree`（`Main.tileAxe` + `TileID.Sets.IsATreeTrunk`），一次砍伐清理整列树干与树冠并掉落对应数量 `MothwoodItem`；
  - 可放置的 `Mothwood` 保留为实心建筑木块；
- [x] 新增地表资源可见采集物：
  - `VeilbloomPlant / 幕花`：可采挖，掉落 `Veilbloom`；
  - `GossamerCocoon / 游丝茧`：可采挖，掉落 1～2 `GossamerSilk`；
  - `MothlightNode / 蛾光节点`：采挖掉落 1～2 `MothAmber`；
  - `GossamerGrass / 游丝草`：挖掘掉落新增可放置物品 `GossamerGrassItem / 游丝草`；
- [x] 游丝宝箱改为在竞技场中央附近必选平地放置的 **金箱**（6 游丝 / 4 蛾珀 / 4 幕花 / 3 弱效治疗 / 10 火把），并避免被树/节点占用；
- [x] 游丝原植被生成改为去重占位：3～5 个蛾光节点、6～10 株幕花、4～7 个游丝茧、1～4 棵蛾木树、3 处蛛网；新增内容计入 `GossamerReachBiome` 计数；
- [x] 本地化同步（1078 键）；`.tmod` 已重新构建；旧世界需新建才能看到新植被与更合理的树木/宝箱分布。

### 9.13 M7 修正（9M，区域传送搜索修复、宝箱位置修复与视野强化）
- [x] `/vtest sanctum`：全图逐格搜索 `LoomAltar`（原 step=4 会漏掉 2×2 祭坛）；
- [x] `/vtest depths`：改为全图搜索 `UnwovenStone`（原只在出生点 ±900 内搜索，忽略远处矿脉），优先落到上方有空气的顶层；
- [x] `/vtest tapestry`：优先传送到 `GreatLoomCore` 附近，否则回退地表；`TryFindTapestrySurface` 改为 step=2、y 范围扩大至 600；
- [x] 新增 `/vtest worldcheck`：统计 GossamerGrass / LoomSanctumBrick / LoomAltar / UnwovenStone / TapestryStone / GreatLoomCore，一眼判断旧世界/生成失败；
- [x] **修复全部 4 处世界生成宝箱位置**（`WorldGen.PlaceChest` 坐标为箱子左下角，原来均偏移 1 格导致可能失败）：
  - 游丝原金箱：`y-1`；命织天幕前哨箱：`y-1`；织机圣所：`chestY`；散织深境：`y+1`；
- [x] 生成兜底：命织天幕尝试 60 → 200 次并加最坏情况兜底生成；散织深境尝试 12 → 40 次并加零生成兜底；游丝原保持 30 次尝试/片；
- [x] 测试加速 `/vtest cheat` 增强视野：自身发光（`Lighting.AddLight` 提高至 2.5/2.4/2.0）+ `Shine` + `NightOwl` + `Spelunker`（洞穴探险荧光）+ `Mining`（挖矿药水加速）；跳转地下不再看不清。

### 9.14 M7 修正（9N，矿石荧光、命织天幕可见性与传送回出生点）
- [x] 矿石 Spelunker 高亮修复：`SpoolstoneOre`、`FrayedCrystalOre`、`StarWeftOre` 增加 `Main.tileSpelunker[Type] = true` 与 `TileID.Sets.Ore[Type] = true`（原先只设 `tileOreFinderPriority`，因此 `/vtest cheat` 的 Spelunker 不发光）；
- [x] 矿量提升：散织深境线轴石簇 28→40、散线晶簇 16→26；命织天幕星纬矿簇 12→24，并保证生成 7 处地表星纬矿露头（便于肉眼发现）；
- [x] `GreatLoomCore.TryFind` 修复：2×2 大织机核心搜索步长 6→1（之前经常跳过核心导致 `/vtest tapestry` 回退传送到浮岛边缘，看不到中央竞技场/核心/守卫柱/命织花）；
- [x] 命织花数量 26→36 且发光亮度提高（`ModifyLight` 0.28/0.36/0.50），配合核心传送后在竞技场周边更易看到；
- [x] `MothwoodTree` 曾临时加入 `Main.tileCut[Type] = true`（9O 已纠正：这会让挥砍/部分工具把树当草切掉，现改为与原版树一致的 `tileFrameImportant=true` + 仅斧头砍伐）；
- [x] 新增 `/vtest spawn`：一键传送回世界出生点，便于测试“回到主世界/返回出生点”流程。

### 9.15 M7 修正（9O，宝箱/深境洞室/传送落点/全项目同类逻辑排查）
- [x] **传送命令鲁棒性**：
  - `/vtest reach` 改为全图搜索、y 逐格扫描（游丝草仅 1 格厚），并检查上方 3 格空气；
  - `/vtest depths` 全图扫描并检查上方 3 格空气（新世界深境洞室保证可用落点）；
  - 新增统一 `TeleportToGround`，所有区域命令与 `LoomAltar.RightClick` 按玩家碰撞箱高度精确站到地面，避免脚部嵌块；
- [x] **宝箱必成兜底**：
  - 游丝原：天然找不到 2 格同高地面时强制整平中央两列；
  - 命织天幕前哨：扫描失败时在核心右侧强制整平两列并铺命织石地板；
  - 散织深境：改为保证生成中央洞室 + 2 层 UnwovenStone 地板后由 `PlaceDepthsChest` 在洞室中央放置宝箱；
- [x] **散织深境洞室与双矿露头**：每片椭圆中心生成 21 格平坦、净高 9 格、带封顶与地板的洞室；地板左侧固定 3×2 线轴石矿、右侧固定 3×2 散线晶矿；随机矿簇改为椭圆内采样（40 组线轴石 / 26 组散线晶），不再大量落在椭圆外；
- [x] **命织天幕**：`IsClearSky` 检查步长 6/4→2/2；前哨宝箱加整平兜底；`GreatLoomCore.TryFind` y 范围 480→600；保留 24 簇星纬矿 + 7 处地表露头与 36 株命织花；
- [x] **游丝原生成兜底**：主尝试全部失败时全图寻找 64 格宽、无液体、非地牢的可用地表生成兜底片，仍失败则在出生点附近强制生成，保证至少 1 片；
- [x] **`MothwoodTree` 最终行为**：移除 `tileCut`，设置 `tileFrameImportant=true`，明确为可穿行、仅斧头砍伐掉落蛾木（镐/剑不可砍，与原版一致）；
- [x] **其他排查**：圣所 4 个蛾光节点偏移避开宝箱；`GossamerReachBiomeSystem` 纳入 `MothlightNode`，`TapestryBiomeSystem` 纳入 `GreatLoomCore`；全项目 `PlaceChest` 4 处/矿石标记 3 种/扫描步长静态核对；
- [x] **文档**：新增 `docs/26_ISSUE_LOG_AND_FIXES_zh-CN.md` 记录问题、根因、修复、全局排查与防复发规则；同步 `docs/00_INDEX.md`、`12_WORLDGEN.md`、`19_QA_ACCEPTANCE.md`、`24_PLAYER_GUIDE_zh-CN.md`、`25_TEST_PLAN_zh-CN.md`（保留玩家勾选）、`22_DEV_STATUS.md`；
- [x] **验证**：`dotnet build` 0 错误 0 警告、QA PASS、服务器 + BossChecklist 冒烟通过、重建 `Mods\Veilward.tmod` 并提交推送。

### 9.16 M7 修正（9P，矿石辨识度/掉落、发光标记、蛾木树必砍与核心保护）
- [x] 重绘三种矿石贴图：砖石底 + 高对比亮色矿块/晶簇/星点（`SpoolstoneOre / FrayedCrystalOre / StarWeftOre`），显著提升无高亮/暗处辨识度；
- [x] 明确图块掉落：`UnwovenStone → UnwovenStoneItem`、`TapestryStone → TapestryStoneItem`、`LoomSanctumBrick → LoomSanctumBrickItem`、`Mothwood → MothwoodItem`、`LoomAltar → LoomAltarItem`；
- [x] 命织花 `TapestryBloom` 采挖掉落 1～2 命织丝；游丝叶 `GossamerLeaves` 25% 掉落 1 游丝；`GreatLoomCore / GreatLoomPillar` 设为不可破坏；
- [x] 修复 `TapestryBloom / MothlightNode / VeilbloomPlant` 缺少 `Main.tileLighted[Type] = true` 导致实际不发光的问题，并补齐节点/幕花的 `ModifyLight`；
- [x] `MothwoodTree` 追加 `Main.tileNoFail[Type] = true`：任意斧头一次砍断整棵树并掉落整棵树数量的蛾木；镐/剑不可砍；
- [x] 文档同步：`docs/12_WORLDGEN.md`、`docs/24_PLAYER_GUIDE_zh-CN.md`、`docs/26_ISSUE_LOG_AND_FIXES_zh-CN.md`、`25_TEST_PLAN_zh-CN.md`（保留勾选）。

### 9.17 M7 修正（9Q，Spelunker 近距离高亮、矿石命名与核心双保险）
- [x] 修复 `/vtest cheat` 强光淹没 Spelunker 高亮的问题：移除 `Shine`，玩家自发光 2.5/2.4/2.0 → 0.45/0.42/0.38，保留 `NightOwl + Spelunker + Mining`；
- [x] 三种矿石增加 `Main.tileLighted` 与微弱自发光，暗处可辨识；保留 Spelunker 金色高亮 + 新矿图；
- [x] 矿石材料显示名统一：`Spoolstone → 线轴石矿 / Spoolstone Ore`、`FrayedCrystal → 散线晶矿 / Frayed Crystal Ore`、`StarWeft → 星纬矿 / Star Weft Ore`；更新中英文说明；
- [x] 更新 `TapestryThread / 命织丝` 说明，明确其由命织花 `TapestryBloom` 采挖掉落，二者不是同一物品；
- [x] `GreatLoomCore / GreatLoomPillar` 增加 `KillTile` 强制 `fail=true`，与 `CanKillTile=false` 双重保护不可破坏。

### 9.18 M7 修正（9R，移除会导致栈溢出的 KillTile 覆写、安全保护地标与 Boss 测试武器）
- [x] 定位核心/守卫柱挖掘崩溃：9Q 的 `KillTile` 覆写取消 2×2 图块击杀，触发 tModLoader `TileLoader.CheckModTile ↔ WorldGen.TileFrame` 递归（`0xc00000fd` 栈溢出）；
- [x] **移除** `GreatLoomCore / GreatLoomPillar` 的 `KillTile` 覆写；改为 `CanKillTile=false + MinPick=9999 + CanExplode=false`，镐类与爆炸物均无法破坏且不触发递归；
- [x] 新增 `/vtest testblade`：发放超充能终焉断刃（8000 伤害/8 ticks/50% 暴击/100 护甲穿透，保留剑气弹幕）便于快速击杀 Boss 验收；正常毕业装仍用 `/vtest gear16`；
- [x] 文档同步：`docs/26_ISSUE_LOG_AND_FIXES_zh-CN.md` 第 8 节、`12_WORLDGEN.md`、`24_PLAYER_GUIDE_zh-CN.md`、`25_TEST_PLAN_zh-CN.md`（新增 1.4 复测，保留原有勾选）、`README.md`。

### 9.19 M7 修正（9S，核心锚点丢失修复、竞技场修复与 NPC 豪宅）
- [x] 定位“核心被挖没”：`CheckModTile` 在脚下支撑地板被破坏时因 `checkStay` 失败自动销毁 2×2 核心/守卫柱；
- [x] `GreatLoomCore / GreatLoomPillar` 移除底部锚点要求（`AnchorBottom=default`），不再因地板缺失自毁；
- [x] `TapestryStone` 在核心/守卫柱正下方时禁止挖掘与爆炸破坏；
- [x] 新增 `/vtest fixarena`：自动扫描命织天幕浮岛并补回缺失的竞技场地板、大织机核心与两侧守卫柱；
- [x] 新增 `/vtest house`：在出生点天空自动建造 8×8=64 间标准 NPC 房屋（桌椅/火把/门/背景墙齐全），并传送玩家到第一间房内；
- [x] 文档同步并保留测试清单所有已勾选内容。

### 9.20 M7 修正（9T，召唤师召唤物伤害修复）
- [x] 新增 `VeilwardSummonWeapon` 基类，16 把召唤法杖统一在 `Shoot` 中设置 `minion.originalDamage = Item.damage`（此前为 0 导致原版按 minionDamage 重算后召唤物伤害为 0）；
- [x] 新增 `MinionCombatHelper` 与 `MinionBoltProjectile`，16 个召唤物 AI 在有目标时周期性发射追踪召唤弹（65% 当前召唤物伤害），并保留本体接触伤害；
- [x] 同步 `docs/26_ISSUE_LOG_AND_FIXES_zh-CN.md` 第 10 节并说明 `/vtest extra` 为测试发放 64 件 9C 物品用途。

### 9.21 M7 核查（9U，Boss 凋落物拾取逻辑审计 + 满背包提示）
- [x] 审计 P1 与全部 Boss 掉落/拾取逻辑：模组无自定义拾取拦截或删除背包逻辑，掉落均走标准 `Item.NewItem` / `ItemDropRule`；
- [x] 确认“捡起不在背包”最可能为测试命令塞满 50 格主背包导致无法拾取（或合并进已有堆叠）；
- [x] `/vtest kit`、`/vtest extra`、`/vtest armor` 结束后增加满背包提示，提醒腾空槽位后再拾取 Boss 掉落。

### 9.22 M7 改造（9V，Boss 掉落改为礼盒右键打开）
- [x] 新增 16 个主线 Boss 礼盒 ModItem、24×24 图标与中英文本地化（`BossBags.cs`）；设置 `ItemID.Sets.BossBag`、`Item.expert`、`CanRightClick`、`ModifyItemLoot`；
- [x] 16 个主线 Boss 的 `ModifyNPCLoot` 改为掉落对应礼盒（专家/大师 `ItemDropRule.BossBag` 每人 1 个，普通模式 `NotExpert` 规则共享 1 个）；移除 `OnKill` 中主材料直接 `Item.NewItem`；奖杯/面具移入礼盒打开时判定；
- [x] 礼盒打开内容：主材料普通 4/专家 6（PM7 6/8）、奖杯 10%、面具 1/7（约 14.3%）；
- [x] 新增 `/vtest bags` 一键发放 16 个 Boss 礼盒；
- [x] 文档/QA 同步。

### 9.23 M7 改造（9W，合成材料箱 + Boss 召唤地点传送）

- [x] 新增 `/vtest craft`：在玩家脚下清理并搭建 11 格木质平台，放置 2 个金宝箱，放入全部 **43 种**配方材料（999 堆叠；水瓶按自身堆叠上限截断）；同时发放 8 种合成站物品（工作台/铁砧/秘银砧/熔炉/织机/工匠作坊/炼药桌/远古操纵器）；宝箱无法放置时材料回退发放到玩家；
- [x] 新增 `/vtest site <1-16>`（也支持 `siteN`）：按 Boss 编号传送至正确召唤地点（1/4 游丝原，2/5 散织深境/洞穴层，3/9 织机圣所祭坛，6–8 散织深境，10–16 命织天幕大织机核心）；
- [x] 修复升格印记（PM1）只接受织机祭坛的问题：现在与 PM2–PM7 及玩家指南一致，同时接受大织机核心附近使用；中英文提示同步；
- [x] 文档同步：README、`docs/22_DEV_STATUS.md`、`docs/24_PLAYER_GUIDE_zh-CN.md`、`docs/25_TEST_PLAN_zh-CN.md`（仅追加 1.8 未勾选复测项）、`docs/26_ISSUE_LOG_AND_FIXES_zh-CN.md`。

### 9.24 M7 改造（9Y，事件进度 HUD 与波次提示）

- [x] 新增客户端 `EventProgressHudSystem`（`Systems/Events/EventProgressHudSystem.cs`），在右下角（原版入侵进度条层之后）绘制事件进度面板，支持多事件纵向堆叠；
- [x] 覆盖全部事件/挑战：
  - Mothfall（蛾落之夜）：显示剩余时间与总时长进度条；
  - Silkstorm（丝暴）：3 波，显示 `第 X/3 波 · 剩余 m:ss` 与整场进度条（新增 `SilkstormSystem.WaveCount = 3`）；
  - Unraveling Tide（散线潮汐）：5 波，显示 `第 X/5 波 · 剩余 m:ss` 与整场进度条；
  - Loomquake（织机震荡）：4 波，显示 `第 X/4 波 · 剩余 m:ss` 与整场进度条；
  - Weft Trials（纬线试炼）：显示 `第 N 阶 · 回响 X/3` 与进度条；
- [x] 波次聊天提示带编号：`丝暴第 {0}/{1} 波来袭！`、`散线潮汐第 {0}/{1} 波涌来了！`、`织机震荡第 {0}/{1} 波开始了！`（中英文同步，服务器广播支持格式化参数）；
- [x] `/vtest status` 增强：`Weft Trials` 显示当前 `step=x/y`；`Events` 在事件激活时附加 `wave=x/Y timeLeft=m:ss`（Mothfall 为 `timeLeft`）；未激活仍显示 `False`；
- [x] 中英文本地化新增 `Events.EventHud` 8 个键；文档/QA 同步。

### 9.25 M7 归档（9Z，玩家实机验收通过 + 发布文档同步）
- [x] 玩家按 `docs/25_TEST_PLAN_zh-CN.md` 完成全部 **185/185** 项实机验收（2026-12-27，单机为主）：P1–PM7 主线、6 Mini-boss、5 城镇 NPC、3 区域/结构、5 事件/试炼、Boss 礼盒、事件进度 HUD、`/vtest craft`/`site`/`bags` 等全部通过；
- [x] 更新 `docs/19_QA_ACCEPTANCE.md` 实机记录与最新自动化数据（543 内容类、1119 本地化键、628 PNG）；
- [x] 更新 `docs/22_DEV_STATUS.md`、`docs/23_WORKSHOP_PAGE.md`（移除 1073/607/305 等旧数据，补齐 9K–9Z 更新日志）、`docs/26_ISSUE_LOG_AND_FIXES_zh-CN.md` 与 `README.md`；
- [ ] 剩余 v1.0 发布前项：多人/专用服务器完整实机、常用模组客户端交互验证、正式美术/音效打磨、Workshop 上传。

### 9.26 M7 打磨（9AA，Mothfall 强制白天持续 + HUD 图标/防重叠）
- [x] `MothfallSystem` 新增 `Forced` 状态（存档/网络同步）：`/vtest mothfall` 强制开启时无视白天并完整持续 3 分钟，自然触发仍在白天/天亮时结束；`/vtest status` 显示 `forced`；
- [x] 事件 HUD 美化：每个面板加入对应物品图标（蛾落之翼/丝暴线轴/潮缚纬线/织机脉冲/试炼纬线）、彩色侧边条、进度条高光边框，面板尺寸适配；
- [x] 原版入侵进度条激活时自动上移 Veilward 事件面板，避免与原生入侵进度条重叠；
- [x] 文档/测试清单同步（仅追加 1.11 未勾选复测项，不改既有已勾选行）。

### 9.27 M7 优化（9AB，内容差异化打磨：Boss/武器/商店/礼盒/饰品/药水）
- [x] **Boss 战表现**：新增 `BossSpectacleGlobalNPC`，全部 16 个主线 Boss 体积按阶段放大到 1.2～1.47 倍并逐阶段继续增大，带专属色系光环粒子与 60% / 30% 阶段转场爆发（尘环/音效/环形螺旋弹）；每个 Boss 在原有招式上额外循环 4 类补充弹幕：螺旋环、追踪光蛾扇、蛇形弹波、丝线地雷（延迟环形爆发）；保持可读性与中等弹速，避免纯堆弹幕；
- [x] **武器差异化**：新增 `WeaponPolishGlobalProjectile`、`VeilPolishCrescent` 等：
  - 近战 `蛾光刃`、`穿牙剑`、`守幕织刃`、`幽影纺锤刃` 挥砍时放出可穿透月牙剑气；
  - `母蛾纺锤` 3 发纺锤弹回旋返回；`晨线` 延时分裂 2 枚追踪晨光弹；`针晶法杖` 针晶可弹射地形 2 次；`折跃射线` 飞行中分裂追踪弹；`散线弹发射器` 命中连锁至附近敌人；`散线射线` 消散引发延迟回响爆裂；`幽影弓` 箭矢轻微追踪并穿透；`守望之线` 旋转丝线缓慢追踪；对应武器 Tooltip 同步；
- [x] **NPC 商店扩充**：5 个城镇 NPC 新增工具/时装/装饰/信息/彩蛋与阶段解锁商品（使用 `Condition` 基于世界 Boss 进度解锁），并新增 2 种特色药水：
  - `蛾群药剂 MothswarmElixir`：4 分钟内每第 3 次武器命中放出 2 枚追踪蛾光弹；
  - `织机共鸣药剂 LoomResonanceTonic`：4 分钟内最大魔力 +20、魔力再生 +1，每第 4 次武器命中在目标处引发回响爆裂；
- [x] **Boss 礼盒**：`AddStandardLoot` 新增 `ItemDropRule.OneFromOptions(1, weaponA, weaponB)`，16 个礼盒各必得 1 把当期随机武器（二选一）；其余武器/护甲/饰品仍保留主材料合成路线；礼盒 Tooltip 同步；
- [x] **配饰特色化**：新增 `AccessoryPolishPlayer` 与 `VeilPolishBolt`/`VeilPolishNeedle`/`VeilPolishEchoBurst` 等：
  - `蛾光护符` 低血防御/再生 + 每 5 秒自动追踪弹；
  - `针牙吊坠` 每 4 次近战/远程命中射出 3 枚穿透针弹；
  - `幽影之缚` 每 4 次近战/远程命中放出 2 枚追踪幽影弹；
  - `回响核心指环` 每 5 次武器命中引发回响爆裂；
  - `巨像甲壳` 免疫击退 + 低血额外防御/减伤；
  - `散线者之泪` 每 90 秒抵挡一次致命伤害并放出追踪弹；
  - `纬缚徽记` 任意 Veilward 事件/试炼期间额外全职业伤害与防御；
- [x] 新增 8 个投射物（4 敌对 + 4 友好）、2 个 Buff 与 2 个药水图标；`/vtest kit` 追加发放 2 种新药水；中英文本地化 1145/1145 键对齐（QA PASS，640 PNG、555 内容类、323 物品）；
- [x] 文档/测试清单同步：`docs/25_TEST_PLAN_zh-CN.md` 仅追加 1.12 未勾选复测项，既有已勾选记录未修改。

### 9.28 M7 优化（9AC，战斗手感、内容节奏与构筑深度）

- [x] **Boss 受击框与视觉分离**：视觉体积保留 1.2～1.47 倍；核心受击框改为独立系数，P1/P3/PM1/PM7 手工取值（0.96 / 0.98 / 1.02 / 1.06），其余 0.88～1.03，整体比视觉小约 20%–30%；阶段只放大视觉、不再放大受击框；
- [x] **阶段转场停顿**：60% / 30% 血量触发 1.3–1.5 秒无敌停顿（PreAI 暂停 AI 并收束速度），清理 1700 像素内敌方弹幕，播放尘环/音效/屏幕震动，结束后立即执行专属开场（记忆招或环形弹）并按阶段切换通用补弹池，避免旧招+新招无脑叠加；
- [x] **6 个专属记忆点招式**（1 秒预警 + 音效）：P1 蛾落风暴（三层带缺口扇+追踪光球）、P3 经线封锁（四壁收缩纺锤框）、H5 潮汐裂隙（四面潮汐墙+斜向光束）、PM1 升格裁决（双旋向环绕光球）、PM4 镜面回廊（两侧光束+收缩光球环）、PM7 织幕收缩（两侧回响幕墙收拢+螺旋弹）；
- [x] **通用补弹调色**：螺旋弹/追踪光蛾/蛇形弹/丝线地雷使用中性贴图，按 Boss 专属色板与尘粒着色；同屏敌方弹幕 ≥60 时退化为 1 枚高伤害压缩追踪弹；
- [x] **武器定位标签**：WeaponRoleGlobalItem 为全部 Veilward 武器在名称下增加“定位：单体/清群/追踪/控制/召唤辅助”；4 把月牙近战剑气缩放为 68% 伤害；
- [x] **召唤物差异**：P1 小蛾近战冲撞、H1 纺锤灵扇形 3 连发、PM2 蛾后幼虫环形 4 弹追踪、PM7 终织守卫蓄力重炮；均有可见蓄力放大与汇聚尘粒前摇；
- [x] **礼盒武器调整**：从必得 1 把改为 33%（1/3）概率额外获得 1 把当期随机武器（OneFromOptions(3, ...)），Tooltip 同步；
- [x] **世界状态变化**：WorldShiftSystem 在 P4 / H5 / PM3 后为对应群落提供轻量光照色偏与漂浮微粒；大织机核心在通关纬线试炼后显示随最高阶数增强的记录光环；
- [x] **事件首通奖励**：Silkstorm 首通发 MatriarchPlume、Unraveling Tide 首通发 StitchboundBuckler、Loomquake 首通发 EchoCoreBand 并广播解锁信息；VeilwardWorld 新增 3 个首通标志（存档 + 网络同步）；
- [x] **配饰功能扩充**：ArchivistLens +1 召唤栏位；MatriarchPlume 羽落+二段跳；ReturnedsCharm 低血（≤30%）自动恢复 80 生命（45 秒冷却）；
- [x] **特色药水扩充**：新增 LastStandTonic（致命伤害保留 1 生命并放出 8 追踪弹）、ResonantCallTonic（召唤/召唤弹 25% 额外追踪弹）、EventFocusTonic（事件/试炼期间全职业 +8%/防 +4/移速 +8%）；均有配方、商店条件与 /vtest kit 发放；
- [x] **织机入门/抄本准备清单**：VeilwardGuide.GetPreparationHintKey() + Guide.Prep.*，使用时追加第三行准备清单（护甲/武器定位/药水/饰品），覆盖 P1–PM7、困难、月主与终局；
- [x] **纬线试炼阶梯**：生命倍率由 55/50/45/40/30% 调整为 55/56/58/62/68%，Tier 5 保留完整阶段与招式，并加入核心记录光环；
- [x] 文档/QA 同步（QA：561 内容类 / 1184 本地化键 / 646 PNG / 326 物品）；docs/25_TEST_PLAN_zh-CN.md 仅追加 1.13 未勾选复测项，既有已勾选记录未修改。

### 9.29 M7 优化（9AD，Boss 终盘高潮、四职业流派感与可感知世界状态）

- [x] **受击框语义显式化**：改为 `视觉倍率 × GetHitboxRatio(slot)`，所有比例 0.70–0.80（P1 0.80 / P3 0.79 / PM1 0.75 / PM7 0.72 手工锚点）；阶段只增加 `npc.scale`，不修改 `width/height`；
- [x] **阶段转场与专属招式一致性**：16 个主线 Boss 统一走 `OnPhaseChanged`（`TransitionClearRadius=1700`、`dontTakeDamage`、暂停 AI、切换招式组）；专属招式前摇 `SignatureWindupTicks=66`（1.1 秒）、音效+收缩尘环预警、不连续释放；伤害封顶为玩家最大生命 40%；H5 潮墙间距调整为 112px 留出安全缝隙，其余 5 招补充安全区参数注释；
- [x] **同屏弹幕上限参数化**：`HostileProjectileSoftCap=60`、`HostileProjectileCapRadius=1500`、压缩弹速度 3.0 / 伤害 ×1.5 / 体型 1.65 / 碰撞 26，替代原硬编码 2.4 速度与 ×2 伤害；
- [x] **30% 终盘高潮**：全部主线 Boss 在 30% 以下普通攻击间隔 ×0.80（-20%）、专属招冷却 ×0.82（-18%）；进入 30% 转场后专属招必定先放一次；追加额外音效、更强震屏/尘环、90 tick 屏幕边缘尘粒脉冲；通用补弹通过 `VeilBossPalette.EncodeSlot(slot, finale)` 加深颜色；无锁血/无额外无敌；
- [x] **四职业流派（流派核心 + Tooltip + 引导）**：新增 `VeilwardSchools`（织幕守卫 / 针翼游猎 / 星织共鸣 / 蛾群织令）与 `Schools` 本地化；`WeaponRoleGlobalItem` 为武器追加推荐流派；`SchoolIdentityGlobalItem` 为核心的防具/饰品/药水追加流派与核心装备说明；`Guide.Prep.*` 重写为“推荐流派 + 装备 + 药水（点名 9AC 新药水）+ 功能饰品 + Boss 注意点/专属招安全缝隙”；
- [x] **四件新功能配饰**（`/vtest extra` 发放，秘银/山铜砧合成）：`织卫反击扣`（手持近战每 6 秒格挡 30% 并反击）、`游猎印记`（远程命中标记 6 秒 +12% 远程伤害，暴击追加追踪弹 0.5 秒冷却）、`溢魔披肩`（满魔力叠 40 护盾，每点 1% 减伤上限 30%，受击消耗 8）、`织令哨`（默认 G 键命令所有召唤物集火齐射，4 秒冷却）；
- [x] **事件首通后续影响（`EnableEventAftermath` 开关）**：Silkstorm 首通后丝暴针翼 25% / 夜间蛾类 4% 额外掉丝暴线轴；Tide 首通后散织深境可自然遇到潮蚀变体（TideFrayed/TideSpool）并出现潮汐痕尘粒；Loomquake 首通后天幕偏冷环境光、第 3–4 波回响构装比例提高并可在天幕自然遇到 `QuakeLoomEcho`；
- [x] **事件 HUD 结束提示**：`EventProgressHudSystem` 监听事件结束，显示 12 秒完成结算面板（两行：解锁内容 / 下一步），聊天栏首通消息同步改写为完整奖励 + 后续影响 + 下一步；
- [x] **世界状态可感知与一次性提示（`EnableWorldStateChanges` 开关）**：P4 后游丝原偏靛光照、丝线粒子与夜间蛾 +0.12；H5 后散织深境裂缝光斑、散线敌人伤害 +10% 且带紫色微尘但数量不变；PM3 后命织天幕织机裂纹与核心基础光环；进入群落首次触发聊天提示；大织机核心光环按试炼阶数增加 spokes/半径/转速/颜色；
- [x] **礼盒与合成说明**：16 个 Boss 礼盒 Tooltip 在 1/3 概率后明确写明其余武器/护甲/饰品需用 Boss 主材料在制作站合成，配方随材料自动可用；
- [x] **试炼结构核对**：T1–T5 生命倍率保持 55/56/58/62/68% 递增，Tier 5 使用真实 Boss 类保留完整阶段/终盘/专属招；记录与最佳用时经 SaveWorldData/NetSend 一致同步；核心光环作为永久标记；
- [x] 文档/QA 同步（QA：566 内容类 / 1231 本地化键 / 651 PNG / 330 物品）；新增 `docs/28_9AD_PLAYER_MOMENTS_zh-CN.md`；`docs/25_TEST_PLAN_zh-CN.md` 仅追加 1.14 未勾选复测项，既有已勾选记录未修改。

### 9.30 M7 优化（9AE/9AF，可学习循环、阶段规则质变、流派反馈与可见世界标记）

- [x] **固定可学习循环**：`BossSpectacleGlobalNPC.BossPatternCycles` 为 16 个 Boss 定义固定四段循环；一阶段取循环前两位、二阶段按偏移混合、30% 后完整循环；螺旋环与丝线地雷的旋转角由循环步数/阶段/槽位确定性计算（不再 `Main.rand`）；每个 Boss 都能被背板；
- [x] **H2 线轴蠕蛇 50% 规则质变**：新增 `BossRuleGlobalNPC` 与 `SpoolwyrmTwin`，50% 时分裂出独立攻击的第二蛇身；击杀分裂体使本体失去 20% 最大生命（至少 1 点）并显示伤害数字；本体死亡分裂体消失；试炼中有效且无掉落；
- [x] **PM5 散线者回声 55%/30% 规则质变**：新增 `EchoMirage`，55% 召唤，30% 无分身时再召唤；分身存活时本体受到伤害 ×0.5（`BossRuleGlobalNPC.ModifyHitByItem/Projectile`），击杀即解除；分身带紫色连线与扇形飞弹；
- [x] **PM7 散线者·织末 30% 规则质变**：新增 `TapestryClosingField` 投射物，45 秒内半径 900→420 收缩；紫色尘环 + 光照可视；环外玩家被向内拉并每 30 tick 受伤（25/45/70），不秒杀；Boss 攻击频率保持二阶段（`GetFinaleAttackIntervalMultiplier(16)=1`，专属招冷却也不缩短）；试炼中中心对齐大织机核心；Boss 死亡场地消失；
- [x] **四流派主动反馈**：守卫格挡成功获得 4 秒 `GuardOpeningBuff`（下一刀近战 `SetCrit` + 反击弹穿透 +1）；游猎击杀标记敌人刷新 5 秒 `HuntMomentumBuff`（移速 +10%、远程暴击 +8%）；共鸣满盾受击触发一次免费回响爆裂（基础 30 魔法伤害）；织令集火后获得 3 秒 `CommandersOrdersBuff`（`MinionCombatHelper` 攻击间隔 ×0.8）；
- [x] **事件首通可见世界标记**：`VeilwardWorld` 新增三组标记坐标（存档 + 网络同步）；事件首通记录通关点；`WorldShiftSystem.UpdateEventMarker` 持续绘制三色尘柱/地面光环/光照，靠近首次发现弹出一次提示；受 `EnableWorldStateChanges` 控制；
- [x] **引导与提示同步**：H2/PM5/PM7 准备行追加新规则与应对；四件 9AD 功能配饰 Tooltip 写明新增反馈；新增 `BossMechanics`、`DeathMessages`、`WorldShift.*Marker` 等中英条目；
- [x] **Boss 检查项整理**：新增 `docs/29_WIKI_DESIGN_STUDY_zh-CN.md`（原版/灾厄 Wiki 学习与落地对照），`docs/28` 追加玩家时刻；`docs/25_TEST_PLAN_zh-CN.md` 仅追加 1.15 未勾选复测项（10 项），既有 185 项与 1.11–1.14 未勾选均未修改；
- [x] 文档/QA 同步（QA：572 内容类 / 1247 本地化键 / 657 PNG / 330 物品）；`docs/19/22/23/24/26/27` 同步 9AE/9AF。

### 9.31 M7 优化（9AG，Boss 完整分层、流派深度、真实世界地标与第二操作）

- [x] **循环预告**：`BossSpectacleGlobalNPC.PatternTelegraphTicks=30`；下一轮补弹前 0.5 秒播放音效并按循环形状生成尘粒（环/锥形/蛇波/目标四周点），不改变攻击节奏；
- [x] **10 个新增终盘专属招**（`ExecuteFinaleSignature`，P2 针雨十字、P4 断线牢笼、H1 幽影钳击、H2 双牙夹击、H3 不谐和环、H4 震击雷环、PM2 蛾翼风暴、PM3 星轨风车、PM5 回声三叠、PM6 未织裁决）：30% 转场后必定先进入 1.1 秒预警并释放，之后按冷却循环；全部使用 Boss 色板、保留安全缝隙与 40% 最大生命伤害上限；
- [x] **H2 真正共享血量**：`SpoolwyrmTwin` 不再独立结算血量；`BossRuleGlobalNPC.OnHitByItem/Projectile` 将对分裂体的伤害通过 `SimpleStrikeNPC(ignoreArmor)` 传给本体，`PostAI` 每 tick 同步 `life`、死亡与消隐；移除 20% 重创折中；
- [x] **PM7 提示明确化**：30% 触发时追加 `UnravelerClosingClarity` 聊天提示，明确“不加快出招、压力来自缩小场地”；攻击与专属招冷却保持不加速；
- [x] **四流派护甲套装效果**：`VeilwardSchools.Has*Set` 检测 3 件套；守卫每 12 秒自动织幕破绽、游猎每 8 秒自动标记 4 秒、共鸣自动 20 上限溢魔护盾（与披肩叠加到 40 + 免费回响）、织令额外 +1 召唤栏；`SchoolIdentityGlobalItem` 为护甲基追加蓝色套装说明；
- [x] **9C 代表配饰机制升级**：`SpoolstoneGuard`（静止 1 秒 +6 防 + 击退免疫）、`ChoirHarmonic`（每 5 次召唤命中释放和声回响）、`MothqueenVeil`（每 5 次远程/召唤命中追加追踪蛾弹）、`StarspindleFocus`（每 6 次魔法命中回蓝 10 并追加星弹），Tooltip 同步；
- [x] **武器第二操作（右键）**：`TensionWire` 引爆已布置丝线（3 秒冷却，9 倍武器伤害->0.90 倍基准）、`WardensWarp` 引爆飞行折跃射线（4 秒冷却，0.85 倍）、`SpindleVolley` 右键 3 发集中穿透集束（伤害 ×1.25、穿透 3、0.75 秒冷却）；新增 `WeaponSecondaryPlayer` 冷却；
- [x] **循环角色注册表**：新增 `VeilwardWeaponRoles` 数据驱动武器定位注册表，`WeaponRoleGlobalItem` 改为查表 + DamageClass 兜底，后续新武器只需加一行；
- [x] **真实世界地标与旧存档迁移**：新增 6 个 `VeilwardRelicTile` 派生 1×1 地标方块（`SilkstormWreckTile`/`TideRiftTile`/`LoomEmberPillarTile`/`GossamerShiftRelic`/`DepthsShiftRelic`/`TapestryShiftRelic`），可地图显示、发光、右键文本、不可破坏；`EventWorldMarkers` 负责找地面放置；旧存档进群落自动补建；P4/H5/PM3 首次落地生成永久织物/晶碑/裂纹碑，并加强随机光照与粒子（`Lighting.AddLight`）；
- [x] 文档漂移修复：`docs/24` 物品总数 326→330；`docs/25` 仅追加 1.16 未勾选复测项（10 项），既有 185 项勾选与 1.11–1.15 未勾选全部未改；
- [x] 文档/QA 同步（QA：572 内容类 / 1260 本地化键 / 663 PNG / 330 物品）；`docs/17/19/22/23/24/26/27/28/29` 同步 9AG。

### 9.32 M7 优化（9AH，稳定性收尾、商店专属与引导排版）

- [x] **PM7 收拢场地生命周期修复**：`TapestryClosingField` 默认寿命改为 `60 * 60 * 20` 并移除每 tick `timeLeft = 5`，减少多人同步抖动风险；Boss 死亡仍由 AI 立即销毁；
- [x] **H2 分裂体死亡保护**：`SpoolwyrmTwin.CheckDead` 在本体仍存活时拒绝独立死亡并把血量拉回本体同步值（配合 `CheckDead` 返回 false）；
- [x] **引导准备清单分页排版**：`VeilwardGuide.SendPreparationHint` 按 `|` / `｜` 拆分准备行，标题行“准备/PREP”金色、正文每段一行青色、注意项带 `⚠` 琥珀色；`LoomCodex` 与 `LoomPrimer` 改调用该函数；
- [x] **四件商店专属消耗品**：新增 `WeaversTraceChalk`（织者；4 分钟洞穴探险+建筑工，90 银）、`MothkeepersLantern`（守蛾人；夜猫子+光芒，90 银）、`SpindlewrightsWhetstone`（纺锤匠；锋利+挖矿，1 金）、`ArchivistsFieldLens`（记线人；猎人+危险感，1 金 20 银）；各自独立图标、Tooltip、商店条目与 `/vtest extra` 发放；
- [x] QA：576 内容类 / 1268 本地化键 / 667 PNG / 334 物品；`docs/25` 仅追加 1.17 的 5 条未勾选复测项（既有 185 条已勾选与 1.11–1.16 未勾选未改）；`docs/00/17/19/22/23/24/26/27/28/29` 同步 9AH。

### 9.33 M7 优化（9AI，9C 配饰继续机制化、测试命令与 QA 自检升级）

- [x] **3 件 9C 配饰继续机制化**：`FrayedCrystalRing` 受击放出 3 枚追踪晶弹（6 秒冷却）；`NeedlefangBand` 每第 5 次远程命中触发针爆回响（16 基础远程伤害）；`SpindleWraithCharm` 每 4 秒自动向 620px 最近敌人放出 2 枚追踪幽影弹（16 基础魔法伤害）；Tooltip/`AccessoryPolishPlayer`/`VeilwardSchools` 同步；
- [x] **测试命令扩展**：`/vtest markers` 一次放置最多 6 种地标方块（三事件 + 三世界状态）并显示数量；`/vtest rules` 将活跃 H2/PM5/PM7 血量压至阈值略下方以即时触发规则；`/vtest help` 用法同步；
- [x] **QA 自检升级**：`tools/qa_check.ps1` 类正则加入 `VeilwardRelicTile`（6 个派生地标计入内容类 582，并校验本地化与贴图）；新增 `docs/24` 与 `docs/00` 物品数一致性检查；QA 输出 `Documentation item count : ... 334 items`；
- [x] 文档/测试同步：`docs/25` 仅追加 1.18 的 6 条未勾选复测项（既有 185 勾选与 1.11–1.17 未勾选未改）；QA：582 内容类 / 1268 本地化键 / 667 PNG / 334 物品。

### 9.34 M7 优化（9AJ，礼盒保底、全员 9C 配饰、武器第二操作、Mothfall 完成与测试命令）

- [x] **礼盒保底**：新增 `BagPityPlayer` + `PityWeaponDropRule`；每盒 1/3 概率二选一，连续 2 个未出随机武器时下一盒必出保底；按玩家 `SaveData/LoadData` 持久化；16 个礼盒 Tooltip 与 `/vtest bags` 同步说明；新增 `/vtest pity [0-2]`；
- [x] **剩余 6 件 9C 配饰机制化**：`ColossusBelt`（3 次受击→24 近战震波 + 4 秒 +6 防，10 秒冷却）、`HeraldsEmblem`（每 4 次暴击→2 枚 18 通用追踪弹）、`AscendantAegis`（18 秒壁垒，格挡 30% 并放 24 魔法反击弹）、`OracleSight`（每 5 次暴击→20 魔法裁决 + 回 5 魔力）、`UnwovenCrownBand`（每 6 次命中→26 通用新星）、`FinalFrayCharm`（每 8 次命中→回复 6 生命 + 28 通用回响）；中英文 Tooltip 同步；
- [x] **4 类武器第二操作**：`WardensLoomblade` 右键 1.5 倍伤害/穿透 5 重斩（90 tick）；`NeedlefangRepeater` 右键 1.35 倍/穿透 3 高速针矛（45 tick）；`StarspindleStaff` 右键 3 枚 55% 追踪星弹（60 tick）；所有 `VeilwardSummonWeapon` 法杖右键集火指令（最多 8 发、12 基础召唤伤害、4 秒冷却，无目标/无召唤物不触发不耗蓝）；`WeaponRoleGlobalItem` 为召唤法杖统一追加指令 Tooltip；
- [x] **Mothfall 完成**：首次自然结束发放 5 蛾落之翼 + 3 蛾光粉并广播；新增第 7 个派生地标 `MothfallRelicTile` 及 `MothfallRelicTile.png`，首通放置/旧存档补建（`VeilwardWorld.MothfallRelicPlaced` 位 16777216）；HUD 12 秒结算面板；通关后夜晚游丝原 `GossamerMoth` 权重 0.05（`EnableEventAftermath`）；
- [x] **测试命令扩展**：`/vtest markers` 扩展为 7 种地标；新增 `/vtest cycle`（输出活跃 Boss 槽位/阶段/循环索引/下一招/倒计时/完整循环）；`/vtest help` 与 Usage 更新 `pity|cycle`；
- [x] 文档/测试同步：`docs/25` 仅追加 1.19 的 12 条未勾选复测项（既有 185 勾选与 1.11–1.18 未勾选未改）；QA：583 内容类 / 1277 本地化键 / 668 PNG / 334 物品；同步 `docs/00/13/14/17/19/22/23/24/26/27/28`。

### 9.35 M7 优化（9AK，归线者专属、15/15 9C 配饰、后期武器右键、Boss 循环小抄与地标光柱）

- [x] **归线者专属商店消耗品**：新增 `ReturnedsWaylight`（归线者引路烛，20×20 独立图标），归线者商店 1 金 50 银出售，4 分钟耐力 + 生命之力；`/vtest kit` 与 `/vtest extra` 各发放 5 个；中英文 Tooltip 同步；
- [x] **9C 配饰 15/15 机制化**：`VeilbloomCharm` 生命 ≤60% 每 12 秒回复 10 并放出 2 枚 12 基础追踪幕花弹；`DowsingLens` 每 15 秒向 700px 内最多 3 个敌人各发射 1 枚 14 基础追踪寻脉弹（无敌人不进入冷却）；保留原有效果；
- [x] **4 把后期武器右键**：`UnravelersEnd` 终末断界斩（1.45 倍/穿透 8/90 tick）、`LastThreadBow` 终末三线（3×0.65 倍/穿透 5/72 tick）、`UnwovenKingsArbalest` 王冠长矛（1.5 倍/穿透 5/60 tick）、`UnwovenCrownStaff` 未织星环（4×0.55 倍追踪/84 tick）；`WeaponSecondaryPlayer` 冷却与 Tooltip 同步；
- [x] **Boss 循环小抄与 BossChecklist 规则**：`VeilwardGuide.SendBossLoopHint` 输出活跃 Boss 槽位/阶段/循环索引/下一招倒计时/完整循环与规则，或下一主线 Boss 固定循环；`LoomPrimer`/`LoomCodex` 调用；`BossChecklistIntegration` 对应 16 个 Boss 的 SpawnInfo 追加中英文规则摘要（通用转场/循环 + H2/PM5/PM7 规则）；`BossSpectacleGlobalNPC.GetBossNpcType` 提供槽位映射；
- [x] **Mothfall 信标光柱**：`VeilwardWorld` 记录 `MothfallMarkerX/Y`（存档 + 网络 int32），`WorldShiftSystem` 在 2600px 内显示暖金地面光环与尘柱、靠近 300px 首次提示；旧存档补建同步记录坐标；
- [x] **测试命令与 QA 扩展**：新增 `/vtest resetevents`（重置四事件状态/冷却/首通与地标坐标、Weft Trials 记录、HUD 摘要与追踪标记；不删除已有地标方块；多人客户端提示到单人/服务端执行）；`qa_check.ps1` 新增固定循环表 16 条、地标枚举 7 项、BossChecklist 规则摘要 16×2、Guide.BossLoop 12 键、测试清单完整性（已勾选 ≥185、章节不重复、含 1.20）校验；QA：584 内容类 / 1292 本地化键 / 669 PNG / 335 物品；
- [x] 文档/测试同步：`docs/25` 仅追加 1.20 的 11 条未勾选复测项（既有 185 勾选与 1.11–1.19 未勾选未改）；同步 `docs/00/14/17/19/22/23/24/26/27/28`。

### 9.36 M7 优化（9AL，礼盒三选一、H4/P4/H3 规则质变与 4 个召唤物新形态）

- [x] **礼盒三选一**：新增 `BossWeaponToken`（单物品实例保存/同步 `BossSlot`，maxStack 1、不自动消耗）与 `BossChoiceUISystem`/`BossChoiceUIState` 自定义卡片选择面板（3 张武器卡片 + 关闭/外部点击不消耗 + 选择后消耗织样并发放对应武器）；`BossWeaponChoices` 按槽位 1–16 提供“原二选一武器 + 对应召唤法杖”三选一表；`PityWeaponDropRule` 保底判定成功改为掉落织样；16 个礼盒 Tooltip 与 `/vtest bags` 更新；新增 `/vtest token [1-16]`；
- [x] **H4 缝线巨像规则**：≤50% 生成 3 枚 `StitchCore`（生命 max(700, 5% Boss 生命)）；任意核心存活时本体受伤 ×0.5；全部击破后进入破防停顿且期间受伤 ×1.5；Boss 死亡自动清核心；新增 `StitchCore` NPC 与贴图/本地化；
- [x] **P4 散线之手规则**：≤50% 激活左右弱点，每 8 秒轮换；弱点侧 +30%，另一侧 -25%；单机弱点侧金色尘粒；`SendExtraAI/ReceiveExtraAI` 同步规则状态；
- [x] **H3 散线唱诗班规则**：≤50% 生成 3 枚 `ChoirNote` 并开始 12 秒倒计时；全破则打断、Boss 破防停顿且期间受伤 ×1.5；超时则 12 枚 `ChoirNoteProjectile` 环形爆发并清除剩余音符；新增 `ChoirNote` NPC 与贴图/本地化；
- [x] **4 个召唤物新形态**：H2 线轴蠕虫双发窄叉穿透弹、PM1 织卫哨兵重型穿透光矛、PM3 星灵五连扇形星弹、PM6 未织王庭双发重弹；`MinionCombatHelper` 前摇/弹道/粒子分化；`/vtest rules` 覆盖 H4/P4/H3/H2/PM5/PM7；
- [x] **引导/清单/文档**：`Guide.BossLoop` 新增 RuleP4/RuleH3/RuleH4；BossChecklist 的 P4/H3/H4 SpawnInfo 追加对应规则；QA 新增 `BossChoice` 5 键校验与 1.21 检查；`docs/25` 仅追加 1.21 的 9 条未勾选复测项（既有 185 勾选与 1.11–1.20 未勾选未改）；QA：587 内容类 / 1310 本地化键 / 672 PNG / 336 物品；同步 `docs/00/17/19/22/23/24/26/27/28`。

### 9.37 M7 优化（9AM，4 个召唤物新形态、PM1/PM4/H5 规则质变、4 把武器右键与工程收口）

- [x] **4 个召唤物新形态**：P2 掘牙者双发弧形咬击（0.44×/scale 1.15/前摇 10 tick）、H3 唱诗幼虫穿透音波（0.85×/scale 1.18/穿透 4/前摇 10 tick）、H5 先驱使者两侧裂隙双弹（0.46×/前摇 14 tick）、PM5 回声召唤高速 + 回声弹（0.50×/0.56×/scale 1.3/穿透 2/前摇 16 tick）；特殊召唤物总数 12/16；
- [x] **PM1 升格织机守卫规则**：≤50% 每 9 秒在当前位置与预测位置落下 2 道金色裁决光柱（1 秒预警、半径 78px、基础 58×难度倍率）；新增 `RuleStrikeProjectile` 与贴图；`RuleStrikeProjectile` 同时支持 PM4 镜爆样式；
- [x] **PM4 散线先知规则**：≤50% 每 10 秒在玩家预测位置标记粉色镜爆（1.2 秒预警、半径 96px、基础 50×难度倍率）；
- [x] **H5 散线先驱规则**：≤50% 每 10 秒从左右 560px 各发射一道 `HeraldTideProjectile` 相向潮汐墙（基础 42×难度倍率）；
- [x] **4 把武器右键（9AM）**：`ChoirbreakerBlade` 和声震爆（1.4×/穿透 7/72 tick）、`StitchworkCannon` 缝合重炮（1.65×/穿透 4/速度 ×0.9/78 tick）、`OraclesSeveringEdge` 预知斩（1.55×/穿透 10/84 tick）、`EchoingVolley` 回声扇射（5×0.46×/穿透 4/72 tick）；Tooltip 同步；
- [x] **测试命令与 QA 收口**：新增 `/vtest bossphase [30]`、`/vtest eventwave [wave]`；`/vtest rules` 扩展到 PM1/PM4/H5；`qa_check.ps1` 将 `TrialSigilBase` 派生的 5 个试炼印记计入 ModItem（内容类 593 / 实际 ModItem 337）并精确校验 `docs/24`/`docs/00`；`Guide.BossLoop` 18 键；删除死键 `SpoolwyrmTwinBreak`；BossChecklist 的 PM1/PM4/H5 SpawnInfo 追加规则；`docs/25` 仅追加 1.22 的 9 条未勾选复测项（既有 185 勾选与 1.11–1.21 未勾选未改）；QA：593 内容类 / 1316 本地化键 / 673 PNG / 337 物品；同步 `docs/00/17/19/22/23/24/26/27/28`。

---

## 10. M8：1.0.0 发布

发布条件：
- 满足 `19_QA_ACCEPTANCE.md` 全部门槛；
- v1.0 范围全部完成；
- 文档/本地化/授权/README 完整；
- 无 Blocker/Major bug；
- 至少完成一次公开发布前通测；
- 版本号、build.txt、Workshop 描述一致。

---

## 11. 实现顺序建议（单内容开发循环）

```text
1. 文档条目确认
2. 数据/数值表锁定
3. 类骨架 + 本地化键
4. 逻辑/AI/UI 实现
5. 编译
6. 单人测试
7. 多人测试
8. 存档重进测试
9. 更新文档/QA 记录
10. 提交并推送
```

---

## 12. 风险与应对

| 风险 | 应对 |
|---|---|
| 规模过大导致长期未完成 | 严格按 M0–M8 分批；每阶段可独立试玩 |
| 世界生成冲突/卡档 | 可配置关闭、偏移检查、先小范围测试 |
| 多人同步复杂 | 每个新系统从第一版就做服务端权威 + 常规多人测试 |
| 性能问题 | 项目/粒子预算，低特效配置，早期性能分析 |
| 美术/音乐不足 | 先占位/概念图，发布前替换/授权记录 |
| 兼容性/模组冲突 | 不全局改写，配置开关，QoL 模组配合测试 |
| 范围膨胀 | 以 `01_PROJECT_BRIEF.md` 和 `05_CONTENT_STANDARDS.md` 约束为准 |
