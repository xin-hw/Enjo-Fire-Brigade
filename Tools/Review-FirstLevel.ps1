#requires -Version 7.0
[CmdletBinding()]
param(
    [ValidateSet('Sofa', 'StudyDoor', 'HoseCorner', 'GasFlow', 'FullLevel')]
    [ValidateNotNullOrEmpty()]
    [string[]] $Case = @('Sofa', 'StudyDoor', 'HoseCorner'),
    [string] $UnityEditor,
    [string] $Ffmpeg,
    [string] $BaselinePlayer,
    [string] $ChangeSummary,
    [switch] $SkipVideo
)

$ErrorActionPreference = 'Stop'
$project = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).ProviderPath
$reviewRoot = Join-Path $project 'Builds/FirstLevelReview'
$profiles = @{
    Sofa = @{
        Title = '沙發右扶手'
        Flag = '--verify-sofa-powder'
        Phases = [ordered]@{
            '蘇打粉熄滅沙發' = @('sofa-before-powder.png', 'powder-sofa', 'sofa-powder-out.png')
        }
        Check = 'the far sofa arm puts out the full-strength sofa'
    }
    StudyDoor = @{
        Title = '書房藍火封門'
        Flag = '--verify-study-door'
        Phases = [ordered]@{
            '藍火擋住入口' = @('study-case-start.png', 'study-case-blocked')
            '用汽水清掉藍火' = @('study-case-patch-*', 'study-case-computer')
            '走進書房' = @('study-case-entry', 'study-case-entered.png')
        }
        Check = 'The same doorway can be crossed after the blue fires are extinguished'
    }
    HoseCorner = @{
        Title = '牆角拔管'
        Flag = '--verify-hose-corner'
        Phases = [ordered]@{
            '牆角拔管後轉彎' = @('corner-start.png', 'sequence', 'corner-clear.png')
        }
        Check = 'The player can cross and turn along the wall with the hose stowed'
    }
    GasFlow = @{
        Title = '汽水風線'
        Flag = '--verify-gas-flow-view'
        Phases = [ordered]@{
            '開始噴射' = @('gas-flow-before.png', 'gas-flow-sweep', 'gas-flow-clear.png')
        }
        Check = 'its wind lines clear after release'
    }
    FullLevel = @{
        Title = '完整通關'
        Flag = ''
        Phases = [ordered]@{}
        Check = 'Handing the book to the seated man immediately completes the level'
    }
}

function Invoke-ReviewProcess {
    param(
        [string] $Executable,
        [string[]] $Arguments,
        [hashtable] $Environment = @{},
        [int] $TimeoutSeconds
    )
    $start = [Diagnostics.ProcessStartInfo]::new($Executable)
    $start.WorkingDirectory = $project
    $start.UseShellExecute = $false
    $start.CreateNoWindow = $true
    foreach ($argument in $Arguments) { $start.ArgumentList.Add($argument) }
    foreach ($variable in $Environment.GetEnumerator()) {
        $start.Environment[$variable.Key] = $variable.Value
    }
    $child = [Diagnostics.Process]::Start($start)
    try {
        if (!$child.WaitForExit($TimeoutSeconds * 1000)) {
            $child.Kill($true)
            throw "Timed out after $TimeoutSeconds seconds: $Executable"
        }
        if ($child.ExitCode -ne 0) { throw "$Executable exited with code $($child.ExitCode)" }
    }
    finally { $child.Dispose() }
}

function Read-ReviewBuild {
    param([string] $Executable)
    if (!(Test-Path -LiteralPath $Executable -PathType Leaf)) { throw "Missing player $Executable" }
    $info = Join-Path (Split-Path -Parent $Executable) 'BUILD_INFO.txt'
    $buildInfo = Get-Content -LiteralPath $info -Raw | ConvertFrom-StringData
    if ($buildInfo.Result -ne 'Succeeded' -or !$buildInfo.Version -or !$buildInfo.Unity -or !$buildInfo.Scene) {
        throw "Invalid first-level build metadata in $info"
    }
    return $buildInfo
}

