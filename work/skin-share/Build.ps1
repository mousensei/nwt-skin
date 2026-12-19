param([switch]$Test)
$ErrorActionPreference='Stop'
$dir=$PSScriptRoot
$publish=[IO.Path]::GetFullPath("$dir\..\..\outputs\内网通换肤工具")
$compiler="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$blob="$dir\themes.zip"
[void][IO.Directory]::CreateDirectory($publish)
Add-Type -AssemblyName System.IO.Compression.FileSystem
if(Test-Path -LiteralPath $blob){Remove-Item -LiteralPath $blob}
[IO.Compression.ZipFile]::CreateFromDirectory("$dir\assets",$blob)
$args16=@('/nologo','/optimize+','/platform:anycpu','/r:System.IO.Compression.dll','/r:System.Drawing.dll','/r:System.Windows.Forms.dll',"/resource:$blob,themes",'/r:Microsoft.CSharp.dll')
if($Test){
  & $compiler /target:exe /define:SKIN_TEST @args16 "/out:$dir\Checks.exe" "$dir\Skin.cs" "$dir\Shortcuts.cs" "$dir\Checks.cs"
}else{
  & $compiler /target:winexe @args16 "/win32icon:$dir\app.ico" "/win32manifest:$dir\app.manifest" "/out:$publish\内网通换肤.exe" "$dir\Skin.cs" "$dir\Shortcuts.cs" "$dir\Window.cs"
}
if($LASTEXITCODE){throw 'Compilation failed'}
