# Veilward 数值与平衡基准

> 状态：v0.8.0 Beta 数值基线。已完成代码静态核对；真实 TTK/DPS 与多人缩放仍待 M7 集中实机验证后微调。

---

## 1. 阶段基准

| 阶段 | 玩家目标生命 | 玩家目标防御 | 目标持续 DPS | 说明 |
|---|---:|---:|---:|---|
| 开局 Pre-HM | 100～140 | 0～8 | 25～45 | 基础武器/饰品 |
| 早期 Pre-HM（P1） | 140～180 | 6～14 | 45～80 | 第一套 Boss 装备 |
| 中期 Pre-HM（P2） | 180～240 | 12～22 | 80～140 | 洞穴/地下探索 |
| 后期 Pre-HM（P3/P4） | 240～320 | 18～32 | 140～240 | WoF 前 |
| 早期 HM（H1） | 300～380 | 30～45 | 240～420 | 新三矿/过渡 |
| 中期 HM（H2/H3） | 380～500 | 42～65 | 420～780 | 机械后/世花前 |
| 后期 HM（H4/H5） | 500～650 | 60～90 | 750～1,300 | 石巨人/月前 |
| Post-ML 前期（PM1/PM2） | 600～750 | 80～120 | 1,300～2,400 | 月后天界 |
| Post-ML 中期（PM3/PM4） | 700～900 | 110～150 | 2,300～4,000 | 命织天幕 |
| 终局（PM5–PM7） | 800～1,000 | 140～200 | 4,000～7,000 | 终局构筑 |

---

## 2. 主线 Boss 当前生命值（与代码一致）

| Boss | 当前生命 | 接触伤害 | 防御 | 目标 TTK（Normal） |
|---|---:|---:|---:|---|
| P1 Mothlight Matron | 1,800 | 22 | 4 | 45～70 秒 |
| P2 The Needlefang | 3,600 | 28 | 6 | 60～90 秒 |
| P3 Loomwarden | 6,000 | 32 | 8 | 70～110 秒 |
| P4 The Unraveling Hand | 9,500 | 36 | 10 | 80～130 秒 |
| H1 Spindle Wraith | 18,000 | 42 | 15 | 70～120 秒 |
| H2 The Spoolwyrm | 30,000 | 45 | 18 | 80～140 秒 |
| H3 The Frayed Choir | 46,000 | 48 | 22 | 90～150 秒 |
| H4 Stitchwork Colossus | 65,000 | 52 | 28 | 90～160 秒 |
| H5 The Unraveling Herald | 95,000 | 58 | 32 | 100～170 秒 |
| PM1 Loomguard Ascendant | 200,000 | 85 | 40 | 100～160 秒 |
| PM2 Mothqueen Ascendant | 290,000 | 90 | 45 | 100～170 秒 |
| PM3 The Spindle of Stars | 380,000 | 95 | 50 | 110～180 秒 |
| PM4 The Frayed Oracle | 500,000 | 100 | 55 | 110～180 秒 |
| PM5 Echo of the Unraveler | 620,000 | 105 | 60 | 120～190 秒 |
| PM6 The Unwoven King | 850,000 | 115 | 65 | 130～200 秒 |
| PM7 The Unraveler | 1,600,000 | 130 | 75 | 180～300 秒 |

- 以上为 Normal 模式基础值；Expert/Master 通过 `ApplyDifficultyAndPlayerScaling` 与原版/模组伤害倍率缩放；
- 允许在实机测试后做 ±15% 生命或伤害微调，并同步更新本表与 Boss 文档。

---

## 3. Mini-boss 当前生命值

| Mini-boss | 当前生命 | 定位 |
|---|---:|---|
| Gossamer Stalker | 1,000 | Pre-HM 早期突袭 |
| Spool Mimic | 800 | Loom Sanctum 宝箱陷阱 |
| Stitchbound Knight | 14,000 | HM 开场精英 |
| Needlewing Matriarch | 9,000 | HM 空中精英 |
| Frayed Echo | 15,000 | Post-ML 命织天幕回响 |
| Loomguard Prime | 24,000 | Post-ML 圣所构装精英 |

---

## 4. 职业与武器约定

- 仅使用四种原版职业（Melee / Ranged / Magic / Summon），不新增职业、资源条或强制系统；
- 每个主线 Boss 提供 5 把武器，覆盖四职业 + 1 把共享/特殊武器；
- 单目标 DPS 差距控制在 ±20% 内，范围/辅助职业允许特殊定位但不可全面取代；
- 追踪弹单发伤害降低并限制同屏数量；多弹幕总 DPS 不超过同阶段非多弹幕基准 1.25 倍；
- 召唤物遵循原版召唤槽规则；
- 不保留 Weave/Oath/Sigil 机制、隐藏乘区或额外强制玩法。

---

## 5. 饰品预算

- 单件常规输出饰品提供约 4%～12% 全职业或分职业伤害加成，并搭配防御/移速/功能属性；
- 示例：`Echo Core Band` 全职业 +8%、防御 +4、移速 +8%；`Weftbound Emblem` 全职业 +12%、防御 +6、移速 +10%；`UnravelersTear` 全职业 +10%；
- 不设置唯一最优、覆盖全部构筑的万能饰品；
- 不允许无限无敌、无限回血或无冷却高倍率爆发循环。

