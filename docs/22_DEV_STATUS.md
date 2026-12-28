# Veilward 开发总览与开发思路（持续更新）

> 更新时间：2026-12-27。本文用于在长线开发中快速回顾已完成内容、架构约定与下一步计划。

## 1. 当前里程碑

| 阶段 | 状态 | 已完成重点 |
|---|---|---|
| M1 基础框架 | 完成 | 模组入口、配置、世界进度、测试命令、BossChecklist 2.x 接入 |
| M2 实验系统移除 | 完成 | 彻底移除 Weave / Woven / Tension / Pull / Sever / Oath / Sigil 面板与相关测试内容 |
| M3 Gossamer Reach + P1 | 完成 | 游丝原世界生成、Mothlight Matron、The Weaver、P1 武器/护甲/饰品/召唤/奖杯/面具、Mothfall |
| M4 Pre-Hardmode 主线 | 完成 | P2 The Needlefang、P3 Loomwarden、P4 The Unraveling Hand；Loom Sanctum；Spool Mimic；Silkstorm 基础；Mothkeeper；P1–P4 装备闭环与收藏品 |
| M5 Hardmode 主线 H1–H5 | 完成 | Spindle Wraith、The Spoolwyrm、The Frayed Choir、Stitchwork Colossus、The Unraveling Herald；Unwoven Depths；Spindlewright；H1–H5 全部装备、收藏品、BossChecklist |
| M5 Hardmode 收尾 | 基本完成 | M3 Stitchbound Knight、M4 Needlewing Matriarch、Archivist 城镇 NPC、Unraveling Tide 5 波事件、Tidecaller、Tide Herald |
| M6 Post-Moon Lord | 完成（原型闭环） | PM1–PM7、5 城镇 NPC、6 Mini、命织浮岛/GreatLoomCore、Loomquake、Weft Trials、正式竞技场与浮岛敌人/植被全部完成 |
| M7 Beta 收尾 | 单机实机已通过 | 发布元数据/图标/描述/README/Workshop 页面与自动化 QA 已落地；玩家完成 `docs/25_TEST_PLAN_zh-CN.md` 全部 **185/185** 项单机实机验收（2026-12-27）；余多人/专用服务器实机、常用模组客户端兼容、正式美术/音频与 Workshop 上传 |

## 2. 内容清单

### 主线 Boss（已实现 16 / 16，全部完成原型闭环）
- Pre-HM：P1 Mothlight Matron、P2 The Needlefang、P3 Loomwarden、P4 The Unraveling Hand
- HM：H1 Spindle Wraith、H2 The Spoolwyrm、H3 The Frayed Choir、H4 Stitchwork Colossus、H5 The Unraveling Herald
- Post-ML：PM1 Loomguard Ascendant、PM2 Mothqueen Ascendant、PM3 The Spindle of Stars、PM4 The Frayed Oracle、PM5 Echo of the Unraveler、PM6 The Unwoven King、PM7 The Unraveler（最终 Boss）
- 主线待办：无；后续为收尾内容与 M7 打磨

### Mini / 精英（已实现 6 / 6）
- Gossamer Stalker (M1)、Spool Mimic (M2)、Stitchbound Knight (M3)、Needlewing Matriarch (M4)、Frayed Echo (M5)、Loomguard Prime (M6)

### 城镇 NPC（已实现 5 / 5）
- The Weaver、Mothkeeper、Spindlewright、The Archivist、The Returned

### 区域 / 事件 / 结构
- 区域：Gossamer Reach、Unwoven Depths（区域计数 + 敌人 + 宝箱 + 矿石）、The Tapestry（命织浮岛 + 命织石 + 星纬矿 + 前哨宝箱 + 3 种自然敌人 + 植被）
- 结构：Loom Sanctum（生成 + Loom Altar + 宝箱 + 战斗大厅 + 命织浮岛传送）；The Tapestry（命织浮岛 + 前哨宝箱 + GreatLoomCore 正式竞技场 + 双 GreatLoomPillar）
- 事件 / 挑战：Mothfall、Silkstorm（基础）、Unraveling Tide（5 波 + 事件精英）、Loomquake（4 波 + 3 种震荡敌人）、Weft Trials（5 Tier 连续 Boss 回响 + 记录/奖励）
- 待实现：无大型内容缺口；进入 M7 平衡、正式美术/音效与验收

