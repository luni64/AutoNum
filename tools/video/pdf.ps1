# First page of each PDF -> PNG next to it
param([string[]]$pdf); $ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Runtime.WindowsRuntime,System.Drawing
$null=[Windows.Storage.StorageFile,Windows.Storage,ContentType=WindowsRuntime];$null=[Windows.Data.Pdf.PdfDocument,Windows.Data.Pdf,ContentType=WindowsRuntime];$null=[Windows.Storage.Streams.InMemoryRandomAccessStream,Windows.Storage.Streams,ContentType=WindowsRuntime]
$m=[System.WindowsRuntimeSystemExtensions].GetMethods()|?{$_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1}
function Aw($op,$t){ $g=($m|?{$_.IsGenericMethod -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1'})[0].MakeGenericMethod($t); $k=$g.Invoke($null,@($op)); $k.Wait(); $k.Result }
function AwA($op){ $g=($m|?{-not $_.IsGenericMethod -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncAction'})[0]; $g.Invoke($null,@($op)).Wait() }
foreach($file in $pdf){ $png=[IO.Path]::ChangeExtension($file,'.png'); $f=Aw ([Windows.Storage.StorageFile]::GetFileFromPathAsync($file)) ([Windows.Storage.StorageFile]); $d=Aw ([Windows.Data.Pdf.PdfDocument]::LoadFromFileAsync($f)) ([Windows.Data.Pdf.PdfDocument])
 $p=$d.GetPage(0); $o=New-Object Windows.Data.Pdf.PdfPageRenderOptions; $o.DestinationWidth=1300; $s=New-Object Windows.Storage.Streams.InMemoryRandomAccessStream; AwA ($p.RenderToStreamAsync($s,$o)); $im=[Drawing.Image]::FromStream([IO.WindowsRuntimeStreamExtensions]::AsStream($s)); $im.Save($png); "$(Split-Path $png -Leaf) $($im.Width)x$($im.Height), $($d.PageCount) page(s)" }