function Invoke-ReviewCase {
    param([string] $Executable, [string] $Version, [string] $Name, [string] $Folder, [bool] $Capture)
    $directory = Join-Path $runDirectory $Folder
    [IO.Directory]::CreateDirectory($directory) | Out-Null
    $caseSpec = $profiles[$Name]
    $result = [ordered]@{ name = $Name; program = 'Failed'; results = "$Folder/results.txt"; video = $null }
    $arguments = @('-force-d3d11', '-popupwindow', '-screen-fullscreen', '0', '-screen-width', '1024',
        '-screen-height', '576', '--verify-water', '-logFile', (Join-Path $directory 'player.log'))
    if ($caseSpec.Flag) { $arguments += $caseSpec.Flag }
    if ($Capture) { $arguments += '--capture-evidence' } else { $arguments += '--no-capture' }
    Write-Host "Running $Folder"
    try {
        Invoke-ReviewProcess -Executable $Executable -TimeoutSeconds 300 -Arguments $arguments -Environment @{
            FIRERESCUE_WATER_SMOKE = $directory
            FIRERESCUE_EXPECTED_VERSION = $Version
        }
        $resultPath = Join-Path $directory 'results.txt'
        $passed = @(Select-String -LiteralPath $resultPath -Pattern '^PASS ')
        $checks = if ($caseSpec.Flag) { $passed | Select-Object -Last 1 } else { $passed }
        if (!(Select-String -LiteralPath $resultPath -Pattern '^REVIEW_WATER_PASS$' -Quiet) -or
            !($checks.Line -like "*$($caseSpec.Check)*")) {
            throw "Replay did not finish the expected $Name check: $resultPath"
        }
        $result.program = 'Passed'
    }
    catch {
        $result.error = $_.Exception.Message
        Write-Warning "$Folder failed. $($_.Exception.Message)"
    }
    return $result
}

. (Join-Path $PSScriptRoot 'FirstLevelReview.Video.ps1')

$baselineBuild = $null
if ($BaselinePlayer) {
    $BaselinePlayer = (Resolve-Path -LiteralPath $BaselinePlayer).ProviderPath
    $baselineBuild = Read-ReviewBuild -Executable $BaselinePlayer
}

$versionFile = Join-Path $project 'ProjectSettings/ProjectVersion.txt'
$editorVersion = (Select-String -LiteralPath $versionFile -Pattern '^m_EditorVersion: (.+)$').Matches.Groups[1].Value
if (!$UnityEditor) {
    $drive = [IO.Path]::GetPathRoot($project)
    $UnityEditor = @(
        $env:FIRERESCUE_UNITY_EDITOR
        (Join-Path $drive "unity/$editorVersion/Editor/Unity.exe")
        (Join-Path $env:ProgramFiles "Unity/Hub/Editor/$editorVersion/Editor/Unity.exe")
    ) | Where-Object { $_ -and (Test-Path -LiteralPath $_ -PathType Leaf) } | Select-Object -First 1
}
if (!$UnityEditor) { throw "Unity $editorVersion was not found. Pass -UnityEditor <path to Unity.exe>." }
$UnityEditor = (Resolve-Path -LiteralPath $UnityEditor).ProviderPath

$cases = @($Case | Select-Object -Unique)
$recordVideo = !$SkipVideo -and @($cases | Where-Object { $profiles[$_].Phases.Count -gt 0 }).Count -gt 0
if ($recordVideo) {
    if (!$Ffmpeg) { $Ffmpeg = $env:FIRERESCUE_FFMPEG }
    if (!$Ffmpeg) { $Ffmpeg = (Get-Command ffmpeg -CommandType Application -ErrorAction SilentlyContinue).Source }
    $cachedFfmpeg = Join-Path $reviewRoot 'Tools/ffmpeg.exe'
    if (!$Ffmpeg -and (Test-Path -LiteralPath $cachedFfmpeg -PathType Leaf)) { $Ffmpeg = $cachedFfmpeg }
    if (!$Ffmpeg) { throw 'Pass -Ffmpeg <path to ffmpeg.exe> for MP4 evidence, or -SkipVideo for checks only.' }
    $Ffmpeg = (Resolve-Path -LiteralPath $Ffmpeg).ProviderPath
}

$runName = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0, 6)
$runDirectory = Join-Path $reviewRoot $runName
$player = Join-Path $runDirectory 'Windows/FireRescue.exe'
$manifestPath = Join-Path $runDirectory 'review.json'
New-Item -ItemType Directory -Path $runDirectory | Out-Null
$manifest = [ordered]@{
    status = 'Building'
    buildLog = 'unity-build.log'
    cases = @()
    renderedReview = 'Pending'
    userAcceptance = 'Pending'
}
$manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath -Encoding utf8

