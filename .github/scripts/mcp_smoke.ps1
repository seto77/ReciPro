# 261211Cl 追加: 配布する ReciPro.exe の MCP サーバー (引数 --mcp) の短い受入試験 (設計 §9.1・§9.6 の 1)。
#   空の一時領域で initialize → tools/list → resolve_crystal("quartz") → simulate_saed ([0001]、10〜200 nm、20 点) → job_status → job_result → simulate_stem (Si [001]、ABF 5 nm、行列共有の方法。261219Cl 追加) → stdin を閉じる。
#   managed・Win32・CRT の 3 経路から雑音を出させ (RECIPRO_MCP_TEST_NOISE=1)、親が受ける stdout の全行が JSON-RPC であることを確かめる。
#   使い方: pwsh .github/scripts/mcp_smoke.ps1 -Exe <ReciPro.exe> [-ExpectNative] [-Keep]  (-Keep: 結果の領域を消さずに場所を表示する)
param(
    [Parameter(Mandatory)][string]$Exe,
    [switch]$ExpectNative,
    [switch]$Keep,
    [int]$TimeoutSec = 600
)
$ErrorActionPreference = 'Stop'
$Exe = (Resolve-Path $Exe).Path
$work = Join-Path ([IO.Path]::GetTempPath()) ("recipro_mcp_smoke_" + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $work | Out-Null

$utf8 = [Text.UTF8Encoding]::new($false)
$psi = [Diagnostics.ProcessStartInfo]::new($Exe, '--mcp')
$psi.RedirectStandardInput = $true; $psi.RedirectStandardOutput = $true; $psi.RedirectStandardError = $true
$psi.UseShellExecute = $false; $psi.WorkingDirectory = Split-Path $Exe
$psi.StandardOutputEncoding = $utf8; $psi.StandardErrorEncoding = $utf8; $psi.StandardInputEncoding = $utf8
$psi.Environment['RECIPRO_MCP_HOME'] = $work
$psi.Environment['RECIPRO_MCP_TEST_NOISE'] = '1'
$p = [Diagnostics.Process]::Start($psi)
$stderrTask = $p.StandardError.ReadToEndAsync()
$script:nextId = 0
$script:bad = [Collections.Generic.List[string]]::new()

function Read-Message([int]$id, [string]$what) {
    while ($true) {
        $t = $p.StandardOutput.ReadLineAsync()
        if (-not $t.Wait($TimeoutSec * 1000)) { throw "No answer to $what within $TimeoutSec s." }
        $line = $t.Result
        if ($null -eq $line) { throw "The server closed stdout while waiting for $what (exit $($p.ExitCode)). stderr: $($stderrTask.Result)" }
        try { $m = $line | ConvertFrom-Json -Depth 64 } catch { $script:bad.Add($line); continue }
        if ($m.jsonrpc -ne '2.0') { $script:bad.Add($line); continue }
        if ($m.id -eq $id) {
            if ($m.error) { throw "$what returned a JSON-RPC error: $line" }
            return $m.result
        }
    }
}

function Send-Request([string]$method, $params) {
    $script:nextId++
    $msg = [ordered]@{ jsonrpc = '2.0'; id = $script:nextId; method = $method }
    if ($null -ne $params) { $msg.params = $params }
    $p.StandardInput.WriteLine(($msg | ConvertTo-Json -Depth 32 -Compress))
    $p.StandardInput.Flush()
    return Read-Message $script:nextId $method
}

function Invoke-Tool([string]$name, $arguments) {
    $r = Send-Request 'tools/call' @{ name = $name; arguments = $arguments }
    if ($r.isError) { throw "$name failed: $($r.content[0].text)" }
    return $r
}

try {
    $init = Send-Request 'initialize' @{ protocolVersion = '2025-06-18'; capabilities = @{}; clientInfo = @{ name = 'mcp_smoke'; version = '1' } }
    if ($init.serverInfo.name -ne 'recipro') { throw "Unexpected serverInfo: $($init.serverInfo | ConvertTo-Json -Compress)" }
    Write-Host "server: $($init.serverInfo.title) $($init.serverInfo.version), protocol $($init.protocolVersion)"
    $p.StandardInput.WriteLine('{"jsonrpc":"2.0","method":"notifications/initialized"}'); $p.StandardInput.Flush()

    $tools = (Send-Request 'tools/list' $null).tools.name
    foreach ($t in 'resolve_crystal', 'simulate_saed', 'simulate_stem', 'simulate_ebsd', 'list_saved_macros', 'run_saved_macro', 'job_status', 'job_cancel', 'job_result') {
        if ($tools -notcontains $t) { throw "tools/list lacks $t (has: $($tools -join ', '))." }
    }

    $res = (Invoke-Tool 'resolve_crystal' @{ query = 'quartz' }).structuredContent
    if ($res.resolution -ne 'exact' -or $res.candidates[0].record_key -ne 'amcsd:0006362') { throw "resolve_crystal: $($res | ConvertTo-Json -Depth 8 -Compress)" }
    $crystalId = $res.candidates[0].crystal_id

    $sw = [Diagnostics.Stopwatch]::StartNew()
    $job = (Invoke-Tool 'simulate_saed' @{ crystal_id = $crystalId; zone = @(0, 0, 0, 1); thickness_nm = @{ start = 10; stop = 200; step = 10 } }).structuredContent.job_id
    do {
        Start-Sleep -Milliseconds 200
        $st = (Invoke-Tool 'job_status' @{ job_id = $job }).structuredContent
        if ($sw.Elapsed.TotalSeconds -gt $TimeoutSec) { throw "The job did not finish within $TimeoutSec s: $($st | ConvertTo-Json -Compress)" }
    } while ($st.state -in 'queued', 'running', 'cancelling')
    if ($st.state -ne 'succeeded') { throw "The job ended $($st.state): $($st | ConvertTo-Json -Depth 8 -Compress)" }

    $r = Invoke-Tool 'job_result' @{ job_id = $job }
    $images = @($r.content | Where-Object type -eq 'image')
    if ($images.Count -ne 2) { throw "job_result returned $($images.Count) images (expected 2)." }
    $sc = $r.structuredContent
    if ($sc.summary.thickness_points -ne 20) { throw "thickness_points = $($sc.summary.thickness_points) (expected 20)." }
    $manifest = Get-Content (Join-Path $sc.result_directory 'manifest.json') -Raw | ConvertFrom-Json -Depth 64
    $native = $manifest.software.native
    Write-Host "SAED: $($sc.summary.beams_used) beams, $([math]::Round($sw.Elapsed.TotalSeconds, 1)) s, native enabled = $($native.enabled) $($native.library)"
    if ($ExpectNative -and -not $native.enabled) { throw "The native library is not enabled in the MCP server: $($native | ConvertTo-Json -Compress)" }
    # 261218Cl 追加: 共有の MCP (Crystallography.Mcp) へ移した後も、manifest がアプリと共有の DLL を取り違えずに記録しているか
    # 261218Cl 変更 (codex2 査読 a5): software.recipro は serverInfo.version と同じ版か (旧: -or -not $manifest.software.recipro)
    if ($manifest.software.app.name -ne 'ReciPro' -or $manifest.software.mcp.name -ne 'Crystallography.Mcp' -or $manifest.software.recipro -ne $init.serverInfo.version) { throw "manifest.software: $($manifest.software | ConvertTo-Json -Depth 4 -Compress)" }
    Write-Host $r.content[0].text

    # 261219Cl 追加 (codex2 a26 §4): STEM の行列共有の方法を小さな条件で 1 本。方法を名指しする (auto では、入射方向別に切り替わっても通ってしまう)
    #   等方性のケイ素で (261219Cl の時点では、石英のレコードは異方性の変位パラメータでこの方法が使えなかった) (261230Cl 訂正)
    if ($native.enabled) { # native が無いと TDS の行列の積ができず、この方法は使えない (-ExpectNative なら上で失敗にしている)
    $si = (Invoke-Tool 'resolve_crystal' @{ query = 'Si' }).structuredContent.candidates[0].crystal_id
    $sw.Restart()
    # 261231Cl 変更: holz_layers は 261225 に引数から外した (渡すと UNKNOWN_ARGUMENT で止まる)。旧: … method = 'shared_matrix'; holz_layers = 0; angular_step_mrad = 3; …
    $job = (Invoke-Tool 'simulate_stem' @{ crystal_id = $si; zone = @(0, 0, 1); detector = 'abf'; method = 'shared_matrix'; angular_step_mrad = 3; thickness_nm = 5; field_nm = 0.5; pixel_nm = 0.025 }).structuredContent.job_id
    do {
        Start-Sleep -Milliseconds 200
        $st = (Invoke-Tool 'job_status' @{ job_id = $job }).structuredContent
        if ($sw.Elapsed.TotalSeconds -gt $TimeoutSec) { throw "The STEM job did not finish within $TimeoutSec s: $($st | ConvertTo-Json -Compress)" }
    } while ($st.state -in 'queued', 'running', 'cancelling')
    if ($st.state -ne 'succeeded') { throw "The STEM job ended $($st.state): $($st | ConvertTo-Json -Depth 8 -Compress)" }
    $sc = (Invoke-Tool 'job_result' @{ job_id = $job }).structuredContent
    if ($sc.summary.method -ne 'shared_matrix' -or $null -ne $sc.summary.beams_used) { throw "STEM method = $($sc.summary.method), beams_used = $($sc.summary.beams_used)." }
    if (-not ($sc.summary.total_mean_last -gt 0 -and $sc.summary.total_mean_last -lt 1 -and $sc.summary.tds_mean_last -gt 0)) { throw "STEM means: $($sc.summary | ConvertTo-Json -Depth 4 -Compress)" }
    foreach ($f in 'abf.png', 'abf.npy', 'series.csv', 'manifest.json') { if (-not (Test-Path (Join-Path $sc.result_directory $f))) { throw "The STEM job has no $f." } }
    # 261231Cl 変更: matrices_solved と matrix_dimension_max は 261225 に結果から外した。旧: "STEM: … matrices, dimension up to …, … s"
    Write-Host "STEM: $($sc.summary.directions_solved) directions solved, $([math]::Round($sw.Elapsed.TotalSeconds, 1)) s"
    Write-Host $sc.summary.text
    }

    $p.StandardInput.Close()
    if (-not $p.WaitForExit($TimeoutSec * 1000)) { throw 'The server did not exit after stdin closed.' }
    while (($line = $p.StandardOutput.ReadLine()) -ne $null) { try { $null = $line | ConvertFrom-Json } catch { $script:bad.Add($line) } }
    if ($p.ExitCode -ne 0) { throw "The server exited with $($p.ExitCode)." }
    if ($script:bad.Count -gt 0) { throw "stdout carried non-MCP lines:`n$($script:bad -join "`n")" }
    $stderr = $stderrTask.Result
    foreach ($path in 'managed Console.Out', 'Win32 STD_OUTPUT_HANDLE', 'CRT stdout') {
        if ($stderr -notmatch [regex]::Escape("recipro-mcp-test-noise: $path")) { throw "The noise from '$path' did not reach stderr. stderr:`n$stderr" }
    }
    Write-Host 'MCP smoke OK: stdout carried only MCP messages; the three noise paths went to stderr.'
}
finally {
    if (-not $p.HasExited) { $p.Kill($true) }
    if ($Keep) { Write-Host "Results kept in $work" } else { Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue }
}
