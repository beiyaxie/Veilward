# Veilward QA 验收标准

> 状态：v0.8.0 Beta。自动化静态检查、构建/服务器加载冒烟与玩家单机实机测试（`docs/25_TEST_PLAN_zh-CN.md` 全部 185/185 项）已通过；多人/专用服务器完整实机、常用模组客户端交互、性能与正式美术/音效仍待补齐。

---

## 1. 测试环境

- tModLoader 当前目标版本（2026.10.3.1）；
- Windows 客户端（单人 / 多人）；
- tModLoader 专用服务器（`-server -nosteam`）；
- 难度：Classic / Expert / Master；
- 语言：`en-US` / `zh-Hans`；
- 多人：2～4 玩家 + 客户端；
- 兼容模组：Boss Checklist、Recipe Browser、Magic Storage、Quality of Terraria。

---

## 2. 通用验收标准（Definition of Done）

每个内容项（物品/NPC/Boss/事件/系统）需要满足：

- [x] 文档条目与当前实现一致，无 `TBD` 占位；
- [x] 代码编译 0 错误 / 0 警告；
- [x] 数据可存档/读取，事件与试炼状态可同步；
- [x] `en-US` 与 `zh-Hans` 文本键对齐，无缺失键；
- [x] 贴图路径正确，无缺失资源；
- [x] 服务端权威生成/推进，多人同步逻辑已实现；
- [x] 召唤物/事件/试炼条件与失败处理完整；
- [x] 不依赖已移除的 Weave/Oath/Sigil 系统；
- [x] 掉落/配方/生成数据已记录到对应文档；
- [ ] 单人 Classic 实机通测；
- [ ] Expert/Master 实机抽测；
- [ ] 2～4 人多人实机通测；
- [ ] 存档重进与配置切换实机验证。

---

## 3. 当前自动化检查结果（2026-12-28，v0.8.0 Beta）

```text
dotnet build Veilward.csproj -c Debug -v:minimal -nologo
-> 0 warnings, 0 errors

hjsoncheck (en-US / zh-Hans)
-> OK en-US_Mods.Veilward.hjson keys=1316
-> OK zh-Hans_Mods.Veilward.hjson keys=1316

tools/qa_check.ps1
-> QA_RESULT=PASS (content classes=593, PNG files=673, localization 1316/1316, items 337)

Dedicated server + BossChecklist 2.2.4 smoke
-> Veilward v0.8.0 + Boss Checklist v2.2.4 constructed/finalized, no integration failure (9Y HUD version re-verified)

Dedicated server compatibility smoke (2026-12-25, M7 9D)
-> Veilward 0.8.0 + BossChecklist 2.2.4 + RecipeBrowser 0.12.0.3
   + MagicStorage 0.7.0.11 + ImproveGame 1.8.3 + OreExcavator 0.8.8
   + SilkyUI 0.3.0 + SerousCommonLib 1.0.7
-> all mods loaded, no load exceptions; OreExcavator auto-whitelisted
   FrayedCrystalOre, SpoolstoneOre and StarWeftOre
```

`tools/qa_check.ps1` 静态检查项：

- [x] `build.txt` 版本号合法（当前 `0.8.0`）；
- [x] `description.txt` / `description_workshop.txt` 非模板占位；
- [x] `icon.png` / `icon_small.png` 存在且非空；
- [x] `en-US` 与 `zh-Hans` HJSON 键集合完全一致（1316 键，差异 0；9AM 新增 7 键：BossMechanics PM1/PM4/H5 3、Guide.BossLoop PM1/PM4/H5 3、Projectiles.RuleStrikeProjectile.DisplayName 1，并删除死键 SpoolwyrmTwinBreak 1，净增 6 键）；
- [x] 所有 `ModItem` / `ModNPC` / `ModTile` 均有中英文条目；
- [x] 所有内容类贴图存在，所有 `[AutoloadBossHead]` Boss 均有 `_Head_Boss.png`；
- [x] 所有 `[AutoloadEquip]` 护甲/时装有对应 `_Head/_Body/_Legs.png`，且 Armor 目录下所有 `Item.defense` 装备均已标记 AutoloadEquip；
- [x] 全部 `Content/**/*.png` PNG 签名有效，护甲/时装装备图集尺寸符合标准（Head/Legs 40×1120，Body 360×224）；
- [x] 中英文本地化格式参数 `{0}` / `{1}` 数量与差异完全一致（9F 新增校验）；
- [x] 代码与发布文本中无 `TODO` / `FIXME` / `TBD-Test` / 模板占位；
- [x] 9AK 新增校验：`BossPatternCycles` 固定循环表 16 条、`EventMarkerKind` 地标枚举 7 项、`BossChecklist` 16 个 Boss 的 SpawnInfo 均含中英文规则摘要、`Guide.BossLoop` 12 个本地化键齐全、`docs/25` 已勾选基线不低于 185 且 1.x 章节不重复/包含未勾选复测；
- [x] 9AL 更新校验：`Guide.BossLoop` 扩至 15 个键（新增 RuleP4/RuleH3/RuleH4）、新增 `BossChoice` 5 个 UI 键校验、`docs/25` 必须包含 1.21 未勾选复测；
- [x] 9AM 更新校验：`TrialSigilBase` 派生的 5 个试炼印记纳入 ModItem 统计（内容类 593 / 实际 ModItem 337），文档物品数与实际类数精确比对；`Guide.BossLoop` 扩至 18 键；`docs/25` 必须包含 1.22 未勾选复测。

