# H1 — Spindle Wraith / 纺锤幽影

```text
ID: boss_spindle_wraith
EN / CN: Spindle Wraith / 纺锤幽影
阶段: Hardmode（Stage 4 早期）
推荐时点: Wall of Flesh 后
Boss Checklist: HM 第 1 位
召唤: Wraith Spindle（Unwoven Depths 使用）
场地: Unwoven Depths 一层，3 个织线节点
HP: 18,000
伤害: 接触 42；弹幕 30～42
防御: 15
击退抗性: 100%
```

## 阶段
- Phase 1：100%～50%；瞬移、纺锤飞弹、残影。
- Phase 2：50%～0%；幽影分身、交叉斩、命丝追踪。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 瞬移斩 | 残影聚集 0.6 秒 | 传送到玩家侧后方斩击 | 42 | 5 秒 | 看残影反方向移动 |
| 纺锤飞弹 | 纺锤旋转 0.7 秒 | 3 枚扇形追踪纺锤 | 30 | 4 秒 | 横向绕开 |
| 分身交叉 | 分身出现 + 丝线 | 2 个残影交叉冲锋 | 36 | 8 秒 | 站中线/跳开 |
| 幽影追踪 | 身体变透明 | 命丝锁定 3 秒后爆炸 | 32 | 9 秒 | 用节点/地形切断 |
| 真身暴露 | 织线标记亮起 | 命中真身打断瞬移 | — | 节点互动 | 命丝标记真身 |

## 公平性约束
- 瞬移落点提前显示残影；分身不重叠同时伤害；
- 真身始终可被非 Weave 伤害命中；不给永久隐身；
- 同屏残影 ≤ 4。

## Weave 交互
- 命丝可标记真身，Pull 拉回并打断瞬移；
- 非 Weave 构筑可通过观察残影/输出击杀。

## 多人缩放
- 标准多人 HP 缩放；分身每玩家最多 +1（≤5）；瞬移目标选择有 0.5 秒预警。

## 掉落
- 必掉：`Spindle Wraith Core` ×4 / ×6（宝藏袋 +2）；
- 武器：`Wraith Spindleblade`、`Spindle Wraith Bow`、`Spindle Wraith Staff`、`Spindle Wisp Staff`、`Wraith Thread`；
- 饰品：`Wraith's Tension`；护甲材料：`Spindle Wraith Armor`；
- 解锁：`Oath Slot 2`、Spindlewright；
- 奖杯 10%，面具 14.29%。

## 音乐 / 音效 / Lore
- 音乐：Fraying Onward；
- 音效：纺锤旋转、幽影传送、丝线收紧；
- Lore：被卷曲命丝困住的旧织工匠灵魂。

## 实现备注
- 节点状态、分身、真身标记需服务器同步；
- 状态：Draft。