### 调试命令
```text
/vtest kit|gear..gear16|boss..boss16|progress..progress16
/vtest stalker|mimic|knight|matriarch|echo|prime|weaver|mothkeeper|spindlewright|archivist|returned
/vtest mothfall|silkstorm|tide|loomquake|weft|weft2|weft3|weft4|weft5
/vtest extra|armor|bags|craft|site <1-16>|cheat|testblade|house|fixarena
/vtest hardmode|moonlord|allprogress|status|reach|sanctum|depths|tapestry|worldcheck|spawn
```

> 注：`gear11..16`、`boss11..16`、`progress11..16` 分别对应 PM2 / PM3 / PM4 / PM5 / PM6 / PM7；`site <1-16>` 编号与 `boss`/`bossN` 一致（也可写 `site5`）。

## 3. 开发思路与架构约定

1. **彻底常规化**：只使用四种原版职业（近战/远程/魔法/召唤）；不做独立资源条、职业、强制系统或必须交互的面板。
2. **每个主线 Boss 的垂直切片结构固定**：
   - Boss 本体（阶段转换 + 破绽窗口 + 粉尘/音效前摇）
   - 召唤物（世界区域/祭坛条件 + 服务端权威包）
   - 1 主材料 + 5 武器（覆盖四职业 + 1 共享/特殊）
   - 1 饰品；部分阶段附加护甲套装
   - 奖杯 + 面具 + BossChecklist 条目 + `/vtest bossN/gearN/progressN`
   - 中英文本地化与设计文档同步
3. **数值与公平性**：
   - 普通/专家/大师伤害通过 `ScaleDamage` 放大，生命由 `ApplyDifficultyAndPlayerScaling` 缩放；
   - 所有高伤招式都有 ≥0.5 秒前摇、可见粉尘与音效；
   - Boss 始终可见可受击，不设锁血、硬性系统门槛或无解弹幕；
   - 召唤小怪有同屏上限，Boss 死亡时清理。
4. **服务端权威与多人同步**：
   - 召唤物在客户端只发 `ModPacket`，服务器校验后生成并 `SyncNPC`；
   - 世界进度 `VeilwardWorld` 使用 `TagCompound` 存档 + 位掩码 `NetSend/NetReceive` 同步；
   - 事件系统保存波次/倒计时/冷却，`MessageID.WorldData` 触发同步。
5. **本地化与资源**：
   - 所有可见文本同时维护 `en-US_Mods.Veilward.hjson` 与 `zh-Hans_Mods.Veilward.hjson`，每次改动做 HJSON 解析校验；
   - 当前美术为脚本生成的占位像素图，后续 M7 统一替换为正式素材；
   - 保持现有公开类名 / BossChecklist 内部名稳定，避免破坏世界存档与图鉴记录。
6. **开发节奏**：
   - 每次批量：设计文档 → 代码/资源 → 本地化 → 临时目录构建 → 服务器 + BossChecklist 冒烟 → 真实 `Veilward.tmod` 构建 → 文档/路线图 → 本地提交（网络恢复时推送）。
   - 网络不稳定时先本地提交积累，不阻塞内容开发。

