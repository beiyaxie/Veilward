param(
    [string]$RepoRoot = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'
$script:FailList = New-Object System.Collections.Generic.List[string]
$script:CheckResults = New-Object System.Collections.Generic.List[string]

function Add-Failure([string]$message) {
    $script:FailList.Add($message)
}

function Add-Check([string]$name, [string]$detail) {
    $script:CheckResults.Add("- $name : $detail")
}

function Parse-HjsonValues([string]$path) {
    $stack = New-Object System.Collections.Generic.List[string]
    $map = @{}
    foreach ($line in [IO.File]::ReadAllLines($path)) {
        if ($line -match '^\s*#' -or $line.Trim().Length -eq 0) { continue }
        $tabs = ([regex]::Match($line, '^\t*')).Value.Length
        $content = $line.Trim()
        if ($content.StartsWith('}')) { continue }
        $m = [regex]::Match($content, '^([A-Za-z0-9_.]+):\s*(.*)$')
        if (-not $m.Success) { continue }
        $key = $m.Groups[1].Value
        $rest = $m.Groups[2].Value.Trim()
        while ($stack.Count -gt $tabs) {
            $stack.RemoveAt($stack.Count - 1)
        }
        if ($rest.StartsWith('{') -and $rest.Length -eq 1) {
            $stack.Add($key)
        }
        else {
            $full = (@($stack) + @($key)) -join '.'
            $map[$full] = $rest
        }
    }
    return $map
}

function Parse-HjsonKeys([string]$path) {
    $stack = New-Object System.Collections.Generic.List[string]
    $keys = New-Object System.Collections.Generic.HashSet[string]
    foreach ($line in [IO.File]::ReadAllLines($path)) {
        if ($line -match '^\s*#' -or $line.Trim().Length -eq 0) { continue }
        $tabs = ([regex]::Match($line, '^\t*')).Value.Length
        $content = $line.Trim()
        if ($content.StartsWith('}')) { continue }
        $m = [regex]::Match($content, '^([A-Za-z0-9_.]+):\s*(.*)$')
        if (-not $m.Success) { continue }
        $key = $m.Groups[1].Value
        $rest = $m.Groups[2].Value.Trim()
        while ($stack.Count -gt $tabs) {
            $stack.RemoveAt($stack.Count - 1)
        }
        if ($rest.StartsWith('{') -and $rest.Length -eq 1) {
            $stack.Add($key)
        }
        else {
            $full = @($stack) + @($key)
            [void]$keys.Add(($full -join '.'))
        }
    }
    return $keys
}

$contentRoot = Join-Path $RepoRoot 'Content'
$csFiles = Get-ChildItem $contentRoot -Recurse -Filter '*.cs'
$classRegex = [regex]'public\s+(?:(abstract)\s+|sealed\s+)?class\s+(\w+)\s*:\s*(ModItem|ModNPC|ModProjectile|ModTile|ModBuff|VeilwardSummonWeapon|VeilwardRelicTile|TrialSigilBase)'
$classes = New-Object System.Collections.Generic.List[object]
foreach ($file in $csFiles) {
    $text = [IO.File]::ReadAllText($file.FullName)
    foreach ($m in $classRegex.Matches($text)) {
        if ($m.Groups[1].Success) { continue }
        $kind = $m.Groups[3].Value
        if ($kind -eq 'VeilwardSummonWeapon' -or $kind -eq 'TrialSigilBase') { $kind = 'ModItem' }
        if ($kind -eq 'VeilwardRelicTile') { $kind = 'ModTile' }
        $classes.Add([pscustomobject]@{
            Name = $m.Groups[2].Value
            Kind = $kind
            Path = $file.FullName
            Dir  = $file.DirectoryName
            Text = $text
        })
    }
}
Add-Check 'Content classes' "found $($classes.Count) ModItem/NPC/Projectile/Tile/Buff classes"

# 1. Release metadata
$buildPath = Join-Path $RepoRoot 'build.txt'
if (-not (Test-Path $buildPath)) {
    Add-Failure 'build.txt missing'
}
else {
    $buildText = [IO.File]::ReadAllText($buildPath)
    if ($buildText -notmatch '(?m)^version\s*=\s*\d+\.\d+\.\d+') {
        Add-Failure 'build.txt missing valid version'
    }
    else {
        $version = [regex]::Match($buildText, '(?m)^version\s*=\s*(\S+)').Groups[1].Value
        Add-Check 'Version' "build.txt version=$version"
    }
}
foreach ($required in @('description.txt', 'description_workshop.txt', 'icon.png', 'icon_small.png')) {
    $p = Join-Path $RepoRoot $required
    if (-not (Test-Path $p)) {
        Add-Failure "Missing release file: $required"
    }
    elseif ((Get-Item $p).Length -lt 60) {
        Add-Failure "Release file too small: $required"
    }
}
$descPath = Join-Path $RepoRoot 'description.txt'
if (Test-Path $descPath) {
    $desc = [IO.File]::ReadAllText($descPath)
    if ($desc -match 'Modify this file') {
        Add-Failure 'description.txt still has template placeholder'
    }
}
$workshopPath = Join-Path $RepoRoot 'description_workshop.txt'
if (Test-Path $workshopPath) {
    $wd = [IO.File]::ReadAllText($workshopPath)
    if ($wd -match 'This description will show up') {
        Add-Failure 'description_workshop.txt still has template placeholder'
    }
}

# 2. HJSON key parity
$enPath = Join-Path $RepoRoot 'Localization\en-US_Mods.Veilward.hjson'
$zhPath = Join-Path $RepoRoot 'Localization\zh-Hans_Mods.Veilward.hjson'
if (-not (Test-Path $enPath) -or -not (Test-Path $zhPath)) {
    Add-Failure 'Missing localization hjson files'
}
else {
    $enKeys = Parse-HjsonKeys $enPath
    $zhKeys = Parse-HjsonKeys $zhPath
    $missingZh = @($enKeys | Where-Object { -not $zhKeys.Contains($_) })
    $missingEn = @($zhKeys | Where-Object { -not $enKeys.Contains($_) })
    if ($missingZh.Count -gt 0) {
        Add-Failure "zh-Hans missing $($missingZh.Count) keys, e.g. $($missingZh[0])"
    }
    if ($missingEn.Count -gt 0) {
        Add-Failure "en-US missing $($missingEn.Count) keys, e.g. $($missingEn[0])"
    }
    if ($missingZh.Count -eq 0 -and $missingEn.Count -eq 0) {
        Add-Check 'Localization key parity' "en-US=$($enKeys.Count), zh-Hans=$($zhKeys.Count), diff=0"
    }

    # 3. Content localization presence
    $missingLoc = New-Object System.Collections.Generic.List[string]
    foreach ($c in $classes) {
        if ($c.Kind -ne 'ModItem' -and $c.Kind -ne 'ModNPC' -and $c.Kind -ne 'ModTile') { continue }
        if ($c.Name -eq 'TrialSigilBase') { continue }
        if ($c.Kind -eq 'ModItem') {
            $k = "Items.$($c.Name).DisplayName"
            if (-not $enKeys.Contains($k) -or -not $zhKeys.Contains($k)) { $missingLoc.Add($k) }
        }
        elseif ($c.Kind -eq 'ModNPC') {
            $k = "NPCs.$($c.Name).DisplayName"
            if (-not $enKeys.Contains($k) -or -not $zhKeys.Contains($k)) { $missingLoc.Add($k) }
        }
        elseif ($c.Kind -eq 'ModTile') {
            $prefix = "Tiles.$($c.Name)."
            $enHas = @($enKeys | Where-Object { $_.StartsWith($prefix) }).Count -gt 0
            $zhHas = @($zhKeys | Where-Object { $_.StartsWith($prefix) }).Count -gt 0
            if (-not $enHas -or -not $zhHas) { $missingLoc.Add($prefix + '*') }
        }
    }
    if ($missingLoc.Count -gt 0) {
        Add-Failure "Missing $($missingLoc.Count) content localization keys, e.g. $($missingLoc[0])"
    }
    else {
        Add-Check 'Content localization coverage' 'all ModItem/ModNPC/ModTile have en-US and zh-Hans entries'
    }

    # 3b. Format placeholder parity ({0}, {1}, ...)
    $enValues = Parse-HjsonValues $enPath
    $zhValues = Parse-HjsonValues $zhPath
    $placeholderBad = New-Object System.Collections.Generic.List[string]
    foreach ($k in $enKeys) {
        $a = @([regex]::Matches($enValues[$k], '\{(\d+)\}') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique)
        $b = @([regex]::Matches($zhValues[$k], '\{(\d+)\}') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique)
        if (($a -join ',') -ne ($b -join ',')) {
            $placeholderBad.Add($k)
        }
    }
    if ($placeholderBad.Count -gt 0) {
        Add-Failure "Localization placeholder mismatch in $($placeholderBad.Count) keys, e.g. $($placeholderBad[0])"
    }
    else {
        Add-Check 'Localization placeholder parity' 'all format placeholders match between en-US and zh-Hans'
    }
}

# 4. Textures and boss heads
$missingTex = New-Object System.Collections.Generic.List[string]
foreach ($c in $classes) {
    if ($c.Name -eq 'TrialSigilBase') { continue }
    $png = Join-Path $c.Dir ($c.Name + '.png')
    if (-not (Test-Path $png)) {
        if ($c.Text -notmatch 'override\s+string\s+Texture') {
            $missingTex.Add("$($c.Name) ($($c.Kind))")
        }
    }
}
foreach ($file in $csFiles) {
    $text = [IO.File]::ReadAllText($file.FullName)
    if ($text -notmatch '\[AutoloadBossHead\]') { continue }
    $name = $file.BaseName
    $head = Join-Path $file.DirectoryName ($name + '_Head_Boss.png')
    if (-not (Test-Path $head)) {
        $missingTex.Add("$name _Head_Boss.png")
    }
}
if ($missingTex.Count -gt 0) {
    Add-Failure "Missing $($missingTex.Count) textures/boss heads, e.g. $($missingTex[0])"
}
else {
    Add-Check 'Textures and boss heads' 'no missing assets'
}

# 4b. Equipment autoload markers and equip textures
$equipMissing = New-Object System.Collections.Generic.List[string]
$equipRegex = [regex]'\[AutoloadEquip\(EquipType\.(Head|Body|Legs)\)\]\s*(?:\r?\n\s*)?public\s+class\s+(\w+)'
foreach ($file in $csFiles) {
    $text = [IO.File]::ReadAllText($file.FullName)
    foreach ($m in $equipRegex.Matches($text)) {
        $kind = $m.Groups[1].Value
        $name = $m.Groups[2].Value
        $equipPng = Join-Path $file.DirectoryName ($name + '_' + $kind + '.png')
        if (-not (Test-Path $equipPng)) {
            $equipMissing.Add("$name _$kind.png")
        }
    }
    if ($file.FullName -match '\\Content\\Items\\Armor\\' -and $text -match 'Item\.defense' -and $text -notmatch '\[AutoloadEquip') {
        $equipMissing.Add("$($file.Name) armor without AutoloadEquip")
    }
}
if ($equipMissing.Count -gt 0) {
    Add-Failure "Missing $($equipMissing.Count) equip textures/markers, e.g. $($equipMissing[0])"
}
else {
    Add-Check 'Equipment autoload and textures' 'all AutoloadEquip items have matching equip textures'
}

# 4c. PNG signature and equipment sheet dimension validation
$pngFiles = Get-ChildItem $contentRoot -Recurse -Filter '*.png'
$badPng = New-Object System.Collections.Generic.List[string]
foreach ($file in $pngFiles) {
    $fs = [IO.File]::OpenRead($file.FullName)
    $buf = New-Object byte[] 24
    $read = $fs.Read($buf, 0, 24)
    $fs.Close()
    $sigOk = $read -ge 24 -and $buf[0] -eq 0x89 -and $buf[1] -eq 0x50 -and $buf[2] -eq 0x4E -and $buf[3] -eq 0x47
    if (-not $sigOk) {
        $badPng.Add("$($file.Name) (invalid PNG signature)")
        continue
    }
    $w = ([int]$buf[16] * 16777216) + ([int]$buf[17] * 65536) + ([int]$buf[18] * 256) + [int]$buf[19]
    $h = ([int]$buf[20] * 16777216) + ([int]$buf[21] * 65536) + ([int]$buf[22] * 256) + [int]$buf[23]
    if ($w -le 0 -or $h -le 0) {
        $badPng.Add("$($file.Name) (invalid dimensions ${w}x${h})")
        continue
    }
    if ($file.FullName -match '\\Content\\Items\\(Armor|Vanity)\\') {
        if ($file.Name.EndsWith('_Head.png') -or $file.Name.EndsWith('_Legs.png')) {
            if ($w -ne 40 -or $h -ne 1120) {
                $badPng.Add("$($file.Name) (expected 40x1120, got ${w}x${h})")
            }
        }
        elseif ($file.Name.EndsWith('_Body.png')) {
            if ($w -ne 360 -or $h -ne 224) {
                $badPng.Add("$($file.Name) (expected 360x224, got ${w}x${h})")
            }
        }
    }
}
if ($badPng.Count -gt 0) {
    Add-Failure "Invalid PNG assets: $($badPng.Count), e.g. $($badPng[0])"
}
else {
    Add-Check 'PNG asset validation' "$($pngFiles.Count) PNG files valid; equipment sheet dimensions correct"
}

# 5. Placeholder scan
$scanFiles = @()
$scanFiles += Get-ChildItem $contentRoot -Recurse -Filter '*.cs'
$scanFiles += Get-ChildItem (Join-Path $RepoRoot 'Systems') -Recurse -Filter '*.cs'
$scanFiles += Get-ChildItem (Join-Path $RepoRoot 'Commands') -Recurse -Filter '*.cs'
$scanFiles += Get-ChildItem (Join-Path $RepoRoot 'Configs') -Recurse -Filter '*.cs'
$scanFiles += Get-Item $descPath, $workshopPath -ErrorAction SilentlyContinue
$placeholders = New-Object System.Collections.Generic.List[string]
foreach ($file in $scanFiles) {
    $text = [IO.File]::ReadAllText($file.FullName)
    if ($text -match 'Modify this file|TBD-Test|TODO|FIXME') {
        $placeholders.Add($file.Name)
    }
}
if ($placeholders.Count -gt 0) {
    Add-Failure "Placeholder markers found: $($placeholders -join ', ')"
}
else {
    Add-Check 'Placeholder scan' 'no TODO/FIXME/TBD-Test/template placeholders'
}

# 6. Documentation item count consistency (actual ModItem classes vs docs/24 vs docs/00)
$guideDocPath = Join-Path $RepoRoot 'docs\24_PLAYER_GUIDE_zh-CN.md'
$indexDocPath = Join-Path $RepoRoot 'docs\00_INDEX.md'
$modItemCount = @($classes | Where-Object { $_.Kind -eq 'ModItem' }).Count
if ((Test-Path $guideDocPath) -and (Test-Path $indexDocPath)) {
    $guideDoc = [IO.File]::ReadAllText($guideDocPath)
    $indexDoc = [IO.File]::ReadAllText($indexDocPath)
    $guideMatch = [regex]::Match($guideDoc, '(\d+)\s*\u4ef6\u7269\u54c1')
    $indexMatch = [regex]::Match($indexDoc, '\u5f53\u524d\s*(\d+)\s*\u4ef6')
    if (-not $guideMatch.Success -or -not $indexMatch.Success -or $guideMatch.Groups[1].Value -ne $indexMatch.Groups[1].Value) {
        Add-Failure "Documentation item count mismatch between docs/24 and docs/00_INDEX"
    }
    elseif ($guideMatch.Groups[1].Value -ne "$modItemCount") {
        Add-Failure "Documentation item count does not match actual ModItem count ($modItemCount)"
    }
    else {
        Add-Check 'Documentation item count' "docs/24 and docs/00 both list $modItemCount items (matches actual ModItem classes)"
    }
}

# 7. Boss loop table and event marker constant checks
$spectaclePath = Join-Path $RepoRoot 'Content\NPCs\Bosses\BossSpectacleGlobalNPC.cs'
if (Test-Path $spectaclePath) {
    $spectacleText = [IO.File]::ReadAllText($spectaclePath)
    $cycleBlock = [regex]::Match($spectacleText, 'BossPatternCycles\s*=\s*\{(?<body>[\s\S]*?)\};')
    $patternCount = if ($cycleBlock.Success) { [regex]::Matches($cycleBlock.Groups['body'].Value, 'new byte\[\]').Count } else { 0 }
    if ($patternCount -ne 16) {
        Add-Failure "Boss pattern cycle table has $patternCount entries (expected 16)"
    }
    else {
        Add-Check 'Boss pattern cycles' '16 boss pattern cycles present'
    }
}
$markerEnumPath = Join-Path $RepoRoot 'Systems\Events\EventWorldMarkers.cs'
if (Test-Path $markerEnumPath) {
    $markerText = [IO.File]::ReadAllText($markerEnumPath)
    $enumBlock = [regex]::Match($markerText, 'public enum EventMarkerKind\s*\{(?<body>[\s\S]*?)\}')
    $markerCount = if ($enumBlock.Success) { [regex]::Matches($enumBlock.Groups['body'].Value, '\b[A-Za-z]+\s*=\s*\d+').Count } else { 0 }
    if ($markerCount -ne 7) {
        Add-Failure "EventMarkerKind enum has $markerCount entries (expected 7)"
    }
    else {
        Add-Check 'Event marker kinds' '7 marker kinds present'
    }
}

# 8. BossChecklist rule summaries and Guide BossLoop keys
$enText = [IO.File]::ReadAllText($enPath)
$zhText = [IO.File]::ReadAllText($zhPath)
$enRuleCount = [regex]::Matches($enText, '(?m)^\t[A-Za-z]+\.SpawnInfo: .*Rule:').Count
$zhRuleCount = [regex]::Matches($zhText, '(?m)^\t[A-Za-z]+\.SpawnInfo: .*\u89c4\u5219\uff1a').Count
if ($enRuleCount -ne 16 -or $zhRuleCount -ne 16) {
    Add-Failure "BossChecklist rule summaries incomplete (en=$enRuleCount, zh=$zhRuleCount, expected 16 each)"
}
else {
    Add-Check 'BossChecklist rule summaries' 'all 16 bosses have en-US and zh-Hans rule notes'
}
$loopKeys = @('Guide.BossLoop.Header','Guide.BossLoop.ActiveBoss','Guide.BossLoop.NextMove','Guide.BossLoop.Loop','Guide.BossLoop.NextBoss','Guide.BossLoop.Endgame','Guide.BossLoop.HardmodeNote','Guide.BossLoop.PhaseNote','Guide.BossLoop.RuleGeneral','Guide.BossLoop.RuleH2','Guide.BossLoop.RuleH3','Guide.BossLoop.RuleH4','Guide.BossLoop.RuleH5','Guide.BossLoop.RuleP4','Guide.BossLoop.RulePM1','Guide.BossLoop.RulePM4','Guide.BossLoop.RulePM5','Guide.BossLoop.RulePM7')
$missingLoopKeys = @($loopKeys | Where-Object { -not $enKeys.Contains($_) -or -not $zhKeys.Contains($_) })
if ($missingLoopKeys.Count -gt 0) {
    Add-Failure "Missing Guide.BossLoop localization keys: $($missingLoopKeys -join ', ')"
}
else {
    Add-Check 'Guide BossLoop keys' '18 loop cheat-sheet keys present in en-US and zh-Hans'
}
$choiceKeys = @('BossChoice.Title','BossChoice.Hint','BossChoice.Pick','BossChoice.Footer','BossChoice.NoToken')
$missingChoiceKeys = @($choiceKeys | Where-Object { -not $enKeys.Contains($_) -or -not $zhKeys.Contains($_) })
if ($missingChoiceKeys.Count -gt 0) {
    Add-Failure "Missing BossChoice UI localization keys: $($missingChoiceKeys -join ', ')"
}
else {
    Add-Check 'BossChoice UI keys' '5 three-choice UI keys present in en-US and zh-Hans'
}

# 9. Test plan integrity
$testPlanPath = Join-Path $RepoRoot 'docs\25_TEST_PLAN_zh-CN.md'
if (Test-Path $testPlanPath) {
    $planText = [IO.File]::ReadAllText($testPlanPath)
    $checkedCount = [regex]::Matches($planText, '(?m)^\s*-\s*\[x\]').Count
    $uncheckedCount = [regex]::Matches($planText, '(?m)^\s*-\s*\[ \]').Count
    $sectionIds = [regex]::Matches($planText, '(?m)^###\s+(1\.\d+)\b') | ForEach-Object { $_.Groups[1].Value }
    $duplicateSections = @($sectionIds | Group-Object | Where-Object { $_.Count -gt 1 } | ForEach-Object { $_.Name })
    if ($checkedCount -lt 185) {
        Add-Failure "Test plan checked baseline dropped below 185 (found $checkedCount)"
    }
    elseif ($duplicateSections.Count -gt 0) {
        Add-Failure "Test plan has duplicate section headings: $($duplicateSections -join ', ')"
    }
    elseif ($uncheckedCount -lt 1 -or -not ($sectionIds -contains '1.22')) {
        Add-Failure 'Test plan missing 1.22 retest section or unchecked items'
    }
    else {
        Add-Check 'Test plan integrity' "$checkedCount checked / $uncheckedCount unchecked; section headings unique; 1.22 present"
    }
}

# Summary
Write-Output '=== Veilward QA Check ==='
foreach ($line in $script:CheckResults) {
    Write-Output $line
}
if ($script:FailList.Count -gt 0) {
    Write-Output ''
    Write-Output 'FAILURES:'
    foreach ($f in $script:FailList) {
        Write-Output "- $f"
    }
    exit 1
}
Write-Output ''
Write-Output 'QA_RESULT=PASS'
exit 0
