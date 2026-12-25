# H4 — Stitchwork Colossus / 缝线巨像

```text
ID: boss_stitchwork_colossus
EN / CN: Stitchwork Colossus / 缝线巨像
阶段: Hardmode（Stage 6 后期）
推荐时点: Plantera 后
Boss Checklist: HM 第 4 位
召唤: Stitchwork Idol（在 Unwoven Depths 使用）
场地: Unwoven Depths 宽阔洞穴/开阔空腔
HP: 65,000
伤害: 接触 52；巨拳 52、震地波 36、缝线针 36、核心射线 44、修补体 14
防御: 28
击退抗性: 100%
```

> 2026-12-24 常规化方向：不依赖 Weave/Oath/Sigil；旧草案中的“锚点 Pull 拉倒 / Sever 破坏修补线”已取消，改为阶段破绽 + 常规弹幕与召唤。

## 阶段
- Phase 1（100%～55%）：巨拳砸地（1 处落点）、5 道缝线扇形弹幕、召唤修补体。
- Phase 2（55%～0%）：进入约 2.5 秒“过载破绽”窗口；巨拳变为双落点、缝线针 7 道、加入核心射线，并以更快节奏循环。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 应对 |
|---|---|---|---:|---|
| 巨拳砸地 | 落点粉尘预兆约 0.8 秒 | 巨拳从上方砸向玩家位置，落地后向左右释放震地波 | 52 / 36 | 离开落点，跳过震地波 |
| 缝线扫射 | 音效 + 粉尘约 0.7 秒 | 朝玩家扇形射出 5 道缝线针（二阶段 7 道） | 36 | 横向移动/穿缝 |
| 核心射线 | 胸口发光 + 音效约 0.9 秒 | 锁定方向后连续射出高速核心射线 | 44 | 侧移离开射线路径 |
| 修补体召唤 | 音效 + 粉尘约 0.6 秒 | 召唤 2 只修补体，同屏上限 4（多人最多 6） | 14（接触） | 优先清理/穿透 |
| 过载破绽 | 阶段转换音效 + 粉尘，约 2.5 秒不攻击 | 原地停顿，可集中输出 | — | 集中输出窗口 |

## 公平性约束
- 巨拳落点、核心射线方向、缝线扫射均有粉尘/音效前摇；
- Boss 本体始终可见且可被任何武器命中，无永久无敌/锁血或特殊系统门槛；
- 修补体同屏有上限，Boss 死亡时一并清除；
- 二阶段破绽对任何构筑开放，不要求特定武器或系统。

## 多人缩放
- 沿用 tModLoader 多人生命缩放 + 标准多人系数；
- 修补体上限随玩家人数提升（基础 4，最多 6）；巨拳双落点错开 90 像素避免完全重叠；
- Boss、弹幕与修补体由服务器权威生成与同步；召唤物 `Stitchwork Idol` 使用独立多人召唤包 `PacketSpawnStitchworkColossus`。

## 掉落
- 必掉：`Colossus Stitch / 巨像缝线` ×4（Normal）/ ×6（Expert/Master），多人每多 1 名玩家额外 +1（最多 +4）；
- 武器（主材料合成，秘银砧）：
  - `Colossus Needle` 巨像缝针（近战，沉重慢速，挥击射出穿透针芒）
  - `Stitchwork Cannon` 缝线炮（远程，重型穿透缝线炮弹）
  - `Stitchwork Sigil Staff` 缝线符杖（魔法，光标处延迟引爆范围法阵）
  - `Stitched Guardian Staff` 缝卫法杖（召唤缝卫）
  - `Colossus Anchor` 巨像锚线（远程，穿透并返回，命中减速）
- 饰品：`Colossus Carapace` 巨像甲壳（防御 +8，伤害减免 +5%）；
- 召唤物配方：`Choir Shard ×1 + Frayed Silk ×8 + Spoolstone ×5`（秘银砧）；
- 首次击败触发状态提示并记录世界进度 `DownedStitchworkColossus`；
- 奖杯 `Stitchwork Colossus Trophy`（10%）与面具 `Stitchwork Colossus Mask`（约 14.29%/1/7）已实现；Boss Checklist 收藏品已绑定。

## 音乐 / 音效 / Lore
- 音乐：当前使用原版 Boss3 占位；正式版替换为 Fraying Onward 重击版；
- 音效：巨拳落地、缝线拉紧、核心过载；
- Lore：织工匠为修补世界裂口造出的巨像，如今只能拆解一切。

## 实现备注
- 当前原型为单实体 Boss + 独立修补体 NPC，未使用场地锚点交互；
- 状态：已实现原型（待平衡与正式美术）；Boss Checklist 已注册。
