# 261220Ch: Parse exactly the first entry so a malformed release never falls back to the previous version.
param([string]$Path = 'ReciPro/Version.cs')
$ErrorActionPreference = 'Stop'
$content = Get-Content -LiteralPath $Path -Raw -Encoding utf8
$pattern = '(?m)^[ \t]*"History" \+[ \t]*\r?\n[ \t]*"\\r\\n (ver([0-9]\.[0-9]{3}) \(([0-9]{4}/[0-9]{2}/[0-9]{2})\)  ([^"\\\s][^"\\\r\n]*))" \+'
if ($content -cnotmatch $pattern) { throw 'Invalid first History entry in Version.cs.' }
$line, $version, $date, $summary = $Matches[1], $Matches[2], $Matches[3], $Matches[4]
[void][datetime]::ParseExact($date, 'yyyy/MM/dd', [Globalization.CultureInfo]::InvariantCulture)
$core = ($summary -creplace '\s*\(see https://github\.com/seto77/ReciPro/issues/[0-9]+\)', '').Trim()
if (!$core -or $core.Length -gt 250) { throw 'History summary must be 1 to 250 characters, excluding issue links.' }
[pscustomobject]@{ Version = $version; HistoryLine = $line }
