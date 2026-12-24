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

## 阶段
- Phase 1：100%～50%；地面/低空，基础弹幕与织痕教学。
- Phase 2：50%～0%；夜蛾鳞粉、追踪光点与俯冲增加。

## 招式
| 招式 | 前摇 / 可读信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 蛾鳞扇 | 翅膀展开发光 0.6 秒 | 前方扇形 5 发鳞粉 | 14 | 3.5 秒 | 横向移动/跳过 |
| 追踪光点 | 腹部亮起 0.5 秒 | 2 个缓慢追踪光球 | 16 | 5 秒 | 引出后绕圈 |
| 丝巢俯冲 | 升空并尖鸣 0.7 秒 | 沿地面俯冲 | 22 | 6 秒 | 侧移或平台跳跃 |
| 小飞蛾召唤 | 身体抖动 0.6 秒 | 召唤 2 只 Pegasus Mothling | 8 | 15 秒 | 优先清理/穿透 |
| 织线节点（教学） | 节点亮起金线 | 场地生成 1 个命丝节点 | — | Phase 2 每 12 秒 | 用 Weave 拉紧/切断，额外破防 |

## 公平性约束
- 俯冲前必须完整前摇；不在俯冲同时释放追踪光球；
- 同屏小飞蛾 ≤ 4；织线节点 ≤ 3；
- 玩家不使用 Weave 仍可正常击杀。

## Weave 交互
- 任意 Weave 命中施加 1 层织痕；`Pull` 拉向节点使 Boss 短暂失衡；
- `Sever` 消耗织痕造成额外爆发，但不锁血/不强制。

## 多人缩放
- 沿用 tModLoader 多人生命缩放；每多 1 名玩家额外 HP 按标准，+15% 上限；
- 弹幕数量不随人数线性增长；小飞蛾上限每玩家 +1（最多 6）。

## 掉落
- 必掉：`Mothlight Dust` ×4（Normal）/ ×6（Expert/Master，宝藏袋额外 +2）；
- 武器：`Mothlight Blade`、`Matron's Spindle`、`Luminous Cocoon`、`Mothling Staff`、`Thread of Dawn`（主材料合成）；
- 饰品：`Mothlight Charm`（主材料合成）；
- 护甲材料：`Gossamer Armor` 线路；
- 奖杯 10%，面具 14.29%；宝藏袋按标准。

## 音乐 / 音效 / Lore
- 音乐：Threads of Trial / Gossamer Morning 主题混合；
- 音效：蛾翅振颤、光粉散射、丝线拉紧；
- Lore：Mothkin 守护丝巢的古老守卫，被散线惊醒。

## 实现备注
- 首个 Boss，教学优先，不加入无法反应的随机弹幕；
- 命中判定和节点交互必须多人同步；
- Status: Draft。
