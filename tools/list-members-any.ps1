# Lists public static/instance method signatures of types in any assembly (names only, via reflection).
# Usage: pwsh tools/list-members-any.ps1 <dll> <out file> Type1 Type2 ...
param([string]$Dll, [string]$Out, [Parameter(ValueFromRemainingArguments)][string[]]$Types)
$managed = "C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\Lethal Company_Data\Managed"
$dir = Split-Path $Dll
[AppDomain]::CurrentDomain.add_AssemblyResolve({
    param($s, $e)
    $n = ($e.Name -split ',')[0] + '.dll'
    foreach ($d in @($managed, $dir, "$env:APPDATA\Thunderstore Mod Manager\DataFolder\LethalCompany\profiles\HomeBase-dev\BepInEx\core")) {
        $p = Join-Path $d $n; if (Test-Path $p) { return [Reflection.Assembly]::LoadFrom($p) } }
    $null
})
$asm = [Reflection.Assembly]::LoadFrom($Dll)
$flags = [Reflection.BindingFlags]'Public,Instance,Static,DeclaredOnly'
$lines = foreach ($t in $Types) {
    $ty = $asm.GetTypes() | Where-Object { $_.FullName -like "*$t" } | Select-Object -First 1
    "=== $($ty.FullName)"
    try {
        foreach ($m in $ty.GetMethods($flags)) {
            $ps = ($m.GetParameters() | ForEach-Object { "$($_.ParameterType.Name) $($_.Name)" }) -join ', '
            "M $($m.ReturnType.Name) $($m.Name)($ps)"
        }
        foreach ($n in $ty.GetNestedTypes()) { "N $($n.Name)" }
    } catch { "ERR $_" }
}
$lines | Set-Content -Path $Out -Encoding utf8
"wrote $($lines.Count) lines"
