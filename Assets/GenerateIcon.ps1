# Genera un .ico simple de 16x16 verde para el tray
Add-Type -AssemblyName System.Drawing

$bmp = New-Object System.Drawing.Bitmap(16, 16)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
$brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(57, 211, 83))
$g.FillEllipse($brush, 2, 2, 12, 12)
$g.Dispose()
$brush.Dispose()

$icon = [System.Drawing.Icon]::FromHandle($bmp.GetHicon())
$stream = [System.IO.File]::OpenWrite("$PSScriptRoot\icon.ico")
$icon.Save($stream)
$stream.Close()
$icon.Dispose()
$bmp.Dispose()

Write-Output "icon.ico generado"
