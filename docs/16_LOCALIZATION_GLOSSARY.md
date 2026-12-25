# Veilward 中英术语表与本地化规范

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

> 状态：v0.1 工作术语表。后续新增内容必须同步更新本文件。

---

## 1. 本地化文件

```text
Localization/en-US_Mods.Veilward.hjson
Localization/zh-Hans_Mods.Veilward.hjson
```

规则：
- 英文为默认/回退语言；
- 中文必须同步更新；
- 所有玩家可见文本都走本地化键，不硬编码；
- 缺键/缺翻译在构建和 QA 中检查；
- 不在代码中拼接人类可读文本（使用格式化占位符）。

---

## 2. 本地化键规范

基本结构：

```text
Mods.Veilward.<Category>.<ContentKey>.<Field>
```

示例：

```text
Mods.Veilward.Items.MothlightBlade.DisplayName
Mods.Veilward.Items.MothlightBlade.Tooltip
Mods.Veilward.NPCs.MothlightMatron.DisplayName
Mods.Veilward.NPCS.TheWeaver.Dialogue.Greeting
Mods.Veilward.Buffs.Woven.DisplayName
Mods.Veilward.Buffs.Woven.Description
Mods.Veilward.UI.WeaveMeter
Mods.Veilward.Config.ShowWeaveMeter
```

---

## 3. 核心术语

| 英文 | 中文 | 说明 |
|---|---|---|
| Veil | 帷幕 | 现实与未织之域的边界 |
| Tapestry | 命织 | 现实织锦 |
| Great Loom | 大织机 | 编织现实的装置 |
| Loom Sanctum | 织机圣所 | 世界核心结构 |
| The Tapestry | 命织天幕 | Post-ML 区域 |
| The Unwoven | 未织之域 | 未成形区域/概念 |
| The Frayed | 散线造物 | 被散线侵蚀的敌人 |
| The Unraveler | 散线者 | 终局 Boss |
| Veilwarden | 守幕人 | 维护帷幕的人 |
| Weaver | 织命者/织者 | 使用织线的人；NPC 名 The Weaver = 织者 |
| Fate-Thread | 命丝 | 世界基本线 |
| Weave | 织线 | 核心机制 |
| Woven | 织痕 | 敌人身上标记/状态 |
| Loom Tension | 织机张力 | 玩家资源 |
| Pull | 拉紧 | Weave 动作 |
| Sever | 切断 | Weave 动作 |
| Unravel | 散线 | 断裂/揭开状态 |
| Oath | 誓约 | 构筑系统 |
| Sigil | 符印 | 构筑系统 |
| Loom Altar | 织机祭坛 | 切换 Oath/Sigil |
| Weft Trials | 纬线试炼 | 可重复挑战 |
| Mothfall | 蛾落之夜 | 事件 |
| Silkstorm | 丝暴 | 事件 |
| Unraveling Tide | 散线潮汐 | 事件 |
| Loomquake | 织机震荡 | 事件 |
| Weft | 纬线 | 织造术语/资源 |
| Warp | 经线 | 织造术语/资源 |
| Mothkin | 蛾裔 | 飞蛾族群 |
| Loomwright | 织工匠 | 古代族群 |
| Fray | 散线/磨损 | 状态/材料命名 |

---

## 4. Boss / 精英 / NPC / 区域官方工作译名

### 4.1 区域
| 英文 | 中文 |
|---|---|
| Gossamer Reach | 游丝原 |
| Unwoven Depths | 散织深境 |
| The Tapestry | 命织天幕 |
| Loom Sanctum | 织机圣所 |
| The Great Loom | 大织机 |

### 4.2 主线 Boss（16）
| 英文 | 中文 |
|---|---|
| Mothlight Matron | 蛾光之母 |
| The Needlefang | 针牙 |
| Loomwarden | 织机守望者 |
| The Unraveling Hand | 散线之手 |
| Spindle Wraith | 纺锤幽影 |
| The Spoolwyrm | 线轴蠕蛇 |
| The Frayed Choir | 散线唱诗班 |
| Stitchwork Colossus | 缝线巨像 |
| The Unraveling Herald | 散线先驱 |
| Loomguard Ascendant | 升格织机守卫 |
| Mothqueen Ascendant | 升格蛾后 |
| The Spindle of Stars | 星纺锤 |
| The Frayed Oracle | 散线先知 |
| Echo of the Unraveler | 散线者回声 |
| The Unwoven King | 未织之王 |
| The Unraveler, End of the Tapestry | 散线者·织末 |

