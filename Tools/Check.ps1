#requires -Version 7.0
[CmdletBinding()]
param(
    [ValidateSet('Logic', 'EditMode', 'PlayMode', 'Build', 'All')]
    [string]$Suite = 'Logic',
    [string]$UnityPath = $env:UNITY_EDITOR,
    [switch]$Isolated
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if ($Suite -in 'Logic', 'All') {
    # Catch broken asset references before a Unity import silently generates a different GUID.
    $owners = @{}
    foreach ($area in 'Scripts', 'Tests', 'Editor') {
        $sources = Get-ChildItem -LiteralPath "$root/Assets/$area" -Recurse -File |
            Where-Object { $_.Extension -in '.cs', '.asmdef' }
        foreach ($source in $sources) {
            $meta = $source.FullName + '.meta'
            if (!(Test-Path -LiteralPath $meta)) { throw "Missing $meta" }
            $match = Select-String -LiteralPath $meta -Pattern '^guid: ([0-9a-f]{32})$'
            if (!$match) { throw "Missing GUID in $meta" }
            $id = $match.Matches[0].Groups[1].Value
            if ($owners.ContainsKey($id)) { throw "Duplicate GUID in $meta and $($owners[$id])" }
            $owners[$id] = $meta
        }
    }
    Write-Host "PASS $($owners.Count) script and assembly GUIDs"
    dotnet run --configuration Release --project "$PSScriptRoot/LogicChecks/LogicChecks.csproj"
    if ($LASTEXITCODE -ne 0) { throw "Logic checks failed ($LASTEXITCODE)" }
    if ($Suite -eq 'Logic') { return }
}

if (!$IsWindows) { throw 'The Unity runner requires Windows.' }
$version = ((Get-Content "$root/ProjectSettings/ProjectVersion.txt" -First 1) -split ' ')[1]
if (!$UnityPath) { $UnityPath = "$env:ProgramFiles/Unity/Hub/Editor/$version/Editor/Unity.exe" }
if (!(Test-Path -LiteralPath $UnityPath)) { throw "Specify -UnityPath for Unity $version." }

$project = $root
if ($Isolated) {
    # Copy only Unity inputs. Local uncommitted changes are included.
    $project = Join-Path $env:LOCALAPPDATA ("LEapsTTT/Checks/" + [guid]::NewGuid().ToString('N'))
    Write-Host "Isolated project: $project"
    foreach ($dir in 'Assets', 'Packages', 'ProjectSettings') {
        robocopy "$root/$dir" "$project/$dir" /E /XJ /R:1 /W:1 /NFL /NDL /NP /NJH /NJS
        if ($LASTEXITCODE -ge 8) { throw "Could not copy $dir" }
    }
} elseif (Test-Path "$project/Temp/UnityLockfile") {
    throw 'Unity owns this checkout. Use -Isolated to run on a temporary copy.'
}

$reports = Join-Path $project ("Logs/Checks/" + [guid]::NewGuid().ToString('N'))
[void](New-Item -ItemType Directory -Path $reports -Force)
Write-Host "Reports: $reports"
$suites = if ($Suite -eq 'All') { 'EditMode', 'PlayMode', 'Build' } else { $Suite }
foreach ($name in $suites) {
    $log = "$reports/$name.log"
    $xmlPath = "$reports/$name.xml"
    $arguments = "-batchmode -projectPath `"$project`" -logFile `"$log`""
    if ($name -eq 'Build') {
        $arguments += ' -quit -executeMethod GameBuild.Windows'
    } else {
        $arguments += " -runTests -testPlatform $name -testResults `"$xmlPath`""
    }

    Write-Host "Starting $name"
    $process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -PassThru -WindowStyle Hidden
    $process.WaitForExit()
    if ($name -ne 'Build' -and (Test-Path -LiteralPath $xmlPath)) {
        [xml]$report = Get-Content -LiteralPath $xmlPath -Raw
        $cases = $report.SelectNodes('//test-case')
        foreach ($case in $cases) {
            Write-Host "$($case.result) $($case.fullname)"
            if ($case.failure) { Write-Host $case.failure.InnerText }
        }
        if (!$cases.Count -or $report.'test-run'.result -ne 'Passed') { throw "Check $xmlPath" }
    } elseif ($name -ne 'Build' -or !(Test-Path "$project/Builds/Windows/TicTacToe.exe")) {
        throw "Missing $name output. Check $log"
    }
    if ($process.ExitCode -ne 0) { throw "Unity exited with $($process.ExitCode). Check $log" }
    if ($name -eq 'Build') { Write-Host "Built $project/Builds/Windows/TicTacToe.exe" }
}
