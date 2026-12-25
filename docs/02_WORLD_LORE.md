# Veilward 世界观：织命之幕

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

## 1. 核心设定

宇宙并非自然形成，而是被一台被称为 **大织机（The Great Loom）** 的古老装置编织出来的。

- 现实世界是一幅巨大的 **命织（The Tapestry）**；
- 命织由无数 **命丝（Fate-Thread）** 构成；
- 现实与未成形的 “未织之域（The Unwoven）” 之间有一层边界，称为 **帷幕（The Veil）**；
- 维系帷幕的人被称为 **守幕人（Veilwardens）**，模组名 `Veilward` 由此而来；
- 命丝不是抽象概念，它在世界里表现为光丝、丝线、飞蛾、织机零件和记忆碎片。

## 2. 当前危机：散线之灾（The Unraveling）

大织机正在失去平衡，命织出现多处断裂：

- 一些命丝从现实中脱落，形成 **散线（Frayed Threads）**；
- 被散线侵蚀的生物变成 **散线造物（The Frayed）**；
- 部分守幕人认为应当修复织机，另一些认为命运本身是牢笼，应当让一切散线；
- 玩家在旅途中被卷入这场冲突，拿起武器与织机造物抗争，逐渐成为新的守幕人 / 织命者。

核心冲突不是简单的“打败邪恶”，而是：

> 命运应当被修复、守护、改写，还是被彻底拆解？

这个问题不会通过大段说教呈现，而是通过 Boss、NPC、Lore、世界状态和事件让玩家体验。

---

## 3. 关键术语

| 中文 | 英文 | 内部 ID 前缀/示例 | 说明 |
|---|---|---|---|
| 帷幕 | The Veil | `veil` | 现实与未织之域的边界 |
| 命织 | The Tapestry | `tapestry` | 由命丝编织出的现实 |
| 大织机 | The Great Loom | `great_loom` | 编织现实的古老装置 |
| 命丝 | Fate-Thread | `thread` | 世界的基本命运线 |
| 织机张力 | Loom Tension | `tension` | 已取消的历史概念，不再作为游戏机制实现 |
| 织痕 | Woven Mark | `woven` | 已取消的历史概念，不再作为游戏机制实现 |
| 散线 | Unravel / Fray | `unravel` | 命丝断裂或被拆解的状态 |
| 散线造物 | The Frayed | `frayed_` | 被散线侵蚀的敌人 |
| 散线者 | The Unraveler | `boss_unraveler` | 终局 Boss / 散线意志的化身 |
| 守幕人 | Veilwarden | `warden` | 维护帷幕的人 |
| 织命者 | Weaver | `weaver` | 能主动操纵命丝的人 |
| 蛾裔 | Mothkin | `mothkin` | 与命丝共生的飞蛾族群 |
| 经与纬 | Warp & Weft | `warp` / `weft` | 织造的经线/纬线，用于命名装备与机制 |
| 织机圣所 | Loom Sanctum | `loom_sanctum` | 世界中的古代织机结构 |
| 散线潮汐 | Unraveling Tide | `unraveling_tide` | Hardmode 散线事件 |

---

## 4. 主要区域与结构

v1.0 包含 **3 个主要生物群落 + 1 个核心结构**，以及终局区域 `The Great Loom`。

### 4.1 Gossamer Reach / 游丝原

- **类型**：Pre-Hardmode 地表小型群落；
- **位置**：地表，通常在森林/草地中形成一片银白色丝线区域；
- **视觉**：银色草地、垂挂的丝线、蛾木（Mothwood）、半透明茧、漂浮的微光孢子；
- **生态**：飞蛾、丝线蜘蛛、游丝精灵、织巢鸟；
- **资源**：Gossamer Silk / 游丝、Moth Amber / 蛾珀、Veilbloom / 幕花；
- **关联 Boss**：Mothlight Matron、The Needlefang（附近地下）、Mothqueen Ascendant（后期）；
- **关联 NPC**：Mothkeeper；
- **世界生成**：新世界创建时生成 1～2 片；不向其他群落蔓延；可通过配置禁用或降低尺寸。

### 4.2 Unwoven Depths / 散织深境

