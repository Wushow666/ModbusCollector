# Generate black-background white-dot test images for vision demo.
Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path $PSScriptRoot -Parent
$outDir = Join-Path $repoRoot "testdata"
$inDir = Join-Path $outDir "input"
New-Item -ItemType Directory -Force -Path $inDir | Out-Null

function Draw-Dot {
    param($g, $brush, [int]$cx, [int]$cy)
    $g.FillEllipse($brush, ($cx - 35), ($cy - 35), 70, 70)
}

function New-DotImage {
    param([string]$Path, [int]$Count)

    $bmp = New-Object System.Drawing.Bitmap 640, 480
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::Black)
    $brush = [System.Drawing.Brushes]::White

    $xs = @(120, 320, 520, 220, 420)
    $ys = @(130, 130, 130, 330, 330)

    for ($i = 0; $i -lt $Count; $i++) {
        Draw-Dot -g $g -brush $brush -cx $xs[$i] -cy $ys[$i]
    }

    $g.Dispose()
    $bmp.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
}

New-DotImage -Path (Join-Path $inDir "part_2.png") -Count 2
New-DotImage -Path (Join-Path $inDir "part_2_b.png") -Count 2
New-DotImage -Path (Join-Path $inDir "part_3.png") -Count 3

$src = [System.Drawing.Image]::FromFile((Join-Path $inDir "part_2.png"))
$tpl = New-Object System.Drawing.Bitmap 60, 60
$g2 = [System.Drawing.Graphics]::FromImage($tpl)
$dest = New-Object System.Drawing.Rectangle 0, 0, 60, 60
$srcRect = New-Object System.Drawing.Rectangle 90, 100, 60, 60
$g2.DrawImage($src, $dest, $srcRect, [System.Drawing.GraphicsUnit]::Pixel)
$tpl.Save((Join-Path $outDir "template.png"), [System.Drawing.Imaging.ImageFormat]::Png)
$g2.Dispose()
$tpl.Dispose()
$src.Dispose()

Write-Host "Generated images in:"
Write-Host $inDir
Write-Host (Join-Path $outDir "template.png")
