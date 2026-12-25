# Veilward Boss 总览

> **状态更新（v0.8.0 Beta）**：本文保留历史设计草案；Weave / Oath / Sigil 系统已取消。当前实现、玩家流程与准确配方请以 [24_PLAYER_GUIDE_zh-CN.md](24_PLAYER_GUIDE_zh-CN.md)、[22_DEV_STATUS.md](22_DEV_STATUS.md) 及代码/本地化为准。

> **2026-12-24 方向调整**：已改为彻底常规化战斗设计，取消 Weave / Woven / Pull / Sever 等系统。本文件及 docs/bosses/ 中残留的旧系统描述属于待改写草案，不再作为实现依据；P1 文档已按当前实现更新。

> 状态：v0.1 Boss 框架草案。每只 Boss 的逐招式详细文档后续放入 `docs/bosses/BOSS_<ID>.md`，使用 `docs/templates/BOSS_TEMPLATE.md`。  
> Boss 名称与内部 ID 按 `04_PROGRESSION.md` 固定。

---

## 1. Boss 总表

| 顺序 | ID | 英文名 | 中文名 | 阶段 | 场地 | 主要召唤方式 | 核心机制 |
|---:|---|---|---|---|---|---|---|
| P1 | `boss_mothlight_matron` | Mothlight Matron | 蛾光之母 | Pre-HM 早期 | Gossamer Reach | `Gossamer Lure` | 织痕/命丝教学，夜蛾弹幕 |
| P2 | `boss_needlefang` | The Needlefang | 针牙 | Pre-HM 中期 | 地下/洞穴 | `Serrated Lure` | 钻地、冲锋、Pull 打断与 Sever 爆发 |
| P3 | `boss_loomwarden` | Loomwarden | 织机守望者 | Pre-HM 后期 | Loom Sanctum | `Loom Seal` | 织机守卫，场地锚点与盾牌 |
| P4 | `boss_unraveling_hand` | The Unraveling Hand | 散线之手 | Pre-HM 终点 | Gossamer Reach/散线裂隙 | `Frayed Offering` | 散线侵蚀，手部弹幕与织痕传染 |
| H1 | `boss_spindle_wraith` | Spindle Wraith | 纺锤幽影 | HM 早期 | Unwoven Depths | `Wraith Spindle` | 瞬移、幽影分身与命丝追踪 |
| H2 | `boss_spoolwyrm` | The Spoolwyrm | 线轴蠕蛇 | HM 中期 | Unwoven Depths | `Spoolwyrm Bait` | 多节蠕虫、线轴轨道、穿墙限制 |
| H3 | `boss_frayed_choir` | The Frayed Choir | 散线唱诗班 | HM 中期 | Unwoven Depths 深层 | `Hymnal of Fraying` | 多目标/声部同步，织痕共鸣 |
| H4 | `boss_stitchwork_colossus` | Stitchwork Colossus | 缝线巨像 | HM 后期 | Unwoven Depths | `Stitchwork Idol` | 大型构装体、场地锚点、拉倒破防 |
| H5 | `boss_unraveling_herald` | The Unraveling Herald | 散线先驱 | HM 终点 | Loom Sanctum 深层 | `Herald Token` | 散线潮汐、多阶段织线审判 |
| PM1 | `boss_loomguard_ascendant` | Loomguard Ascendant | 升格织机守卫 | Post-ML 起点 | Great Loom / Tapestry | `Ascendant Sigil` | 护盾节点、织线拉断、升格机关 |
| PM2 | `boss_mothqueen_ascendant` | Mothqueen Ascendant | 升格蛾后 | Post-ML 前期 | The Tapestry 空中 | `Mothqueen Crown` | 空中追逐、蛾群、鳞粉视野 |
| PM3 | `boss_spindle_of_stars` | The Spindle of Stars | 星纺锤 | Post-ML 中期 | The Tapestry | `Star Spindle Key` | 旋转激光、星丝连接与轨道 |
| PM4 | `boss_frayed_oracle` | The Frayed Oracle | 散线先知 | Post-ML 中期 | The Tapestry | `Frayed Eye` | 预判圈、镜像复制、多层场地 |
| PM5 | `boss_echo_of_unraveler` | Echo of the Unraveler | 散线者回声 | Post-ML 后期 | Great Loom | `Echo Chime` | 回响上一段攻击、残影同步 |
| PM6 | `boss_unwoven_king` | The Unwoven King | 未织之王 | Post-ML 终盘前 | Great Loom | `Unwoven Crown` | 王权领域、断线斩击、多阶段王座 |
| PM7 | `boss_unraveler` | The Unraveler, End of the Tapestry | 散线者·织末 | 终局 | The Great Loom 核心 | `Last Spindle` | 全阶段命运织机终战 |

