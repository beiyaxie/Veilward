# Veilward Steam Workshop 页面与发布清单

> 状态：v0.8.0 Beta 发布准备。`description_workshop.txt` 为最终上传文本，本文件同步保存副本与发布检查项。

---

## 1. Workshop 简介（与 `description_workshop.txt` 同步）

### 标题
Veilward / 织命之幕

### 正文

```bbcode
[h1]Veilward / 织命之幕[/h1]
[b]A conventional Terraria content expansion woven around the threads of fate.[/b]

Veilward adds a complete progression line for the four vanilla classes - Melee, Ranged, Magic and Summon - without custom classes, resource bars, or mandatory menus. Everything is built from standard Terraria weapons, armor, accessories, biomes, NPCs, bosses and events.

[h2]Content[/h2]
[list]
[*][b]16 main bosses[/b] - 4 Pre-Hardmode (P1-P4), 5 Hardmode (H1-H5) and 7 Post-Moon Lord (PM1-PM7), each with a summon item, 5 weapons, an accessory, optional armor, trophy, mask and Boss Checklist entry.
[*][b]6 minibosses[/b] - Gossamer Stalker, Spool Mimic, Stitchbound Knight, Needlewing Matriarch, Frayed Echo and Loomguard Prime.
[*][b]5 town NPCs[/b] - The Weaver, Mothkeeper, Spindlewright, The Archivist and The Returned.
[*][b]3 biomes and structures[/b] - Gossamer Reach, the underground Unwoven Depths and Loom Sanctum, and the sky island The Tapestry with the Great Loom arena.
[*][b]Events and challenges[/b] - Mothfall, Silkstorm, Unraveling Tide, Loomquake and the 5-tier Weft Trials with best-time records and rewards.
[*][b]300+ items[/b] - weapons, armor, accessories, materials, summon items, potions, vanity, trophies and masks.
[/list]

[h2]Progression[/h2]
Start in Gossamer Reach and defeat the Mothlight Matron, descend through the caverns and Loom Sanctum, face the Unraveling Hand to open Hardmode, explore the Unwoven Depths and its five Hardmode bosses, then challenge the Moon Lord and The Unraveling Herald to unlock The Tapestry. From there, climb through PM1-PM7 and test your build in the Weft Trials.

[h2]Multiplayer and Configuration[/h2]
Boss summons, events and trials are server-authoritative and synchronized for multiplayer. World generation, event toggles and trial toggles can be configured in the server config.

[h2]Localization[/h2]
English (en-US) and Simplified Chinese (zh-Hans) are included.

[h2]Compatibility and Testing[/h2]
Boss Checklist integration is included. Developer test commands (/vtest) are available to singleplayer hosts and server operators for jumping directly to bosses, gear, events and trials.

[h2]Status[/h2]
Version 0.8.0 Beta. All main content is implemented; visual and audio assets are still prototype-quality and will be refined toward 1.0.0. Balance feedback is welcome.

[h2]Credits[/h2]
Created by beiyaxie. Built with tModLoader. Terraria is a trademark of Re-Logic; this mod is not affiliated with Re-Logic.
```

### 建议标签
`Content`, `Bosses`, `Items`, `NPCs`, `World Generation`

---

## 2. 发布文件检查清单

- [x] `build.txt`：`displayName = Veilward`、`author = beiyaxie`、`version = 0.8.0`
- [x] `description.txt`：Mod 浏览器简介，已移除模板占位
- [x] `description_workshop.txt`：Steam 页面 BBCode，已移除模板占位
- [x] `icon.png`：80×80 正式模组图标
- [x] `icon_small.png`：30×30 小图标
- [x] `tools/qa_check.ps1`：静态 QA 通过（本地化 1316/1316、格式参数一致、673 PNG 校验、装备图集尺寸、资源覆盖、文档物品数与实际 ModItem 类精确一致 337、固定循环表/地标枚举/BossChecklist 规则/Guide 键/BossChoice 键/测试清单自检）
- [x] 本地中英文本地化：1316 键对齐
- [x] 多模组专用服务器兼容冒烟：BossChecklist / RecipeBrowser / MagicStorage / ImproveGame(QoT) / OreExcavator / SilkyUI / SerousCommonLib（9D 通过）
- [x] 玩家完整指南：`docs/24_PLAYER_GUIDE_zh-CN.md`
- [x] 代表美术精修（9H）：P1 蛾光之母、P3 织机守望者、PM1 升格织机守卫、PM7 散线者·织末 Boss 与头部图标，以及 `Unraveler's End`、`Tapestry Breaker` 图标
- [x] 9H 发布前预检：构建 0/0、QA PASS、HJSON 1073/1073、服务器 + BossChecklist 冒烟通过
- [x] 0.8.0 Beta 单机实机验收：玩家按 `docs/25_TEST_PLAN_zh-CN.md` 完成全部 **185/185** 项（2026-12-27）
- [ ] 多人/专用服务器完整实机通测后上传 Workshop
- [ ] Workshop 页面上传后核对标题、简介、图标、标签与版本号
- [ ] 1.0.0 正式发布前继续精修剩余占位美术/音效并再次运行全部 QA

