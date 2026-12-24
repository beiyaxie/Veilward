# PM1 — Loomguard Ascendant / 升格织机守卫

```text
ID: boss_loomguard_ascendant
EN / CN: Loomguard Ascendant / 升格织机守卫
阶段: Post-Moon Lord（Stage 7 起点）
推荐时点: Moon Lord 后、H5 已击败
Boss Checklist: Post-ML 第 1 位
召唤: Ascendant Sigil（Great Loom 入口使用）
场地: The Great Loom 入口平台，4 个织线节点
HP: 200,000
伤害: 接触 85；弹幕 55～85
防御: 40
击退抗性: 100%
```

## 阶段
- Phase 1：100%～65%；护盾节点与漩涡弹幕。
- Phase 2：65%～30%；核心暴露，节点激光/冲撞。
- Phase 3：30%～0%；升格超载，场地缩放与全屏扫射。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 漩涡弹幕 | 手臂展开 0.8 秒 | 旋转双漩涡 | 60 | 5 秒 | 顺/逆时针绕行 |
| 节点激光 | 节点亮起 0.9 秒 | 4 条节点激光 | 70 | 7 秒 | 离开连线 |
| 升格冲撞 | 身体发光 0.8 秒 | 高速冲撞 | 85 | 8 秒 | 侧移/平台 |
| 护盾节点 | 节点连接护盾 | Pull 拉断/切断破盾 | — | 每阶段 1 次 | Weave 或常规输出破盾 |
| 全屏扫射 | 核心过载 1.2 秒 | 旋转扇形弹幕 | 65 | Phase 3 每 14 秒 | 找安全扇形缺口 |

## 公平性约束
- 所有节点/冲撞/扫射均有清晰预警；全屏扫射保留安全缺口；
- 护盾可被非 Weave 常规伤害打破，不设硬性 Weave 门槛；
- 同屏节点 ≤ 4。

## Weave 交互
- 连接节点 `Pull` 可拉断护盾；`Sever` 使核心过载 5 秒；
- 非 Weave 可通过持续输出破盾。

## 多人缩放
- 标准 HP 缩放；弹幕密度仅 +10%/额外玩家（上限 +30%）；节点数量不变。

## 掉落
- 必掉：`Ascendant Loomcore` ×4 / ×6（宝藏袋 +2）；
- 武器：`Ascendant Loomblade`、`Loomguard Repeater`、`Ascendant Warp Staff`、`Loomguard Sentinel Staff`、`Ascendant Thread`；
- 饰品：`Loomguard Crest`；护甲材料：`Loomguard Ascendant Armor`；
- 解锁：`Weft Trials`、The Tapestry 探索；
- 奖杯 10%，面具 14.29%。

## 音乐 / 音效 / Lore
- 音乐：The Tapestry Unravels；
- 音效：机械启动、护盾碎裂、核心过载；
- Lore：大织机最后的守门构装体，被升格命令唤醒。

## 实现备注
- 战斗场地锁定与退出处理；节点/阶段状态多人同步；
- 状态：Draft。
