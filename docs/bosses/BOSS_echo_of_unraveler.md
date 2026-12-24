# PM5 — Echo of the Unraveler / 散线者回声

```text
ID: boss_echo_of_unraveler
EN / CN: Echo of the Unraveler / 散线者回声
阶段: Post-Moon Lord（Stage 9 后期）
推荐时点: 击败 PM4 后
Boss Checklist: Post-ML 第 5 位
召唤: Echo Chime（The Great Loom 回廊使用）
场地: The Great Loom 回廊
HP: 620,000
伤害: 接触 105；弹幕 75～105
防御: 60
击退抗性: 100%
```

## 阶段
- Phase 1：100%～55%；记录玩家动作并回响。
- Phase 2：55%～0%；残影协同、延迟爆炸、空间收缩。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 动作回响 | 残影出现 0.9 秒 | 延迟复现玩家最近攻击/位移 | 85 | 6 秒 | 改变走位/不要停在残影轨迹 |
| 回响齐射 | 背光凝聚 0.8 秒 | 复制上一轮弹幕方向 | 75 | 5 秒 | 提前换方向 |
| 残影交叉 | 两侧残影亮起 | 交叉冲锋 | 90 | 7 秒 | 站中间/跳起 |
| 延迟爆炸 | 地面留下 X 形线 | 2 秒后爆炸 | 95 | 8 秒 | 离开标记或切断 |
| 空间收缩 | 场地边缘收束 1.0 秒 | 可活动区缩小，再恢复 | 70 | Phase 2 每 15 秒 | 移向中心安全区 |

## 公平性约束
- 回响复现也有清晰前摇/颜色区别；
- 空间收缩提供安全区/倒计时提示；同屏残影 ≤ 4；
- 非 Weave 可通过换位/走位处理。

## Weave 交互
- 识别并切断残响线可提前消除延迟攻击；
- 非 Weave 可通过观察地面 Xi 线与倒计时躲避。

## 多人缩放
- 标准 HP 缩放；残影每玩家 +1（最多 6），延迟爆炸独立显示，不同时叠在同一位置。

## 掉落
- 必掉：`Echoing Fray` ×4 / ×6（宝藏袋额外 +2）；
- 武器：`Echoing Severance`、`Echoing Volley`、`Echoing Thread Staff`、`Echoing Summons`、`Echoing Weft`；
- 饰品：`Echoing Heart`；
- 解锁：`The Returned` NPC、终局 Oath 线索；
- 奖杯 10%，面具 14.29%。

## 音乐 / 音效 / Lore
- 音乐：The Tapestry Unravels 回响版；
- 音效：反向播放片段、残响铃音、空间收缩；
- Lore：散线者留在大织机中的回音，已经开始拥有自己的意志。

## 实现备注
- 回响记录逻辑限制历史长度和同步频率，防性能问题；
- 状态：Draft。
