# 9AD–9AF 玩家时刻地图（每项改动“玩家在哪个时刻能感受到”）

> 用途：9AC 已解决“有哪些内容”，9AD 解决“这些内容什么时候能被玩家清楚感受到”。  
> 本轮不做实机测试；本表用于指导 1.14 复测与后续评审。

| 改动 | 玩家能感受到的时刻 | 实现位置 |
|---|---|---|
| 受击框 = 视觉 × 0.70–0.80（P1 0.80 / P3 0.79 / PM1 0.75 / PM7 0.72） | 第一次贴近 Boss 挥砍或躲弹时：Boss 看起来很大，但实际命中/被命中范围清楚小一圈；Boss 变大阶段时命中范围不再跟着膨胀 | `BossSpectacleGlobalNPC.GetHitboxRatio` / `OnSpawn` / `PostAI` |
| 30% 终盘高潮（攻击间隔 -20%、专属招冷却 -18%、必放一次专属招、音效/震屏/屏幕边缘尘粒、弹幕颜色加深） | Boss 血量第一次跌破 30% 时：先停顿转场，随后进入专属招的 1.1 秒收缩尘环预警并释放；之后明显感觉“它开始加速了”，屏幕边缘有脉冲、通用弹幕颜色变深 | `BossSpectacleGlobalNPC.OnPhaseChanged` / `PostAI` / `FirePhaseOpening` / `VeilBossPalette` |
| 6 专属招式反制性（≥1.1 秒前摇 + 音效/收缩尘环；安全缝隙；伤害封顶 40% 最大生命；不连续释放） | 第一次遇到专属招时：先看到收缩尘环与听到预警音，再看到可穿过的缺口/走廊；被打中知道疼但不会被满血秒杀；两次专属招之间有明显间隔 | `BossSpectacleGlobalNPC.DrawSignatureTelegraph` / `ExecuteSignature` / `SignatureCooldown` |
| 同屏弹幕上限显式参数（≥60 枚、1500px 范围 → 1 枚 1.5 倍伤害、3.0 速度、1.65 倍体型压缩追踪弹） | 长时间打高弹幕阶段或试炼连战时：画面没有越来越乱，而是突然变成一枚又大又慢的高伤害追踪弹，节奏从“刷屏”转为“单点压力” | `BossSpectacleGlobalNPC.HostileProjectileSoftCap` 等常量 / `FireCompressedBolt` |
| 四流派核心定义 + Tooltip/引导（织幕守卫 / 针翼游猎 / 星织共鸣 / 蛾群织令） | 第一次捡到防具/饰品/武器或打开 `织机入门` 时：Tooltip 直接写出“你玩的是什么流派、核心装备是什么、该带哪瓶药”，准备行按阶段推荐不同流派 | `VeilwardSchools` / `WeaponRoleGlobalItem` / `SchoolIdentityGlobalItem` / `Guide.Prep.*` |
| 织卫反击扣（近战格挡/反击） | 手持近战武器被击中瞬间：伤害数字明显变小（约 -30%），同时自己向攻击者方向弹出一道反击弹；之后 6 秒内不会再次触发 | `AccessoryPolishPlayer.PrepareIncomingHit` / `ResolveIncomingHit` |
| 游猎印记（远程标记暴击） | 远程命中敌人时：敌人头顶出现粉色标记与尘粒；继续射击时伤害更高，暴击时额外飞出一枚追踪弹 | `HuntersSigil`、`HuntMarkBuff`、`AccessoryPolishPlayer.ModifyHitNPCWithProj` / `OnHitNPCWithProj` |
| 溢魔披肩（魔力溢出转护盾） | 满蓝站桩/输出时：角色周围开始出现蓝色盾粒，约 4 秒叠满；被击中时伤害被削减且盾粒爆散，盾值下降 | `AccessoryPolishPlayer.UpdateManaOverflowShield` / `PrepareIncomingHit` / `ResolveIncomingHit` |
| 织令哨（召唤集火指令，默认 G 键） | 带召唤物时按下 G：所有召唤物同时转向光标附近敌人并各射出一枚追踪弹，目标处爆出紫色尘环；4 秒后才能再次下令 | `Veilward.FocusCommandKeybind`、`AccessoryPolishPlayer.TryWeaversFocusVolley` |
| 事件首通后续影响（丝暴线轴掉率/夜蛾、潮汐痕迹/潮蚀变体、天幕环境光/回响构装出现率） | 首通后再次进入对应群落或再次打同一个事件时：掉落更多、夜晚蛾更多、深处能遇到潮蚀变体、天幕更冷更亮、织机震荡第 3–4 波出现更多回响构装 | `EventAftermathGlobalNPC`、`TideEnemies`、`GossamerMoth`、`QuakeEnemies`、`LoomquakeSystem`、`WorldShiftSystem` |
| 事件 HUD 结束提示“解锁内容 + 下一步” | 事件结束的那一秒：右下角波次条消失后出现约 12 秒的完成结算面板，两行分别写解锁内容与下一步；聊天栏首通消息同步写清去哪制作/挑战 | `EventProgressHudSystem.DrawCompletionSummary`、`Events.*.HudSummary` |
| 世界状态变化与一次性提示（P4/H5/PM3） | 击败 Boss 后第一次重新踏入对应群落：聊天栏出现一次“世界变了”提示；天空/裂缝/织机裂纹光照与粒子持续存在，H5 后深处敌人带紫色微尘且更疼但不变多，PM3 后大织机核心出现基础光环 | `WorldShiftSystem`、`EventAftermathGlobalNPC` |
| 配置开关（`EnableWorldStateChanges` / `EnableEventAftermath`） | 服务器管理员关闭开关后：上述视觉、生成变化和一次性提示全部消失，但 Boss/事件本体与奖励仍正常 | `VeilwardServerConfig` |
| 礼盒 Tooltip 写明“其余装备需合成” | 打开任意 Boss 礼盒查看 Tooltip 时：1/3 武器概率后紧跟“其余武器、护甲与饰品需用主材料在制作站合成” | `Localization/*.hjson` 礼盒 Tooltip |
| 准备清单升级为“为什么” | 每次使用 `织机入门/抄本`：第三行不再只有装备清单，而是直接点名推荐流派、9AC 新药水、功能型饰品，并附该 Boss 专属招/安全区提醒 | `VeilwardGuide.GetPreparationHintKey`、`Guide.Prep.*` |
| 试炼阶梯与核心记录光环 | 通关试炼后回到大织机核心：光环比原来更密更快更亮；未通关任何阶但击败 PM3 时也能看到淡色基础环，明确提示“这里记录你的进度” | `WeftTrialSystem`、`WorldShiftSystem` |
| 固定可学习循环（9AE/9AF） | 同一个 Boss 死几次后：你会发现补弹顺序每次都一样（如 PM1 螺旋→追踪→蛇波→地雷），螺旋/地雷的方向也按循环步数固定，能提前走位 | `BossSpectacleGlobalNPC.BossPatternCycles` / `GetPatternForPhase` / `PatternStep` |
| H2 分裂体（9AE/9AF） | 线轴蠕蛇到 50% 时：聊天提示分裂、第二条蛇身从另一侧出现并独立攻击；击杀分裂体时本体血条瞬间掉 20% 并弹出金色伤害数字 | `SpoolwyrmTwin`、`BossRuleGlobalNPC.SpawnSpoolwyrmTwin` |
| PM5 回声分身（9AE/9AF） | 55% / 30% 时：紫色分身出现并以尘线连向本体；分身活着时打本体伤害只有一半，先打掉分身立刻恢复完整伤害 | `EchoMirage`、`BossRuleGlobalNPC.ApplyEchoMirageReduction` |
| PM7 收拢织幕（9AE/9AF） | 30% 后：场地出现紫色尘环并慢慢向你收拢；走出环外会被拉回并持续受伤，Boss 出招速度不变，紧张感来自“站位空间越来越小” | `TapestryClosingField`、`BossRuleGlobalNPC.SpawnClosingField` |
| 流派主动反馈（9AE/9AF） | 守卫格挡后看到 `织幕破绽` 图标、下一刀必暴；游猎击杀标记敌人刷新 `游猎势能`；共鸣满盾受击时目标处炸出回响；织令集火后召唤物攻速明显变快 3 秒 | `GuardOpeningBuff` / `HuntMomentumBuff` / `CommandersOrdersBuff`、`AccessoryPolishPlayer`、`MinionCombatHelper` |
| 事件首通可见世界标记（9AE/9AF） | 首通丝暴/潮汐/织机震荡后回到通关位置：能看到一根持续发光的尘柱与地面光环；首次靠近弹出发现提示；读档/联机后仍在 | `VeilwardWorld` 标记坐标、`WorldShiftSystem.UpdateEventMarker` |
| 固定循环预告（9AG） | 死几次后你会发现下一招前约 0.5 秒会出现对应尘粒形状与音效（环/锥形/蛇形/目标四周点），可以提前走位 | `BossSpectacleGlobalNPC.DrawPatternTelegraph` |
| 10 个新增终盘专属招（9AG） | 每个主线 Boss 在 30% 转场后都会进入自己的终盘招式（如 P2 针雨十字、PM3 星轨风车、PM6 未织裁决），不再是同一套通用环形弹 | `BossSpectacleGlobalNPC.ExecuteFinaleSignature` |
| H2 真正共享血量（9AG） | 50% 分裂后两条蛇血条完全同步：打任意一条另一条同步掉血；两条一起死且只结算一次击杀 | `BossRuleGlobalNPC.TransferSplitDamage`、`PostAI` |
| 流派护甲套装效果（9AG） | 穿齐 3 件本流派护甲后：守卫每 12 秒自动获得必暴破绽；游猎每 8 秒自动标记；共鸣满蓝自动叠 20 护盾；织令多 1 个召唤位 | `VeilwardSchools.Has*Set`、`AccessoryPolishPlayer` |
| 9C 配饰机制升级（9AG） | 线轴石护符静止 1 秒后防御提升并免疫击退；唱诗共鸣/蛾后帷幕/星纺聚焦每 5–6 次对应命中触发额外回响/追踪蛾弹/星弹并回蓝 | `AccessoryPolishPlayer`、`ExtendedAccessories` |
| 武器右键第二操作（9AG） | 张力丝/守望经线右键可引爆已布置/飞行中的弹幕；纺锤连射右键变为 3 发高伤穿透集束 | `TensionWire`、`WardensWarp`、`SpindleVolley`、`WeaponSecondaryPlayer` |
| 真实地标方块与旧存档迁移（9AG） | 首通事件与 P4/H5/PM3 后地表出现真正可右键、地图可见、发光且不可破坏的方碑；旧存档进入群落自动补建；关闭世界状态开关则不生成 | `Content/Tiles/EventMarkerTiles.cs`、`EventWorldMarkers`、`WorldShiftSystem.EnsureWorldMarkersServerSide` |
| 引导分页与商店专属（9AH） | 使用织机入门/抄本时准备清单变成多行标题+要点+⚠注意，不再挤成一行；四个城镇 NPC 商店出现各自专属的消耗品（粉笔/提灯/磨刀石/透镜），用完获得两种实用 Buff | `VeilwardGuide.SendPreparationHint`、`ShopExclusiveConsumables.cs`、各 NPC `AddShops` |
| 更多 9C 配饰机制与测试命令（9AI） | 散线晶戒指受击自动放晶弹；针牙指环每 5 次远程命中引爆针爆；纺锤幽影护符每 4 秒自动放出追踪幽影弹；`/vtest markers` 一次摆出 6 种地标，`/vtest rules` 直接把 H2/PM5/PM7 压到规则阈值 | `AccessoryPolishPlayer`、`ExtendedAccessories`、`VeilwardTestCommand` |
| 礼盒武器保底（9AJ） | 连续两个礼盒都没出随机武器时，第三个礼盒右键必出当期随机武器；计数随角色存档保留，`/vtest pity 2` 可立刻验证 | `BagPitySystem.cs`、`BossBags.cs`、`VeilwardTestCommand.cs` |
| 最后 6 件 9C 配饰机制化（9AJ） | 巨像腰带挨打 3 次自动震地；先驱徽章暴击四连追加追踪弹；升格壁垒定时充能挡伤反击；先知视界暴击回蓝+裁决；未织王冠指环命中六连引发新星；终末散线护符命中八连回血+回响 | `AccessoryPolishPlayer`、`ExtendedAccessories` |
| 更多武器第二操作（9AJ） | 守幕织刃右键重斩、针牙连射右键长矛、星纺法杖右键三连追踪星弹；任意召唤法杖右键让全部召唤物立刻集火一轮 | `WardensLoomblade`、`NeedlefangRepeater`、`StarspindleWeapons`、`SummonWeaponBase`、`WeaponRoleGlobalItem` |
| Mothfall 首通完成体验（9AJ） | 第一次自然结束蛾落之夜后，聊天栏广播并发放 5 蛾落之翼+3 蛾光粉，右下角弹出结算面板，附近留下可右键的暖金「蛾落信标」；之后夜晚游丝原偶遇稀有提灯蛾 | `MothfallSystem`、`MothfallRelicTile`、`EventProgressHudSystem`、`GossamerMoth`、`WorldShiftSystem` |
| 调试命令继续补齐（9AJ） | `/vtest cycle` 直接查看当前 Boss 的固定循环与下一招倒计时；`/vtest markers` 一次摆出 7 种地标；`/vtest pity` 查看/设置礼盒保底计数 | `VeilwardTestCommand`、`BossSpectacleGlobalNPC` |
| 归线者引路烛（9AK） | 在归线者商店看到专属的暖金色引路烛，点用后同时获得 4 分钟耐力与生命之力，补齐全五名城镇 NPC 的独家消耗品 | `ReturnedsWaylight`、`Returned.AddShops`、`ShopExclusiveConsumables.cs` |
| 最后两件 9C 配饰机制（9AK） | 低血时幕花护符自动绽放回血+两枚追踪花弹；寻脉镜每隔一段时间向附近敌人放出寻脉追踪弹，同时保留探宝/探敌视觉 | `AccessoryPolishPlayer`、`ExtendedAccessories` |
| 四把后期武器右键（9AK） | 终末断刃右键大范围断界斩；终末线弓右键三线扇形箭；未织之王弩炮右键王冠长矛；未织王冠法杖右键四枚追踪星弹 | `UnravelerWeapons.cs`、`UnwovenKingWeapons.cs`、`WeaponSecondaryPlayer` |
| 织机抄本 Boss 循环小抄（9AK） | 使用织机入门/抄本后直接在聊天栏看到当前或下一个 Boss 的固定循环、下一招倒计时，以及 H2 共享血量 / PM5 分身 / PM7 收拢织幕等规则提醒；BossChecklist 条目中也写着同样规则 | `VeilwardGuide.SendBossLoopHint`、`LoomPrimer`、`LoomCodex`、`BossChecklistIntegration` |
| 蛾落信标光柱与提示（9AK） | 通关蛾落后回到游丝原，远远能看到暖金色尘柱和地面光环；走近时弹出信标提示，旧存档补建后也会出现 | `VeilwardWorld.MothfallMarkerX/Y`、`WorldShiftSystem.UpdateEventMarker`、`MothfallSystem` |
| 一键重置事件测试（9AK） | `/vtest resetevents` 后事件首通、冷却、地标坐标和试炼记录清空，可立刻重新测试首通奖励/信标/HUD；已有地标方块不会删除 | `MothfallSystem.ResetForTesting` 等事件系统、`VeilwardWorld.ResetEventProgressForTesting`、`VeilwardTestCommand` |
| 礼盒三选一（9AL） | 礼盒保底/1/3 成功时掉落「Boss 武器织样」，右键弹出三张武器卡片（原二选一武器 + 对应召唤法杖），左键选中心仪武器并消耗织样，点外部/X 可反悔不消耗 | `BossWeaponToken`、`BossChoiceUIState`、`BossWeaponChoices`、`PityWeaponDropRule` |
| H4 缝线核心（9AL） | 巨像半血后身边浮出 3 枚金线核心，不拆核心打本体明显变慢；拆完核心后巨像短暂罚站并更脆，适合集火 | `BossRuleGlobalNPC`、`StitchCore`、`BossMechanics.H4*` |
| P4 左右手弱点（9AL） | 散线之手半血后左右两侧每 8 秒轮换金色弱点，从弱侧打伤害更高，打错侧明显刮痧 | `BossRuleGlobalNPC`、`BossMechanics.HandWeakStart` |
| H3 合唱音符（9AL） | 唱诗班半血后召出 3 枚紫色音符并倒计时：12 秒内全拆可打断合唱并让 Boss 破防；超时则吃一圈音符爆发 | `BossRuleGlobalNPC`、`ChoirNote`、`ChoirNoteProjectile` |
| 4 个召唤物新形态（9AL） | H2 线轴蠕虫双叉弹、PM1 织卫哨兵贯穿光矛、PM3 星灵五连星弹、PM6 未织王庭双发重弹，蓄力发光与弹道明显不同 | `MinionCombatHelper`、各 `*MinionProjectile` |
| 又 4 个召唤物新形态（9AM） | P2 掘牙者双发弧形咬、H3 唱诗幼虫穿透音波、H5 先驱使者两侧裂隙双弹、PM5 回声召唤高速弹+大号回声弹；特殊形态召唤物累计 12/16 | `MinionCombatHelper`、各 `*MinionProjectile` |
| PM1 裁决光柱（9AM） | 升格织机守卫半血后，脚下与预测位置每隔约 9 秒出现金色光圈，1 秒后光柱落下；看到光圈走出即可 | `BossRuleGlobalNPC`、`RuleStrikeProjectile`、`BossMechanics.Pm1RuleStart` |
| PM4 预知镜爆（9AM） | 散线先知半血后每隔约 10 秒在预测位置留下粉色镜爆标记，1.2 秒后炸开；保持移动可躲 | `BossRuleGlobalNPC`、`RuleStrikeProjectile`、`BossMechanics.Pm4RuleStart` |
| H5 双侧潮汐（9AM） | 散线先驱半血后每隔约 10 秒从左右各推来一道紫色潮墙；上下移动穿过中间安全带即可 | `BossRuleGlobalNPC`、`HeraldTideProjectile`、`BossMechanics.H5RuleStart` |
| 再 4 把武器右键（9AM） | 碎唱刃右键和声大斩、缝线炮右键重型炮弹、先知断刃右键预知大斩、回响齐射右键五连宽扇面 | `ChoirWeapons`、`ColossusWeapons`、`OracleWeapons`、`EchoWeapons`、`WeaponSecondaryPlayer` |
| 快速阶段/波次测试（9AM） | `/vtest bossphase 30` 把活跃 Boss 直接压到 30% 终盘；`/vtest eventwave 3` 把当前事件跳到第 3 波，便于反复测转场与波次 | `VeilwardTestCommand`、事件系统 `SetWaveForTesting` |