### 发布与自动化 QA（M7 9A–9C）
- 版本：`build.txt` = `0.8.0`；`description.txt`、`description_workshop.txt`、`icon.png`（80×80）、`icon_small.png`（30×30）已补齐；
- `tools/qa_check.ps1`：`QA_RESULT=PASS`（版本号、本地化键 1054/1054 对齐、内容本地化覆盖、贴图/Boss 头图、装备标记与装备贴图、占位符扫描）；
- 新增 `README.md`、`docs/23_WORKSHOP_PAGE.md`；`docs/17_BALANCE_NUMBERS.md`、`docs/19_QA_ACCEPTANCE.md` 已更新到常规化 v0.8.0 基线；
- M7 9C：新增 64 件常规物品（ModItem 总量 **305**），修复全部 35 件护甲的可装备标记与装备贴图，修复 16 个 Boss 面具标准头图尺寸；
- M7 9D：新增 `/vtest extra`（9C 全部物品）与 `/vtest armor`（35 件护甲）；完成 BossChecklist / RecipeBrowser / MagicStorage / ImproveGame / OreExcavator 兼容加载冒烟，无异常，OreExcavator 已自动白名单 Veilward 矿石；
- M7 9E：QA 新增加全量 PNG 校验与装备图集尺寸校验；完成 9C 新物品平衡微调；`docs/21_CREDITS_LICENSES.md` 登记资源来源/许可（当前均为原创程序化美术 + 原版音乐音效引用）；
- M7 9F：5 个城镇 NPC 商店接入 18 个 9C 新商品；三群落绑定原版音乐（OverworldDay / Underground / Space）；护甲 10 套套装效果与本地化核对完整；QA 新增本地化 `{0}/{1}` 格式参数中英文一致性校验；
- M7 9G：织机入门/织机抄本新增随进度变化的下一步提示（19 条阶段提示）；5 种事件/Mini 材料接入现有配方不再闲置；新增玩家向完整中文指南 `docs/24_PLAYER_GUIDE_zh-CN.md`；
- M7 9H：精修 P1/P3/PM1/PM7 Boss 本体与头部图标、`Unraveler's End` 与 `Tapestry Breaker` 图标；16 份旧设计文档添加状态横幅并修正世界观文档过期系统描述；完成 Workshop 测试版发布前预检；
- M7 9I：新增 `/vtest hardmode`、`/vtest moonlord`、`/vtest allprogress` 快速测试命令与 status 世界标志输出；新增 `docs/25_TEST_PLAN_zh-CN.md` 完整实机测试清单（含最小必测 12 项与问题反馈模板）；
- M7 9J：新增 `TestCheatPlayer` 与 `/vtest cheat` 测试加速模式（5 倍移速、快速挖矿/放置、生命上限 +5000、约 0.5 秒复活、无摔落伤害）；重新构建 `.tmod` 含全部测试命令；
- M7 9K：修复游丝原世界生成 `FindSurfaceY` 被自然植被阻挡的问题；`/vtest cheat` 增加 `Shine` 增益与玩家位置照明；
- M7 9L：拆分不可阻挡/可斧砍的 `MothwoodTree` 与实心可放置 `Mothwood`；新增幕花/游丝茧/可掉落蛾珀的蛾光节点/可掉落游丝草块的游丝草；游丝宝箱改为中央平地金箱并保证生成；植被与节点占位去重；本地化 1078 键；
- M7 9M：修复 `/vtest sanctum|depths|tapestry` 搜索范围/步长导致找不到区域的问题（全图搜索、优先传大织机核心）；新增 `/vtest worldcheck`；修复 4 处世界生成箱子坐标（PlaceChest 左下角坐标）；命织天幕与散织深境加生成兜底；`/vtest cheat` 增加 NightOwl + Spelunker + Mining 与更强照明；
- M7 9N：矿石启用 `Main.tileSpelunker`（Spelunker/cheat 下高亮）；提高散织深境矿石与星纬矿数量并增加地表星纬矿露头；修复 `GreatLoomCore.TryFind` 步长导致 `/vtest tapestry` 落点偏移；命织花数量/亮度提高；新增 `/vtest spawn` 返回出生点；`MothwoodTree` 的 `tileCut` 方案已在 9O 纠正为仅斧头砍伐。
- M7 9O：完成实机反馈问题的全局排查与收尾修复——`/vtest reach` 全图逐格搜索、`/vtest sanctum/depths/tapestry` 落点对齐地面（`TeleportToGround`）与 `LoomAltar` 传送同步；游丝原/命织天幕宝箱整平兜底；散织深境保证中央洞室+双矿露头+宝箱；游丝原全图兜底生成；`MothwoodTree` 改为原版树标记（`tileFrameImportant` + 仅斧砍，移除 `tileCut`）；命织天幕 `IsClearSky` 检查精细化；圣所节点避让宝箱；群落计数补充核心/节点；新增 `docs/26_ISSUE_LOG_AND_FIXES_zh-CN.md` 并同步 12/19/20/24/25 文档（保留测试清单已有勾选）。
- M7 9P：重绘三种矿石贴图提高辨识度；为 UnwovenStone/TapestryStone/LoomSanctumBrick/Mothwood/LoomAltar 补明确 GetItemDrops；TapestryBloom 掉落 1～2 命织丝、GossamerLeaves 25% 掉游丝；GreatLoomCore/GreatLoomPillar 不可破坏；补齐 TapestryBloom/MothlightNode/VeilbloomPlant 的 `tileLighted` 与发光；MothwoodTree 增加 `tileNoFail` 使任意斧头一击砍断整棵树。
- M7 9Q：修正 `/vtest cheat` 强光淹没 Spelunker 高亮（移除 Shine、自发光降至 0.45/0.42/0.38）；三种矿石增加微弱自发光；矿石材料物品名统一带“矿”（线轴石矿/散线晶矿/星纬矿，英文 Ore）；更新命织丝/星纬矿说明；GreatLoomCore/GreatLoomPillar 追加 KillTile fail 双保险（9R 已因崩溃移除）。
- M7 9R：核心/守卫柱挖掘崩溃修复——移除会触发 `TileLoader.CheckModTile ↔ TileFrame` 递归的 KillTile 覆写，改用 `CanKillTile=false + MinPick=9999 + CanExplode=false` 安全保护；新增 `/vtest testblade` 超充能终焉断刃（8000 伤害、8 ticks、50% 暴击、100 护甲穿透）便于 Boss 快速验收。
- M7 9S：修复核心/守卫柱因脚下命织石地板被挖/炸而触发 `CheckModTile checkStay` 自毁丢失的问题（移除 AnchorBottom 要求 + TapestryStone 支撑保护）；新增 `/vtest fixarena` 修复现有世界缺失的竞技场核心/守卫柱/地板；新增 `/vtest house` 自动建造 64 间标准 NPC 豪宅。
- M7 9T：修复召唤师召唤物无伤害——16 把召唤法杖改用 `VeilwardSummonWeapon` 基类正确设置 `originalDamage`；新增 `MinionCombatHelper` / `MinionBoltProjectile`，16 个召唤物均会发射追踪召唤弹并保留本体伤害。
- M7 9U：核查 Boss 掉落与拾取逻辑（无模组拾取拦截/删除逻辑；P1 掉落为标准 MothlightDust + 奖杯/面具规则）；为 `/vtest kit/extra/armor` 增加主背包已满提示，避免测试物品塞满后误以为 Boss 掉落消失。
- M7 9V：16 个主线 Boss 全部改为掉落对应的 Boss 礼盒（右键打开）；礼盒内含主材料（普通 4/专家 6，PM7 6/8）+ 10% 奖杯 + 1/7（约 14.3%）面具；专家/大师模式使用原版 `ItemDropRule.BossBag` 每名玩家各掉 1 个，普通模式掉落 1 个共享礼盒；移除 OnKill 直接材料掉落与散落奖杯/面具；新增 `/vtest bags`。
- M7 9W：新增 `/vtest craft`（脚下木平台 + 2 个金宝箱，含全部 43 种配方材料 999 堆叠，并发放 8 种合成站物品）与 `/vtest site <1-16>`（按 Boss 编号传送到对应召唤地点，支持 `site5` 写法）；修复升格印记 PM1 只认织机祭坛的问题，现支持大织机核心附近使用。
- M7 9X：核查礼盒开启反馈（P1 开出蛾光粉+奖杯但未见面具）：确认礼盒仅含主材料+奖杯/面具判定，无装备掉落；主材料必得，奖杯 10%、面具 1/7，单个礼盒未出面具属正常概率；同步修正所有礼盒 Tooltip 与文档中误写的“7%”为“1/7（约 14.3%）”，明确礼盒不含装备及未出物品不会落地。
- M7 9Y：新增客户端事件进度 HUD（右下角面板，支持多事件堆叠）：Mothfall 剩余时间；Silkstorm 3 波 / 散线潮汐 5 波 / 织机震荡 4 波显示当前波数、剩余时间与整场进度条；Weft Trials 显示阶数与回响进度；波次聊天提示带 `X/Y` 编号；`/vtest status` 输出事件波数/剩余时间与试炼 step。
- M7 9Z：验收归档与文档同步——玩家按 `docs/25_TEST_PLAN_zh-CN.md` 完成全部 **185/185** 项实机验收（单机为主）；同步 QA 最新数据（543 内容类、1119 本地化键、628 PNG、321 物品）、Workshop 清单与发布状态；新增“自然通关（不用测试命令）”、多人/服务器与客户端模组交互待办。
- M7 9AA：打磨 Mothfall 测试体验与事件 HUD——`/vtest mothfall` 强制开启时无视白天完整持续约 3 分钟并同步 `Forced` 状态（`/vtest status` 标注 `forced`），自然触发仍只夜晚/天亮结束；HUD 面板加入事件物品图标、彩色侧边条与进度条边框，并在原版入侵进度条激活时自动上移避让。
- M7 9AB：内容差异化优化——`BossSpectacleGlobalNPC` 放大全部 16 个主线 Boss（1.2～1.47 倍，三阶段转场光环/环形弹）并追加螺旋环/追踪扇/蛇形波/丝线地雷 4 类补充弹幕；早期与代表武器加入月牙剑气/回旋/分裂/弹射/连锁/延迟回响/追踪等差异化机制；5 个城镇 NPC 商店新增工具/时装/装饰/信息类与阶段解锁商品；Boss 礼盒必得 1 把当期随机武器（二选一），其余保留合成；7 件代表饰品增加连击/低血/保命/事件联动机制；新增 2 种自定义效果药水（蛾群药剂、织机共鸣药剂）。QA 更新为 555 内容类 / 1145 本地化键 / 640 PNG / 323 物品。
- M7 9AC：战斗手感与内容深度优化——Boss 视觉与核心受击框分离（P1/P3/PM1/PM7 手工核心判定）；60%/30% 阶段转为 1.3–1.5 秒无敌停顿+清弹+震屏，再进入新招式组；P1/P3/H5/PM1/PM4/PM7 专属记忆点招式与按 Boss 配色的通用弹幕；同屏弹幕≥60 退化为高伤害压缩弹；武器名称下增加定位标签；4 个代表召唤物改为冲撞/扇形/环形/蓄力炮；礼盒武器改为 1/3 概率；P4/H5/PM3 世界状态光照与粒子变化；Silkstorm/Tide/Loomquake 首通发放可用饰品；3 件额外功能性配饰与 3 种触发型药水；织机入门/抄本追加准备清单；复古 5 阶试炼生命倍率并加入核心记录光环。QA 561 内容类 / 1184 键 / 646 PNG / 326 物品。
- M7 9AD：Boss 终盘高潮、四职业流派感与可感知世界状态——受击框改为显式 `视觉 × 0.70–0.80`（P1/P3/PM1/PM7 手工锚点），阶段只放大视觉；16 Boss 统一 60%/30% 转场与 30% 终盘高潮（攻击间隔 -20%、专属招冷却 -18%、必放专属招、额外音效/震屏/屏幕边缘尘粒、通用弹幕颜色加深）；6 专属招前摇 1.1 秒、伤害封顶 40% 最大生命、安全缝隙参数化（H5 潮墙间距 112px）；同屏弹幕上限参数化（60 枚 / 1500px → 1 枚 1.5× 伤害、3.0 速度压缩弹）；新增四流派 `VeilwardSchools` 与 Tooltip/引导（19 阶段准备行升级为推荐流派+9AC 新药水+功能饰品+Boss 注意点）；4 件改变操作的新功能配饰（织卫反击扣/游猎印记/溢魔披肩/织令哨，集火默认 G 键）；事件首通后续影响（丝暴掉率、潮蚀变体、回响构装）与 12 秒 HUD 完成提示（解锁+下一步）；P4/H5/PM3 世界状态升级（夜蛾、裂缝光斑与敌人 +10%、织机裂纹与核心基础/阶数光环、一次性提示）；新增两个服务器配置开关；礼盒 Tooltip 写明其余装备需合成；QA 566 内容类 / 1231 键 / 651 PNG / 330 物品。
- M7 9AE/9AF：Wiki 参考设计落地——Boss 固定可学习循环（16 Boss 独立循环表 + 螺旋/地雷朝向确定化）；三个代表 Boss 规则质变（H2 50% 分裂体击杀重创 20%、PM5 55%/30% 回声分身存活期间本体减伤 50%、PM7 30% 收拢织幕 900→420 且攻击频率不变）；四流派主动反馈（织卫破绽必暴+反击穿透、游猎势能、满盾受击免费回响、织令军令 +20% 攻速 3 秒）；三事件首通可见世界标记（存坐标、尘柱/光环/光照/发现提示）；新增 2 个 NPC、1 个投射物、3 个 Buff、6 张 PNG；QA 572 内容类 / 1247 键 / 657 PNG / 330 物品。
- M7 9AG：Boss 完整分层、流派深度、真实世界地标与第二操作——固定循环加入 30 tick 形状尘粒预告；其余 10 个 Boss 获得独立 30% 终盘专属招；H2 升级为真正共享血量；PM7 显式提示不加速；四流派护甲套装机制（守卫自动破绽/游猎自动标记/共鸣自动 20 护盾/织令 +1 召唤栏）；9C 四件配饰机制升级；三把武器右键第二操作（张力丝/守望经线引爆，纺锤连射集束）；6 个可右键/地图可见/发光/不可破坏的地标方块，旧存档自动补建，P4/H5/PM3 首次落地生成永久残碑/晶碑/裂纹碑并增强光效；武器定位改数据注册表。QA 572 内容类 / 1260 键 / 663 PNG / 330 物品。
- M7 9AH：稳定性与商店/引导收尾——PM7 收拢场地改为固定 20 分钟寿命并移除每 tick `timeLeft=5`；H2 分裂体加 `CheckDead` 防止本体存活时独立死亡；织机入门/抄本准备清单按 `|` 分段逐行输出（标题+要点+⚠注意）；四名 NPC 新增商店专属消耗品（织者探线粉笔/守蛾人提灯/纺锤匠磨刀石/记线人野外透镜，各 2 种 4 分钟原版 Buff + 独立图标）。QA 576 内容类 / 1268 键 / 667 PNG / 334 物品。
- M7 9AI：9C 配饰继续机制化（散线晶戒指受击晶弹/6s、针牙指环每 5 次远程命中针爆、纺锤幽影护符每 4s 双追踪幽影弹）；新增 `/vtest markers`（放 6 种地标）与 `/vtest rules`（压低 H2/PM5/PM7 触发规则）；QA 纳入 6 个派生地标类并增加文档物品数一致性检查。QA 582 内容类 / 1268 键 / 667 PNG / 334 物品。
- M7 9AJ：礼盒保底（1/3 随机武器、连续 2 次未中后必出，按玩家存档）、剩余 6 件 9C 配饰机制化（巨像腰带/先驱徽章/升格壁垒/先知视界/未织王冠指环/终末散线护符）、4 类武器第二操作（守幕织刃重斩/针牙连射长矛/星纺法杖连珠/全部召唤法杖集火指令）、Mothfall 首通奖励与第 7 个地标 `MothfallRelicTile`、HUD 结算与通关后夜间稀有 `GossamerMoth`；新增 `/vtest pity [0-2]` 与 `/vtest cycle`，`/vtest markers` 扩为 7 地标。QA 583 内容类 / 1277 键 / 668 PNG / 334 物品。
- M7 9AK：归线者专属消耗品 `ReturnedsWaylight`（4 分钟耐力+生命之力）、补完最后 2 件 9C 配饰（`VeilbloomCharm` 低血绽放、`DowsingLens` 寻脉脉冲）、4 把后期武器右键（终末断刃/终末线弓/未织之王弩炮/未织王冠法杖）、织机入门/抄本 Boss 循环小抄与 BossChecklist 16 Boss 规则摘要、Mothfall 信标坐标/尘柱/发现提示、`/vtest resetevents`；QA 增加固定循环表/地标枚举/BossChecklist 规则/Guide 键/测试清单完整性校验。QA 584 内容类 / 1292 键 / 669 PNG / 335 物品。
- M7 9AL：礼盒三选一（`BossWeaponToken` 保存槽位 + `BossChoiceUI` 三卡片选择面板 + 原二选一武器与召唤法杖三选一 + `/vtest token`）、H4 缝线核心/ P4 左右弱点/ H3 合唱音符三个新规则质变与 `StitchCore`/`ChoirNote` NPC、4 个召唤物新形态（H2 线叉双弹/PM1 贯穿光矛/PM3 五连星弹/PM6 双发重弹）、Guide/BossChecklist 规则同步；QA 587 内容类 / 1310 键 / 672 PNG / 336 物品。
- M7 9AM：4 个召唤物新形态（P2 双咬/H3 穿透音波/H5 裂隙双弹/PM5 回声双弹，特殊总数 12/16）、PM1 裁决光柱/PM4 预知镜爆/H5 双侧潮汐三个规则质变（新增 `RuleStrikeProjectile`）、4 把武器右键（碎唱刃/缝线炮/先知断刃/回响齐射）、`/vtest bossphase`/`/vtest eventwave`、QA 纳入 `TrialSigilBase` 5 枚试炼印记并精确核对实际 ModItem 数（593 内容类 / 1316 键 / 673 PNG / 337 物品），删除死键 `SpoolwyrmTwinBreak`。

