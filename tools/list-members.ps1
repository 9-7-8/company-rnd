# Lists fields, properties and method signatures of game types (names only, via reflection),
# to check the names our code uses. Usage: pwsh tools/list-members.ps1 <out file> Type1 Type2 ...
param([string]$Out, [Parameter(ValueFromRemainingArguments)][string[]]$Types)
$managed = "C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\Lethal Company_Data\Managed"
[AppDomain]::CurrentDomain.add_AssemblyResolve({
    param($s, $e)
    $p = Join-Path $managed (($e.Name -split ',')[0] + '.dll')
    if (Test-Path $p) { [Reflection.Assembly]::LoadFrom($p) } else { $null }
})
$asm = [Reflection.Assembly]::LoadFrom((Join-Path $managed 'Assembly-CSharp.dll'))
$flags = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static,DeclaredOnly'
$lines = foreach ($t in $Types) {
    $ty = $asm.GetType($t)
    if (-not $ty) { $ty = $asm.GetTypes() | Where-Object { $_.Name -eq $t } | Select-Object -First 1 }
    "=== $t : $($ty.BaseType)"
    try {
        foreach ($f in $ty.GetFields($flags)) { "F $($f.FieldType.Name) $($f.Name)" }
        foreach ($m in $ty.GetMethods($flags)) {
            $ps = ($m.GetParameters() | ForEach-Object { "$($_.ParameterType.Name) $($_.Name)" }) -join ', '
            "M $($m.ReturnType.Name) $($m.Name)($ps)"
        }
    } catch { "ERR $_" }
}
$lines | Set-Content -Path $Out -Encoding utf8
"wrote $($lines.Count) lines"
