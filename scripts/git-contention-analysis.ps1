param(
    [string]$OutputPath = (Join-Path $PSScriptRoot "..\docs\GIT_CONTENTION_REPORT.md")
)

$ErrorActionPreference = "Stop"
$repo = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path

function Invoke-Git {
    param([string[]]$Arguments)
    $output = & git -C $repo @Arguments 2>&1
    if ($LASTEXITCODE -ne 0) { throw "git $($Arguments -join ' ') failed: $output" }
    return $output
}

$totalCommits = [int](Invoke-Git @("rev-list", "--all", "--count"))

# Authors (normalized by email where possible)
$authorRows = Invoke-Git @("log", "--all", "--format=%ae|%an")
$authorGroups = $authorRows | Where-Object { $_ -ne "" } | Group-Object
$authors = foreach ($g in $authorGroups) {
    $parts = $g.Name -split "\|", 2
    [pscustomobject]@{ Email = $parts[0]; Name = $parts[1]; Commits = $g.Count }
}
# Normalize GitHub noreply emails to the canonical local email when names match.
$canonicalEmail = "ofqueria37@gmail.com"
foreach ($a in $authors) {
    if ($a.Email -match "users\.noreply\.github\.com" -and $a.Name -eq "Rey Mikefel H. Ofqueria") {
        $a.Email = $canonicalEmail
    }
}
$authors = $authors | Group-Object Email | ForEach-Object {
    [pscustomobject]@{ Email = $_.Name; Name = ($_.Group | Select-Object -First 1).Name; Commits = ($_.Group | Measure-Object -Property Commits -Sum).Sum }
} | Sort-Object Commits -Descending

# Per-file commit counts
$fileCommitLines = Invoke-Git @("log", "--all", "--name-only", "--pretty=format:")
$fileCommitCounts = $fileCommitLines | Where-Object { $_ -ne "" } | Group-Object | Sort-Object Count -Descending

# Additions/deletions per file
$numstatLines = Invoke-Git @("log", "--all", "--numstat", "--pretty=format:")
$addDel = @{}
foreach ($line in $numstatLines) {
    if ([string]::IsNullOrWhiteSpace($line)) { continue }
    $cols = $line -split "`t"
    if ($cols.Count -lt 3) { continue }
    $add = $cols[0]; $del = $cols[1]; $file = $cols[2]
    if ($add -eq "-" -or $del -eq "-") { $add = 0; $del = 0 }
    if (-not $addDel.ContainsKey($file)) { $addDel[$file] = @{ Add = 0; Del = 0 } }
    $addDel[$file].Add += [int]$add
    $addDel[$file].Del += [int]$del
}

# Co-modified file pairs
$pairCounts = @{}
$commits = Invoke-Git @("rev-list", "--all")
foreach ($commit in $commits) {
    if ([string]::IsNullOrWhiteSpace($commit)) { continue }
    $files = Invoke-Git @("show", "--pretty=format:", "--name-only", $commit) | Where-Object { $_ -ne "" }
    $files = $files | Sort-Object -Unique
    for ($i = 0; $i -lt $files.Count; $i++) {
        for ($j = $i + 1; $j -lt $files.Count; $j++) {
            $a = $files[$i]; $b = $files[$j]
            if ($a -gt $b) { $tmp = $a; $a = $b; $b = $tmp }
            $key = "$a`t$b"
            if (-not $pairCounts.ContainsKey($key)) { $pairCounts[$key] = 0 }
            $pairCounts[$key]++
        }
    }
}
$allPairs = $pairCounts.GetEnumerator() | Sort-Object Value -Descending
$pairs = $allPairs | Select-Object -First 25

# Branches
$branches = Invoke-Git @("branch", "-a")
# Merge commits
$merges = Invoke-Git @("log", "--all", "--merges", "--pretty=format:%h|%an|%ae|%ad|%s", "--date=short")
$commitRows = Invoke-Git @("log", "--all", "--pretty=format:%H|%h|%an|%ad|%s", "--date=short")
$commitDetails = foreach ($row in $commitRows) {
    if ([string]::IsNullOrWhiteSpace($row)) { continue }
    $cols = $row -split "\|", 5
    $changedFiles = Invoke-Git @("show", "--pretty=format:", "--name-only", $cols[0]) | Where-Object { $_ -ne "" } | Sort-Object -Unique
    [pscustomobject]@{ Hash = $cols[1]; Author = $cols[2]; Date = $cols[3]; Subject = $cols[4]; Files = ($changedFiles -join "; ") }
}