## 4. 当前已知限制 / 待办

- 部分旧设计文档仍含历史 Weave 描述，但对应已实现的 Boss 文档均已重写为常规化版本；
- 所有美术/音效仍为原型占位；单机实机流程已通过（185/185），但数值平衡与 Expert/Master 体验仍需抽测微调；
- PM2–PM7 召唤物已同时支持织机圣所祭坛与命织浮岛 `GreatLoomCore` 附近使用；
- Weft Trials 试炼期间生成的敌对 NPC（含 Boss 小怪）已通过 `SuppressLoot` 屏蔽普通掉落；
- 内容预算：当前 **337 件 ModItem**（305 件基础内容 + 9V 的 16 个主线 Boss 礼盒 + 9AB 的 2 种特色药水 + 9AC 的 3 种特色药水 + 9AD 的 4 件功能型配饰 + 9AH/9AK 的 5 件商店专属消耗品 + 9AL 的 Boss 武器织样；基础 305 含 5 枚 `TrialSigilBase` 试炼印记），已达成 300～400 件目标下限（后续可在 M7/M8 继续扩充）；
- 多人/专用服务器完整实机验收、常用模组客户端交互兼容与 Workshop 上传尚未执行；
- 9AB 的 Boss 追加弹幕为 4 类通用补充模式（螺旋环/追踪扇/蛇形波/丝线地雷，保留各 Boss 原专属招式），并非每个 Boss 单独新动画；7 件代表性配饰新增机制，其余配饰仍以数值为主；新增美术仍为程序化像素图；
- 9AD 新增 4 件功能配饰与事件后续影响尚未实机复测（见 `docs/25` 1.14）；四流派“不允许某流派在所有 Boss 最优”为引导/数值方向，仍需后续平衡抽测；键位 `FocusCommand` 与服务器配置开关需在客户端配置界面复核显示。
- 9AE/9AF 新增固定循环、H2 分裂体、PM5 回声分身、PM7 收拢场地、四流派反馈与事件世界标记均仅静态验证（见 `docs/25` 1.15）；H2 采用“独立分裂体 + 击杀重创 20%”而非共享血量实现，需实机验证优先级手感；PM5 分身/PM7 场地在多人下的同步与视觉表现待复测。

## 5. 下一步（按顺序）

1. M7 单机实机验收已完成（`docs/25` 185/185）；下一步补多人/专用服务器完整实机与常用模组（BossChecklist / Recipe Browser / Magic Storage / Ore Excavator 等）客户端交互抽测；
2. 正式美术/音效替换与本地化细节检查（当前仍为原型占位）；
3. 按实机反馈做 Boss TTK/四职业 DPS/掉落与配方微调，并完成 Workshop 测试版上传与 1.0.0 发布准备。