- **类型**：Hardmode 地下/洞穴群落；
- **位置**：洞穴层，生成一片被散线侵蚀的裂隙区域；
- **视觉**：断裂的丝线、悬空线轴、散线水晶、灰白/靛蓝岩层、破损织机残骸；
- **生态**：散线造物、线轴蠕虫、针翼生物、缝合怪；
- **资源**：Frayed Silk / 散丝、Spoolstone / 线轴石、Unraveled Crystal / 散线晶；
- **关联 Boss**：Spindle Wraith、The Spoolwyrm、Frayed Choir、Stitchwork Colossus、The Unraveling Herald；
- **世界生成**：新世界创建时生成休眠核心区域，进入 Hardmode 后激活；可配置禁用/缩小；避免覆盖岩浆池和大型洞穴核心结构。

### 4.3 The Tapestry / 命织天幕

- **类型**：Post-Moon Lord 高空/异空间区域；
- **入口**：通过 Loom Sanctum 深处的 Great Loom 传送门进入；
- **视觉**：漂浮的织锦岛屿、经纬线海洋、飞舞的纸蛾、星辉般的丝线、破碎的星辰织机；
- **生态**：高阶散线造物、织机守卫、命丝幽灵、星蛾；
- **资源**：Tapestry Thread / 命织丝、Star Weft / 星纬、Loom Core / 织机核心；
- **关联 Boss**：Post-Moon Lord 7 个主线 Boss；
- **实现备注**：v1.0 不强制使用 Subworld Library；优先考虑预生成结构/专用竞技场/通过传送门进入的独立区域；具体实现在 `12_WORLDGEN.md` 决定。

### 4.4 Loom Sanctum / 织机圣所

- **类型**：全球生成的核心古代结构；
- **位置**：洞穴层或地下纺锤形遗迹，可由地表裂口/地下通道发现；
- **功能（当前实现）**：
  - 提供 Lore 与宝箱；
  - `Loom Altar / 织机祭坛`：在附近使用织机印记、先驱信物、升格印记等召唤 Boss；
  - 提供织机相关合成与探索提示；
  - 击败 H5 与月之主后，右键祭坛传送到 The Tapestry / Great Loom Core；
  - 包含守卫 Boss `Loomwarden` 和 Mini-boss / 精英遭遇；
- **世界生成**：每世界 1 座；可配置禁用或只保留部分功能；必须避免与常见模组地下结构冲突。

### 4.5 The Great Loom / 大织机

- **类型**：终局区域 / 最终 Boss 竞技场；
- **入口**：Loom Sanctum 深处，Post-Moon Lord 解锁；
- **视觉**：巨大织机核心、悬挂的命织、无数断线、中央纺锤；
- **功能**：Post-ML 高阶内容、最终 Boss `The Unraveler`、`Weft Trials` 可重复挑战；
- **实现备注**：作为 The Tapestry 或 Loom Sanctum 的一部分实现，不单独算作第 5 个群落。

---

## 5. 阵营与角色

### 守幕人（Veilwardens）
- 古代维护帷幕的组织；
- 多数已消失或堕落；
- 部分 Boss 是失控/堕落的守幕人；
- 玩家被承认为新一代守幕人。

### 蛾裔（Mothkin）
- 与命丝共生的飞蛾族群；
- 不是单一善恶阵营，有的守护织机，有的被散线侵蚀；
- 视觉符号：蛾翅、复眼、鳞粉、丝茧、灯笼。

### 散线造物（The Frayed）
- 被散线侵蚀的生物和构装体；
- 大多敌对，但本质是失去命运线的受害者；
- 构成 Pre-HM 后期和 Hardmode 主要敌人。

### 织工匠（Loomwrights）
- 古代制作织机和命丝工具的族群；
- 留下 Loom Sanctum、线轴、纺锤和大量 Lore；
- 部分构装体仍在执行旧命令。

### 散线者（The Unraveler）
- 终局核心存在；
- 可能是第一个主动切断自己命运线的守幕人，也可能是大织机的失控意志；
- 其追随者认为“散线”是自由，而守幕人认为这是毁灭；
- 具体背景在 `14_EVENTS_QUESTS.md` 和 `08_BOSSES.md` 进一步展开。

---

## 6. 故事推进

### 开局：发现散线
- 玩家在 Gossamer Reach 发现脱落的命丝；
- 遇到 `The Weaver` / `Mothkeeper`；
- 击败 Mothlight Matron，第一次接触蛾裔与织命装备；
- 进入 Loom Sanctum，了解守幕人历史。

### Pre-Hardmode：织机回应
- 击败 Needlefang、Loomwarden；
- 发现散线之灾不只在 Gossamer Reach；
- 在 Loom Sanctum 击败守卫并了解守幕人历史；
- 面对 The Unraveling Hand，初次接触真正的散线意志。

