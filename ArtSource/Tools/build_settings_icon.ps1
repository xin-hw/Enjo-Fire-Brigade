Add-Type -AssemblyName PresentationCore,WindowsBase
$visual = New-Object Windows.Media.DrawingVisual
$canvas = $visual.RenderOpen()
$canvas.PushTransform([Windows.Media.ScaleTransform]::new(4,4))
$ink = '#402826'
$red = '#EF4938'
$yellow = '#FFB93E'
$brushes = New-Object Windows.Media.BrushConverter
$pen = [Windows.Media.Pen]::new($brushes.ConvertFromString($ink),3)
$pen.LineJoin = 'Round'
$pen.StartLineCap = $pen.EndLineCap = 'Round'
function Draw-Shape($color,$path,$outline=$pen) {
    $canvas.DrawGeometry($brushes.ConvertFromString($color),$outline,[Windows.Media.Geometry]::Parse($path))
}
# Hydrant cap, ports and face
Draw-Shape $yellow 'M20,78 Q20,56 39,56 Q61,56 69,75 L36,103 L20,96 Z'
Draw-Shape $red 'M5,38 H70 V53 H5 Z'
Draw-Shape $red 'M14,30 H61 V54 Q61,65 49,65 H26 Q14,65 14,54 Z'
Draw-Shape $red 'M29,16 V7 H46 V16 Z'
Draw-Shape $red 'M12,29 Q16,13 37,13 Q58,13 63,29 Z'
Draw-Shape $red 'M10,33 V26 H65 V33 Z'
Draw-Shape $ink 'M24,46 A3,3 0 1 0 30,46 A3,3 0 1 0 24,46 M45,46 A3,3 0 1 0 51,46 A3,3 0 1 0 45,46' $null
Draw-Shape $ink 'M34,55 H41'
# One continuous combination wrench, angled open jaws and hollow ring end
Draw-Shape '#FFFEF6' 'M29,93 L76,53 C70,36 84,19 102,23 L90,36 L94,49 L107,52 L120,39 C125,57 109,73 91,68 L42,107 A16,16 0 1 1 29,93 Z M19,108 A7,7 0 1 0 33,108 A7,7 0 1 0 19,108 Z'
Draw-Shape $yellow 'M34,86 Q28,79 36,73 Q43,67 49,74 L53,79 Q59,86 51,92 Q44,98 38,91 Z'
Draw-Shape $yellow 'M60,65 Q54,58 62,52 Q69,46 75,53 L79,58 Q85,65 77,71 Q70,77 64,70 Z'
$canvas.Pop()
$canvas.Close()
$bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new(512,512,96,96,[Windows.Media.PixelFormats]::Pbgra32)
$bitmap.Render($visual)
$png = New-Object Windows.Media.Imaging.PngBitmapEncoder
$png.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
$stream = [IO.File]::Create((Join-Path $PSScriptRoot '../../Assets/StreamingAssets/SettingsMascot.png'))
try { $png.Save($stream) } finally { $stream.Dispose() }
