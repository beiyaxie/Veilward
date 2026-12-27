# Veilward / 织命之幕

A conventional Terraria content expansion for tModLoader built around the threads of fate. All content uses the four vanilla classes (Melee, Ranged, Magic, Summon) with standard items, biomes, town NPCs, bosses and events.

## Current Status

- Version: **0.8.0 Beta** (`build.txt`)
- Content: 16 main bosses, 6 minibosses, 5 town NPCs, 3 biomes/structures, 5 events/challenges, 300+ items
- Localization: `en-US` and `zh-Hans`
- Event HUD: bottom-right progress bars for Mothfall, Silkstorm, Unraveling Tide, Loomquake and Weft Trials (wave and remaining time)
- Acceptance: player completed the full test plan (`docs/25_TEST_PLAN_zh-CN.md`, 185/185 items, 2026-12-27, singleplayer-focused); multiplayer, mod-client compatibility, final art/audio polish and Workshop upload remain
- Automated QA: `tools/qa_check.ps1`
- Full status and next steps: `docs/22_DEV_STATUS.md`

## Repository Layout

```text
Veilward.cs                 Mod entry, packet handlers
Content/Items/              Weapons, armor, accessories, consumables, materials, placeables, vanity
Content/NPCs/               Bosses, minibosses, enemies, town NPCs
Content/Projectiles/        Projectiles and minions
Content/Tiles/              Tiles and furniture/trophy tiles
Systems/Biomes/             Mod biomes and tile counters
Systems/Events/             Mothfall, Silkstorm, Unraveling Tide, Loomquake, Weft Trials
Systems/Progression/        World progress flags and Boss Checklist integration
Systems/WorldGen/           Gossamer Reach, Loom Sanctum, Unwoven Depths, The Tapestry
Localization/               en-US and zh-Hans HJSON files
docs/                       Design, balance, QA and release documentation
tools/                      QA helper scripts
```

## Build

Close the tModLoader client, then run from the mod source directory:

```powershell
dotnet build Veilward.csproj -c Debug -v:minimal -nologo
```

The built mod is written to `tModLoader/Mods/Veilward.tmod`.

Temporary-save-dir build and dedicated-server smoke test:

```powershell
dotnet build Veilward.csproj -c Debug -v:minimal -nologo "-p:ExtraBuildModFlags=-tmlsavedirectory C:\path\to\temp"
dotnet "D:\Steam\steamapps\common\tModLoader\tModLoader.dll" -server -nosteam -tmlsavedirectory "C:\path\to\temp"
```

## QA

Run the static QA checks:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\qa_check.ps1
```

The script checks release metadata, localization key parity, content localization coverage, missing textures/boss heads and placeholder markers. HJSON syntax is also validated during the build/test workflow.

## Developer Commands

Use `/vtest` in chat (singleplayer host or server console with a player) for fast testing:

```text
/vtest kit
/vtest gear | gear2 .. gear16
/vtest boss | boss2 .. boss16
/vtest progress | progress2 .. progress16
/vtest stalker | mimic | knight | matriarch | echo | prime
/vtest weaver | mothkeeper | spindlewright | archivist | returned
/vtest mothfall | silkstorm | tide | loomquake
/vtest weft | weft2 | weft3 | weft4 | weft5
/vtest extra
/vtest bags
/vtest craft                    Place 2 chests with all 43 recipe ingredients (999 stacks) and grant every crafting station
/vtest site <1-16>              Teleport to the summoning site for boss 1..16 (same numbering as bossN; site5 also works)
/vtest armor
/vtest cheat                   5x move speed, fast mining, +5000 max life, fast respawn, bright glow + Night Owl + Spelunker + Mining
/vtest testblade               Supercharged Unraveler's End for fast boss testing (8000 dmg, fast swing, 50% crit, 100 armor pen)
/vtest house                   Build a 64-room valid NPC mansion in the sky above spawn and teleport into it
/vtest fixarena                Restore missing Great Loom Core / pillars / floor on The Tapestry
/vtest hardmode | moonlord | allprogress
/vtest status
/vtest reach | sanctum | depths | tapestry
/vtest worldcheck
/vtest spawn
```

## Compatibility

Dedicated-server load smoke tested with Boss Checklist, Recipe Browser, Magic Storage, Quality of Terraria (ImproveGame), Ore Excavator, SilkyUI and SerousCommonLib. Ore Excavator automatically whitelists Veilward's three ores.

## Documentation

Key documents:

- `docs/20_ROADMAP_RELEASE.md` - milestone and batch progress
- `docs/22_DEV_STATUS.md` - current implementation inventory and next steps
- `docs/19_QA_ACCEPTANCE.md` - QA acceptance checklist and automated results
- `docs/17_BALANCE_NUMBERS.md` - current balance baseline
- `docs/23_WORKSHOP_PAGE.md` - Steam Workshop page draft and release checklist
- `docs/24_PLAYER_GUIDE_zh-CN.md` - 面向玩家的完整中文指南（剧情 / 流程 / Boss / NPC / 合成）
- `docs/25_TEST_PLAN_zh-CN.md` - 完整实机测试清单与问题反馈模板
- `docs/26_ISSUE_LOG_AND_FIXES_zh-CN.md` - 实机问题日志、根因、修复与全局同类逻辑排查

## Credits

Created by beiyaxie. Built with tModLoader. Terraria is a trademark of Re-Logic; this mod is not affiliated with Re-Logic.