# Contention score. Responsibility and dependency ratings are explicit, reviewable inputs.
$coChangeEvents = @{}
foreach ($p in $allPairs) {
    $parts = $p.Key -split "`t"
    foreach ($f in $parts) {
        if (-not $coChangeEvents.ContainsKey($f)) { $coChangeEvents[$f] = 0 }
        $coChangeEvents[$f] += $p.Value
    }
}
$roleScores = @{
    "AppState.cs" = @{ Responsibility = 3; Dependency = 5 }
    "Models/Models.cs" = @{ Responsibility = 2; Dependency = 5 }
    "Forms/MainForm.cs" = @{ Responsibility = 4; Dependency = 5 }
    "PageCatalog.cs" = @{ Responsibility = 1; Dependency = 4 }
    "Theme.cs" = @{ Responsibility = 2; Dependency = 4 }
    "GBE_Fork_Manager.csproj" = @{ Responsibility = 2; Dependency = 5 }
    "Forms/GeneratorForm.cs" = @{ Responsibility = 4; Dependency = 3 }
    "Services/GenerationOrchestrator.cs" = @{ Responsibility = 3; Dependency = 3 }
    "Forms/ApplyChangesForm.cs" = @{ Responsibility = 3; Dependency = 2 }
    "Forms/SteamDbSearchDialog.cs" = @{ Responsibility = 3; Dependency = 2 }
    "Services/Services.cs" = @{ Responsibility = 5; Dependency = 5 }
    "Forms/OtherForms.cs" = @{ Responsibility = 4; Dependency = 3 }
}
$maxActivity = [double](($fileCommitCounts | Measure-Object -Property Count -Maximum).Maximum)
$maxCoChange = [double](($coChangeEvents.Values | Measure-Object -Maximum).Maximum)
$scored = @(
foreach ($fc in $fileCommitCounts) {
    $file = $fc.Name
    $commits = $fc.Count
    $coEvents = if ($coChangeEvents.ContainsKey($file)) { $coChangeEvents[$file] } else { 0 }
    $add = if ($addDel.ContainsKey($file)) { $addDel[$file].Add } else { 0 }
    $del = if ($addDel.ContainsKey($file)) { $addDel[$file].Del } else { 0 }
    $responsibility = if ($roleScores.ContainsKey($file)) { $roleScores[$file].Responsibility } else { 1 }
    $dependency = if ($roleScores.ContainsKey($file)) { $roleScores[$file].Dependency } else { 1 }
    $activityNorm = if ($maxActivity -gt 0) { $commits / $maxActivity } else { 0 }
    $coChangeNorm = if ($maxCoChange -gt 0) { $coEvents / $maxCoChange } else { 0 }
    $score = [math]::Round(100 * ((0.3 * $activityNorm) + (0.3 * $coChangeNorm) + (0.2 * ($responsibility / 5.0)) + (0.2 * ($dependency / 5.0))), 1)
    [pscustomobject]@{ File = $file; Commits = $commits; CoChangeEvents = $coEvents; Responsibility = $responsibility; Dependency = $dependency; Additions = $add; Deletions = $del; Score = $score }
} ) | Sort-Object Score -Descending

# Write report
$report = New-Object System.Text.StringBuilder
[void]$report.AppendLine("# Git Contention Report")
[void]$report.AppendLine("")
[void]$report.AppendLine('Generated by `scripts/git-contention-analysis.ps1`. Re-run to reproduce.')
[void]$report.AppendLine("")
[void]$report.AppendLine("## Scope")
[void]$report.AppendLine("- Repository: GBE_Fork_Manager")
[void]$report.AppendLine('- Branches analyzed: all local and remote-tracking branches (`git ... --all`).')
[void]$report.AppendLine("- Total commits analyzed: $totalCommits")
[void]$report.AppendLine("- Git-derived tables preserve historical paths, including files deleted from the current checkout; those are historical evidence, not current ownership instructions.")
[void]$report.AppendLine("- Generated: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')")
[void]$report.AppendLine("")

