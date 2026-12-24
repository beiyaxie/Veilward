# Veilward 武器、护甲、饰品、Oath / Sigil 数值规格

> 状态：v0.1 设计数值草案。最终数值在 `17_BALANCE_NUMBERS.md` 中按阶段验证后锁定。  
> 核心原则：四职业均有阶段装备；Weave 只作用于 Veilward 标记内容；Oath/Sigil 为可选构筑。

---

## 1. 阶段数值基准（草案）

| 阶段 | 目标武器单次伤害 | 目标持续 DPS | 玩家目标防御 | Boss 目标生命区间 | Boss 目标 TTK |
|---|---:|---:|---:|---:|---:|
| 早期 Pre-HM | 12～24 | 40～80 | 0～12 | 1,500～3,000 | 45～75 秒 |
| 中期 Pre-HM | 20～38 | 80～140 | 10～20 | 3,000～6,000 | 60～100 秒 |
| 后期 Pre-HM | 35～60 | 150～260 | 18～30 | 6,000～12,000 | 70～120 秒 |
| 早期 HM | 55～90 | 260～450 | 28～45 | 15,000～28,000 | 75～130 秒 |
| 中期 HM | 85～140 | 450～800 | 42～65 | 30,000～60,000 | 80～150 秒 |
| 后期 HM | 130～220 | 800～1,400 | 60～90 | 65,000～120,000 | 90～160 秒 |
| Post-ML 前期 | 220～350 | 1,400～2,400 | 85～120 | 130,000～300,000 | 90～160 秒 |
| Post-ML 中期 | 320～520 | 2,400～4,000 | 110～150 | 300,000～650,000 | 90～170 秒 |
| Post-ML 终局 | 500～900 | 4,000～7,000 | 140～200 | 650,000～1,500,000 | 120～220 秒 |

说明：
- 以上为设计区间，不是强制实现值；
- 专家/大师/多人模式按 tModLoader 与 `17_BALANCE_NUMBERS.md` 规则缩放；
- 不通过单纯堆血量制造难度，Boss 机制与招式决定实际挑战。

---

## 2. Boss 武器定位（16 × 5）

> 每只主线 Boss 提供：一把近战、一把远程、一把魔法、一把召唤、一把共享/Weave 武器。具体英文/中文名称见 `06_ITEMS.md` 第 3 节。  
> 所有武器 `item_weapon_*` 内部 ID 从英文名自动生成，示例：`Mothlight Blade` → `item_weapon_mothlight_blade`。

| Boss | 近战定位 | 远程定位 | 魔法定位 | 召唤定位 | 共享/Weave 武器 |
|---|---|---|---|---|---|
| P1 Mothlight Matron | 快速短剑，命中施加织痕 | 三连发纺锤，轨迹稳定 | 光茧法杖，延时爆炸 | 小蛾追踪召唤 | 首次教学织线：命中上织痕 |
| P2 The Needlefang | 穿刺阔剑，叠层爆发 | 连弩，高单发/低攻速 | 针晶散射，穿透 | 钻地牙虫召唤 | Pull 教学：拉紧造成牵引/打断 |
| P3 Loomwarden | 攻防一体织刃 | 散射纺锤连射 | 经线射线，持续照射 | 架设织机哨卫 | Sever 教学：切断引爆织痕 |
| P4 The Unraveling Hand | 高伤慢速手刃 | 散线弩，弹射 | 散线射线，衰减穿透 | 手骸近战召唤 | 织痕扩散/传染 |
| H1 Spindle Wraith | 高速双刃 | 幽影连弓 | 幽影追踪弹 | 幽影灵体召唤 | 隐身后留下线连接 |
| H2 The Spoolwyrm | 长柄/链锤 | 线轴穿透炮 | 盘绕光束 | 线虫召唤 | 线轴轨道连接多个目标 |
| H3 The Frayed Choir | 范围斩击 | 扇形赞美诗弓 | 三段蓄力安魂弹 | 合唱灵体三联 | 多目标织痕 + 共鸣爆炸 |
| H4 Stitchwork Colossus | 巨针重击 | 缝线重炮 | 符杖范围法阵 | 缝卫巨像召唤 | 锚点连接/拉倒 |
| H5 The Unraveling Herald | 长刃斩击 | 长弓蓄力穿透 | 散线射线分裂 | 使者召唤 | 先驱经线，连接全场节点 |
| PM1 Loomguard Ascendant | 织刃连斩 | 织卫连发 | 经线折射 | 织卫哨兵 | 节点护盾破坏与牵引 |
| PM2 Mothqueen Ascendant | 双爪连击 | 针弓散射 | 翼杖追踪弹 | 蛾群召唤 | 蛾丝附着与引爆 |
| PM3 Spindle of Stars | 星刃旋转 | 星纬蓄力弓 | 星纺光束 | 星灵召唤 | 星丝连接星体 |
| PM4 Frayed Oracle | 预判斩击 | 凝视狙击 | 预言延迟爆炸 | 回声召唤 | 镜像/预言织线 |
| PM5 Echo of the Unraveler | 回响连斩 | 回响齐射 | 回响线杖 | 回响召唤 | 重复上一段织线效果 |
| PM6 Unwoven King | 王刃重击 | 王弩高穿透 | 王冠法阵 | 王庭召唤 | 未织线，不连接同色目标 |
| PM7 The Unraveler | 终末断刃 | 终线弓 | 终局法杖 | 终织召唤 | 终末命丝，全屏节点收束 |

