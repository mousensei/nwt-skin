param([Parameter(Mandatory=$true)][string]$Root)

$ErrorActionPreference='Stop'
function Test-MenuAssets([string]$Base){
 $ui=Join-Path $Base 'res\ShiYeLine'
 $text=@{}
 foreach($s in Get-ChildItem "$ui\value" -Recurse -Filter 'string.xml'){
  $strings=[xml]([IO.File]::ReadAllText($s.FullName) -replace '<!-{3,}([^-<>]+)-{3,}>','<!--$1-->')
  foreach($entry in $strings.SelectNodes('//String[@Id]')){$text[$entry.Id]=$entry.InnerText}
 }
 $errors=@();$total=0;$refs=0
 $menus=Get-ChildItem "$ui\menu" -Filter *.xml
 foreach($menu in $menus){
  $doc=[xml][IO.File]::ReadAllText($menu.FullName)
  if($doc.DocumentElement.Name -ne 'Menu'){throw "Unexpected menu root $($menu.Name)"}
  $ids=@{}
  foreach($item in $doc.SelectNodes('//MenuItem')){
   if($item.Separator -eq 'true'){continue}
   if($item.Id){
    $total++
    if($ids.ContainsKey($item.Id)){$errors+="duplicate $($menu.Name) $($item.Id)"}
    $ids[$item.Id]=$true
   }
   if($item.Text -like 'IDS_*'){
    $refs++
    if([string]::IsNullOrWhiteSpace($text[$item.Text])){$errors+="label $($menu.Name) $($item.Text)"}
   }
   if($item.Icon -and !(Test-Path -LiteralPath "$ui\image\$($item.Icon)")){$errors+="icon $($menu.Name) $($item.Icon)"}
  }
  if($menu.Name -in 'StatusMenu.xml','MainMenu.xml' -and (!$ids['1018'] -or !$ids['1012'])){$errors+='quit/settings missing'}
 }
 $layout=[xml][IO.File]::ReadAllText("$ui\layout\system\Menu.xml")
 if(!$layout.SelectSingleNode('//SkinMenuList[@Id="100001"]')){$errors+='Menu list missing'}
 foreach($bg in $layout.SelectNodes('//*[@BkgImage]')){
  if(!(Test-Path -LiteralPath "$ui\image\$($bg.BkgImage)")){$errors+='No menu background'}
 }
 $config=[xml][IO.File]::ReadAllText("$ui\value\config.xml")
 "Menus=$($menus.Count) actions=$total labels=$refs width=$($config.Configs.MenuMinWidth) height=$($config.Configs.MenuItemHeight) errors=$($errors.Count)"
 if($errors.Count){throw ($errors -join [Environment]::NewLine)}
}

Test-MenuAssets $Root