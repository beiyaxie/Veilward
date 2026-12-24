# P3 — Loomwarden / 织机守望者

```text
ID: boss_loomwarden
EN / CN: Loomwarden / 织机守望者
阶段: Pre-Hardmode（Stage 3 后期）
推荐时点: Skeletron / Queen Bee 前后
Boss Checklist: Pre-HM 第 3 位
召唤: Loom Seal（Loom Sanctum 主厅祭坛使用）
场地: Loom Sanctum 主厅，固定 6 个织线节点
HP: 6,000
伤害: 接触 32；弹幕 20～32
防御: 8
击退抗性: 100%
```

## 阶段
- Phase 1：100%～60%；盾牌防御、盾冲、射线。
- Phase 2：60%～25%；展开织机，场地锚点与环形弹幕。
- Phase 3：25%～0%；核心暴露，高速连射与收束攻击。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 盾冲 | 盾牌亮起 0.7 秒 | 直线冲撞 | 32 | 6 秒 | 跳起/绕后 |
| 织机射线 | 肩部织机张开 0.8 秒 | 旋转照射 2 道射线 | 24 | 5 秒 | 穿过间隙 |
| 锚点牵引 | 节点连线亮起 | 拉向节点并震地 | 26 | 8 秒 | Pull 反向/切段 |
| 环形纺锤 | 身体旋转 0.7 秒 | 16 枚环形纺锤 | 20 | 7 秒 | 靠内/外圈躲避 |
| 核心暴露 | 盾牌破碎音效 | Phase 2/3 输出窗口 | — | 破盾后 6 秒 | 集中输出 |

## 公平性约束
- 射线旋转速度固定、有安全间隔；不出现全屏无提示锁定；
- 节点连接状态清晰显示；同屏节点 ≤ 6；
- 盾牌不提供永久无敌；非 Weave 可通过机制/伤害破盾。

## Weave 交互
- 连接节点拉紧可破盾/拉倒 Boss 6 秒；
- Sever 可切断射线的场地织线；非 Weave 可用常规走位等待破盾。

## 多人缩放
- 标准多人生命缩放；射线数量最多 +1（2 人以上），不随人数翻倍；
- 节点/场地状态由服务器同步。

## 掉落
- 必掉：`Warden's Weft` ×4 / ×6（宝藏袋 +2）；
- 武器：`Warden's Loomblade`、`Spindle Volley`、`Warden's Warp`、`Loom Sentinel Staff`、`Loomwarden's Thread`；
- 饰品：`Oath Anchor`；护甲材料：`Loomwarden Armor`；
- 解锁：`Oath Slot 1`、`Loom Altar` 交互；
- 奖杯 10%，面具 14.29%，宝藏袋标准。

## 音乐 / 音效 / Lore
- 音乐：The Loom Sleeps + 战斗版；
- 音效：机械齿轮、织机射线、盾牌破裂；
- Lore：最后仍在执行守幕命令的构装守卫。

## 实现备注
- 击败后永久解锁 Loom Altar；重进不丢失；
- 状态：Draft。