### 2.1 武器通用规则
- 每把武器在 `07` 最终实现前补全：
  - 伤害、击退、使用时间、弹药/魔力消耗、暴击率、弹速；
  - 弹幕 ID、穿透/追踪/范围；
  - Weave 标签与交互；
  - 合成材料/掉落来源；
  - 中英文 Tooltip。
- 不允许同阶段某一把武器无条件覆盖同职业全部武器；
- 共享/Weave 武器通常稍低于纯输出武器，但提供破招、续航或机动；
- 不要求非 Weave 构筑使用织线武器才能打 Boss；
- `Pull/Sever` 的交互只对带标签内容生效。

---

## 3. 护甲路线（10 条，约 35 件）

### 3.1 数值基准
- 护甲防御按阶段基准控制在原版同阶段 ±15% 范围内；
- 一套护甲提供：单件防御 + 套装奖励 + 1～2 个特色属性；
- 不授予必须依赖 Weave 才能触发的被动（除非该套明确为 Weave 装备）；
- 四职业每阶段至少有一条可用路线。

### 3.2 路线表

| 路线 | 英文名 | 中文名 | 阶段 | 职业覆盖 | 件数 | 套装效果方向（草案） |
|---|---|---|---|---|---:|---|
| L1 | Gossamer Armor | 游丝套 | Pre-HM | 魔法/召唤（双头） | 4 | 魔法命中留下织痕；召唤物攻击带织痕目标时额外伤害 |
| L2 | Needlefang Armor | 针牙套 | Pre-HM | 近战/远程（双头） | 4 | 近战/远程暴击叠加针痕；触发 Sever 时额外爆发 |
| L3 | Loomwarden Armor | 守幕套 | Pre-HM | 近战/坦克 | 3 | 受击获得减伤/格挡；提高张力上限 |
| L4 | Spindle Wraith Armor | 纺锤幽影套 | HM | 近战/远程（双头） | 4 | 移动/冲刺后下一击强化；命中生成短暂命丝 |
| L5 | Frayed Armor | 散线套 | HM | 魔法/召唤（双头） | 4 | 持续伤害与织痕扩散；召唤物继承部分织痕层数 |
| L6 | Herald Armor | 先驱套 | HM | 全职业/Weave | 3 | 提高张力效率与 Sever 爆发；适合通用构筑 |
| L7 | Loomguard Ascendant Armor | 升格织卫套 | Post-ML | 近战 | 3 | 格挡/反击与织线护盾；受击释放织线冲击 |
| L8 | Mothqueen Ascendant Armor | 升格蛾后套 | Post-ML | 远程/召唤（双头） | 4 | 飞行/机动强化；针翼/蛾群与织痕联动 |
| L9 | Starweave Armor | 星织套 | Post-ML | 魔法 | 3 | 星丝连锁、魔力回复与法术织痕 |
| L10 | Unraveler Armor | 散线者套 | Post-ML | 全职业/高风险 | 3 | 低血量/高风险高收益，Sever 与终局资源联动 |

