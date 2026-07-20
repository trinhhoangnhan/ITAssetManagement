param(
    [string]$Root = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
)

$ErrorActionPreference = "Stop"
$forms = Join-Path $Root "src\ITAssetManagement.UI\Forms"
$errors = New-Object System.Collections.Generic.List[string]

$dxFontFiles = Get-ChildItem $forms -Filter *.Designer.cs -File | Where-Object {
    Select-String -Path $_.FullName -Pattern 'DevExpress\.Drawing\.DXFont' -Quiet
}
foreach ($file in $dxFontFiles) {
    $errors.Add("DXFont còn trong form Designer: $($file.FullName)")
}

$catalogForms = @(
    'frmToaNha','frmDonVi','frmDonViToaNha','frmPhong','frmNhanVien','frmNhanVienDonVi',
    'frmChungLoaiThietBi','frmHangSanXuat','frmModelThietBi','frmTrangThaiThietBi',
    'frmTinhTrangThietBi','frmHangMucCauHinh'
)
foreach ($name in $catalogForms) {
    $designer = Join-Path $forms ($name + '.Designer.cs')
    if (Select-String -Path $designer -Pattern 'FocusedRowChanged\s*\+=' -Quiet) {
        $errors.Add("Form kế thừa đăng ký lại FocusedRowChanged: $designer")
    }

    $code = Join-Path $forms ($name + '.cs')
    if (-not (Select-String -Path $code -Pattern 'protected override void OnMainFocusedRowChanged\(DataRow r\)' -Quiet)) {
        $errors.Add("Thiếu override OnMainFocusedRowChanged: $code")
    }
}

$baseDesigner = Join-Path $forms 'frmCrudBase.Designer.cs'
$baseSubscriptions = (Select-String -Path $baseDesigner -Pattern 'viewMain\.FocusedRowChanged\s*\+=' -AllMatches).Matches.Count
if ($baseSubscriptions -ne 1) {
    $errors.Add("frmCrudBase.Designer.cs phải đăng ký FocusedRowChanged đúng 1 lần; hiện tại: $baseSubscriptions")
}

$mainDesigner = Join-Path $Root 'src\ITAssetManagement.UI\frmITAsset_Management.Designer.cs'

$mainResx = Join-Path $Root 'src\ITAssetManagement.UI\frmITAsset_Management.resx'
if (Test-Path $mainResx) {
    $errors.Add("Không được giữ frmITAsset_Management.resx vì Ribbon SVG được nạp trực tiếp trong Designer: $mainResx")
}

$uiProject = Join-Path $Root 'src\ITAssetManagement.UI\ITAssetManagement.UI.csproj'
if (Select-String -Path $uiProject -Pattern 'EmbeddedResource Include="frmITAsset_Management\.resx"' -Quiet) {
    $errors.Add("Project vẫn tham chiếu frmITAsset_Management.resx: $uiProject")
}

if (Select-String -Path $mainDesigner -Pattern 'ComponentResourceManager|resources\.GetObject\(' -Quiet) {
    $errors.Add("Ribbon Designer không được nạp SvgImage qua .resx/resources.GetObject(): $mainDesigner")
}

$svgFiles = Get-ChildItem (Join-Path $Root 'src\ITAssetManagement.UI\Images\Ribbon') -Filter *.svg -File
foreach ($svg in $svgFiles) {
    try {
        [xml](Get-Content $svg.FullName -Raw) | Out-Null
    }
    catch {
        $errors.Add("SVG không hợp lệ hoặc thiếu root element: $($svg.FullName)")
    }
}

$svgCount = (Select-String -Path $mainDesigner -Pattern 'ImageOptions\.SvgImage\s*=' -AllMatches).Matches.Count
if ($svgCount -ne 26) {
    $errors.Add("Số menu Ribbon có SvgImage phải là 26; hiện tại: $svgCount")
}

if ($errors.Count -gt 0) {
    Write-Host "[FAILED] Designer compatibility check" -ForegroundColor Red
    $errors | ForEach-Object { Write-Host " - $_" -ForegroundColor Red }
    exit 1
}

Write-Host "[OK] Không còn DXFont trong WinForms Designer thông thường." -ForegroundColor Green
Write-Host "[OK] FocusedRowChanged chỉ được đăng ký tại frmCrudBase.Designer.cs." -ForegroundColor Green
Write-Host "[OK] 12 form danh mục dùng OnMainFocusedRowChanged(DataRow)." -ForegroundColor Green
Write-Host "[OK] 26 menu Ribbon có SvgImage trong Designer, không dùng form RESX." -ForegroundColor Green
Write-Host "[OK] Tất cả file SVG Ribbon đều có XML root hợp lệ." -ForegroundColor Green
