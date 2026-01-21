$Cesta = "C:\Windows\System32"
$SouborReport = "$env:USERPROFILE\Desktop\Report.txt"

$DatumText = "Generuji report ze dne: $(Get-Date -Format 'dd.MM.yyyy HH:mm:ss')"
Write-Host $DatumText -ForegroundColor Yellow

$Soubory = Get-ChildItem -Path $Cesta -File | 
    Where-Object { $_.Length -gt 1MB } | 
    Sort-Object Length -Descending | 
    Select-Object Name, @{Name="Velikost(MB)"; Expression={ [Math]::Round($_.Length / 1MB, 2) }}

$DatumText | Out-File -FilePath $SouborReport -Encoding utf8
$Soubory | Out-String | Add-Content -Path $SouborReport

Write-Host "Nalezeno $($Soubory.Count) souborů." -ForegroundColor Cyan
Write-Host "Hotovo! Report najdes na plose." -ForegroundColor Green