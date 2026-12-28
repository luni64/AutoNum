# Word name template -> page1.png (as exported) and page2.png (with the names filled in). Needs Word.
param($docx,$out,[string[]]$names); $ErrorActionPreference='Stop'
$w=New-Object -ComObject Word.Application; $w.Visible=$false; $w.DisplayAlerts=0
try { $d=$w.Documents.Open($docx,$false,$true,$false); $d.ExportAsFixedFormat("$out\page1.pdf",17); $t=$d.Tables(1)
 foreach($c in @($t.Range.Cells)){ $n=if($c.Range.Text -match '^\s*(\d+)\W*$'){$Matches[1]}; if($c.ColumnIndex -eq 1 -and $n -and [int]$n -le $names.Count){ $t.Cell($c.RowIndex,2).Range.Text=$names[[int]$n-1] } }
 $d.ExportAsFixedFormat("$out\page2.pdf",17); $d.Close($false)
} finally { $w.Quit(); [void][Runtime.InteropServices.Marshal]::ReleaseComObject($w) }
& "$PSScriptRoot\pdf.ps1" "$out\page1.pdf","$out\page2.pdf"