---

## 6. 事件 / 试炼基准

| 事件 / 挑战 | 波次 / 结构 | 建议进度 | 主要奖励 |
|---|---|---|---|
| Mothfall | 环境事件 | Pre-HM | 蛾落之翼、材料 |
| Silkstorm | 3 波基础 | Pre-HM 中后期 | 丝暴线轴、材料 |
| Unraveling Tide | 5 波 + 事件精英 | HM 中期 | 潮缚纬线、Tide 装备 |
| Loomquake | 4 波 × 45 秒 | Post-ML 中期 | 震线、命织丝、星纬，概率织机核心 |
| Weft Trials Tier 1–5 | 每阶 3 个 Boss 回响 | PM1 后逐步解锁 | 试炼纬线、星纬、震线，Tier 5 首通纬缚徽记 |

- Weft Trials 回响生命倍率：T1 55% / T2 56% / T3 58% / T4 62% / T5 68%（9AC 调整，Tier 5 保留完整阶段与专属记忆招）；
- 试炼击杀不推进主线进度、不掉主线材料；离开场地 > 4200 像素或全员死亡失败，无持久惩罚；
- 事件与试炼失败不惩罚存档或金币。

---

## 7. 经济与掉落预算

- Boss 主材料：Normal 4～6、Expert/Master 6～8，随队伍人数略增；
- 1 次 Boss 击杀材料 ≥ 制作 1 把武器或 1 件护甲；
- 稀有掉落率以 5%～25% 为主，主线唯一材料不放在低概率掉落；
- 商店价格：Pre-HM 50 铜～5 金；HM 5～30 金；Post-ML 1～10 铂金；
- 事件重复奖励提供适量材料，不制造无限金币漏洞。

---

## 8. 难度模式与配置

- 支持原版 Classic / Expert / Master；不新增强制独立难度层；
- 服务器配置可关闭世界生成（`GenerateGossamerReach`、`GenerateLoomSanctum`、`GenerateUnwovenDepths`、`GenerateTapestry`）与事件/试炼（`EnableMothfall`、`EnableSilkstorm`、`EnableUnravelingTide`、`EnableLoomquake`、`EnableWeftTrials`）；
- 配置开关不影响已生成存档内容与已有记录。

---

## 9. M7 静态审计记录（9B）

- 武器：32 个武器文件，共 80 个武器类；四职业在各阶段均有对应武器，基础 DPS 估算随阶段递增（P1 约 18～57，PM7 约 390～700，含多弹/召唤特性差异）；
- 护甲：18 个文件共 35 件护甲，防御与阶段递增（P1 约 9 总防，H5 约 68 总防，PM7 约 126 总防）；
- 饰品：22 件；主输出饰品全职业加成约 4%～12%，无单一饰品覆盖全部功能；
- Boss：16 主线 Boss 的生命/防御/接触伤害与第 2 节表一致；6 Mini 生命值一致；
- 弹幕：126 个弹幕类、50 个 NPC 类；未发现缺失贴图或未注册本地化；
- 内容预算（9B 审计时）：当时约 241 件 ModItem；已在 M7 9C 补全 64 件常规物品，9V 新增 16 个主线 Boss 礼盒，9AB 新增 2 种特色药水、9AC 新增 3 种特色药水，当前 **326 件**，达成 300～400 件目标下限。
- 9C 新增概览：4 材料、15 饰品、16 额外武器、14 药水、12 时装（4 套）、3 工具/鱼饵；全部走常规配方（Anvils / MythrilAnvil / LunarCraftingStation / Loom / Bottles / Furnaces / Tinkerers Workbench）。
- 9E 新物品平衡微调：
  - `FinalFrayCharm` 与 `UnravelersTear` 原属性重复，改为全职业伤害 +10%、攻击速度 +6%、移动速度 +6%、防御 +4，避免同材料双胞胎饰品；
  - `MothqueenVeil` 远程/召唤伤害 8%→10%、移速 3%→6%，与 PM2 阶段匹配；
  - `EchoingLongbow` 伤害 170→145、使用时间 18→20，避免额外弓超过 PM7 主线远程武器；
  - `HeraldsRiftStaff` 伤害 95→88、`StarspindleWand` 伤害 150→140，回到与同阶段主线武器接近的档位；
  - `StarforgedPickaxe`（镐力 230）、`StarforgedHammer`（锤 115 / 斧 110）、`StarWeftLure`（鱼饵力 55%）作为终局工具/鱼饵合理。

## 10. M7 待验证项

- [ ] 每个 Boss 实际 TTK 与玩家装备曲线；
- [ ] 四职业在每阶段 DPS 差距；
- [ ] 饰品叠加是否出现唯一最优解；
- [ ] 事件波次压力与奖励效率；
- [ ] 多人缩放难度与掉落分配；
- [ ] 材料消耗与刷取时间；
- [ ] 数值表与 `06_ITEMS`、`07_WEAPONS_ARMOR`、`11_RECIPES`、`13_DROPS_SPAWN_RATES` 一致。
