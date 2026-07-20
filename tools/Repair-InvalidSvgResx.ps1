param(
    [string]$Root = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
)

$ErrorActionPreference = "Stop"
$uiRoot = Join-Path $Root "src\ITAssetManagement.UI"
$projectFile = Join-Path $uiRoot "ITAssetManagement.UI.csproj"
$mainResx = Join-Path $uiRoot "frmITAsset_Management.resx"
$mainDesigner = Join-Path $uiRoot "frmITAsset_Management.Designer.cs"
$stamp = Get-Date -Format "yyyyMMdd_HHmmss"

function Backup-And-Remove([string]$Path) {
    if (-not (Test-Path $Path)) { return }
    $backup = "$Path.invalid-svg-$stamp.bak"
    Copy-Item $Path $backup -Force
    Remove-Item $Path -Force
    Write-Host "[FIXED] Đã sao lưu và xóa resource lỗi: $Path" -ForegroundColor Yellow
    Write-Host "        Backup: $backup" -ForegroundColor DarkGray
}

# Ribbon SVG is loaded explicitly from embedded .svg files in Designer.cs.
# A form .resx created by the DevExpress property editor may contain a serialized
# SvgImage payload. If that payload is empty/corrupt, MSBuild throws
# 'Root element is missing' while constructing SvgImage. The main form does not
# need a .resx, therefore remove the stale file safely after creating a backup.
Backup-And-Remove $mainResx

# Sanitize any other non-report WinForms .resx files that contain serialized SvgImage entries.
Get-ChildItem $uiRoot -Recurse -Filter *.resx -File | Where-Object {
    $_.FullName -notlike "*\Reports\*"
} | ForEach-Object {
    $file = $_.FullName
    try {
        [xml]$doc = Get-Content $file -Raw
    }
    catch {
        $backup = "$file.invalid-xml-$stamp.bak"
        Copy-Item $file $backup -Force
        Write-Warning "RESX không đọc được, đã giữ nguyên file và tạo backup: $backup"
        return
    }

    $badNodes = @($doc.root.data | Where-Object {
        ($_.type -match 'DevExpress\.Utils\.Svg\.SvgImage') -or
        ($_.name -match 'SvgImage|ImageOptions\.SvgImage')
    })

    if ($badNodes.Count -gt 0) {
        $backup = "$file.invalid-svg-$stamp.bak"
        Copy-Item $file $backup -Force
        foreach ($node in $badNodes) {
            [void]$doc.root.RemoveChild($node)
        }
        $settings = New-Object System.Xml.XmlWriterSettings
        $settings.Indent = $true
        $settings.Encoding = New-Object System.Text.UTF8Encoding($false)
        $writer = [System.Xml.XmlWriter]::Create($file, $settings)
        try { $doc.Save($writer) } finally { $writer.Dispose() }
        Write-Host "[FIXED] Đã loại bỏ $($badNodes.Count) SvgImage serialized khỏi: $file" -ForegroundColor Yellow
    }
}

# Remove stale project reference to the main form resx, if Visual Studio added it.
if (Test-Path $projectFile) {
    [xml]$project = Get-Content $projectFile -Raw
    $ns = New-Object System.Xml.XmlNamespaceManager($project.NameTable)
    $ns.AddNamespace("msb", "http://schemas.microsoft.com/developer/msbuild/2003")
    $nodes = @($project.SelectNodes("//msb:EmbeddedResource[@Include='frmITAsset_Management.resx']", $ns))
    if ($nodes.Count -gt 0) {
        $backup = "$projectFile.before-resx-fix-$stamp.bak"
        Copy-Item $projectFile $backup -Force
        foreach ($node in $nodes) {
            [void]$node.ParentNode.RemoveChild($node)
        }
        $settings = New-Object System.Xml.XmlWriterSettings
        $settings.Indent = $true
        $settings.Encoding = New-Object System.Text.UTF8Encoding($true)
        $writer = [System.Xml.XmlWriter]::Create($projectFile, $settings)
        try { $project.Save($writer) } finally { $writer.Dispose() }
        Write-Host "[FIXED] Đã bỏ EmbeddedResource frmITAsset_Management.resx khỏi project." -ForegroundColor Yellow
    }
}

if (Test-Path $mainDesigner) {
    $designerText = Get-Content $mainDesigner -Raw
    if ($designerText -match 'ComponentResourceManager|resources\.GetObject\(') {
        Write-Warning "Designer vẫn còn resources.GetObject(). Hãy chép đè frmITAsset_Management.Designer.cs từ patch v1.9.4."
    }
    else {
        Write-Host "[OK] Ribbon SVG đang được nạp trực tiếp từ EmbeddedResource trong Designer.cs." -ForegroundColor Green
    }
}

Write-Host "Hoàn tất sửa RESX/SVG. Hãy xóa .vs, bin, obj rồi Rebuild Solution." -ForegroundColor Green
