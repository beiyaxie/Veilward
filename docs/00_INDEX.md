# Veilward 文档索引

> 项目：Veilward（中文名：织命之幕）  
> 仓库：`https://github.com/beiyaxie/Veilward`  
> 本地开发目录：`ModSources/Veilward`  
> 草案状态：v1.0 基础设计文档  
> 文档语言：中文正文 + 英文内部 ID / 英文名称 / 中文名称

---

## 1. 已确认的核心决策

| 项目 | 决策 |
|---|---|
| 模组名 | **Veilward / 织命之幕** |
| 主题 | **主题 1：织命之幕（Loom of Fate）** |
| 核心机制 A | **Weave（织线）**：局部战斗机制，主要作用于 Veilward 内容，不是全局效果 |
| 核心机制 D | **Oath / Sigil（誓约 / 符印）**：可选构筑系统，不强制要求，不重写原版基础玩法 |
| 机制层级 | **A 为主，D 为辅**；Weave 是战斗主轴，Oath/Sigil 是构筑与成长层 |
| v1.0 规模 | **B 档：更激进的完整基础版** |
| 主线 Boss | **16 个**（Pre-Hardmode 4 / Hardmode 5 / Post-Moon Lord 7） |
| Mini-boss / 精英 | **6 个**（Pre-Hardmode 2 / Hardmode 2 / Post-Moon Lord 2） |
| 物品 / 装备 | **300～400 件**，v1.0 目标区间 **340～360 件** |
| 城镇 NPC | **5 个** |
| 生物群落 / 结构 | **3 个群落 + 1 个结构**（共 4 个主要区域/结构） |
| 事件 / 挑战 | **5 个**（4 个事件 + 1 个可重复挑战） |
| 本地化 | 开发时同步维护 `en-US` 与 `zh-Hans`，使用同一个模组，不做独立汉化插件 |
| 美术 / 音乐 | 先做概念图、占位资源与规格文档；最终像素美术、音乐和正式音效后续制作或委约 |
| 目标平台 | tModLoader / Steam 创意工坊 |

---

## 2. 文档地图

### 基础设计层（第一批）

| 文档 | 作用 |
|---|---|
| `00_INDEX.md` | 本文件：文档索引、核心决策、文档规则、状态定义 |
| `01_PROJECT_BRIEF.md` | 模组定位、核心体验、设计支柱、反模式、v1.0 范围与验收目标 |
| `02_WORLD_LORE.md` | 织命之幕世界观、阵营、区域、关键词、视觉与音乐方向 |
| `03_CORE_SYSTEMS.md` | Weave 与 Oath/Sigil 机制、作用范围、UI、多人同步、配置原则 |
| `04_PROGRESSION.md` | 通关时间线、16 个主线 Boss 槽位、6 个 Mini/精英、5 个 NPC、5 个事件、阶段解锁 |
| `05_CONTENT_STANDARDS.md` | 命名规范、ID 规则、目录结构、本地化规范、内容表格模板、完成定义 |

### 内容规格层（后续批次）

