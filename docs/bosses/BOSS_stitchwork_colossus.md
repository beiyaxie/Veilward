# H4 — Stitchwork Colossus / 缝线巨像

```text
ID: boss_stitchwork_colossus
EN / CN: Stitchwork Colossus / 缝线巨像
阶段: Hardmode（Stage 6 后期）
推荐时点: Plantera 后
Boss Checklist: HM 第 4 位
召唤: Stitchwork Idol（Unwoven Depths 大厅使用）
场地: Unwoven Depths 深处大厅，2 个场地锚点
HP: 65,000
伤害: 接触 52；弹幕 36～52
防御: 28
击退抗性: 100%
```

## 阶段
- Phase 1：100%～55%；站立构装体、巨拳、缝线扫射。
- Phase 2：55%～0%；被拉倒后核心暴露，修补体与过载攻击。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 巨拳砸地 | 拳头高举 0.8 秒 | 前方/落点砸击 + 震波 | 52 | 5 秒 | 离开落点/跳震波 |
| 缝线扫射 | 肩部线轴转动 0.7 秒 | 横向缝线弹幕 | 36 | 4.5 秒 | 跳/穿间隙 |
| 核心射线 | 胸口核心发光 0.9 秒 | 直线持续射线 | 44 | 8 秒 | 绕到背后/侧移 |
| 修补体召唤 | 身体抖动 0.6 秒 | 召唤 2 个修补体 | 14 | 14 秒 | 优先击杀 |
| 锚点拉倒 | 锚点亮起 | Pull 锚点使巨像倒地破防 6 秒 | — | 节点互动 | 破防期间输出核心 |

## 公平性约束
- 砸地/射线有明确前摇与落点/方向提示；
- 不永久无敌，不限制非 Weave 玩家破防；修补体上限 4；
- 倒地后仅暴露核心，不给额外无法躲避弹幕。

## Weave 交互
- 连接场地锚点 `Pull` 可拉倒巨像；`Sever` 破坏修补线；
- 非 Weave 可通过常规输出/等待机制破防。

## 多人缩放
- 标准 HP 缩放；修补体每玩家 +1（最多 6）；巨拳可多目标但同一落点不叠加。

## 掉落
- 必掉：`Colossus Stitch` ×4 / ×6（宝藏袋 +2）；
- 武器：`Colossus Needle`、`Stitchwork Cannon`、`Stitchwork Sigil Staff`、`Stitched Guardian Staff`、`Colossus Anchor`；
- 饰品：`Colossus Carapace`；
- 解锁：Unwoven Depths 深层、终局 Sigil 配方；
- 奖杯 10%，面具 14.29%。

## 音乐 / 音效 / Lore
- 音乐：Fraying Onward 重击版；
- 音效：巨拳落地、缝线拉紧、核心过载；
- Lore：织工匠为修补世界裂口造出的巨像，如今只能拆解一切。

## 实现备注
- 大型 sprite/碰撞需性能测试；锚点/倒地状态需同步；
- 状态：Draft。
