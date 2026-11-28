param(
    [string]$OutputDirectory = (Join-Path $PSScriptRoot '..\QL_DiemHocTap\Reports')
)

$ErrorActionPreference = 'Stop'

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
    if (-not $assembly) {
        throw "Crystal Reports runtime assembly not found: $assemblyName"
    }
    [void][Reflection.Assembly]::LoadFrom($assembly.FullName)
}

function ConvertFrom-Utf8Base64([string]$value) {
    return [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($value))
}

function New-FontColor([string]$name, [decimal]$size, [bool]$bold) {
    $font = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.FontClass
    $font.Name = $name
    $font.Size = $size
    $font.Bold = $bold

    $fontColor = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.FontColorClass
    $fontColor.Font = $font
    $fontColor.Color = 0
    return $fontColor
}

function Add-TextObject($clientDocument, $section, [string]$name, [string]$text, [int]$left, [int]$top, [int]$width, [int]$height, [string]$fontName, [decimal]$fontSize, [bool]$bold, [bool]$canGrow) {
    $element = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphTextElementClass
    $element.Text = $text
    $element.Kind = [CrystalDecisions.ReportAppServer.ReportDefModel.CrParagraphElementKindEnum]::crParagraphElementKindText

    $elements = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphElementsClass
    $elements.Add($element)
    $paragraph = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphClass
    $paragraph.ParagraphElements = $elements
    $paragraph.Alignment = [CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum]::crAlignmentLeft
    $paragraphs = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphsClass
    $paragraphs.Add($paragraph)

    $textObject = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.TextObjectClass
    $textObject.Name = $name
    $textObject.Paragraphs = $paragraphs
    $textObject.Left = $left
    $textObject.Top = $top
    $textObject.Width = $width
    $textObject.Height = $height
    $textObject.FontColor = New-FontColor $fontName $fontSize $bold

    $objectFormat = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ObjectFormatClass
    $objectFormat.EnableCanGrow = $canGrow
    $objectFormat.EnableKeepTogether = $false
    $textObject.Format = $objectFormat
    $clientDocument.ReportDefController.ReportObjectController.Add($textObject, $section, 0)
}

function New-Report([string]$fileName, [string]$titleBase64, [int]$leftOffset) {
    $reportPath = Join-Path $OutputDirectory $fileName
    $report = New-Object CrystalDecisions.CrystalReports.Engine.ReportDocument
    try {
        $clientDocument = $report.ReportClientDocument
        $clientDocument.New()
        $clientDocument.HasUI = $false

        $printOptions = $clientDocument.PrintOutputController.GetPrintOptions()
        $printOptions.PaperSize = [CrystalDecisions.ReportAppServer.ReportDefModel.CrPaperSizeEnum]::crPaperSizePaperA4
        $printOptions.PaperOrientation = [CrystalDecisions.ReportAppServer.ReportDefModel.CrPaperOrientationEnum]::crPaperOrientationPortrait
        $printOptions.DissociatePageSizeAndPrinterPaperSize = $true
        $printOptions.PageContentWidth = 11328
        $printOptions.PageContentHeight = 16262
        $clientDocument.PrintOutputController.ModifyPrintOptions($printOptions)

        $reportHeader = $clientDocument.ReportDefController.ReportDefinition.ReportHeaderArea.Sections[0]
        $details = $clientDocument.ReportDefController.ReportDefinition.DetailArea.Sections[0]
        $reportHeader.Height = 1500
        $details.Height = 450

        $pageOrientation = [CrystalDecisions.ReportAppServer.ReportDefModel.CrPaperOrientationEnum]::crPaperOrientationPortrait
        foreach ($area in @(
            $clientDocument.ReportDefController.ReportDefinition.ReportHeaderArea,
            $clientDocument.ReportDefController.ReportDefinition.PageHeaderArea,
            $clientDocument.ReportDefController.ReportDefinition.DetailArea,
            $clientDocument.ReportDefController.ReportDefinition.PageFooterArea,
            $clientDocument.ReportDefController.ReportDefinition.ReportFooterArea)) {
            foreach ($section in @($area.Sections)) {
                $section.Format.PageOrientation = $pageOrientation
            }
        }

        foreach ($reportObject in @($details.ReportObjects)) {
            $clientDocument.ReportDefController.ReportObjectController.Remove($reportObject)
        }

        $contentWidth = $reportHeader.Width - 600 - $leftOffset
        Add-TextObject $clientDocument $reportHeader 'ReportTitleObject' (ConvertFrom-Utf8Base64 $titleBase64) $leftOffset 0 $contentWidth 420 'Arial' 16 $true $false
        Add-TextObject $clientDocument $reportHeader 'ReportContextObject' '-' $leftOffset 500 $contentWidth 420 'Arial' 9 $false $true
        Add-TextObject $clientDocument $reportHeader 'GeneratedAtObject' '-' $leftOffset 1020 $contentWidth 500 'Arial' 8 $false $false
        Add-TextObject $clientDocument $details 'ReportBodyObject' '-' ($leftOffset + 300) 0 ($contentWidth - 300) 400 'Consolas' 8 $false $true
        $reportHeader.Height = 1500
        $details.Height = 500

        $report.PrintOptions.PaperSize = [CrystalDecisions.Shared.PaperSize]::PaperA4
        $report.PrintOptions.PaperOrientation = [CrystalDecisions.Shared.PaperOrientation]::Portrait

        $report.SaveAs($reportPath)
        Write-Output "Generated $reportPath ($(([IO.FileInfo]$reportPath).Length) bytes)"
    }
    finally {
        $report.Close()
        $report.Dispose()
    }
}

[IO.Directory]::CreateDirectory($OutputDirectory) | Out-Null
New-Report 'rptBangDiemMonHoc.rpt' 'QuG6ok5HIMSQSeG7gk0gTcOUTiBI4buMQw==' 0
New-Report 'rptTongKetLop.rpt' 'QuG6ok5HIFThu5RORyBL4bq+VCBI4buMQyBL4buy' 900
New-Report 'rptPhieuKetQuaHocSinh.rpt' 'UEhJ4bq+VSBL4bq+VCBRVeG6oiBI4buMQyBU4bqsUA==' 0