| 文档 | 作用 |
|---|---|
| `06_ITEMS.md` | 全部物品总表：材料、消耗品、饰品、工具、家具、召唤物等 |
| `07_WEAPONS_ARMOR.md` | 武器、防具、套装、饰品详细数值与升级链 |
| `08_BOSSES.md` + `bosses/BOSS_<ID>.md` | Boss 总表、召唤、阶段、招式、判定、掉落、演出 |
| `09_ENEMIES.md` | 普通敌人、精英、Mini-boss 的 AI、数值、掉落、生成条件 |
| `10_NPCS.md` | 5 个城镇 NPC 的入住、商店、对话、任务、解锁 |
| `11_RECIPES.md` | 完整合成链、工作站、材料数量、解锁条件、替代配方 |
| `12_WORLDGEN.md` | 群落、结构、矿石、箱子、世界生成规则与兼容开关 |
| `13_DROPS_SPAWN_RATES.md` | 掉落表、概率、保底、生成率、条件、多人分配 |
| `14_EVENTS_QUESTS.md` | 事件、任务、剧情节点、选择分支、世界状态变化 |
| `15_UI_AUDIO_VISUAL.md` | UI、资源条、Boss 提示、音效、音乐、粒子、美术规格 |
| `16_LOCALIZATION_GLOSSARY.md` | 中英文术语表、译名规范、本地化键规则 |
| `17_BALANCE_NUMBERS.md` | 各阶段数值预算、Boss TTK、DPS/EHP 目标、掉落期望 |
| `18_CONFIG_MULTIPLAYER_COMPAT.md` | 配置项、多人同步、存档字段、兼容性与世界生成开关 |
| `19_QA_ACCEPTANCE.md` | 验收标准、测试矩阵、性能/多人/存档/本地化测试 |
| `20_ROADMAP_RELEASE.md` | 里程碑、批次实现顺序、版本号、创意工坊发布计划 |
| `21_CREDITS_LICENSES.md` | 美术/音乐/音效/代码来源、授权、署名、占位资源清单 |

### 模板

```text
docs/templates/
├─ BOSS_TEMPLATE.md
├─ ITEM_TEMPLATE.md
├─ NPC_TEMPLATE.md
└─ RECIPE_TEMPLATE.md
```

---

## 3. 文档规则

### 3.1 单一事实来源

- 世界观和主题以 `02_WORLD_LORE.md` 为准；
- 核心机制、作用范围、配置原则以 `03_CORE_SYSTEMS.md` 为准；
- Boss 顺序、阶段解锁和内容预算以 `04_PROGRESSION.md` 为准；
- 命名、ID、目录和写法以 `05_CONTENT_STANDARDS.md` 为准；
- 具体物品、Boss、NPC、配方、掉落、数值以对应内容文档为准；
- 如果发现文档冲突，先修改文档再写代码，不能带着冲突实现。

### 3.2 内容状态标签

每个文档或条目可以使用以下状态：

```text
Draft      // 草案，允许修改
Approved   // 已确认，可以开始实现
TBD        // 待定，需要讨论
Blocked    // 依赖其他设计先确定
Cut        // v1.0 明确不做
```

### 3.3 内部 ID 稳定性

- 内部注册名和类名一旦发布，不得随意改名；
- 玩家可见的中英文名可以通过本地化修改；
- 所有内容必须先在文档中有条目，再进入实现；
- 文档、代码、本地化、Boss Checklist 使用同一套内部 ID。

### 3.4 数值标记

- 未测试数值标记为 `v0.1` 或 `TBD-Test`；
- 经过试玩验证的数值标记为 `Verified`；
- 概率同时写百分比和 `1/N`，例如 `20% (1/5)`；
- 生成率除百分比外，尽量写“预期每小时/每屏幕数量”；
- Boss 生命值同时写预期击杀时间范围。

### 3.5 实现与文档同步

每次提交内容时必须同步更新：

1. 对应内容文档；
2. `en-US` 与 `zh-Hans` 本地化；
3. 掉落/生成率文档；
4. 若改变核心规则，更新 `03_CORE_SYSTEMS.md`；
5. 若改变进度，更新 `04_PROGRESSION.md`；
6. 若改变数值，更新 `17_BALANCE_NUMBERS.md`。

---

## 4. 当前进度

- [x] 模组命名：Veilward / 织命之幕
- [x] 主题选择：织命之幕（Loom of Fate）
- [x] 核心方向：A（Weave，局部战斗）+ D（Oath/Sigil，可选构筑）
- [x] v1.0 规模：B 档
- [x] 美术/音乐策略确认
- [x] 第一批基础文档起草
- [ ] 内容规格文档起草
- [ ] 第一批实现与编译验证
- [ ] 创意工坊 beta 发布
