# PM3 — The Spindle of Stars / 星纺锤

```text
ID: boss_spindle_of_stars
EN / CN: The Spindle of Stars / 星纺锤
阶段: Post-Moon Lord（Stage 8 中期）
推荐时点: 击败 PM2 后
Boss Checklist: Post-ML 第 3 位
召唤: Star Spindle Key（The Tapestry 使用）
场地: The Tapestry 星织台，4 个星图节点
HP: 380,000
伤害: 接触 95；弹幕 65～95
防御: 50
击退抗性: 100%
```

## 阶段
- Phase 1：100%～65%；旋转星束与星丝轨道。
- Phase 2：65%～30%；星图连线、追踪星点、核心暴露。
- Phase 3：30%～0%；超载旋转、星图收束。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 旋转星束 | 纺锤加速旋转 0.9 秒 | 4 臂旋转激光 | 75 | 持续 5 秒/9 秒循环 | 绕圈保持间隙 |
| 星丝轨道 | 星丝亮起 | 2 条轨道移动弹幕 | 65 | 6 秒 | 穿轨道间空隙 |
| 追踪星点 | 星图闪烁 0.7 秒 | 4 枚追踪星点 | 60 | 5.5 秒 | 绕大圈/切节点 |
| 星图连线 | 节点按顺序亮起 | 按顺序连接节点可打断旋转 | — | 每 12 秒 | Weave 或躲避到窗口结束 |
| 星图收束 | 全场节点亮起 1.2 秒 | 向中心收束的星线 | 95 | Phase 3 每 15 秒 | 站在安全扇区 |

## 公平性约束
- 旋转激光方向/速度可见，定期反向有 1 秒预警；
- 星图收束安全区清晰；非 Weave 可正常躲避并输出；
- 不出现追踪星点同时与旋转激光封死全部路线。

## Weave 交互
- 按星图顺序连接节点可打断旋转并延长输出窗口；
- 非 Weave 可通过常规移动躲避。

## 多人缩放
- 标准 HP 缩放；追踪星点数量最多 +2；旋转激光不变。

## 掉落
- 必掉：`Star Spindle Core` ×4 / ×6（宝藏袋 +2）；
- 武器：`Starspindle Blade`、`Starweft Bow`、`Starspindle Staff`、`Starling Staff`、`Star Thread`；
- 饰品：`Starspindle Charm`；护甲材料：`Starweave Armor`；
- 解锁：`Loomquake`；
- 奖杯 10%，面具 14.29%。

## 音乐 / 音效 / Lore
- 音乐：The Tapestry Unravels 星织版；
- 音效：纺锤旋转、星丝嗡鸣、星图激活；
- Lore：以大织机零件铸成的星体纺锤，仍在抽取命织天幕的线。

## 实现备注
- 旋转激光/节点状态多人同步；安全区提示清晰；
- 状态：Draft。