### 4.3 Mini-boss / 精英（6）
| 英文 | 中文 |
|---|---|
| Gossamer Stalker | 游丝猎行者 |
| Spool Mimic | 线轴拟怪 |
| Stitchbound Knight | 缚线骑士 |
| Needlewing Matriarch | 针翼主母 |
| Frayed Echo | 散线残响 |
| Loomguard Prime | 织机守卫原型 |

### 4.4 城镇 NPC（5）
| 英文 | 中文 |
|---|---|
| The Weaver | 织者 |
| Mothkeeper | 守蛾人 |
| Spindlewright | 纺锤匠 |
| The Archivist | 记线人 |
| The Returned | 归线者 |

### 4.5 事件/挑战
| 英文 | 中文 |
|---|---|
| Mothfall | 蛾落之夜 |
| Silkstorm | 丝暴 |
| The Unraveling Tide | 散线潮汐 |
| Loomquake | 织机震荡 |
| Weft Trials | 纬线试炼 |

### 4.6 Oath（12）
| 英文 | 中文 |
|---|---|
| Oath of the Loom | 织机誓约 |
| Oath of the Moth | 飞蛾誓约 |
| Oath of the Spindle | 纺锤誓约 |
| Oath of the Warden | 守望誓约 |
| Oath of the Unraveler | 散线誓约 |
| Oath of the Mothkeeper | 守蛾誓约 |
| Oath of the Weaver | 织命誓约 |
| Oath of the Frayed | 散线之誓 |
| Oath of the Needle | 针誓约 |
| Oath of the Warp | 经线誓约 |
| Oath of the Weft | 纬线誓约 |
| Oath of the Last Thread | 终线誓约 |

### 4.7 Sigil（20）
| 英文 | 中文 |
|---|---|
| Sigil of Gossamer | 游丝符印 |
| Sigil of the Needle | 针符印 |
| Sigil of the Cocoon | 茧符印 |
| Sigil of Loomstep | 织步符印 |
| Sigil of the Spindle | 纺锤符印 |
| Sigil of the Frayed | 散线符印 |
| Sigil of the Choir | 唱诗符印 |
| Sigil of Stitching | 缝线符印 |
| Sigil of the Herald | 先驱符印 |
| Sigil of the Spool | 线轴符印 |
| Sigil of the Warden | 守望符印 |
| Sigil of the Ascendant | 升格符印 |
| Sigil of the Mothqueen | 蛾后符印 |
| Sigil of Starweft | 星纬符印 |
| Sigil of the Oracle | 先知符印 |
| Sigil of the Echo | 残响符印 |
| Sigil of the Unwoven | 未织符印 |
| Sigil of the Tapestry | 命织符印 |
| Sigil of Trials | 试炼符印 |
| Sigil of the Last Thread | 终线符印 |

---

## 5. 关键材料译名

| 英文 | 中文 |
|---|---|
| Gossamer Silk | 游丝 |
| Moth Amber | 蛾珀 |
| Veilbloom | 幕花 |
| Mothwood | 蛾木 |
| Frayed Silk | 散丝 |
| Spoolstone | 线轴石 |
| Unraveled Crystal | 散线晶 |
| Tapestry Thread | 命织丝 |
| Star Weft | 星纬 |
| Loom Core | 织机核心 |
| Mothlight Dust | 蛾光粉 |
| Needle Fang | 针牙 |
| Warden's Weft | 守望纬线 |
| Unraveled Knot | 散线结 |

---

## 6. 翻译风格

- 英文：简洁、偏奇幻但易读；避免过于晦涩的古英语；
- 中文：优先意译，保留织造/飞蛾/命运意象；2～8 字为主；
- Boss 名可带身份副标题（例如：`散线者·织末`），但避免过长；
- 不照搬 Calamity/Thorium 等模组已有译名；
- 同一术语在物品、对话、UI、Boss、事件中必须一致；
- Tooltip 先写核心效果，再写代价/条件；复杂效果用换行分点。

---

## 7. 本地化 QA

- 构建后检查缺失键；
- 中英文长度溢出测试（物品名/Tooltip/UI/商店）；
- Boss 对话/事件文本语法检查；
- 所有新内容提交必须同时带 `en-US` 和 `zh-Hans`；
- 最终发布前通读一次全部文本，统一术语。