### 实机验收记录（2026-12-27）

- [x] 玩家按 `docs/25_TEST_PLAN_zh-CN.md` 完成全部 **185/185** 项实机验收（以单人/主机测试为主）：覆盖 P1–PM7 主线、6 Mini-boss、5 城镇 NPC、3 区域/结构、5 事件/试炼、Boss 礼盒、事件进度 HUD、`/vtest craft`/`site`/`bags` 等测试命令与合成流程；
- [ ] 多人 2–4 人、专用服务器完整实机流程待集中验收；
- [ ] 常用模组客户端交互兼容、性能目标与正式美术/音效待完成。

---

## 4. 手动验收清单（进行中：单机实机已通过，多人/兼容/性能待补）

### 4.1 全流程
- [x] 玩家实机验收清单 `docs/25_TEST_PLAN_zh-CN.md` 全部 185 项通过（2026-12-27）；
- [ ] Classic 单人从开局到 PM7、Weft Trials Tier 5 完整自然通关（不使用测试命令）；
- [ ] Expert / Master 各抽测关键 Boss 与最终 Boss；
- [ ] 四职业（近战/远程/魔法/召唤）每阶段均有可通关构筑；
- [ ] 16 主线 Boss 召唤条件、阶段转换、破绽窗口、礼盒掉落与右键打开、奖杯/面具判定；
- [ ] 6 Mini-boss 召唤、掉落与重复挑战；
- [ ] 5 城镇 NPC 入住条件与商店；
- [ ] 3 区域/结构世界生成与冲突重试；
- [ ] 5 事件/挑战（Mothfall、Silkstorm、Unraveling Tide、Loomquake、Weft Trials）；
- [ ] 全部事件右下角进度 HUD（波数、剩余时间、整场进度/回响进度）与多事件堆叠正常；
- [ ] 配置开关关闭时对应内容正确禁用。

### 4.2 多人 / 服务器
- [ ] 2～4 人 Boss 召唤、同步、掉落归属；
- [ ] 事件波次与试炼进度/记录同步；
- [ ] 玩家中途加入/离开、重进存档状态一致；
- [ ] 专用服务器 `-server -nosteam` 启动、世界生成与命令可用。

### 4.3 存档 / 兼容
- [ ] 存档退出重进后 `VeilwardWorld` 进度、事件冷却、Weft Trials 记录保留；
- [x] 专用服务器与 Boss Checklist / Recipe Browser / Magic Storage / Quality of Terraria / Ore Excavator 联合加载无加载异常（9D 冒烟）；
- [ ] 客户端界面下与上述模组交互无冲突（待实机）；
- [ ] `en-US` / `zh-Hans` 切换后无缺字或键名外露。

### 4.4 性能
- [ ] Boss 战 60 FPS 目标（中端机）；
- [ ] 同屏敌对 NPC 与弹幕数量在预算内；
- [ ] 事件波次清理正常，无残留事件敌人；
- [ ] 世界生成额外耗时 < 10 秒目标。

---

## 5. 本地化 QA

- [x] `en-US` / `zh-Hans` 键集合一致；
- [x] 所有内容类存在本地化条目；
- [ ] 手动核对术语与 `16_LOCALIZATION_GLOSSARY.md` 一致；
- [ ] 检查格式参数 `{0}` / `{1}` 与调用参数数量一致；
- [ ] 发布前在两种语言下各自通读主要 Boss/事件/试炼提示。

---

## 6. Bug 严重度与发布门槛

| 等级 | 示例 | 发布要求 |
|---|---|---|
| Blocker | 崩溃、无法启动、存档损坏 | 必须修复 |
| Major | Boss 无法击败、事件无法完成、多人不同步 | 必须修复 |
| Minor | 数值偏差、文本错误、非关键视觉问题 | 可记录后修复 |
| Cosmetic | 轻微贴图/音效问题 | 可记录后修复 |

发布门槛：
- 无 Blocker；
- 无 Major；
- 所有 v1.0 范围条目达到 DoD；
- 自动化 QA + 构建 + 服务器冒烟通过；
- 文档/本地化/授权/README/Workshop 页面完整；
- 实机通测记录写入 `19_QA_ACCEPTANCE.md`。

---

## 7. 测试记录模板

```text
测试日期:
测试版本:
测试环境: 单人 / 多人 / 专用服务器 / 难度 / 语言
测试内容:
结果: Pass / Fail / Blocked
备注/日志/截图:
```
