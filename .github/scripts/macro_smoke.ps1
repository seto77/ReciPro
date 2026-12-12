# 261212Cl 追加: 配布する ReciPro.exe で、コマンドラインのマクロ (/m /o /x) が最後まで走り、正常に終了することの短い受入試験。
#   .NET 11 の単一ファイル版は、マクロの終わりまで動いた後、プロセスの終了時に落ちていた (v.4.956 のポータブル版。終了コード 0xE0434352)。
#   --smoke と MCP の受入試験は主画面を作らないので、この失敗を検出できない。終了コードまで見る。
#   使い方: pwsh .github/scripts/macro_smoke.ps1 -Exe <ReciPro.exe> [-TimeoutSec 600]
param(
    [Parameter(Mandatory)][string]$Exe,
    [int]$TimeoutSec = 600
)
$ErrorActionPreference = 'Stop'
$Exe = (Resolve-Path $Exe).Path
$work = Join-Path ([IO.Path]::GetTempPath()) ("recipro_macro_smoke_" + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $work | Out-Null
try {
    $macro = Join-Path $work 'smoke.mcr'; $out = Join-Path $work 'out.txt'; $mark = Join-Path $work 'reached.txt'
    # 最後の行まで走った印をファイルに残す (終了コードだけでは、途中で止まったことと区別できない)
    [IO.File]::WriteAllText($macro, "assert ReciPro.ApiVersion >= 1`nf = open(r`"$mark`", `"w`")`nf.write(`"ok`")`nf.close()`n")
    $psi = [Diagnostics.ProcessStartInfo]::new($Exe)
    foreach ($a in '/m', $macro, '/o', $out, '/x') { $psi.ArgumentList.Add($a) }
    $psi.UseShellExecute = $false; $psi.WorkingDirectory = Split-Path $Exe
    $psi.Environment['RECIPRO_MACRO_TEST_NO_SAVE'] = '1' # 利用者の設定と結晶リストに書かない
    $psi.Environment['CRYSTALLOGRAPHY_DISABLE_OPENGL'] = '1' # GPU の無い runner では OpenGL の判定がエラーの窓を出して止まる (release.yml の Smoke 3 のコメント)
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $p = [Diagnostics.Process]::Start($psi)
    if (-not $p.WaitForExit($TimeoutSec * 1000)) { $p.Kill($true); throw "The macro did not finish within $TimeoutSec s." }
    $text = if (Test-Path $out) { [IO.File]::ReadAllText($out).Trim() } else { '(no output file)' }
    if (-not (Test-Path $mark)) { throw "The macro did not reach its last line (exit $($p.ExitCode)). Output: $text" }
    if ($p.ExitCode -ne 0) { throw ("The macro ran to the end, but ReciPro exited with 0x{0:X8}. Output: {1}" -f $p.ExitCode, $text) }
    if ($text) { throw "The macro reported: $text" }
    Write-Host "Macro smoke OK: the macro ran and ReciPro exited with 0 ($([math]::Round($sw.Elapsed.TotalSeconds, 1)) s)."
}
finally { Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue }
