# Veilward 开发总览与开发思路（持续更新）

> 更新时间：2026-12-25。本文用于在长线开发中快速回顾已完成内容、架构约定与下一步计划。

## 1. 当前里程碑

| 阶段 | 状态 | 已完成重点 |
|---|---|---|
| M1 基础框架 | 完成 | 模组入口、配置、世界进度、测试命令、BossChecklist 2.x 接入 |
| M2 实验系统移除 | 完成 | 彻底移除 Weave / Woven / Tension / Pull / Sever / Oath / Sigil 面板与相关测试内容 |
| M3 Gossamer Reach + P1 | 完成 | 游丝原世界生成、Mothlight Matron、The Weaver、P1 武器/护甲/饰品/召唤/奖杯/面具、Mothfall |
| M4 Pre-Hardmode 主线 | 完成 | P2 The Needlefang、P3 Loomwarden、P4 The Unraveling Hand；Loom Sanctum；Spool Mimic；Silkstorm 基础；Mothkeeper；P1–P4 装备闭环与收藏品 |
| M5 Hardmode 主线 H1–H5 | 完成 | Spindle Wraith、The Spoolwyrm、The Frayed Choir、Stitchwork Colossus、The Unraveling Herald；Unwoven Depths；Spindlewright；H1–H5 全部装备、收藏品、BossChecklist |
| M5 Hardmode 收尾 | 基本完成 | M3 Stitchbound Knight、M4 Needlewing Matriarch、Archivist 城镇 NPC、Unraveling Tide 5 波事件、Tidecaller、Tide Herald |
| M6 Post-Moon Lord | 进行中 | PM1–PM6 垂直切片（Loomguard Ascendant、Mothqueen Ascendant、The Spindle of Stars、The Frayed Oracle、Echo of the Unraveler、The Unwoven King）；仅 PM7 待实现 |
| M7 Beta 收尾 | 未开始 | 平衡、正式美术/音频、完整 QA、工坊发布 |

## 2. 内容清单

### 主线 Boss（已实现 15 / 16，仅 PM7 待实现）
- Pre-HM：P1 Mothlight Matron、P2 The Needlefang、P3 Loomwarden、P4 The Unraveling Hand
- HM：H1 Spindle Wraith、H2 The Spoolwyrm、H3 The Frayed Choir、H4 Stitchwork Colossus、H5 The Unraveling Herald
- Post-ML：PM1 Loomguard Ascendant、PM2 Mothqueen Ascendant、PM3 The Spindle of Stars、PM4 The Frayed Oracle、PM5 Echo of the Unraveler、PM6 The Unwoven King
- 待实现：PM7 The Unraveler（最终 Boss）

### Mini / 精英（已实现 4 / 6）
- 已完成：Gossamer Stalker (M1)、Spool Mimic (M2)、Stitchbound Knight (M3)、Needlewing Matriarch (M4)
- 待实现（Post-ML）：Frayed Echo (M5)、Loomguard Prime (M6)

### 城镇 NPC（已实现 4 / 5）
- The Weaver、Mothkeeper、Spindlewright、The Archivist
- 待实现：The Returned（Post-ML）

### 区域 / 事件 / 结构
- 区域：Gossamer Reach、Unwoven Depths（区域计数 + 敌人 + 宝箱 + 矿石）
- 结构：Loom Sanctum（生成 + Loom Altar + 宝箱 + 战斗大厅）
- 事件：Mothfall、Silkstorm（基础）、Unraveling Tide（5 波 + 事件精英）
- 待实现：The Tapestry / Great Loom、Loomquake、Weft Trials

### 调试命令
```text
/vtest kit|gear..gear11|boss..boss11|progress..progress11
/vtest stalker|mimic|knight|matriarch|weaver|mothkeeper|spindlewright|archivist
/vtest mothfall|silkstorm|tide|reach|sanctum|depths
```

> 注：`gear11/12/13/14/15`、`boss11/12/13/14/15`、`progress11/12/13/14/15` 分别对应 PM2 / PM3 / PM4 / PM5 / PM6。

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

## 4. 当前已知限制 / 待办

- 网络推送多次失败：本地 `master` 可能领先 `origin/master`，需在恢复后补推；
- PM7、M5/M6 Post-ML Mini、The Returned NPC、The Tapestry / Great Loom、Loomquake、Weft Trials 尚未实现；
- PM2–PM6 召唤物（`Mothqueen Crown`、`Star Spindle Key`、`Frayed Eye`、`Echo Chime`、`Unwoven Crown`）暂借织机圣所祭坛作为使用地点，待 The Tapestry 落地后迁移；
- 部分旧设计文档仍含历史 Weave 描述，但对应已实现的 Boss 文档均已重写为常规化版本；
- 所有美术/音效为原型占位，平衡数值尚未经过完整实战验证。

## 5. 下一步（按顺序）

1. PM7 The Unraveler + The Tapestry / Great Loom；
2. Post-ML Mini（M5 Frayed Echo、M6 Loomguard Prime）、The Returned NPC、Loomquake、Weft Trials；
3. M7 平衡、正式美术/音效、完整验收、工坊发布。
