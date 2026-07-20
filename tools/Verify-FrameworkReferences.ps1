param(
    [string]$SolutionRoot = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'

function Load-ProjectXml([string]$Path) {
    if (-not (Test-Path $Path)) {
        throw "Không tìm thấy project: $Path"
    }
    [xml](Get-Content -LiteralPath $Path -Raw)
}

function Get-ReferenceNames([xml]$ProjectXml) {
    $ns = New-Object System.Xml.XmlNamespaceManager($ProjectXml.NameTable)
    $ns.AddNamespace('m', 'http://schemas.microsoft.com/developer/msbuild/2003')
    @($ProjectXml.SelectNodes('//m:Reference', $ns) | ForEach-Object { $_.Include })
}

function Get-ProjectReferenceNames([xml]$ProjectXml) {
    $ns = New-Object System.Xml.XmlNamespaceManager($ProjectXml.NameTable)
    $ns.AddNamespace('m', 'http://schemas.microsoft.com/developer/msbuild/2003')
    @($ProjectXml.SelectNodes('//m:ProjectReference/m:Name', $ns) | ForEach-Object { $_.'#text' })
}

$busPath = Join-Path $SolutionRoot 'src\ITAssetManagement.BUS\ITAssetManagement.BUS.csproj'
$uiPath  = Join-Path $SolutionRoot 'src\ITAssetManagement.UI\ITAssetManagement.UI.csproj'
$daoPath = Join-Path $SolutionRoot 'src\ITAssetManagement.DAO\ITAssetManagement.DAO.csproj'

$bus = Load-ProjectXml $busPath
$ui  = Load-ProjectXml $uiPath
$dao = Load-ProjectXml $daoPath

$errors = New-Object System.Collections.Generic.List[string]
$busRefs = Get-ReferenceNames $bus
foreach ($required in @('System.Data', 'System.Data.DataSetExtensions', 'System.Xml')) {
    if ($busRefs -notcontains $required) {
        $errors.Add("ITAssetManagement.BUS thiếu reference: $required")
    }
}

$daoRefs = Get-ReferenceNames $dao
foreach ($required in @('System.Data', 'System.Xml')) {
    if ($daoRefs -notcontains $required) {
        $errors.Add("ITAssetManagement.DAO thiếu reference: $required")
    }
}

$uiProjectRefs = Get-ProjectReferenceNames $ui
foreach ($required in @('ITAssetManagement.BUS', 'ITAssetManagement.DTO')) {
    if ($uiProjectRefs -notcontains $required) {
        $errors.Add("ITAssetManagement.UI thiếu ProjectReference: $required")
    }
}

if ($errors.Count -gt 0) {
    Write-Host 'Framework/project reference chưa hợp lệ:' -ForegroundColor Red
    $errors | ForEach-Object { Write-Host " - $_" -ForegroundColor Red }
    exit 1
}

Write-Host '[OK] ITAssetManagement.BUS có System.Xml.' -ForegroundColor Green
Write-Host '[OK] DAO có các reference dữ liệu/XML bắt buộc.' -ForegroundColor Green
Write-Host '[OK] UI tham chiếu BUS và DTO bằng ProjectReference.' -ForegroundColor Green
Write-Host 'Có thể Clean và Rebuild Solution.' -ForegroundColor Green