[void]$report.AppendLine("## Distinct Authors (normalized by email)")
[void]$report.AppendLine("| Name | Email | Commits |")
[void]$report.AppendLine("|---|---|---|")
foreach ($a in $authors) {
    [void]$report.AppendLine("| $($a.Name) | $($a.Email) | $($a.Commits) |")
}
[void]$report.AppendLine("")
[void]$report.AppendLine('Normalization note: GitHub noreply emails for ''Rey Mikefel H. Ofqueria'' were folded into the canonical email `ofqueria37@gmail.com`. No other normalization was possible from available metadata.')
[void]$report.AppendLine("")

[void]$report.AppendLine("## Commit Counts Per File (top 30)")
[void]$report.AppendLine("| File | Commits |")
[void]$report.AppendLine("|---|---|")
foreach ($fc in ($fileCommitCounts | Select-Object -First 30)) {
    [void]$report.AppendLine("| $($fc.Name) | $($fc.Count) |")
}
[void]$report.AppendLine("")

[void]$report.AppendLine("## File Additions and Deletions (top 30 by churn)")
[void]$report.AppendLine("| File | Additions | Deletions |")
[void]$report.AppendLine("|---|---|---|")
$churnSorted = $addDel.GetEnumerator() | ForEach-Object {
    [pscustomobject]@{ File = $_.Key; Additions = $_.Value.Add; Deletions = $_.Value.Del; Churn = $_.Value.Add + $_.Value.Del }
} | Sort-Object Churn -Descending | Select-Object -First 30
foreach ($c in $churnSorted) {
    [void]$report.AppendLine("| $($c.File) | $($c.Additions) | $($c.Deletions) |")
}
[void]$report.AppendLine("")

[void]$report.AppendLine("## Frequently Co-Modified File Pairs (top 25)")
[void]$report.AppendLine("| File A | File B | Co-modifications |")
[void]$report.AppendLine("|---|---|---|")
foreach ($p in $pairs) {
    $parts = $p.Key -split "`t"
    [void]$report.AppendLine("| $($parts[0]) | $($parts[1]) | $($p.Value) |")
}
[void]$report.AppendLine("")

[void]$report.AppendLine("## Commit-Level Change Relationships")
[void]$report.AppendLine("Each row lists the paths changed by one commit; shared paths across commits and co-modified pairs indicate historical coupling, not simultaneous editing.")
[void]$report.AppendLine("| Hash | Author | Date | Subject | Changed files |")
[void]$report.AppendLine("|---|---|---|---|---|")
foreach ($c in $commitDetails) {
    [void]$report.AppendLine("| $($c.Hash) | $($c.Author) | $($c.Date) | $($c.Subject) | $($c.Files) |")
}
[void]$report.AppendLine("")

[void]$report.AppendLine("## Branches")
[void]$report.AppendLine('```')
foreach ($b in $branches) { [void]$report.AppendLine($b) }
[void]$report.AppendLine('```')
[void]$report.AppendLine("")

[void]$report.AppendLine("## Merge History")
[void]$report.AppendLine("| Hash | Author | Date | Subject |")
[void]$report.AppendLine("|---|---|---|---|")
foreach ($m in $merges) {
    if ([string]::IsNullOrWhiteSpace($m)) { continue }
    $cols = $m -split "\|", 5
    [void]$report.AppendLine("| $($cols[0]) | $($cols[1]) | $($cols[3]) | $($cols[4]) |")
}
[void]$report.AppendLine("")

[void]$report.AppendLine("## Priority Ranking (contention score)")
[void]$report.AppendLine("| Rank | File | Commits | Co-change events | Responsibility (0-5) | Dependency impact (0-5) | Score / 100 |")
[void]$report.AppendLine("|---|---|---|---|---|---|---|")
$rank = 1
foreach ($s in ($scored | Select-Object -First 20)) {
    [void]$report.AppendLine("| $rank | $($s.File) | $($s.Commits) | $($s.CoChangeEvents) | $($s.Responsibility) | $($s.Dependency) | $($s.Score) |")
    $rank++
}
[void]$report.AppendLine("")

[void]$report.AppendLine("## Priority Interpretation")
[void]$report.AppendLine('- `Forms/MainForm.cs` has both high historical activity and central UI/dependency impact; keep it orchestrator-owned and route page-specific work into per-form files.')
[void]$report.AppendLine('- `AppState.cs` and `Models/Models.cs` have lower historical activity but high dependency impact; require coordination before changing their public state/schema.')
[void]$report.AppendLine('- `Services/Services.cs` and `Forms/OtherForms.cs` score highly because they were historical aggregate files. Both are deleted in the current tree, so their old scores explain past contention rather than current ownership risk.')
[void]$report.AppendLine('- Current single-purpose service and form files are stronger parallel task boundaries when shared contracts remain stable.')
[void]$report.AppendLine("")