---

## 2. 详细概要（v0.1）

### P1 Mothlight Matron / 蛾光之母
- 场地：Gossamer Reach 地表丝巢；
- 召唤：`Gossamer Lure`，在 Gossamer Reach 使用；
- 阶段：2 阶段（100%～50%，50%～0%）；
- 招式：扇形蛾鳞、追踪光点、俯冲、召唤小飞蛾、织痕教学节点；
- Weave：攻击织痕目标可触发基础 Pull；非 Weave 可直接输出；
- 掉落：`Mothlight Dust`、`Mothlight Blade/Spindle/Cocoon/Mothling Staff/Thread of Dawn`、`Mothlight Charm`、奖杯/面具；
- 音乐：轻快弦乐 + 玻璃琴 + 飞蛾振翅。

### P2 The Needlefang / 针牙
- 场地：地下洞穴，召唤后形成短暂丝线区域；
- 召唤：`Serrated Lure`，在地下/洞穴使用；
- 阶段：2 阶段；钻地→扑咬→针刺散射；
- 招式：地底突进、针雨、直线冲撞、召唤小针虫；
- Weave：突进落点/线节点可 Pull 打断，Sever 可引爆织痕破防；
- 掉落：`Needle Fang`、P2 武器、`Needlefang Pendant`、奖杯/面具。

### P3 Loomwarden / 织机守望者
- 场地：Loom Sanctum 主厅；
- 召唤：`Loom Seal`，在 Loom Sanctum 祭坛使用；
- 阶段：3 阶段；盾牌→展开织机→核心暴露；
- 招式：盾冲、织机射线、场地锚点拉扯、环形弹幕；
- Weave：连接锚点将 Boss 拉向地面/打断护盾；切断可清除场地织线；
- 掉落：`Warden's Weft`、P3 武器、`Oath Anchor`、`Loomwarden Trophy`；击败后解锁 Oath Slot 1。

### P4 The Unraveling Hand / 散线之手
- 场地：Gossamer Reach 边缘的散线裂隙；
- 召唤：`Frayed Offering`，在裂隙使用；
- 阶段：2 阶段；巨大手掌从地面/裂缝探出；
- 招式：拍击、横向扫动、散线雨、织痕传染、尖刺突刺；
- Weave：织痕可传染到多只手/召唤物，Sever 可清除 Debuff 区域；
- 掉落：`Unraveled Knot`、P4 武器、`Unraveling Band`、奖杯。

### H1 Spindle Wraith / 纺锤幽影
- 场地：Unwoven Depths 一层；
- 召唤：`Wraith Spindle`，在 Unwoven Depths 使用；
- 阶段：2 阶段；实体→幽影分身；
- 招式：瞬移斩、纺锤飞弹、分身交叉、残影追踪；
- Weave：命丝可标记真身，Pull 拉出隐身本体；
- 掉落：`Spindle Wraith Core`、H1 武器、`Wraith's Tension`、奖杯；解锁 Oath Slot 2。

### H2 The Spoolwyrm / 线轴蠕蛇
- 场地：Unwoven Depths 宽阔洞穴或专用腔室；
- 召唤：`Spoolwyrm Bait`，击败任意机械 Boss 后可用；
- 阶段：2 阶段；多节蠕虫，遵循原版蠕虫限制不无脑穿墙；
- 招式：线轴环绕、钻地追踪、弹幕鳞片、断节重组（有限次）；
- Weave：连接多个体节可触发传导/减速，Sever 可切断外环线轴；
- 掉落：`Spoolwyrm Scale`、H2 武器、`Spoolwyrm Sash`、奖杯。

