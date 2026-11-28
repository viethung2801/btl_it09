param(
    [string]$Configuration = 'Debug',
    [string]$OutputDirectory = (Join-Path $PSScriptRoot '..\tmp\pdfs'),
    [ValidateSet('', 'BangDiemMonHoc', 'TongKetLop', 'PhieuKetQuaHocSinh')]
    [string]$Only = ''
)

$ErrorActionPreference = 'Stop'
$projectDirectory = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\QL_DiemHocTap'))
$applicationPath = Join-Path $projectDirectory "bin\$Configuration\QL_DiemHocTap.exe"
$reportDirectory = Join-Path $projectDirectory "bin\$Configuration\Reports"
$configPath = Join-Path $projectDirectory 'App.config'

if (-not $Only) {
    $windowsPowerShell = 'C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe'
    $originalTemp = $env:TEMP
    $originalTmp = $env:TMP
    try {
        foreach ($reportName in @('BangDiemMonHoc', 'TongKetLop', 'PhieuKetQuaHocSinh')) {
            $isolatedTemp = "C:\Temp\ql-diem-crystal\$reportName"
            [IO.Directory]::CreateDirectory($isolatedTemp) | Out-Null
            $env:TEMP = $isolatedTemp
            $env:TMP = $isolatedTemp
            $arguments = "-NoProfile -ExecutionPolicy Bypass -STA -File `"$PSCommandPath`" -Configuration `"$Configuration`" -OutputDirectory `"$OutputDirectory`" -Only `"$reportName`""
            $process = Start-Process -FilePath $windowsPowerShell -ArgumentList $arguments -Wait -PassThru -WindowStyle Hidden
            if ($process.ExitCode -ne 0) { throw "Crystal smoke test failed: $reportName" }
        }
    }
    finally {
        $env:TEMP = $originalTemp
        $env:TMP = $originalTmp
    }
    exit 0
}

if (-not (Test-Path -LiteralPath $applicationPath)) {
    throw "Build output not found: $applicationPath"
}

$assemblyNames = @(
    'CrystalDecisions.CrystalReports.Engine',
    'CrystalDecisions.ReportAppServer.ClientDoc',
    'CrystalDecisions.ReportAppServer.Controllers',
    'CrystalDecisions.ReportAppServer.DataDefModel',
    'CrystalDecisions.ReportAppServer.ReportDefModel',
    'CrystalDecisions.Shared'
)
foreach ($assemblyName in $assemblyNames) {
    $assembly = Get-ChildItem 'C:\Windows\Microsoft.NET\assembly' -Recurse -File -Filter "$assemblyName.dll" |
        Select-Object -First 1
    if (-not $assembly) { throw "Crystal Reports runtime assembly not found: $assemblyName" }
    [void][Reflection.Assembly]::LoadFrom($assembly.FullName)
}

$applicationAssembly = [Reflection.Assembly]::LoadFrom($applicationPath)
$formatterType = $applicationAssembly.GetType('QL_DiemHocTap.BLL.BaoCaoTextFormatter', $true)
$formatMethod = $formatterType.GetMethod('Format', [Reflection.BindingFlags] 'Public, Static')

[xml]$config = Get-Content -LiteralPath $configPath
$connectionString = ($config.configuration.connectionStrings.add | Where-Object name -eq 'QL_DiemTHCS').connectionString
if ([string]::IsNullOrWhiteSpace($connectionString)) { throw 'QLDiemTHCS connection string was not found.' }

$reports = @(
    @{ Procedure = 'sp_BaoCao_BangDiemMonHoc'; Table = 'BangDiemMonHoc'; Template = 'rptBangDiemMonHoc.rpt'; Pdf = 'BangDiemMonHoc.pdf'; Parameters = @{ '@MaLop' = 'L6A'; '@MaMonHoc' = 'TOAN'; '@HocKy' = 1; '@NamHoc' = '2023-2024' } },
    @{ Procedure = 'sp_BaoCao_TongKetLop'; Table = 'TongKetLop'; Template = 'rptTongKetLop.rpt'; Pdf = 'TongKetLop.pdf'; Parameters = @{ '@MaLop' = 'L6A'; '@HocKy' = 1; '@NamHoc' = '2023-2024' } },
    @{ Procedure = 'sp_BaoCao_PhieuKetQuaHocSinh'; Table = 'PhieuKetQuaHocSinh'; Template = 'rptPhieuKetQuaHocSinh.rpt'; Pdf = 'PhieuKetQuaHocSinh.pdf'; Parameters = @{ '@MaHocSinh' = 'HS001'; '@HocKy' = 1; '@NamHoc' = '2023-2024' } }
)
if ($Only) {
    $reports = @($reports | Where-Object Table -eq $Only)
}

function Set-ReportTextObject($report, [string]$name, [string]$value) {
    foreach ($section in $report.ReportDefinition.Sections) {
        foreach ($reportObject in $section.ReportObjects) {
            if ($reportObject.Name -eq $name) {
                $reportObject.Text = $value
                return
            }
        }
    }
    throw "Crystal report text object not found: $name"
}

[IO.Directory]::CreateDirectory($OutputDirectory) | Out-Null
$connection = New-Object Data.SqlClient.SqlConnection $connectionString
$connection.Open()
try {
    foreach ($definition in $reports) {
        $command = $connection.CreateCommand()
        $command.CommandText = $definition.Procedure
        $command.CommandType = [Data.CommandType]::StoredProcedure
        foreach ($entry in $definition.Parameters.GetEnumerator()) {
            [void]$command.Parameters.AddWithValue($entry.Key, $entry.Value)
        }

        $adapter = New-Object Data.SqlClient.SqlDataAdapter $command
        $table = New-Object Data.DataTable $definition.Table
        [void]$adapter.Fill($table)
        if ($table.Rows.Count -eq 0) { throw "$($definition.Procedure) returned no rows." }

        $invokeArguments = New-Object 'object[]' 1
        $invokeArguments[0] = $table.PSObject.BaseObject
        $content = $formatMethod.Invoke($null, $invokeArguments)
        $reportPath = Join-Path $reportDirectory $definition.Template
        $pdfPath = Join-Path $OutputDirectory $definition.Pdf
        $report = New-Object CrystalDecisions.CrystalReports.Engine.ReportDocument
        try {
            $report.Load($reportPath)
            $generatedAt = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('TOG6rXAgbMO6YzogMjQvMTEvMjAyNiAxODozMA=='))
            Set-ReportTextObject $report 'ReportContextObject' $content.Context
            Set-ReportTextObject $report 'ReportBodyObject' $content.Body
            Set-ReportTextObject $report 'GeneratedAtObject' $generatedAt
            $report.ExportToDisk([CrystalDecisions.Shared.ExportFormatType]::PortableDocFormat, $pdfPath)
            Write-Output "PASS $($definition.Table): $($table.Rows.Count) rows -> $pdfPath ($(([IO.FileInfo]$pdfPath).Length) bytes)"
        }
        finally {
            $report.Close()
            $report.Dispose()
        }
    }
}
finally {
    $connection.Dispose()
}
