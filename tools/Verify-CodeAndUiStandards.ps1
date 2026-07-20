param(
    [string]$RootPath = ""
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($RootPath)) {
    $RootPath = Split-Path $PSScriptRoot -Parent
}

$sourcePath = Join-Path $RootPath "src"
$uiPath = Join-Path $sourcePath "ITAssetManagement.UI"
$errors = New-Object System.Collections.Generic.List[string]

function Add-Error([string]$Message) {
    $errors.Add($Message)
}

function Get-SourceFiles {
    return Get-ChildItem -LiteralPath $sourcePath -Recurse -Filter "*.cs" -File
}

$sourceFiles = @(Get-SourceFiles)
$nonDesignerFiles = @($sourceFiles | Where-Object {
    -not $_.Name.EndsWith(".Designer.cs", [System.StringComparison]::OrdinalIgnoreCase)
})

foreach ($file in $nonDesignerFiles) {
    $content = Get-Content -LiteralPath $file.FullName -Raw
    $relativePath = $file.FullName.Substring($RootPath.Length).TrimStart('\')

    if ($content -match '\b(?:class|record|struct)\s+(?:frm|uct|rpt)[A-Z_]') {
        Add-Error "Type con dung prefix cu frm/uct/rpt: $relativePath"
    }

    if ($content -match '\b(?:class|record|struct)\s+\w+(?:BUS|DAO|DTO)\b') {
        Add-Error "Type con dung suffix cu BUS/DAO/DTO: $relativePath"
    }

    if ($content -match 'catch\s*\(\s*Exception\b') {
        Add-Error "Con catch Exception tong quat: $relativePath"
    }

    if ($content -match '\.Result\b|\.Wait\s*\(') {
        Add-Error "Con blocking async .Result/.Wait(): $relativePath"
    }

    if ($content -match '\basync\s+[\w<>,\.\[\]\?]+\s+(?!\w*Async\b)\w+\s*\(') {
        Add-Error "Async method thieu hau to Async: $relativePath"
    }
}

$designerFiles = @(Get-ChildItem -LiteralPath $uiPath -Recurse -Filter "*.Designer.cs" -File)
foreach ($file in $designerFiles) {
    $content = Get-Content -LiteralPath $file.FullName -Raw
    $relativePath = $file.FullName.Substring($RootPath.Length).TrimStart('\')

    if ($content -match 'AutoScaleMode\.Font') {
        Add-Error "Designer chua dung DPI scaling: $relativePath"
    }

    if ($file.FullName -notmatch '[\\/]Reports[\\/]' -and $content -match 'DevExpress\.Drawing\.DXFont') {
        Add-Error "Form thuong con dung DXFont thay cho System.Drawing.Font: $relativePath"
    }
}

$rasterFiles = @(Get-ChildItem -LiteralPath $uiPath -Recurse -File | Where-Object {
    $_.Extension -match '^\.(png|jpg|jpeg|bmp|gif)$'
})
foreach ($file in $rasterFiles) {
    Add-Error "UI resource raster khong phu hop High DPI: $($file.FullName)"
}

$mainDesigner = Join-Path $uiPath "FrmItAssetManagement.Designer.cs"
if (-not (Test-Path -LiteralPath $mainDesigner -PathType Leaf)) {
    Add-Error "Khong tim thay FrmItAssetManagement.Designer.cs"
}
else {
    $mainContent = Get-Content -LiteralPath $mainDesigner -Raw
    if ($mainContent -notmatch 'SvgImageCollection') {
        Add-Error "Ribbon chua dung SvgImageCollection trong Designer."
    }

    $svgAssignments = [regex]::Matches($mainContent, 'ImageOptions\.SvgImage\s*=')
    if ($svgAssignments.Count -lt 26) {
        Add-Error "Ribbon thieu SVG menu: tim thay $($svgAssignments.Count), yeu cau toi thieu 26."
    }
}

$crudDesigner = Join-Path $uiPath "Forms\FrmCrudBase.Designer.cs"
if (-not (Test-Path -LiteralPath $crudDesigner)) {
    Add-Error "Khong tim thay FrmCrudBase.Designer.cs"
}
else {
    $crudContent = Get-Content -LiteralPath $crudDesigner -Raw
    foreach ($controlName in @('TablePanel', 'StackPanel', 'ShowAutoFilterRow', 'OptionsFind.AlwaysVisible')) {
        if ($crudContent -notmatch [regex]::Escape($controlName)) {
            Add-Error "FrmCrudBase thieu cau hinh UX: $controlName"
        }
    }
}

foreach ($configurationDesigner in @(
    "Forms\FrmDatabaseConnection.Designer.cs",
    "Forms\FrmFtpSettings.Designer.cs",
    "Forms\FrmPrinterSettings.Designer.cs"
)) {
    $filePath = Join-Path $uiPath $configurationDesigner
    if (-not (Test-Path -LiteralPath $filePath)) {
        Add-Error "Thieu form cau hinh: $configurationDesigner"
        continue
    }

    $content = Get-Content -LiteralPath $filePath -Raw
    if ($content -notmatch 'LayoutControl') {
        Add-Error "$configurationDesigner chua dung LayoutControl."
    }

    if ($content -notmatch 'StackPanel') {
        Add-Error "$configurationDesigner chua dung StackPanel cho thanh thao tac."
    }
}

$programFile = Join-Path $uiPath "Program.cs"
if (Test-Path -LiteralPath $programFile) {
    $programContent = Get-Content -LiteralPath $programFile -Raw
    foreach ($requiredSetting in @('WXI', 'SetPerMonitorDpiAware', 'DirectX')) {
        if ($programContent -notmatch $requiredSetting) {
            Add-Error "Program.cs thieu cau hinh hien dai: $requiredSetting"
        }
    }
}
else {
    Add-Error "Khong tim thay Program.cs"
}

$appConfigFile = Join-Path $uiPath "App.config"
if (Test-Path -LiteralPath $appConfigFile) {
    $appConfigContent = Get-Content -LiteralPath $appConfigFile -Raw
    if ($appConfigContent -notmatch 'PerMonitorV2') {
        Add-Error "App.config thieu PerMonitorV2 DPI awareness."
    }
}
else {
    Add-Error "Khong tim thay App.config"
}

$targetsFile = Join-Path $RootPath "Build\DevExpress.WinForms23.2.targets"
if (Test-Path -LiteralPath $targetsFile) {
    $targetsContent = Get-Content -LiteralPath $targetsFile -Raw
    if ($targetsContent -notmatch 'DevExpress\.XtraLayout\.v23\.2') {
        Add-Error "Targets thieu DevExpress.XtraLayout.v23.2."
    }
}
else {
    Add-Error "Khong tim thay DevExpress.WinForms23.2.targets"
}

if ($errors.Count -gt 0) {
    Write-Host ""
    Write-Host "Phat hien $($errors.Count) loi coding/UI standard:" -ForegroundColor Red
    foreach ($errorMessage in $errors) {
        Write-Host " - $errorMessage" -ForegroundColor Red
    }

    exit 1
}

Write-Host "[OK] Coding conventions va UX/UI standards da duoc kiem tra." -ForegroundColor Green
Write-Host "[OK] Naming, async, exception, DPI, SVG, LayoutControl, TablePanel va StackPanel hop le." -ForegroundColor Green
exit 0
