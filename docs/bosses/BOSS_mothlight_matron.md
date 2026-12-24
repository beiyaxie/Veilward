# P1 — Mothlight Matron / 蛾光之母

```text
ID: boss_mothlight_matron
EN / CN: Mothlight Matron / 蛾光之母
阶段: Pre-Hardmode（Stage 1 早期）
推荐时点: 击败 King Slime / Eye of Cthulhu 前后
Boss Checklist: Pre-HM 第 1 位
召唤: Gossamer Lure（Gossamer Reach 使用）
场地: Gossamer Reach 地表丝巢
HP: 1,800（Normal 基准）
伤害: 接触 22；弹幕 14～22
防御: 4
击退抗性: 100%
```

> 当前实现（2026-12-24 常规化方向）：P1 战斗不依赖 Weave/Oath/Sigil；使用常规弹幕、阶段与可破坏弱点节点。

## 阶段
- Phase 1：100%～50%；地面/低空，基础弹幕与召唤小怪。
- Phase 2：50%～0%；攻击节奏加快，加入可破坏的蛾光弱点节点。

## 招式
| 招式 | 前摇 / 可读信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 蛾鳞扇 | 翅膀展开发光约 0.6 秒 + 提示音/粉尘 | 前方扇形 5 发鳞粉 | 14 | 约 3.5～5 秒（与其他招式轮换） | 横向移动/跳过 |
| 追踪光点 | 腹部亮起约 0.5 秒 + 提示音/粉尘 | 2 个缓慢追踪光球 | 16 | 约 5 秒 | 引出后绕圈 |
| 丝巢俯冲 | 升空并尖鸣约 0.7 秒 | 沿玩家方向俯冲 | 22 | 约 6 秒 | 侧移或平台跳跃 |
| 小飞蛾召唤 | 身体抖动约 0.6 秒 + 紫色粉尘 | 召唤最多 2 只 Pegasus Mothling | 8 | 约 15 秒轮换 | 优先清理/穿透 |
| 蛾光弱点（二阶段） | 金色提示音/粉尘 | 场地生成 1 个可破坏的蛾光弱点 | — | 二阶段约 12 秒轮换 | 打掉弱点对 Boss 造成额外伤害并施加破甲 |

## 公平性约束
- 俯冲前必须完整前摇；不在俯冲同时释放追踪光球；
- 同屏小飞蛾 ≤ 4（多人每多 1 名玩家 +1，最多 6）；
- 同屏蛾光弱点 ≤ 3；
- 玩家只使用原版武器也能正常击杀；
- 弱点节点是奖励机制，不是通关硬门槛。

## 弱点节点交互（常规）
- 二阶段生成的 `Mothlight Weak Point / 蛾光弱点` 可被任意玩家攻击摧毁；
- 摧毁时对 Boss 造成约 3% 最大生命值的额外伤害，并施加 5 秒 `Broken Armor / 破甲`；
- 节点超时自动消失，不会永久残留。

## 多人缩放
- 沿用 tModLoader 多人生命缩放；
- 弹幕数量不随人数线性增长；小飞蛾上限按玩家人数小幅增加（最多 6）；
- Boss 召唤、弱点和小怪由服务器权威生成与同步。

## 掉落
- 必掉：`Mothlight Dust / 蛾光粉` ×4（Normal）/ ×6（Expert/Master），多人每多 1 名玩家额外 +1（最多 +4）；
- 武器（主材料合成）：
  - `Mothlight Blade` 蛾光刃（近战）
  - `Matron's Spindle` 母蛾纺锤（远程）
  - `Luminous Cocoon` 光茧杖（魔法）
  - `Mothling Staff` 小蛾法杖（召唤）
  - `Thread of Dawn` 晨线（魔法/共享）
- 饰品：`Mothlight Charm` 蛾光护符（最大生命 +20，防御 +2）；
- 护甲：`Gossamer Armor` 游丝套（双头部：兜帽/风帽 + 长袍 + 护腿；套装：魔法与召唤伤害 +8%）；
- 首次击败后解锁 `The Weaver` 入住条件并开启 Mothfall 触发资格；
- 奖杯 `Mothlight Matron Trophy`（可放置，10% / 1/10）、面具 `Mothlight Matron Mask`（时装，约 14.29% / 1/7）；
- 已注册 Boss Checklist（`LogBoss`，含召唤物、召唤提示、收藏品）。

## 音乐 / 音效 / Lore
- 音乐：当前使用原版 Boss1 占位；正式版替换为 Threads of Trial / Gossamer Morning 主题混合；
- 音效：蛾翅振颤、光粉散射、丝线拉紧、弱点破坏提示；
- Lore：Mothkin 守护丝巢的古老守卫，被散线惊醒。

## 实现备注
- 首个 Boss，教学优先，不加入无法反应的随机弹幕；
- 命中判定、弱点节点和召唤必须多人同步；
- 状态：已实现原型（待平衡与正式美术）；Boss Checklist 已注册。