[void]$report.AppendLine("## Scoring Methodology")
[void]$report.AppendLine("1. **Activity**: number of commits touching a file across all branches. High activity alone is not treated as conflict risk.")
[void]$report.AppendLine("2. **Co-change frequency**: sum of pairwise co-modification counts for the file, normalized by the repository maximum.")
[void]$report.AppendLine("3. **Responsibility overlap**: manually rated 0-5 from one focused responsibility to multiple cross-cutting responsibilities.")
[void]$report.AppendLine('4. **Dependency impact**: manually rated 0-5 based on breadth and criticality of dependent modules (e.g. `AppState`, `Models/Models.cs`, and `Forms/MainForm.cs`).')
[void]$report.AppendLine("5. **Formula**: score = 100 * (0.30 * normalized activity + 0.30 * normalized co-change events + 0.20 * responsibility / 5 + 0.20 * dependency / 5). Additions/deletions are reported separately as churn evidence, not conflated with actual concurrency risk.")
[void]$report.AppendLine("| Paths with explicit ratings | Responsibility | Dependency | Rating basis |")
[void]$report.AppendLine("|---|---:|---:|---|")
[void]$report.AppendLine('| `Forms/MainForm.cs` | 4 | 5 | Shell plus capture lifecycle; routes and hosts every page. |')
[void]$report.AppendLine('| `AppState.cs` | 3 | 5 | Small API surface, but global mutable state is read by multiple forms. |')
[void]$report.AppendLine('| `Models/Models.cs` | 2 | 5 | DTO-focused, but public types are shared across UI and services. |')
[void]$report.AppendLine('| `PageCatalog.cs`, `Theme.cs` | 1-2 | 4 | Focused registry/theme responsibilities with broad UI reach. |')
[void]$report.AppendLine('| `GBE_Fork_Manager.csproj` | 2 | 5 | Project-wide compile, framework, and dependency impact. |')
[void]$report.AppendLine('| `Forms/GeneratorForm.cs`, `Services/GenerationOrchestrator.cs` | 3-4 | 3 | UI orchestration split across a shared generation contract. |')
[void]$report.AppendLine('| `Forms/ApplyChangesForm.cs`, `Forms/SteamDbSearchDialog.cs` | 3 | 2 | Mixed UI responsibilities with moderate but bounded dependencies. |')
[void]$report.AppendLine('| `Services/Services.cs` (deleted) | 5 | 5 | Historical service aggregator mixed responsibilities and had broad reach. |')
[void]$report.AppendLine('| `Forms/OtherForms.cs` (deleted) | 4 | 3 | Historical multi-form aggregate with mixed UI responsibilities. |')
[void]$report.AppendLine('| Other files | 1 | 1 | Default rating for focused modules unless explicitly noted in the script. |')
[void]$report.AppendLine("Historical deleted aggregate files are rated for explanatory context and are not current ownership targets.")
[void]$report.AppendLine('Responsibility/dependency ratings are encoded in `$roleScores` in the script and are expert judgments; all raw historical measures are reproducible from Git metadata.')
[void]$report.AppendLine("")

[void]$report.AppendLine("## Limitations")
[void]$report.AppendLine("- This analysis is activity-based. It cannot prove that two developers edited the same file concurrently; it only shows historical co-change patterns.")
[void]$report.AppendLine("- Merge commits and squashed PRs may inflate or collapse per-file counts.")
[void]$report.AppendLine("- File identity is by path; renames are not tracked as the same file.")
[void]$report.AppendLine('- Binary assets are included in churn as zero (numstat reports `-`).')
[void]$report.AppendLine("- Author identity relies on commit metadata; the same person may appear under multiple emails.")
[void]$report.AppendLine("- Small repository history (11 commits) limits statistical confidence.")
[void]$report.Append('- Branches that have not been merged may introduce changes not present on `main`.')

$report.ToString() | Set-Content -Path $OutputPath -Encoding UTF8
Write-Host "Report written to $OutputPath"