### H3 The Frayed Choir / 散线唱诗班
- 场地：Unwoven Depths 深层唱诗厅；
- 召唤：`Hymnal of Fraying`，机械三王后使用；
- 阶段：3 声部（主唱 + 两侧伴唱）；按血量触发合唱；
- 招式：声波环、追踪音符、织痕共鸣、召唤唱诗灵体；
- Weave：同时给多个声部上织痕，在共鸣时 Sever 打断；
- 掉落：`Choir Shard`、H3 武器、`Frayed Choir Bell`；解锁 Sigil Slot 2 与 Archivist。

### H4 Stitchwork Colossus / 缝线巨像
- 场地：Unwoven Depths 深处大厅；
- 召唤：`Stitchwork Idol`，Plantera 后使用；
- 阶段：2 阶段；巨像站立→倒伏核心；
- 招式：巨拳砸地、缝线扫射、胸口核心、召唤修补体；
- Weave：连接场地锚点拉倒巨像，Sever 破坏修补线；
- 掉落：`Colossus Stitch`、H4 武器、`Colossus Carapace`、奖杯。

### H5 The Unraveling Herald / 散线先驱
- 场地：Loom Sanctum 深层祭坛；
- 召唤：`Herald Token`，Golem 后使用；
- 阶段：3 阶段；使者→散线潮汐→织机审判；
- 招式：散线贯穿、空间裂缝、潮汐 wave、场地织线封锁；
- Weave：利用场地节点与 Sever 清理潮汐；非 Weave 需常规走位；
- 掉落：`Herald's Fray`、H5 武器、`Herald's Seal`、奖杯；击败后与 Moon Lord 共同解锁 Tapestry。

### PM1 Loomguard Ascendant / 升格织机守卫
- 场地：The Great Loom 入口平台；
- 召唤：`Ascendant Sigil`，Moon Lord 后、H5 已击败；
- 阶段：3 阶段；护盾节点→核心暴露→升格超载；
- 招式：漩涡弹幕、节点激光、冲撞、场地缩放；
- Weave：连接并切断节点护盾；Sever 使其超载；
- 掉落：`Ascendant Loomcore`、PM1 武器、`Loomguard Crest`、奖杯；解锁 Weft Trials。

### PM2 Mothqueen Ascendant / 升格蛾后
- 场地：The Tapestry 高空平台；
- 召唤：`Mothqueen Crown`，PM1 后；
- 阶段：3 阶段；空中追逐→鳞粉领域→狂暴俯冲；
- 招式：鳞粉风暴、追踪针翼、俯冲、召唤蛾群；
- Weave：蛾群可被织线连接传导；Pull 可拉低飞行高度；
- 掉落：`Mothqueen Scale`、PM2 武器、`Ascendant Mothwing`、奖杯。

### PM3 The Spindle of Stars / 星纺锤
- 场地：The Tapestry 星织台；
- 召唤：`Star Spindle Key`，PM2 后；
- 阶段：3 阶段；旋转激光、星座连线、核心暴露；
- 招式：旋转星束、星丝轨道、追踪星点、场地星图节点；
- Weave：按星图顺序连接节点可打断旋转/制造输出窗口；
- 掉落：`Star Spindle Core`、PM3 武器、`Starspindle Charm`、奖杯；解锁 Loomquake。

### PM4 The Frayed Oracle / 散线先知
- 场地：The Tapestry 镜面神殿；
- 召唤：`Frayed Eye`，PM3 后；
- 阶段：3 阶段；预判→镜像分身→命运反转；
- 招式：预判圈、镜像弹幕、视线激光、真假场地；
- Weave：织线可标记真身；错误连接假身会触发反击；
- 掉落：`Oracle's Eye`、PM4 武器、`Oracle's Third Eye`、奖杯；解锁 Sigil Slot 3。

### PM5 Echo of the Unraveler / 散线者回声
- 场地：The Great Loom 回廊；
- 召唤：`Echo Chime`，PM4 后；
- 阶段：2 阶段；回响记录→残影协同；
- 招式：复现上一段动作、延迟爆炸、残影交叉、空间收缩；
- Weave：识别并切断残响线可清除延迟攻击；
- 掉落：`Echoing Fray`、PM5 武器、`Echoing Heart`、奖杯；解锁归线者 NPC。

