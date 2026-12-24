# P4 — The Unraveling Hand / 散线之手

```text
ID: boss_unraveling_hand
EN / CN: The Unraveling Hand / 散线之手
阶段: Pre-Hardmode（Stage 3 后期终点）
推荐时点: 击败 P3 后、WoF 前
Boss Checklist: Pre-HM 第 4 位
召唤: Frayed Offering（Gossamer Reach 裂隙使用）
场地: Gossamer Reach 边缘散线裂隙
HP: 9,500
伤害: 接触 36；弹幕 22～34
防御: 10
击退抗性: 100%
```

## 阶段
- Phase 1：100%～55%；地面巨手与直线攻击。
- Phase 2：55%～0%；裂隙扩大，织痕传染/散线雨。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 巨掌拍击 | 阴影落下 0.8 秒 | 区域拍击并震波 | 36 | 5 秒 | 离开阴影 |
| 横扫 | 手掌后撤 0.7 秒 | 横向扫过地面 | 30 | 6 秒 | 跳跃/平台 |
| 散线雨 | 裂隙发光 0.8 秒 | 5 条垂直落线 | 24 | 4.5 秒 | 观察地面线 |
| 手骸召唤 | 指尖点亮 | 召唤 2 只小型手骸 | 12 | 14 秒 | 范围清理 |
| 织痕传染 | 织痕扩散动画 | 织痕在敌群间传播 | — | 持续 | Sever 清除/转为爆发 |

## 公平性约束
- 拍击落点先显示 0.8 秒；不在地震波同时落散线雨；
- 最大同屏小怪 ≤ 4；不生成无法躲避的封口；
- 非 Weave 可正常击杀。

## Weave 交互
- 织痕可在手骸与 Boss 间传染；Sever 引爆造成范围伤害并清除地面污染；
- 非 Weave 构筑可通过走位击杀。

## 多人缩放
- 标准多人生命缩放；手骸每玩家 +1（最多 6）；拍击可同时出现 2 个目标但不同时重叠。

## 掉落
- 必掉：`Unraveled Knot` ×4 / ×6（宝藏袋 +2）；
- 武器：`Hand of Severance`、`Frayed Bolt Launcher`、`Unraveling Ray`、`Handshard Summon`、`Severing Thread`；
- 饰品：`Unraveling Band`；奖杯 10%，面具 14.29%。

## 音乐 / 音效 / Lore
- 音乐：Threads of Trial 高潮变奏；
- 音效：巨掌震地、丝线断裂、裂隙低鸣；
- Lore：散线者伸向现实的“手”，只是更大意志的碎片。

## 实现备注
- 场地以 Gossamer Reach 裂隙为中心，不强制破坏大范围地形；
- 状态：Draft。
