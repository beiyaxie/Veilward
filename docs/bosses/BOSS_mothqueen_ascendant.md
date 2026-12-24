# PM2 — Mothqueen Ascendant / 升格蛾后

```text
ID: boss_mothqueen_ascendant
EN / CN: Mothqueen Ascendant / 升格蛾后
阶段: Post-Moon Lord（Stage 7）
推荐时点: 击败 PM1 后
Boss Checklist: Post-ML 第 2 位
召唤: Mothqueen Crown（The Tapestry 使用）
场地: The Tapestry 高空平台
HP: 290,000
伤害: 接触 90；弹幕 60～90
防御: 45
击退抗性: 100%
```

## 阶段
- Phase 1：100%～60%；空中盘旋、针翼弹幕。
- Phase 2：60%～25%；鳞粉领域与蛾群。
- Phase 3：25%～0%；狂暴俯冲与追踪针雨。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 频率 | 应对 |
|---|---|---|---:|---|---|
| 针翼风暴 | 双翼展开 0.8 秒 | 扇形 7 发针翼 | 60 | 4.5 秒 | 从缝隙穿过 |
| 鳞粉领域 | 翅膀洒落金粉 0.9 秒 | 圆形领域降低视野 | 45 | 9 秒 | 离开领域/清理蛾群 |
| 俯冲 | 尖啸并升空 0.8 秒 | 追踪俯冲 | 90 | 6 秒 | 侧移/平台躲避 |
| 蛾群召唤 | 鳞粉凝聚 0.6 秒 | 召唤 3 只针翼蛾 | 20 | 12 秒 | 范围清理/织线传导 |
| 追踪针雨 | 尾部发光 0.9 秒 | 5 枚延迟追踪针 | 55 | Phase 3 每 8 秒 | 绕圈拉开距离 |

## 公平性约束
- 俯冲前有明确路径残影；鳞粉领域不完全遮挡 Boss；
- 同屏蛾群 ≤ 6；不在地面无处落脚时强制俯冲。

## Weave 交互
- 蛾群可连接传导伤害；`Pull` 可将低空蛾后拉向平台；非 Weave 可正常击杀。

## 多人缩放
- 标准 HP 缩放；蛾群每玩家 +1（≤8）；追踪针数最多 +2。

## 掉落
- 必掉：`Mothqueen Scale` ×4 / ×6（宝藏袋 +2）；
- 武器：`Mothqueen Talons`、`Mothqueen Needlebow`、`Mothqueen Wing Staff`、`Mothqueen Brood Staff`、`Mothqueen Silk`；
- 饰品：`Ascendant Mothwing`；护甲材料：`Mothqueen Ascendant Armor`；
- 奖杯 10%，面具 14.29%。

## 音乐 / 音效 / Lore
- 音乐：The Tapestry Unravels 变奏；
- 音效：蛾翅震动、鳞粉散落、俯冲尖啸；
- Lore：Mothkin 的古代女王，在命织天幕中守护最后的蛾群。

## 实现备注
- 高空战斗需确保不会无限脱离场地；
- 状态：Draft。