### PM6 The Unwoven King / 未织之王
- 场地：The Great Loom 王座前；
- 召唤：`Unwoven Crown`，PM5 后；
- 阶段：3 阶段；王权领域→王座碎裂→终局暴走；
- 招式：断线斩、王冠射线、场地领域、召唤未织骑士；
- Weave：领域内节点连接可削弱王权护盾；
- 掉落：`Unwoven Crown Shard`、PM6 武器、`Unwoven King's Mantle`、奖杯。

### PM7 The Unraveler / 散线者·织末
- 场地：The Great Loom 核心；
- 召唤：`Last Spindle`，击败全部前 15 个主线 Boss 后，在 Great Loom 核心使用；
- 阶段：4 阶段（或 3 大阶段 + 终局阶段）；
- 招式：
  - 剪切命线（场地分割/织线重构）；
  - 命运回响（复现之前 Boss 代表招式）；
  - 织机核心（旋转/收缩/安全区）；
  - 终末散线（全屏但清晰预兆的终结技）；
- Weave：全场节点收束、切断/连接用于打开输出窗口和安全区；不强制唯一解法；
- 掉落：`The Final Fray`、PM7 武器、`Unraveler's Tear`、终局 Lore、奖杯/面具；
- 击败后：解锁全部 Weft Trials Tier、世界重织状态、NPC 新对话。

---

## 3. Boss 通用规则

### 3.1 公平性与可读性
- 所有高伤害攻击必须有至少 0.5 秒前摇/特效/音效提示；
- 阶段转换必须有明确视觉/声音信号；
- 高难度不得随机组合出无法反应的攻击同时发生；
- 屏幕震动、白闪、粒子总量受 `15_UI_AUDIO_VISUAL.md` 限制；
- 禁止纯随机传送玩家到无落脚点位置；
- 不依赖超长无敌帧或无法躲避的持续伤害。

### 3.2 Weave 交互约束
- 每个 Boss 至少有一个与 Weave 相关的可选交互或机制提示（P1/P2 教学最明显）；
- 不允许必须使用 Weave 才能造成伤害；
- 非 Weave 玩家应能通过正常走位/输出击杀；
- 织线节点数量同屏 ≤ 12，且仅对 Veilward 标签生效。

### 3.3 多人规则
- 服务端权威：生命、阶段、弹幕、场地节点、掉落；
- 玩家数量增加时生命值按 tModLoader 标准/本模组规则缩放（在 `17_BALANCE_NUMBERS.md` 固定）；
- 弹幕和生成数量上限不得随人数无限增长；
- Boss 死亡与奖励分配支持所有在线参与者；
- 中途加入客户端需同步当前阶段/血量/场地节点状态。

### 3.4 掉落通用规则
- 每个 Boss 必掉 1 个核心材料；
- 每阶段提供四职业武器 + 共享/Weave 武器；
- 专家/大师奖励与宝藏袋按 tModLoader 规范实现；
- 稀有掉落只用于额外变体/时装/早期过渡；
- 所有掉落写入 `13_DROPS_SPAWN_RATES.md`；
- 不出现“同阶段唯一解”武器。

---

## 4. 待后续每 Boss 详细文件

后续将按 `docs/templates/BOSS_TEMPLATE.md` 生成并补全：

```text
docs/bosses/BOSS_mothlight_matron.md
docs/bosses/BOSS_needlefang.md
docs/bosses/BOSS_loomwarden.md
docs/bosses/BOSS_unraveling_hand.md
docs/bosses/BOSS_spindle_wraith.md
docs/bosses/BOSS_spoolwyrm.md
docs/bosses/BOSS_frayed_choir.md
docs/bosses/BOSS_stitchwork_colossus.md
docs/bosses/BOSS_unraveling_herald.md
docs/bosses/BOSS_loomguard_ascendant.md
docs/bosses/BOSS_mothqueen_ascendant.md
docs/bosses/BOSS_spindle_of_stars.md
docs/bosses/BOSS_frayed_oracle.md
docs/bosses/BOSS_echo_of_unraveler.md
docs/bosses/BOSS_unwoven_king.md
docs/bosses/BOSS_unraveler.md
```

每个详细文件需要补全：精确 HP/伤害/防御、逐招式前摇/伤害/弹幕数量/冷却、阶段阈值、多人缩放、召唤物/掉落表、音乐/音效、实现备注和测试验收项。
