# PM2 — Mothqueen Ascendant / 升格蛾后

```text
ID: boss_mothqueen_ascendant
EN / CN: Mothqueen Ascendant / 升格蛾后
阶段: Post-Moon Lord（Stage 7）
推荐时点: 击败 PM1 后
Boss Checklist: Post-ML 第 2 位
召唤: Mothqueen Crown（击败 PM1 后，在 Loom Sanctum 的织机祭坛附近使用；The Tapestry 落地后迁移）
场地: Loom Sanctum 祭坛大厅/开阔平台（暂借；正式场地为 The Tapestry 高空平台）
HP: 290,000
伤害: 接触/俯冲 90；针翼风暴 60、鳞粉领域 45、蛾群 20、追踪针雨 55
防御: 45
击退抗性: 100%
```

> 2026-12-24 常规化方向：不依赖 Weave/Oath/Sigil；旧草案中的“蛾群连接传导 / Pull 拉向平台”已取消，改为常规三阶段空战弹幕与召唤。

## 阶段
- Phase 1（100%～60%）：针翼风暴（7 发扇形针翼）、鳞粉领域（1 处）、蛾群召唤。
- Phase 2（60%～25%）：进入约 2.5 秒破绽窗口；针翼风暴 9 发，加入俯冲。
- Phase 3（25%～0%）：再次进入约 2.5 秒破绽窗口；针翼风暴 11 发、鳞粉领域 2 处，并加入“追踪针雨”（5 枚延迟追踪针）。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 应对 |
|---|---|---|---:|---|
| 针翼风暴 | 双翼粉尘展开约 0.67～0.8 秒 | 朝玩家扇形射出 7/9/11 枚针翼 | 60 | 从缝隙穿过/横向移动 |
| 鳞粉领域 | 落点粉尘预兆约 0.7～0.9 秒 | 生成大范围圆形鳞粉领域（三阶段 2 处） | 45 | 离开领域范围 |
| 俯冲 | 音效 + 粉尘约 0.6～0.8 秒 | 朝玩家方向高速直线俯冲 | 90（接触） | 侧移/绕背/平台躲避 |
| 蛾群召唤 | 音效 + 粉尘约 0.6 秒 | 召唤 2 只 `Mothqueen Brood`，同屏上限 6 | 20（接触） | 范围清理/穿透 |
| 追踪针雨（三阶段） | 音效 + 翼缘粉尘约 0.9 秒 | 5 枚延迟追踪针从身周散开并追踪玩家 | 55 | 绕圈拉开距离 |
| 阶段破绽 | 阶段转换音效 + 粉尘，约 2.5 秒不攻击 | 原地停顿，可集中输出 | — | 集中输出窗口 |

## 公平性约束
- 所有招式均有 ≥0.6 秒音效与粉尘前摇；
- 鳞粉领域半透明、不会遮挡 Boss；领域有固定持续时间且可通过离开范围规避；
- Boss 本体始终可见且可被任何武器命中，无永久无敌/锁血或特殊系统门槛；
- 蛾群同屏上限 6，Boss 死亡时一并清除。

## 多人缩放
- 沿用 tModLoader 多人生命缩放 + 标准多人系数；
- 针翼/追踪针数量不随人数线性翻倍；
- Boss、弹幕与蛾群由服务器权威生成与同步；召唤物 `Mothqueen Crown` 使用独立多人召唤包 `PacketSpawnMothqueenAscendant`。

## 掉落
- 必掉：`Mothqueen Scale / 蛾后鳞粉` ×4（Normal）/ ×6（Expert/Master），多人每多 1 名玩家额外 +1（最多 +4）；
- 武器（主材料合成，远古操纵机）：
  - `Mothqueen Talons` 蛾后之爪（近战，快速双爪，挥击释放短程爪波）
  - `Mothqueen Needlebow` 蛾后针弓（远程，三发扇形穿透针箭）
  - `Mothqueen Wing Staff` 蛾后翼杖（魔法，追踪穿透翼刃）
  - `Mothqueen Brood Staff` 蛾后虫群杖（召唤蛾群）
  - `Mothqueen Silk` 蛾后丝（远程，追踪穿透并施加中毒）
- 饰品：`Ascendant Mothwing` 升格蛾翼（远程/召唤伤害 +8%，远程暴击 +4%，移速 +10%）；
- 护甲 `Mothqueen Ascendant Armor / 升格蛾后套`（4 件双头部，远程/召唤）：
  - `Mothqueen Visor` 蛾后护目镜：防御 32，远程暴击 +6%，远程伤害 +4%；
  - `Mothqueen Cowl` 蛾后兜帽：防御 28，召唤伤害 +8%，最大召唤栏 +1；
  - `Mothqueen Breastplate` 蛾后胸甲：防御 44，远程/召唤伤害 +5%；
  - `Mothqueen Greaves` 蛾后护胫：防御 36，移速 +8%，远程暴击 +3%；
  - 套装：远程/召唤伤害 +10%，移速 +10%，防御 +8；
- 召唤物配方：`Ascendant Loomcore ×1 + Frayed Silk ×5 + Frayed Crystal ×5`（远古操纵机），需先击败 PM1 且在织机圣所祭坛附近使用；
- 首次击败触发状态提示并记录世界进度 `DownedMothqueenAscendant`；
- 奖杯 `Mothqueen Ascendant Trophy`（10%）与面具 `Mothqueen Ascendant Mask`（约 14.29%/1/7）已实现；Boss Checklist 收藏品已绑定。

## 音乐 / 音效 / Lore
- 音乐：当前使用原版 Boss2 占位；正式版替换为 The Tapestry Unravels 变奏；
- 音效：蛾翅震动、鳞粉散落、俯冲尖啸；
- Lore：Mothkin 的古代女王，在命织天幕中守护最后的蛾群。

## 实现备注
- 当前原型为单实体 Boss + 独立蛾群 NPC（同屏上限 6）；The Tapestry 尚未实现，暂借织机圣所祭坛作为召唤点；
- 状态：已实现原型（待平衡与正式美术）；Boss Checklist 已注册。
