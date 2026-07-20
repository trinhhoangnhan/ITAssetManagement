[CmdletBinding()]
param(
    [string]$RootPath = "",
    [switch]$SkipBackup,
    [switch]$VerifyOnly
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Write-Step
{
    param([string]$Message)
    Write-Host $Message -ForegroundColor Cyan
}

function Assert-Path
{
    param(
        [string]$Path,
        [string]$Description
    )

    if (-not (Test-Path -LiteralPath $Path))
    {
        throw "Không tìm thấy $Description: $Path"
    }
}

function Get-RelativePath
{
    param(
        [string]$BasePath,
        [string]$FullPath
    )

    $baseUri = [System.Uri]::new(($BasePath.TrimEnd('\') + '\'))
    $fileUri = [System.Uri]::new($FullPath)
    return [System.Uri]::UnescapeDataString($baseUri.MakeRelativeUri($fileUri).ToString()).Replace('/', '\')
}

function New-SourceBackup
{
    param(
        [string]$SourceRoot,
        [string]$DestinationZip
    )

    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem

    $stream = [System.IO.File]::Open(
        $DestinationZip,
        [System.IO.FileMode]::CreateNew,
        [System.IO.FileAccess]::ReadWrite,
        [System.IO.FileShare]::None)

    $archive = $null
    try
    {
        $archive = [System.IO.Compression.ZipArchive]::new(
            $stream,
            [System.IO.Compression.ZipArchiveMode]::Create,
            $false)

        try
        {
            $files = Get-ChildItem -LiteralPath $SourceRoot -Recurse -File | Where-Object {
                $_.FullName -notmatch '[\\/](?:\.git|\.vs|bin|obj|BuildLogs|_format_backup)[\\/]'
            }

            foreach ($file in $files)
            {
                $entryName = (Get-RelativePath -BasePath $SourceRoot -FullPath $file.FullName).Replace('\', '/')
                [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                    $archive,
                    $file.FullName,
                    $entryName,
                    [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
            }
        }
        finally
        {
            if ($null -ne $archive)
            {
                $archive.Dispose()
            }
        }
    }
    finally
    {
        $stream.Dispose()
    }
}

function Assert-V194Baseline
{
    param([string]$SourceRoot)

    $requiredPaths = @(
        "ITAssetManagement.sln",
        "src\ITAssetManagement.DTO\ITAssetManagement.DTO.csproj",
        "src\ITAssetManagement.DAO\ITAssetManagement.DAO.csproj",
        "src\ITAssetManagement.BUS\ITAssetManagement.BUS.csproj",
        "src\ITAssetManagement.UI\ITAssetManagement.UI.csproj"
    )

    foreach ($relativePath in $requiredPaths)
    {
        Assert-Path -Path (Join-Path $SourceRoot $relativePath) -Description $relativePath
    }

    $projectFiles = Get-ChildItem -LiteralPath (Join-Path $SourceRoot "src") -Recurse -Filter "*.csproj" -File
    foreach ($projectFile in $projectFiles)
    {
        $content = Get-Content -LiteralPath $projectFile.FullName -Raw
        if ($content -notmatch '<TargetFrameworkVersion>v4\.8</TargetFrameworkVersion>')
        {
            throw "Project không còn target .NET Framework 4.8: $($projectFile.FullName)"
        }

        if ($content -match '<LangVersion>\s*(?:9|latest|preview)')
        {
            throw "Phát hiện LangVersion không thuộc baseline C# 7.3: $($projectFile.FullName)"
        }
    }

    $forbiddenV2Files = @(
        "src\ITAssetManagement.UI\Infrastructure\ApplicationServices.cs",
        "src\ITAssetManagement.UI\Infrastructure\ModernXtraFormBase.cs",
        "src\ITAssetManagement.UI\Infrastructure\ModernXtraUserControlBase.cs"
    )

    foreach ($relativePath in $forbiddenV2Files)
    {
        if (Test-Path -LiteralPath (Join-Path $SourceRoot $relativePath))
        {
            throw "Source đang chứa thành phần refactor v2.x không thuộc baseline v1.9.4: $relativePath"
        }
    }
}

function Assert-LayerReferences
{
    param([string]$SourceRoot)

    $dtoProject = Get-Content -LiteralPath (Join-Path $SourceRoot "src\ITAssetManagement.DTO\ITAssetManagement.DTO.csproj") -Raw
    $daoProject = Get-Content -LiteralPath (Join-Path $SourceRoot "src\ITAssetManagement.DAO\ITAssetManagement.DAO.csproj") -Raw
    $busProject = Get-Content -LiteralPath (Join-Path $SourceRoot "src\ITAssetManagement.BUS\ITAssetManagement.BUS.csproj") -Raw
    $uiProject = Get-Content -LiteralPath (Join-Path $SourceRoot "src\ITAssetManagement.UI\ITAssetManagement.UI.csproj") -Raw

    if ($dtoProject -match '<ProjectReference')
    {
        throw "DTO không được tham chiếu project tầng trên."
    }

    if ($daoProject -notmatch 'ITAssetManagement\.DTO\.csproj')
    {
        throw "DAO phải tham chiếu DTO."
    }

    if ($busProject -notmatch 'ITAssetManagement\.DAO\.csproj' -or
        $busProject -notmatch 'ITAssetManagement\.DTO\.csproj')
    {
        throw "BUS phải tham chiếu DAO và DTO."
    }

    if ($uiProject -notmatch 'ITAssetManagement\.BUS\.csproj' -or
        $uiProject -notmatch 'ITAssetManagement\.DTO\.csproj')
    {
        throw "UI phải tham chiếu BUS và DTO."
    }

    if ($uiProject -match 'ITAssetManagement\.DAO\.csproj')
    {
        throw "UI không được tham chiếu trực tiếp DAO."
    }
}

function Assert-NoDirectDataAccessOutsideDao
{
    param([string]$SourceRoot)

    $paths = @(
        (Join-Path $SourceRoot "src\ITAssetManagement.BUS"),
        (Join-Path $SourceRoot "src\ITAssetManagement.UI")
    )

    $patterns = @(
        '\bSqlConnection\b',
        '\bSqlCommand\b',
        '\bSqlDataAdapter\b',
        '\bSqlBulkCopy\b'
    )

    foreach ($path in $paths)
    {
        $files = Get-ChildItem -LiteralPath $path -Recurse -Filter "*.cs" -File
        foreach ($file in $files)
        {
            $content = Get-Content -LiteralPath $file.FullName -Raw
            foreach ($pattern in $patterns)
            {
                if ($content -match $pattern)
                {
                    throw "Phát hiện truy cập SQL trực tiếp ngoài DAO: $($file.FullName)"
                }
            }
        }
    }
}

function Assert-DesignerSafety
{
    param([string]$SourceRoot)

    $uiRoot = Join-Path $SourceRoot "src\ITAssetManagement.UI"
    $designerFiles = Get-ChildItem -LiteralPath $uiRoot -Recurse -Filter "*.Designer.cs" -File

    foreach ($file in $designerFiles)
    {
        $content = Get-Content -LiteralPath $file.FullName -Raw
        if ($file.FullName -notmatch '[\\/]Reports[\\/]' -and
            $content -match 'DevExpress\.Drawing\.DXFont')
        {
            throw "Form Designer thường không được dùng DXFont: $($file.FullName)"
        }
    }

    $mainResx = Join-Path $uiRoot "frmITAsset_Management.resx"
    if (Test-Path -LiteralPath $mainResx)
    {
        $resxContent = Get-Content -LiteralPath $mainResx -Raw
        if ($resxContent -match 'DevExpress\.Utils\.Svg\.SvgImage|ImageOptions\.SvgImage')
        {
            throw "frmITAsset_Management.resx còn chứa SVG serialize có nguy cơ lỗi Root element is missing."
        }
    }
}

function Invoke-DotNetFormat
{
    param(
        [string]$SourceRoot,
        [switch]$CheckOnly
    )

    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    if ($null -eq $dotnet)
    {
        throw "Không tìm thấy dotnet CLI. Hãy cài .NET SDK 6 trở lên."
    }

    $versionText = (& $dotnet.Source --version).Trim()
    $majorVersion = 0
    if (-not [int]::TryParse(($versionText.Split('.')[0]), [ref]$majorVersion) -or $majorVersion -lt 6)
    {
        throw "dotnet format yêu cầu .NET SDK 6 trở lên. Phiên bản hiện tại: $versionText"
    }

    $arguments = @(
        "format",
        "whitespace",
        (Join-Path $SourceRoot "src"),
        "--folder",
        "--include-generated",
        "--verbosity",
        "minimal"
    )

    if ($CheckOnly)
    {
        $arguments += "--verify-no-changes"
    }

    & $dotnet.Source @arguments
    if ($LASTEXITCODE -ne 0)
    {
        if ($CheckOnly)
        {
            throw "Source chưa đúng định dạng .editorconfig."
        }

        throw "dotnet format kết thúc với mã lỗi $LASTEXITCODE."
    }
}

if ([string]::IsNullOrWhiteSpace($RootPath))
{
    $RootPath = Split-Path -Parent $PSScriptRoot
}

$RootPath = (Resolve-Path -LiteralPath $RootPath).Path
Write-Step "[1/6] Kiểm tra baseline IT Asset Management v1.9.4..."
Assert-V194Baseline -SourceRoot $RootPath

Write-Step "[2/6] Kiểm tra kiến trúc DTO -> DAO -> BUS -> UI..."
Assert-LayerReferences -SourceRoot $RootPath
Assert-NoDirectDataAccessOutsideDao -SourceRoot $RootPath
Assert-DesignerSafety -SourceRoot $RootPath

if ($VerifyOnly)
{
    Write-Step "[3/6] Kiểm tra định dạng, không thay đổi file..."
    Invoke-DotNetFormat -SourceRoot $RootPath -CheckOnly
    Write-Host "[OK] Source v1.9.4 đúng chuẩn định dạng và kiến trúc đã đặt ra." -ForegroundColor Green
    exit 0
}

if (-not $SkipBackup)
{
    Write-Step "[3/6] Sao lưu source trước khi format..."
    $backupDirectory = Join-Path $RootPath "_format_backup"
    New-Item -ItemType Directory -Path $backupDirectory -Force | Out-Null
    $backupPath = Join-Path $backupDirectory ("ITAssetManagement_v1.9.4_before_format_" + (Get-Date -Format "yyyyMMdd_HHmmss") + ".zip")
    New-SourceBackup -SourceRoot $RootPath -DestinationZip $backupPath
    Write-Host "Backup: $backupPath" -ForegroundColor DarkGray
}
else
{
    Write-Step "[3/6] Bỏ qua sao lưu theo tham số -SkipBackup."
}

Write-Step "[4/6] Format toàn bộ file C# trong thư mục src..."
Invoke-DotNetFormat -SourceRoot $RootPath

Write-Step "[5/6] Kiểm tra lại sau format..."
Assert-LayerReferences -SourceRoot $RootPath
Assert-NoDirectDataAccessOutsideDao -SourceRoot $RootPath
Assert-DesignerSafety -SourceRoot $RootPath
Invoke-DotNetFormat -SourceRoot $RootPath -CheckOnly

Write-Step "[6/6] Hoàn tất."
Write-Host "[OK] Đã format source mà không đổi nghiệp vụ, database, tên type, event hoặc kiến trúc." -ForegroundColor Green
Write-Host "Tiếp theo hãy chạy các tool verify hiện có và Rebuild theo thứ tự DTO -> DAO -> BUS -> UI." -ForegroundColor Yellow
