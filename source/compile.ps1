param([string]$OutputDir='build\package')
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$compiler=Join-Path $env:VSROOT "MSBuild\Current\Bin\Roslyn\csc.exe"
$wpf="$env:windir\Microsoft.NET\Framework64\v4.0.30319\WPF"
$libs=@("System.Runtime","System.Runtime.WindowsRuntime","System.Runtime.InteropServices.WindowsRuntime","System.Collections","System.Threading.Tasks","System.IO") | ForEach-Object { "/r:"+ (Get-ChildItem "$env:windir\Microsoft.NET\assembly\GAC_MSIL\$_\*\$_.dll")[0].FullName }
$libs+=@("WindowsBase","PresentationCore","PresentationFramework") | ForEach-Object { "/r:$wpf\$_.dll" }
$metadata=(Get-ChildItem "$env:WindowsSdkDir\UnionMetadata\10.*\Windows.winmd" | Sort-Object FullName -Descending | Select-Object -First 1).FullName
$libs+=@("/r:$metadata","/r:System.Xaml.dll","/r:System.Windows.Forms.dll","/r:System.Drawing.dll")
Add-Type -AssemblyName System.Drawing
# The app icon: a blue road sign with an exit branching off the main road. Drawn once per size on a 22 unit grid.
$frames=foreach($size in 16,20,24,32,48,64,256) {
    $bmp=New-Object System.Drawing.Bitmap $size,$size
    $g=[System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode='AntiAlias'; $g.PixelOffsetMode='HighQuality'
    $g.ScaleTransform($size/22,$size/22)
    $plate=New-Object System.Drawing.Drawing2D.GraphicsPath
    $plate.AddArc(0,0,10,10,180,90); $plate.AddArc(12,0,10,10,270,90); $plate.AddArc(12,12,10,10,0,90); $plate.AddArc(0,12,10,10,90,90); $plate.CloseFigure()
    $blue=New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(11,90,166))
    $main=New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(244,245,245)),3.2
    $exit=New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(244,245,245)),2.2
    $g.FillPath($blue,$plate)
    $g.DrawLine($main,8.0,18.5,8.0,3.5)
    $g.DrawBezier($exit,8.0,16.5,8.0,11.5,15.5,12.5,15.5,6.0)
    $png=New-Object IO.MemoryStream
    $bmp.Save($png,[System.Drawing.Imaging.ImageFormat]::Png)
    $blue.Dispose(); $main.Dispose(); $exit.Dispose(); $plate.Dispose(); $g.Dispose(); $bmp.Dispose()
    @{Size=$size;Data=$png.ToArray()}
}
$out=New-Object IO.BinaryWriter ([IO.File]::Create("$PSScriptRoot\build\RadioPilot.ico"))
$out.Write([uint16]0); $out.Write([uint16]1); $out.Write([uint16]$frames.Count)
$offset=6+16*$frames.Count
foreach($frame in $frames) {
    $edge=[byte]($frame.Size%256) # 0 stands for 256
    $out.Write($edge); $out.Write($edge); $out.Write([uint16]0); $out.Write([uint16]1); $out.Write([uint16]32)
    $out.Write([uint32]$frame.Data.Length); $out.Write([uint32]$offset)
    $offset+=$frame.Data.Length
}
foreach($frame in $frames) { $out.Write([byte[]]$frame.Data) }
$out.Dispose()
& $compiler /nologo /target:winexe /platform:x64 /optimize+ /utf8output /win32icon:build\RadioPilot.ico /resource:src\Main.xaml,Main.xaml "/out:$OutputDir\RadioPilot.exe" @libs src\*.cs
if ($LASTEXITCODE) { exit 1 }
if (Test-Path tests\Tests.cs) {
    & $compiler /nologo /target:exe /platform:x64 /optimize+ /utf8output /out:build\Tests.exe @libs src\Strings.cs src\Controls.cs src\Profiles.cs src\Player.cs tests\Tests.cs
    if ($LASTEXITCODE) { exit 1 }
    New-Item -ItemType Directory -Force -Path build\files | Out-Null
    Copy-Item "$OutputDir\files\WheelAudio.dll" build\files\WheelAudio.dll -Force
    & $compiler /nologo /target:exe /platform:x64 /optimize+ /utf8output /win32icon:build\RadioPilot.ico /resource:src\Main.xaml,Main.xaml /define:WINDOWTEST /out:build\WindowTest.exe @libs src\*.cs tests\WindowTest.cs
    if ($LASTEXITCODE) { exit 1 }
    & .\build\Tests.exe
    exit $LASTEXITCODE
}
