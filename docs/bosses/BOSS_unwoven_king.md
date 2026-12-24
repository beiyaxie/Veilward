# PM6 — The Unwoven King / 未织之王

```text
ID: boss_unwoven_king
EN / CN: The Unwoven King / 未织之王
阶段: Post-Moon Lord（Stage 9 终局前）
推荐时点: 击败 PM5 后
Boss Checklist: Post-ML 第 6 位
召唤: Unwoven Crown（The Great Loom 王座前使用）
场地: The Great Loom 王座前，6 个织线节点
HP: 850,000
伤害: 接触 115；弹幕 80～115
防御: 65
击退抗性: 100%
```

## 阶段
- Phase 1：100%～60%；王权领域、断线斩击。
- Phase 2：60%～25%；王座碎裂，召唤未织骑士、全场领域。
- Phase 3：25%～0%；终局暴走，连续高难组合。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 断线斩 | 王刃亮起 0.8 秒 | 横/竖/斜三方向斩击线 | 105 | 4.5 秒 | 观察方向离开 |
| 王权领域 | 王冠发光 1.0 秒 | 领域内削弱玩家/强化 Boss | 50/秒 | 10 秒 | 离开领域或拉断节点 |
| 王冠射线 | 王座核心亮起 0.9 秒 | 追踪射线 + 散射 | 95 | 6 秒 | 绕后/穿缝 |
| 未织骑士 | 王座震裂 0.7 秒 | 召唤 2 名未织骑士 | 25 | 15 秒 | 优先清理/拉线传导 |
| 王座凋零 | 全场节点同时亮起 1.3 秒 | 收束大范围斩击 | 115 | Phase 3 每 16 秒 | 安全扇区/切断节点 |

## 公平性约束
- 所有大范围招式前摇 ≥0.9 秒；领域边界清晰可见；
- 同屏骑士 ≤ 4；不出现领域与收束安全区互相封死；
- 非 Weave 可通过常规走位与输出。

## Weave 交互
- 连接领域节点 `Pull` 可缩小/解除王权领域；`Sever` 可打断王座凋零；
- 非 Weave 可等待安全区或正常躲避。

## 多人缩放
- 标准 HP 缩放；骑士每玩家 +1（最多 5）；王座凋零安全区不减少至无解。

## 掉落
- 必掉：`Unwoven Crown Shard` ×4 / ×6（宝藏袋额外 +2）；
- 武器：`Unwoven King's Edge`、`Unwoven King's Arbalest`、`Unwoven Crown Staff`、`Unwoven King's Court`、`Unwoven Thread`；
- 饰品：`Unwoven King's Mantle`；
- 解锁：`Last Spindle` 配方、最终 Boss 前置；
- 奖杯 10%，面具 14.29%。

## 音乐 / 音效 / Lore
- 音乐：The Tapestry Unravels 王座版；
- 音效：王座碎裂、断线斩击、领域低鸣；
- Lore：旧时代守幕人的王，主动拥抱散线，成为未织之王。

## 实现备注
- 场地节点/领域/骑士需同步；大型斩击判定与视觉一致；
- 状态：Draft。
