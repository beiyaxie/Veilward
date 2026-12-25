# Veilward 内容与制作规范

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

本规范约束所有文档、代码、资源、本地化、测试和提交方式。

---

## 1. 项目目录规划

最终代码与内容计划：

```text
Veilward/
├─ Veilward.cs
├─ Veilward.csproj
├─ build.txt
├─ description.txt
├─ description_workshop.txt
├─ icon.png
├─ icon_small.png
├─ docs/
├─ Localization/
│  ├─ en-US_Mods.Veilward.hjson
│  └─ zh-Hans_Mods.Veilward.hjson
├─ Content/
│  ├─ Items/
│  │  ├─ Materials/
│  │  ├─ Weapons/
│  │  ├─ Accessories/
│  │  ├─ Armor/
│  │  ├─ Consumables/
│  │  ├─ Placeables/
│  │  └─ Vanity/
│  ├─ NPCs/
│  │  ├─ Town/
│  │  ├─ Enemies/
│  │  ├─ Bosses/
│  │  └─ Minibosses/
│  ├─ Projectiles/
│  ├─ Buffs/
│  ├─ Tiles/
│  ├─ Walls/
│  ├─ Biomes/
│  ├─ UI/
│  └─ Music/
├─ Systems/
│  ├─ Weave/
│  ├─ Oaths/
│  ├─ Progression/
│  ├─ Events/
│  ├─ WorldGen/
│  └─ Multiplayer/
├─ Players/
├─ Configs/
├─ Assets/
│  ├─ Textures/
│  ├─ Music/
│  ├─ Sounds/
│  └─ Placeholder/
└─ Properties/
```

说明：
- 目录按功能拆分为 `Content/`、`Systems/`、`Players/`、`Configs/`、`Assets/`；
- 同类内容按类别或阶段放置，避免全部堆在一个文件夹；
- 如果某类内容后续过大，再在该类下按主题拆分。

---

## 2. 命名与 ID 规则

### 2.1 文档与设计 ID
文档使用 `snake_case` 前缀：

```text
main boss:     boss_<name>
mini/elite:    mini_<name>
item:          item_<category>_<name>
weapon:        item_weapon_<name>
armor:         item_armor_<set>_<piece>
accessory:     item_accessory_<name>
oath:          oath_<name>
sigil:         sigil_<name>
npc:           npc_<name>
buff/debuff:   buff_<name> / debuff_<name>
projectile:    proj_<name>
tile:          tile_<name>
wall:          wall_<name>
biome:         biome_<name>
structure:     structure_<name>
event:         event_<name>
quest:         quest_<name>
```

### 2.2 代码内部名
- 类名和注册名使用 `PascalCase`；
- 从文档 ID 去掉前缀并转 PascalCase：
  - `boss_mothlight_matron` → `MothlightMatron`
  - `item_weapon_hollow_blade` → `HollowBlade`
  - `oath_loom` → `OathOfTheLoom`
- 冲突时在类名中加类别前缀，但注册名保持清晰唯一。

### 2.3 显示名
- 英文显示名由英文文档/本地化给出；
- 中文显示名由中文文档/本地化给出；
- 显示名可以修改，内部注册名发布后不得随意修改；
- 所有玩家可见文字必须走本地化键。

---

## 3. 本地化规范

### 3.1 文件
- `Localization/en-US_Mods.Veilward.hjson`
- `Localization/zh-Hans_Mods.Veilward.hjson`

### 3.2 规则
- 英文是默认/回退语言，中文必须同步补齐；
- 每个内容条目至少包含：
  - `DisplayName`
  - `Tooltip`（如适用）
  - 对话/事件/UI 文本（如适用）
- 代码中不写死英文/中文文本；
- 使用 `Language.GetTextValue` / 本地化键，不直接拼接人类可读字符串；
- 缺中文时不允许默默保留英文上线，必须在 QA 清单标注；
- 中英文名字长度限制：
  - 物品英文名建议不超过 28 个字符；
  - 物品中文名建议 2～8 个汉字；
  - Tooltip 尽量 1～3 行，复杂效果分点；
  - Boss 英文名建议不超过 32 个字符；
  - Boss 中文名建议 2～8 个汉字。

### 3.3 术语表
`16_LOCALIZATION_GLOSSARY.md` 维护中英术语对照，所有文档和代码必须遵循，例如：

```text
Weave = 织线
Thread = 命丝
Woven = 织痕
Loom Tension = 织机张力
Oath = 誓约
Sigil = 符印
Veil = 帷幕
Tapestry = 命织
The Unraveler = 散线者
```

---

## 4. 内容文档写法

### 4.1 物品条目至少包含
```text
ID:
EN / CN:
Category:
Tier/Stage:
Source:
Craft/Recipe:
Stack:
Rarity:
Stats/Effects:
Tooltip:
Implementation Notes:
Status:
```

### 4.2 Boss 条目至少包含
```text
ID:
EN / CN:
Stage:
Recommended Tier:
Summon:
Arena/Biome:
HP / Damage / Defense:
Phases:
Attacks (telegraph / pattern / damage / cooldown):
Fairness Constraints:
Multiplayer Scaling:
Drops:
Music/SFX:
Lore:
Boss Checklist Order:
Status:
```