最终每件防御/加成、配方、Boss 来源写入 `06_ITEMS.md` / `11_RECIPES.md` / `17_BALANCE_NUMBERS.md`。

---

## 4. 饰品与移动装备（24 件）

| 阶段 | 饰品 | 定位/效果方向 |
|---|---|---|
| Pre-HM | Mothlight Charm / 蛾光护符 | 提高织痕持续时间/基础张力 |
| Pre-HM | Needlefang Pendant / 针牙坠饰 | 暴击/穿刺，Sever 后短暂增益 |
| Pre-HM | Loomstep Boots / 织步靴 | 移动速度/基础跳跃 |
| Pre-HM | Oath Anchor / 誓约锚饰 | 提高 Oath 切换便利/轻微 Oath 效果 |
| Pre-HM | Gossamer Wings / 游丝翼 | 早期有限飞行/缓降（Pre-HM 后段或 HM 过渡） |
| Pre-HM | Threadbound Band / 缚线指环 | 张力获取/命丝距离 |
| HM | Wraith's Tension / 幽影张力 | 闪避/冲刺后张力恢复 |
| HM | Spoolwyrm Sash / 线轴腰带 | 弹幕/召唤物相关 |
| HM | Frayed Choir Bell / 散线唱铃 | 多目标织痕与共鸣 |
| HM | Colossus Carapace / 巨像甲壳 | 防御/受击反击锚定 |
| HM | Herald's Seal / 先驱封印 | Weave 技能冷却/爆发 |
| Post-ML | Loomguard Crest / 织卫纹章 | 护盾/格挡与团队减伤 |
| Post-ML | Ascendant Mothwing / 升格蛾翼 | 飞行时间/机动强化 |
| Post-ML | Starspindle Charm / 星纺护符 | 星丝/连锁伤害 |
| Post-ML | Oracle's Third Eye / 先知第三眼 | 闪避/预判提示 |
| Post-ML | Echoing Heart / 回响之心 | 重复上一段伤害/技能 |
| Post-ML | Unwoven King's Mantle / 未织王披风 | 高风险增伤/减益抗性 |
| Post-ML | Unraveler's Tear / 散线者之泪 | 终局生存/复活/濒死强化 |
| Post-ML | Weaver's Stitch / 织者缝线 | Oath/Sigil 构筑辅助 |
| Post-ML | Warden's Warp Cloak / 守幕经线披风 | 防御/团队保护 |
| HM/Post | Mothkeeper's Charm / 守蛾人护符 | 探索/照明/掉落辅助 |
| HM/Post | Spindlewright's Loupe / 纺锤匠放大镜 | 制作/材料获取辅助 |
| HM/Post | Archivist's Lens / 记线人透镜 | 发现隐藏节点/事件提示 |
| Post-ML | Returned's Charm / 归线者护符 | 终局综合辅助 |

- 具体数值/冷却/叠加规则在 `07` 实现时补充；
- 不允许所有饰品无条件叠加导致数值爆炸；
- 每个阶段至少有一个移动类或生存类选择。

---

## 5. Oath 具体效果草案（12）

| Oath | 核心收益 | 明确代价 | 解锁 |
|---|---|---|---|
| Oath of the Loom / 织机誓约 | 织痕 +2 持续、张力获取 +10% | 无明显代价，默认教学誓约 | P3 / Loom Altar |
| Oath of the Moth / 飞蛾誓约 | 移速/跳跃/闪避提升 | 防御 -10% | P1 / 早期 |
| Oath of the Spindle / 纺锤誓约 | 攻速 +12%，Weave 触发更快 | 防御 -8%，张力自然恢复 -15% | H1 |
| Oath of the Warden / 守望誓约 | 减伤/护盾/团队保护 | 输出 -12% | P3 |
| Oath of the Unraveler / 散线誓约 | Sever 爆发 +25%，织痕上限 +1 | 最大生命 -10% | H3 |
| Oath of the Mothkeeper / 守蛾誓约 | 召唤物/蛾群 +20% 相关效果 | 武器直接伤害 -10% | H2 |
| Oath of the Weaver / 织命誓约 | 张力上限 +25，技能冷却 -15% | 武器伤害 -8% | H4 |
| Oath of the Frayed / 散线之誓 | 持续伤害/崩解 +25% | 初始爆发 -15% | H5 |
| Oath of the Needle / 针誓约 | 暴击/穿甲 +15%，单体强化 | 范围/清怪 -15% | PM1 |
| Oath of the Warp / 经线誓约 | 牵引/固定/区域控制强化 | 位移/范围伤害 -10% | PM2 |
| Oath of the Weft / 纬线誓约 | 多目标连接传导 +20% | 单目标伤害 -10% | PM3 |
| Oath of the Last Thread / 终线誓约 | 濒死/终结伤害与生存能力 | 容错低，受击惩罚更重 | PM6/终局 |

