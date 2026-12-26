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
$bmp=New-Object System.Drawing.Bitmap 64,64
$g=[System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode="AntiAlias"
$brush=New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,133,75))
$g.FillEllipse([System.Drawing.Brushes]::Black,0,0,64,64)
$g.ScaleTransform(1.84,1.84)
$g.TranslateTransform(4.5,7.5)
$points=[System.Drawing.Point[]]@([System.Drawing.Point]::new(0,15),[System.Drawing.Point]::new(5,4),[System.Drawing.Point]::new(10,4),[System.Drawing.Point]::new(5,15))
$g.FillPolygon($brush,$points)
$points=[System.Drawing.Point[]]@([System.Drawing.Point]::new(7,20),[System.Drawing.Point]::new(16,0),[System.Drawing.Point]::new(21,0),[System.Drawing.Point]::new(12,20))
$g.FillPolygon($brush,$points)
$g.TranslateTransform(16,1)
$points=[System.Drawing.Point[]]@([System.Drawing.Point]::new(0,15),[System.Drawing.Point]::new(5,4),[System.Drawing.Point]::new(10,4),[System.Drawing.Point]::new(5,15))
$g.FillPolygon($brush,$points)
$brush.Dispose()
$icon=[System.Drawing.Icon]::FromHandle($bmp.GetHicon())
$stream=[IO.File]::Create("$PSScriptRoot\build\RadioPilot.ico")
$icon.Save($stream)
$stream.Dispose()
$icon.Dispose()
$g.Dispose()
$bmp.Dispose()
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