### Hardmode：散织深境
- Unwoven Depths 激活；
- 守幕人分裂，部分守幕人选择散线；
- 织机守卫、散线唱诗班、缝线巨像等 Boss 出现；
- 通过事件 The Unraveling Tide 了解散线潮汐的扩大；
- 击败 The Unraveling Herald，为 Moon Lord 之后的真相做准备。

### Post-Moon Lord：命织天幕
- Moon Lord 之后，Loom Sanctum 深处 Great Loom 传送门开启；
- 进入 The Tapestry；
- 面对升格守卫、蛾后、星纺锤、散线先知；
- 遇到 Echo of the Unraveler 和归线者；
- 击败 Unwoven King；
- 最终在 The Great Loom 核心面对 The Unraveler。

### 结局之后
- 解锁 `Weft Trials` 可重复挑战；
- 部分 NPC 对话更新；
- 获得终局 Lore 物品、制作材料与收藏品；
- 世界进入“重织”状态（视觉/状态变化，不做不可逆破坏）。

---

## 7. 视觉方向

### 配色
- 主色：靛蓝（Indigo）、象牙白（Ivory）、暗金（Antique Gold）、绯红（Crimson）；
- 辅色：冷青（Teal）、微光紫（Violet Glow）；
- 散线侵蚀：断裂的白金丝线渐变到暗红/暗紫；
- 警告色：亮金与冷青，用于前摇和可交互节点。

### 视觉母题
- 丝线、经纬、纺锤、线轴、针、织机齿轮；
- 飞蛾翅膀、复眼、鳞粉、茧；
- 镜子、记忆碎片、旧织锦、被剪断的线头；
- 不要过度使用“纯星空/纯宇宙”意象，保持“织造”与“命运”的独特识别度。

### 可读性规则
- 敌方弹幕主色与玩家/友方颜色明确区分；
- 重要攻击前摇使用统一形状/闪光/音效；
- 织线显示为细、清晰的高对比线，可配置降低透明度或关闭；
- Boss 阶段转换时使用全屏短促但不过度遮挡的演出。

---

## 8. 音乐与音效方向

当前不能直接生成音乐，v1.0 先定义需求，后续使用原版占位或授权资源。

### 音乐主题
- **Gossamer Reach**：轻柔弦乐、玻璃琴、音乐盒，带一点不安的颤音；
- **Loom Sanctum**：低频织机节奏、竖琴、合唱长音；
- **Unwoven Depths**：断裂节拍、失真弦乐、低压环境音；
- **The Tapestry**：宏大弦乐 + 电子脉冲 + 空灵女声/合唱；
- **Boss 战**：
  - Pre-HM：轻快但紧张的交响/弦乐；
  - Hardmode：织机节奏 + 强打击乐；
  - Post-ML：完整管弦 + 电子/合唱，融合主题旋律。

### 音效需求
- 织线连接/拉紧/切断各有独立音效；
- Oath 切换、Sigil 触发有清晰反馈；
- Boss 前摇、阶段转换、弹幕发射、死亡均有独特音效；
- 音效不刺耳、不长期重复、不压过音乐。

具体清单在 `15_UI_AUDIO_VISUAL.md` 中定义。

---

## 9. 命名规范

### 英文
- 使用清晰、可读、易记的奇幻/织造词汇；
- 避免直接使用 Calamity/Thorium/Spirit/Redemption 等已有 Boss/物品名称；
- 避免过度通用的 “Ancient/Shadow/Dark/Chaos” 前缀堆叠；
- 内部 ID 使用 `snake_case`（文档）/ `PascalCase`（代码注册名）。

### 中文
- 2～6 个汉字为主，必要时可长一些；
- 保留织造、飞蛾、丝线、命运意象；
- 音译与意译结合，优先意译；
- 不在中文名中直接照搬其他模组译名。

---

## 10. 待后续文档确认的 Lore 细节

以下内容在 `02_WORLD_LORE.md` 中只做框架，具体细节在对应文档中确定：

- [ ] The Unraveler 的真实身份与最终台词；
- [ ] 5 个 NPC 的个人背景与对话；
- [ ] 16 个主线 Boss 的完整背景文本；
- [ ] 5 个事件的剧情触发；
- [ ] Loom Sanctum 的具体房间布局；
- [ ] The Tapestry 的实现方式（独立区域/传送门竞技场/预生成结构）；
- [ ] 各区域的详细物产与敌人生态；
- [ ] 终局后世界状态变化。