> 以上为方向草案；精确数值和条件在 `17_BALANCE_NUMBERS.md` 中测试并锁定；所有 Oath 都不得成为唯一解。

---

## 6. Sigil 效果方向（20）

| 阶段 | Sigil | 主要方向 | 备注 |
|---:|---|---|---|
| Pre-HM | Sigil of Gossamer / 游丝符印 | 织痕持续/张力 | 基础 |
| Pre-HM | Sigil of the Needle / 针符印 | 暴击/穿甲 | 输出 |
| Pre-HM | Sigil of the Cocoon / 茧符印 | 防御/恢复 | 生存 |
| Pre-HM | Sigil of Loomstep / 织步符印 | 移动 | 探索 |
| HM | Sigil of the Spindle / 纺锤符印 | 攻速/张力 | 循环 |
| HM | Sigil of the Frayed / 散线符印 | 持续伤害 | 异常 |
| HM | Sigil of the Choir / 唱诗符印 | 多目标/辅助 | 团队 |
| HM | Sigil of Stitching / 缝线符印 | 减伤/修复 | 生存 |
| HM | Sigil of the Herald / 先驱符印 | Weave 触发 | 通用 |
| HM | Sigil of the Spool / 线轴符印 | 召唤/弹幕 | 召唤/远程 |
| HM | Sigil of the Warden / 守望符印 | 团队/防御 | 辅助 |
| Post-ML | Sigil of the Ascendant / 升格符印 | 综合强化 | 平衡 |
| Post-ML | Sigil of the Mothqueen / 蛾后符印 | 飞行/机动 | 探索/战斗 |
| Post-ML | Sigil of Starweft / 星纬符印 | 魔法/星织 | 魔法 |
| Post-ML | Sigil of the Oracle / 先知符印 | 预判/闪避 | 容错 |
| Post-ML | Sigil of the Echo / 残响符印 | 复现/残影 | Weave 进阶 |
| Post-ML | Sigil of the Unwoven / 未织符印 | 高风险爆发 | 风险构筑 |
| Post-ML | Sigil of the Tapestry / 命织符印 | 终局综合 | 通用 |
| Post-ML | Sigil of Trials / 试炼符印 | Weft Trials 挑战 | 挑战 |
| Post-ML | Sigil of the Last Thread / 终线符印 | 终局防御/复活辅助 | 生存 |

> Sigil 可升级或分级，具体升级材料、数值和槽位规则在 `07` 最终确定；不允许全部无条件同时生效，最多装备 2～3 个。

---

## 7. 获取与升级链原则

- 每个 Boss 必掉 1 个核心材料，足够制作该阶段至少 1 件核心装备；
- 核心装备 100% 可用必掉材料制作，不依赖低于 5% 的单次掉落；
- 稀有额外掉落只提供外观、额外变体、早期过渡或收藏；
- 不允许出现“打完 Boss 没有任何实用提升”；
- 每个阶段至少有四职业各 1 把可用武器、1 套护甲或饰品；
- 升级链不能出现空档超过一个主要原版阶段；
- 所有装备在 `06_ITEMS.md`、`11_RECIPES.md`、`13_DROPS_SPAWN_RATES.md` 中有对应条目；
- 后续内容加入不淘汰已有装备，保持旧装备在对应阶段可用。

---

## 8. 待后续锁定

- [ ] 每件武器完整数值与弹幕；
- [ ] 每件护甲单件防御/套装效果精确数值；
- [ ] 每个饰品精确效果/冷却；
- [ ] Oath / Sigil 精确数值与解锁来源；
- [ ] 所有武器/装备的中英文 Tooltip；
- [ ] 数值验证记录。
