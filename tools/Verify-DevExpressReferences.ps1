param(
    [string]$DevExpressBin = "C:\Program Files\DevExpress 23.2\Components\Bin\Framework",
    [string]$TargetsFile = "",
    [string]$UIProjectFile = ""
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent

if ([string]::IsNullOrWhiteSpace($TargetsFile)) {
    $TargetsFile = Join-Path $root "Build\DevExpress.WinForms23.2.targets"
}
if ([string]::IsNullOrWhiteSpace($UIProjectFile)) {
    $UIProjectFile = Join-Path $root "src\ITAssetManagement.UI\ITAssetManagement.UI.csproj"
}

function Fail([string]$Message) {
    Write-Host "[LOI] $Message" -ForegroundColor Red
    exit 1
}

if (-not (Test-Path -LiteralPath $DevExpressBin -PathType Container)) {
    Fail "Khong tim thay thu muc DevExpress: $DevExpressBin"
}
foreach ($file in @($TargetsFile, $UIProjectFile)) {
    if (-not (Test-Path -LiteralPath $file -PathType Leaf)) {
        Fail "Khong tim thay file cau hinh reference: $file"
    }
}

function Get-DevExpressReferences([string]$FilePath) {
    [xml]$project = Get-Content -LiteralPath $FilePath -Raw
    $ns = New-Object System.Xml.XmlNamespaceManager($project.NameTable)
    $ns.AddNamespace("msb", "http://schemas.microsoft.com/developer/msbuild/2003")
    return @($project.SelectNodes("//msb:Reference[starts-with(@Include, 'DevExpress.') ]", $ns))
}

$nodeMap = @{}
foreach ($sourceFile in @($TargetsFile, $UIProjectFile)) {
    foreach ($node in (Get-DevExpressReferences $sourceFile)) {
        $include = [string]$node.Include
        $nodeMap[$include] = [PSCustomObject]@{
            Node = $node
            Source = $sourceFile
        }
    }
}

if ($nodeMap.Count -eq 0) {
    Fail "Khong tim thay reference DevExpress trong targets va UI project."
}

$requiredChartReferences = @(
    "DevExpress.Charts.v23.2.Core",
    "DevExpress.XtraCharts.v23.2"
)
foreach ($chartReference in $requiredChartReferences) {
    if (-not $nodeMap.ContainsKey($chartReference)) {
        Fail "UI project thieu reference chart bat buoc: $chartReference"
    }
    if ($nodeMap[$chartReference].Source -ne $UIProjectFile) {
        Fail "Reference $chartReference phai duoc khai bao truc tiep trong ITAssetManagement.UI.csproj de Designer nhan dien."
    }
}

$errors = New-Object System.Collections.Generic.List[string]
$versions = @{}
$rootAssemblies = New-Object System.Collections.Generic.List[string]

Write-Host "Kiem tra DevExpress tai: $DevExpressBin" -ForegroundColor Cyan
foreach ($include in ($nodeMap.Keys | Sort-Object)) {
    $entry = $nodeMap[$include]
    $node = $entry.Node
    $hint = [string]$node.HintPath
    if ([string]::IsNullOrWhiteSpace($hint)) {
        $errors.Add("Reference '$include' khong co HintPath ($($entry.Source))")
        continue
    }

    $relative = $hint.Replace('$(DevExpressBin)\', '').Replace('$(DevExpressBin)/', '')
    $path = Join-Path $DevExpressBin $relative

    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        $errors.Add("Thieu file: $relative")
        continue
    }

    try {
        $identity = [System.Reflection.AssemblyName]::GetAssemblyName($path)
        $rootAssemblies.Add($path)
        if ($identity.Name -ne $include) {
            $errors.Add("Sai assembly: reference '$include' nhung file la '$($identity.Name)' ($relative)")
        }
        if ($identity.Version.Major -ne 23 -or $identity.Version.Minor -ne 2) {
            $errors.Add("Sai phien ban: $relative = $($identity.Version), yeu cau 23.2.x.x")
        }
        $versions[$relative] = $identity.Version.ToString()
        $sourceName = [IO.Path]::GetFileName($entry.Source)
        Write-Host ("[OK] {0,-43} {1,-12} [{2}]" -f $relative, $identity.Version, $sourceName) -ForegroundColor Green
    }
    catch {
        $errors.Add("Khong doc duoc assembly '$relative': $($_.Exception.Message)")
    }
}

$distinctVersions = @($versions.Values | Sort-Object -Unique)
if ($distinctVersions.Count -gt 1) {
    $errors.Add("Cac DLL DevExpress khong cung service patch: " + ($distinctVersions -join ', '))
}

$knownFiles = @{}
Get-ChildItem -LiteralPath $DevExpressBin -Filter "DevExpress*.dll" -File | ForEach-Object {
    try {
        $id = [System.Reflection.AssemblyName]::GetAssemblyName($_.FullName)
        $knownFiles[$id.Name] = $_.FullName
    } catch { }
}

foreach ($path in ($rootAssemblies | Sort-Object -Unique)) {
    try {
        $asm = [System.Reflection.Assembly]::ReflectionOnlyLoadFrom($path)
        foreach ($dep in $asm.GetReferencedAssemblies()) {
            if ($dep.Name.StartsWith("DevExpress.") -and $dep.Version.Major -eq 23 -and $dep.Version.Minor -eq 2) {
                if (-not $knownFiles.ContainsKey($dep.Name)) {
                    $errors.Add("Thieu dependency '$($dep.Name).dll' do '$([IO.Path]::GetFileName($path))' yeu cau")
                } else {
                    $actual = [System.Reflection.AssemblyName]::GetAssemblyName($knownFiles[$dep.Name])
                    if ($actual.Version -ne $dep.Version) {
                        $errors.Add("Lech phien ban dependency '$($dep.Name)': can $($dep.Version), hien co $($actual.Version)")
                    }
                }
            }
        }
    }
    catch {
        $errors.Add("Khong phan tich duoc dependency cua '$([IO.Path]::GetFileName($path))': $($_.Exception.Message)")
    }
}

if ($errors.Count -gt 0) {
    Write-Host ""
    Write-Host "Phat hien $($errors.Count) loi:" -ForegroundColor Red
    foreach ($e in $errors) { Write-Host " - $e" -ForegroundColor Red }
    Write-Host ""
    Write-Host "Hay Repair DevExpress WinForms 23.2 hoac sua DevExpressBin trong Directory.Build.props." -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "Tat ca reference DevExpress va Chart 23.2 hop le." -ForegroundColor Green
exit 0