### 4.3 NPC 条目至少包含
```text
ID:
EN / CN:
Move-in Condition:
Biome/Housing:
Shop:
Dialogue Topics:
Quests/Unlocks:
Multiplayer Notes:
Status:
```

### 4.4 配方条目至少包含
```text
ID:
Result:
Ingredients:
Station:
Unlock Condition:
Alternative Recipe:
Shimmer/Decraft:
Status:
```

### 4.5 概率与生成率写法
- 掉落：`20% (1/5)`，并写期望次数；
- 保底：`每次失败 +2%，最多 10 次必掉`；
- 生成：`每 60 秒期望 X 只` 或 `权重 Y`，并写环境条件；
- 事件触发：写触发条件、冷却、重复规则。

---

## 5. 代码与架构规范

### 5.1 类职责
- `Mod` 主类保持薄，只做初始化和卸载；
- `ModItem` / `ModNPC` / `ModProjectile` 处理自身内容；
- `ModPlayer` 保存玩家状态与本地统计；
- `ModSystem` 处理全局系统、UI、存读档、事件和网络；
- `GlobalNPC` / `GlobalItem` / `GlobalProjectile` 仅在必要时使用，并在 `18_CONFIG_MULTIPLAYER_COMPAT.md` 记录原因和范围。

### 5.2 全局钩子约束
任何全局钩子必须满足：
- 只对明确标记的 Veilward 内容或玩家状态生效；
- 不无条件重写原版武器/敌人行为；
- 可配置关闭（如适用）；
- 在多人测试中验证；
- 有性能预算和注释说明。

### 5.3 世界生成约束
- 优先使用 `GenPass` 进行有限世界生成；
- 每个生成元素必须可配置禁用；
- 不在生成过程中使用不可控随机或无限循环；
- 不与常见结构生成抢关键位置；
- 小/中/大世界都必须测试。

### 5.4 存档兼容
- 发布的内部 ID 不改名；
- 世界/玩家数据带版本号；
- 旧版本数据迁移写入 `18_CONFIG_MULTIPLAYER_COMPAT.md`；
- 退出重进必须保持 Oath/Sigil、Boss 击杀、事件计数、NPC、Weft Trials 记录。

---

## 6. 资源规范

### 6.1 图片
- 使用 PNG，透明背景（如适用）；
- 像素风，避免模糊缩放和非整数缩放；
- 占位图必须标记在文件名或 `Assets/Placeholder/` 中；
- 图标建议规格：
  - 模组图标：`icon.png` 标准方块尺寸；
  - 物品图标：Terraria 标准 16×16 或合适尺寸；
  - Boss/敌人：按实际 sprite 尺寸和帧数制作；
- 最终正式资源发布前不得保留未授权或来源不明素材。

### 6.2 音乐/音效
- 当前不直接生成正式音乐；
- 占位音乐/音效必须在 `21_CREDITS_LICENSES.md` 记录来源；
- 正式音乐需原创或明确授权；
- 文件命名：`Music_<Scene>.ogg`，`Sound_<Action>.wav/ogg`（具体格式以 tModLoader 支持为准）；
- 所有音频要有触发场景和音量/循环说明。

---

## 7. 开发与提交规范

### 7.1 提交信息前缀
建议：

```text
docs: 文档/设计变更
feat: 新内容/新系统
fix: 修复
balance: 数值/平衡调整
assets: 美术/音频资源
refactor: 重构
test: 测试/验证
```

### 7.2 文档与实现顺序
1. 先在文档中创建/更新条目；
2. 再实现代码和资源；
3. 同步 `en-US` 和 `zh-Hans`；
4. 本地构建 + 测试；
5. 更新 `19_QA_ACCEPTANCE.md` 的检查结果；
6. 提交时文档、代码、资源一起提交。

### 7.3 内容完成定义（DoD）
一个内容条目完成必须满足：
- 文档有完整条目且状态不是 `TBD`；
- 代码可编译，无新增编译错误；
- 物品/NPC/Boss 可正常获得/生成/召唤/击败；
- 中英文文本齐全且无缺键；
- 资源路径正确，无占位资源遗留（除非明确标记）；
- 掉落/生成率已写入文档；
- 单人和多人基础测试通过；
- 退出重进状态保持；
- Boss 战可读、可通过、无明显卡死/坏档问题；
- 若影响进度，`04_PROGRESSION.md` 和 Boss Checklist 已更新。

---

## 8. 版本与里程碑命名

建议版本号：

```text
0.1.x  // 文档完成 + 技术骨架
0.2.x  // 核心机制原型
0.3.x  // 第一阶段内容/Boss 原型
0.5.x  // 垂直切片可玩版
0.8.x  // 内容齐全 beta
1.0.0  // 完整基础版发布
```

具体里程碑在 `20_ROADMAP_RELEASE.md` 定义。

---

## 9. 禁止事项

- 禁止复制其他模组的代码、贴图、音乐、文本或命名；
- 禁止未授权使用外部资源；
- 禁止在代码里硬编码玩家可见文本；
- 禁止发布后随意重命名内部 ID；
- 禁止无说明使用全局钩子；
- 禁止把关键装备做成极低概率唯一来源；
- 禁止把未测试数值标成 `Verified`；
- 禁止在没有文档条目的情况下直接实现系统或大批内容。
