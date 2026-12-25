# PM1 — Loomguard Ascendant / 升格织机守卫

```text
ID: boss_loomguard_ascendant
EN / CN: Loomguard Ascendant / 升格织机守卫
阶段: Post-Moon Lord（Stage 7 起点）
推荐时点: Moon Lord 后、H5 已击败
Boss Checklist: Post-ML 第 1 位
召唤: Ascendant Sigil（击败 Moon Lord 后，在 Loom Sanctum 的织机祭坛附近使用）
场地: Loom Sanctum 祭坛大厅/开阔平台（Great Loom 入口后续接入）
HP: 200,000
伤害: 接触/冲撞 85；漩涡弹 60、节点激光 70、全屏扫射 65
防御: 40
击退抗性: 100%
```

> 2026-12-24 常规化方向：不依赖 Weave/Oath/Sigil；旧草案中的“护盾节点 / Pull 拉断 / Sever 过载”已取消，改为三阶段常规弹幕轮转与破绽窗口。

## 阶段
- Phase 1（100%～65%）：漩涡弹幕、节点激光（4 道）、升格冲撞。
- Phase 2（65%～30%）：进入约 2.5 秒破绽窗口；漩涡弹增至 12 枚、节点激光更快、冲撞更频繁。
- Phase 3（30%～0%）：再次进入约 2.5 秒破绽窗口；漩涡弹 14 枚，并加入“全屏扫射”（18 等分中保留 3 格安全缺口）。

## 招式
| 招式 | 前摇 / 信号 | 模式 | 伤害 | 应对 |
|---|---|---|---:|---|
| 漩涡弹幕 | 双肩粉尘旋转约 0.67～0.8 秒 | 10/12/14 枚弧形旋转弹，相邻弹体反向弯曲 | 60 | 顺/逆时针绕行或穿过缝隙 |
| 节点激光 | 四角节点与目标中心粉尘约 0.7～0.9 秒 | 4 道激光从四角向目标位置汇聚 | 70 | 离开中心与连线 |
| 升格冲撞 | 音效 + 粉尘约 0.57～0.8 秒 | 朝玩家方向高速直线冲撞 | 85（接触） | 侧移/绕背 |
| 全屏扫射（三阶段） | 音效 + 缺口方向粉尘约 1.2 秒 | 环形 18 方向中留出 3 格安全缺口（玩家对侧） | 65 | 绕到缺口方向躲避 |
| 阶段破绽 | 阶段转换音效 + 粉尘，约 2.5 秒不攻击 | 原地停顿，可集中输出 | — | 集中输出窗口 |

## 公平性约束
- 所有招式均有 ≥0.57 秒音效与粉尘前摇，全屏扫射有 1.2 秒预警与明确缺口标记；
- Boss 本体始终可见且可被任何武器命中，无永久无敌/锁血或特殊系统门槛；
- 不再有护盾节点或必须用 Weave 破盾的机制；
- 冲撞轨迹固定，全屏扫射缺口固定 60°。

## 多人缩放
- 沿用 tModLoader 多人生命缩放 + 标准多人系数；
- 漩涡/节点/扫射数量不随人数线性翻倍（当前固定数量）；
- Boss 与弹幕由服务器权威生成与同步；召唤物 `Ascendant Sigil` 使用独立多人召唤包 `PacketSpawnLoomguardAscendant`。

## 掉落
- 必掉：`Ascendant Loomcore / 升格织核` ×4（Normal）/ ×6（Expert/Master），多人每多 1 名玩家额外 +1（最多 +4）；
- 武器（主材料合成，远古操纵机）：
  - `Ascendant Loomblade` 升格织刃（近战，挥砍释放宽幅升格斩击波）
  - `Loomguard Repeater` 织卫连射（远程，高速穿透升格弹）
  - `Ascendant Warp Staff` 升格经杖（魔法，穿透折射经线枪）
  - `Loomguard Sentinel Staff` 织卫法杖（召唤织卫哨兵）
  - `Ascendant Thread` 升格之线（远程，追踪弹射并施加贝蒂诅咒）
- 饰品：`Loomguard Crest` 织卫纹章（全职业伤害 +8%，防御 +8，伤害减免 +6%）；
- 护甲 `Loomguard Ascendant Armor / 升格织机守卫套`（3 件，近战/坦克）：
  - `Ascendant Helm` 升格织盔：防御 30，近战暴击 +6%；
  - `Ascendant Breastplate` 升格织甲：防御 42，近战伤害 +8%；
  - `Ascendant Greaves` 升格织胫：防御 34，移速 +8%，近战暴击 +3%；
  - 套装：防御 +10，伤害减免 +7%，近战伤害 +10%，近战速度 +8%；
- 召唤物配方：`Herald's Fray ×1 + Frayed Crystal ×5 + Spoolstone ×5`（远古操纵机），需击败 Moon Lord 且在织机圣所祭坛附近使用；
- 首次击败触发状态提示并记录世界进度 `DownedLoomguardAscendant`；
- 奖杯 `Loomguard Ascendant Trophy`（10%）与面具 `Loomguard Ascendant Mask`（约 14.29%/1/7）已实现；Boss Checklist 收藏品已绑定。

## 音乐 / 音效 / Lore
- 音乐：当前使用原版 Boss3 占位；正式版替换为 The Tapestry Unravels；
- 音效：机械启动、护盾碎裂、核心过载；
- Lore：大织机最后的守门构装体，被升格命令唤醒。

## 实现备注
- 当前原型为单实体 Boss + 常规弹幕轮转；Great Loom / The Tapestry 入口尚未实现，暂用 Loom Sanctum 祭坛作为召唤点；
- 状态：已实现原型（待平衡与正式美术）；Boss Checklist 已注册。