Write-Host "Building first level in $runDirectory"
try {
    Invoke-ReviewProcess -Executable $UnityEditor -TimeoutSeconds 900 -Environment @{
        FIRERESCUE_FIRST_LEVEL_EXE = $player
    } -Arguments @(
        '-batchmode', '-nographics', '-projectPath', $project, '-buildTarget', 'Win64',
        '-executeMethod', 'FireRescue.Editor.FirstReview1027Setup.BatchBuild',
        '-logFile', (Join-Path $runDirectory $manifest.buildLog)
    )
    $build = Read-ReviewBuild -Executable $player
    if ($build.Unity -ne $editorVersion) { throw 'Player was built by an unexpected Unity version.' }
    if ($baselineBuild -and $baselineBuild.Scene -ne $build.Scene) {
        throw 'The baseline and candidate build metadata refer to different scenes.'
    }
    $manifest.build = $build
    $manifest.player = 'Windows/FireRescue.exe'
    if ($baselineBuild) { $manifest.baseline = @{ build = $baselineBuild; player = $BaselinePlayer } }
    $manifest.status = 'Running'
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath -Encoding utf8
}
catch {
    $manifest.status = 'BuildFailed'
    $manifest.error = $_.Exception.Message
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath -Encoding utf8
    throw "Build failed. See $runDirectory. $($_.Exception.Message)"
}

$allPassed = $true
$captions = [Collections.Generic.List[string]]::new()
$captions.Add('# 第一關重播對照')
$captions.Add('')
foreach ($name in $cases) {
    $caseSpec = $profiles[$name]
    $caseDirectory = Join-Path $runDirectory $name
    $capture = !$SkipVideo -and $caseSpec.Phases.Count -gt 0
    if ($baselineBuild) {
        $baselineFolder = "Baseline/$name"
        $baselineResult = Invoke-ReviewCase -Executable $BaselinePlayer -Version $baselineBuild.Version -Name $name -Folder $baselineFolder -Capture $capture
        if ($baselineResult.program -ne 'Passed') { $allPassed = $false }
    }
    $caseResult = Invoke-ReviewCase -Executable $player -Version $build.Version -Name $name -Folder $name -Capture $capture
    if ($caseResult.program -ne 'Passed') { $allPassed = $false }

    try {
        if ($capture -and $baselineBuild) {
            $videoInputs = @{
                BaselineDirectory = Join-Path $runDirectory $baselineFolder
                CandidateDirectory = $caseDirectory
                Phases = $caseSpec.Phases
                Output = Join-Path $caseDirectory 'comparison.mp4'
            }
            $caseResult.phases = @(Write-ReviewComparisonVideo @videoInputs)
            $caseResult.video = "$name/comparison.mp4"
        }
        elseif ($capture -and $caseResult.program -eq 'Passed') {
            $sources = @($caseSpec.Phases.Values | ForEach-Object { $_ })
            Write-ReviewVideo -Directory $caseDirectory -Sources $sources -Output (Join-Path $caseDirectory 'replay.mp4')
            $caseResult.video = "$name/replay.mp4"
        }
    }
    catch {
        $caseResult.videoError = $_.Exception.Message
        $allPassed = $false
        Write-Warning "$name video export failed. $($_.Exception.Message)"
    }

    if ($baselineBuild) {
        $caseResult.baseline = $baselineResult
        $captions.Add("## $($caseSpec.Title)")
        $captions.Add('')
        if ($caseResult.video) {
            $captions.Add("[播放並排影片]($($caseResult.video))")
            $captions.Add('')
            $captions.Add(('左側基準版 v{0}，右側候選版 v{1}' -f $baselineBuild.Version, $build.Version))
            $captions.Add('')
        }
        if ($ChangeSummary) { $captions.Add($ChangeSummary); $captions.Add('') }
        $baselineStatus = if ($baselineResult.program -eq 'Passed') { '通過' } else { '失敗' }
        $candidateStatus = if ($caseResult.program -eq 'Passed') { '通過' } else { '失敗' }
        $captions.Add("- 基準版 v$($baselineBuild.Version) 程式測試$baselineStatus [測試紀錄]($($baselineResult.results))")
        $captions.Add("- 候選版 v$($build.Version) 程式測試$candidateStatus [測試紀錄]($($caseResult.results))")
        if ($caseResult.videoError) { $captions.Add('- 影片輸出失敗，原因記在 review.json') }
        $captions.Add('')
    }
    $manifest.cases += $caseResult
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath -Encoding utf8
}
if ($baselineBuild) {
    $manifest.comparison = 'comparison.md'
    Set-Content -LiteralPath (Join-Path $runDirectory $manifest.comparison) -Value $captions -Encoding utf8
}
$manifest.status = if ($allPassed) { 'Passed' } else { 'Failed' }
$manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath -Encoding utf8
Write-Host "Review report: $manifestPath"
if (!$allPassed) { throw 'One or more replays or evidence exports failed.' }