---

## 3. 更新日志

### 0.8.0 Beta（M7 第一批）
- 发布元数据：更新 `build.txt` 为 `0.8.0`，补齐 `description.txt`、`description_workshop.txt` 与正式图标；
- 新增 `README.md`、`docs/23_WORKSHOP_PAGE.md` 与发布检查清单；
- 新增 `tools/qa_check.ps1` 自动化静态 QA：版本号、发布文件、本地化键对齐、内容本地化覆盖、贴图/Boss 头部图标与占位标记检查；
- 同步更新 `docs/17_BALANCE_NUMBERS.md`、`docs/19_QA_ACCEPTANCE.md`、`docs/20_ROADMAP_RELEASE.md`、`docs/22_DEV_STATUS.md`；
- M0–M6 全部内容原型已完成：16 主线 Boss、6 Mini、5 城镇 NPC、3 区域/结构、5 事件/挑战；
- 9C 内容补全：ModItem 总量 305（9V 后 321，9AB 后 323，9AC 后 326，9AD 后 330，9AH 后 334，含 16 个主线 Boss 礼盒与 5 种特色药水、4 件功能型配饰、4 件商店专属消耗品），新增 4 材料、15 饰品、16 额外武器、14 药水、12 时装、3 工具/鱼饵；修复 35 件护甲的 AutoloadEquip 与装备贴图、16 个 Boss 面具标准头图尺寸；
- 9D 验收命令与兼容：新增 `/vtest extra`、`/vtest armor`；完成 BossChecklist / RecipeBrowser / MagicStorage / Quality of Terraria / Ore Excavator 联合加载冒烟；
- 9E 平衡与资源登记：微调 5 件 9C 新物品，QA 增加 PNG 签名与装备图集尺寸校验，资源来源/许可登记完整；
- 9F 商店与氛围：5 个城镇 NPC 接入 18 个新商品，三个群落绑定原版氛围音乐，QA 增加本地化格式参数一致性校验；
- 9G 玩家引导：织机入门/织机抄本支持当前进度动态提示，事件/Mini 材料接入更多配方，新增玩家向完整中文指南 `docs/24_PLAYER_GUIDE_zh-CN.md`；
- 9H M7 收尾：精修 4 个代表 Boss 与 2 把代表武器贴图；旧设计文档统一添加状态横幅并修正世界观文档中的过期系统描述；完成 Workshop 测试版发布前预检；
- 9I 完整实机测试支持：新增 `/vtest hardmode`、`/vtest moonlord`、`/vtest allprogress`，并加入 `docs/25_TEST_PLAN_zh-CN.md` 完整实机测试清单；
- 9J 测试加速：新增 `/vtest cheat`（5 倍移速、快速挖矿/放置、+5000 生命上限、约 0.5 秒复活、无摔落伤害）。

