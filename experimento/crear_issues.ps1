# Crea los 20 issues (work items) del experimento, en orden T01..T20 → #1..#20.
# Requisitos: GitHub CLI (https://cli.github.com) y haber hecho "gh auth login".
# Ejecutar desde la carpeta del repositorio, ANTES de crear cualquier PR:
#   powershell -ExecutionPolicy Bypass -File experimento/crear_issues.ps1
$ErrorActionPreference = "Stop"
gh label create "tanda-A" --color "D93F0B" --force | Out-Null
gh label create "tanda-B" --color "0E8A16" --force | Out-Null
$issues = Get-Content -Raw -Encoding UTF8 "experimento/issues.json" | ConvertFrom-Json
foreach ($i in $issues) {
    $tmp = New-TemporaryFile
    Set-Content -Path $tmp -Value $i.body -Encoding UTF8
    gh issue create --title $i.title --body-file $tmp --label ($i.labels -join ",")
    Remove-Item $tmp
    Start-Sleep -Milliseconds 800
}
Write-Host "Listo: 20 issues creados."
