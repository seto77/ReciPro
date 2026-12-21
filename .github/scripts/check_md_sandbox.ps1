# 261221Ch 追加 (I99): 通常ビルドと MSI の配布前検査を共用。単一 exe の格納対象は RejectMdSandboxBundle でも調べる。
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string] $Directory,
    [ValidateSet('Normal', 'Trial', 'SingleFile')][string] $Mode = 'Normal'
)

$ErrorActionPreference = 'Stop'
$app = Join-Path $Directory 'ReciPro.dll'
$core = Join-Path $Directory 'Crystallography.MD.dll'
$old = Join-Path $Directory 'ReciPro.Atomistics.dll'
$trial = $Mode -eq 'Trial'
if (Test-Path -LiteralPath $old) { throw "Obsolete MD assembly in $Directory" }
if ((Test-Path -LiteralPath $core -PathType Leaf) -ne $trial) { throw "Unexpected MD library state in $Directory ($Mode)" }

if ($Mode -eq 'SingleFile') {
    if (-not (Test-Path -LiteralPath (Join-Path $Directory 'ReciPro.exe') -PathType Leaf)) { throw "Missing ReciPro.exe in $Directory" }
    return
}

if (-not (Test-Path -LiteralPath $app -PathType Leaf)) { throw "Missing $app" }
# 旧 CI の DLL 文字列検査を新旧の名前に拡張。旗ありでは参照と窓の両方を要求する。
# 試作版の旧例外キー (UTF-16) と旧アセンブリ名 (メタデータの UTF-8) を区別する。通常版は従来どおり両方を検出する。
if ($trial) {
    $oldReference = Select-String -LiteralPath $app -Pattern 'ReciPro.Atomistics' -SimpleMatch -Culture Ordinal -CaseSensitive -Quiet
} else {
    $oldReference = Select-String -LiteralPath $app -Pattern 'ReciPro.Atomistics' -SimpleMatch -Quiet
}
if ($oldReference) { throw "Obsolete MD reference in $app" }
foreach ($name in 'Crystallography.MD', 'FormMDSimulation', 'ReciPro.MDSimulation.Presentation') {
    $found = [bool](Select-String -LiteralPath $app -Pattern $name -SimpleMatch -Quiet)
    if ($found -ne $trial) { throw "Unexpected reference to $name in $app (mode $Mode, found $found)" }
}