### 0.8.0 Beta 后续更新（9K–9AB）
- 9K–9S：修复游丝原/散织深境/命织天幕生成与传送落点、矿石高亮与名称、核心/守卫柱保护（移除导致栈溢出的 KillTile 覆写并保护脚下命织石）；新增 `/vtest testblade`、`/vtest fixarena`、`/vtest house`；
- 9T：修复 16 把召唤法杖的召唤物伤害为 0 与无攻击逻辑问题（追踪召唤弹 + 本体伤害）；
- 9U–9X：Boss 掉落改为 16 个可右键打开的 Boss 礼盒（必得主材料，10% 奖杯、1/7 约 14.3% 面具），补充满背包提示并修正 Tooltip/文档概率说明；
- 9W：新增 `/vtest craft`（2 个宝箱含全部 43 种配方材料 + 8 种合成站）与 `/vtest site <1-16>` Boss 召唤地点传送，PM1 升格印记同步支持大织机核心；
- 9Y：全部事件新增右下角进度 HUD（波数/剩余时间/整场进度/试炼回响进度）与带编号波次提示，`/vtest status` 显示事件波数与剩余时间；
- 9Z：玩家完成 `docs/25_TEST_PLAN_zh-CN.md` 全部 **185/185** 项实机验收，归档最新 QA 数据（321 物品、1119 本地化键、628 PNG、543 内容类）；单机实机验收通过，多人/兼容/正式美术音效与 Workshop 上传仍待完成。
- 9AA：打磨 Mothfall 强制测试与事件 HUD——白天 `/vtest mothfall` 也能完整持续 3 分钟并标注 `forced`；HUD 增加事件图标、侧边条、进度条高光/边框，并在原版入侵进度条出现时自动上移避让。
- 9AB 内容差异化优化：全部 16 个主线 Boss 体积放大（1.2～1.47 倍，按 60%/30% 血量进入三阶段）、阶段光环/爆发与 4 类新增弹幕模式（螺旋环、追踪光蛾扇、蛇形弹波、丝线地雷）；早期/代表武器加入月牙剑气、回旋、分裂、弹射、连锁、延迟回响、追踪等差异化机制；5 个城镇 NPC 商店新增工具/时装/装饰/信息类与阶段解锁商品；Boss 礼盒改为必得主材料 + 随机 1 把当期武器（二选一）+ 奖杯/面具判定；7 件代表饰品增加连击触发/低血强化/致命保护/事件联动等机制；新增 2 种自定义效果药水（蛾群药剂、织机共鸣药剂）。
- 9AC 战斗手感与深度：Boss 视觉放大但核心受击框缩小 20%–30%（P1/P3/PM1/PM7 手工判定）；阶段转场 1.3–1.5 秒无敌停顿+清弹+震屏+新招式组；6 个 Boss 专属记忆点招式；通用弹幕按 Boss 配色；弹幕≥60 时压缩为高伤害弹；武器 Tooltip 定位标签；4 个代表召唤物独立攻击形态；礼盒武器改为 1/3 概率；P4/H5/PM3 世界光照与粒子变化；3 个事件首通发放饰品；额外 3 件功能配饰与 3 种特色药水；织机指南增加准备清单；试炼生命倍率重调与核心记录光环。
- 9AD 终盘高潮、四职业流派与可感知世界：受击框显式改为视觉 × 0.70–0.80 且阶段只放大视觉；全部 16 Boss 30% 血进入终盘加速（普通间隔 -20%、专属招冷却 -18%、必放专属招、音效/震屏/屏幕边缘尘粒、弹幕颜色加深）；6 专属招前摇 1.1 秒且伤害封顶 40% 最大生命、安全缝隙参数化（H5 潮墙 112px 间距）；同屏弹幕上限参数化（≥60 枚改发 1 枚 1.5× 伤害压缩追踪弹）；四流派（织幕守卫/针翼游猎/星织共鸣/蛾群织令）Tooltip、武器推荐流派与 19 阶段“为什么”准备清单；4 件改变操作的新配饰（织卫反击扣/游猎印记/溢魔披肩/织令哨，集火默认 G 键）；事件首通后续影响（丝暴线轴掉率与夜蛾、潮蚀变体与潮汐痕、回响构装出现率与天幕冷光）；事件 HUD 12 秒“解锁+下一步”完成结算；P4/H5/PM3 世界变化升级（夜蛾、裂缝光斑+敌人 +10%、织机裂纹+核心基础/阶数光环、一次性提示）与两个服务器配置开关；礼盒 Tooltip 写明其余装备需合成。
- 9AE/9AF 可学习循环与规则质变：16 个主线 Boss 各自拥有固定补弹循环表与确定性旋转方向；H2 50% 分裂出独立攻击的分裂体（击杀重创本体 20% 生命）；PM5 55%/30% 召唤回声分身（存活期间本体减伤 50%）；PM7 30% 收拢场地（半径 900→420，紫色尘环边界伤害，攻击频率不变）；四流派主动反馈（织卫破绽必暴 + 反击穿透、游猎势能、满盾受击免费回响、织令军令召唤攻速 +20%）；三事件首通生成存档/同步的可见尘柱标记与发现提示；工具提示与 19 阶段准备行同步新规则。
- 9AI 收尾完善：9C 三件配饰继续机制化（散线晶戒指受击晶弹、针牙指环每 5 次远程命中针爆、纺锤幽影护符每 4 秒双追踪弹）；新增 `/vtest markers` 与 `/vtest rules`；QA 纳入 6 个派生地标类与文档物品数一致性检查（582 内容类 / 1268 键 / 667 PNG / 334 物品）。
- 9AH 收尾完善：PM7 收拢场地改为固定长生命周期避免多人刷新风险；H2 分裂体加入 `CheckDead` 防止本体存活时被单独击杀；织机入门/抄本准备清单按段分行为标题+4 行要点+`⚠` 注意事项；四名商店 NPC 各新增 1 件独家消耗品（织者探线粉笔 / 守蛾人提灯 / 纺锤匠磨刀石 / 记线人野外透镜），带独立图标与双 Buff 效果。
- 9AG 完整分层与深度：固定循环新增 30 tick 形状尘粒预告；其余 10 Boss 获得独立终盘专属招；H2 真正共享血量；PM7 明确不加速提示；四流派 3 件套护甲机制（自动破绽/自动标记/自动 20 护盾/额外召唤栏）；9C 四件配饰机制升级；三把武器右键第二操作；事件与 P4/H5/PM3 永久可右键地标方块（地图可见、发光、不可破坏、旧存档自动补建）；武器定位改数据驱动注册表。
- 9AJ 收尾体验：礼盒随机武器保底（1/3 概率，连续 2 次未中后下一盒必出，按玩家存档）；剩余 6 件 9C 配饰机制化（巨像腰带/先驱徽章/升格壁垒/先知视界/未织王冠指环/终末散线护符）；守幕织刃重斩、针牙连射长矛、星纺法杖连珠与全部召唤法杖右键集火指令；Mothfall 首通奖励（5 蛾落之翼 + 3 蛾光粉）、第 7 个永久可右键地标「蛾落信标」、HUD 结算与通关后夜晚稀有提灯蛾；新增 `/vtest pity`、`/vtest cycle`，地标命令扩为 7 种；QA 583 内容类 / 1277 键 / 668 PNG / 334 物品。
- 9AK 内容补完与引导：归线者新增专属消耗品「归线者引路烛」（耐力+生命之力）；补完最后 2 件 9C 配饰（幕花护符低血绽放、寻脉镜寻脉脉冲）；4 把后期武器右键（终末断刃/终末线弓/未织之王弩炮/未织王冠法杖）；织机入门/抄本追加 Boss 循环小抄，BossChecklist 16 Boss 条目补充规则摘要；Mothfall 信标记录坐标并显示暖金尘柱/首次发现提示；新增 `/vtest resetevents`；QA 584 内容类 / 1292 键 / 669 PNG / 335 物品。
- 9AL 礼盒三选一与规则质变：Boss 礼盒 1/3 保底判定改为掉落「Boss 武器织样」，右键打开三选一卡片面板（原二选一武器 + 对应召唤法杖）；H4 缝线核心（存活减伤 50%、全破破防 +50%）、P4 左右手弱点（每 8 秒轮换，弱侧 +30%/另一侧 -25%）、H3 合唱音符（12 秒内击破打断，失败触发环形音符爆发）；4 个召唤物新增独立形态（H2 线轴蠕虫/PM1 织卫哨兵/PM3 星灵/PM6 未织王庭）；Guide/BossChecklist/QA 同步；QA 587 内容类 / 1310 键 / 672 PNG / 336 物品。
- 9AM 规则质变与召唤物补完：再补 4 个召唤物独立形态（P2 掘牙者/ H3 唱诗幼虫/ H5 先驱使者/ PM5 回声召唤，特殊总数 12/16）；PM1 裁决光柱（每 9 秒 2 道 1 秒预警光柱）、PM4 预知镜爆（每 10 秒预测落点 1.2 秒预警）、H5 双侧潮汐（每 10 秒左右夹击、上下躲避）；4 把武器右键（碎唱刃/缝线炮/先知断刃/回响齐射）；新增 `/vtest bossphase`、`/vtest eventwave`；QA 纳入 5 枚试炼印记并精确校验实际 ModItem 数（593 内容类 / 1316 键 / 673 PNG / 337 物品）。

### M0–M6 摘要
- M1–M2：模组框架、配置、世界进度、测试命令、BossChecklist 接入，移除实验性 Weave/Oath/Sigil 机制；
- M3–M4：Gossamer Reach、P1–P4、Loom Sanctum、Spool Mimic、Silkstorm、The Weaver、Mothkeeper；
- M5：H1–H5、Unwoven Depths、Spindlewright、Stitchbound Knight、Needlewing Matriarch、The Archivist、Unraveling Tide；
- M6：PM1–PM7、The Tapestry、GreatLoomCore 正式竞技场、Frayed Echo、Loomguard Prime、The Returned、Loomquake、Weft Trials、命织天幕敌人与植被。
