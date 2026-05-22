# Build script for Tropas-com-Genero-Misto
# Compila o mod e copia o DLL para a pasta Modules do Bannerlord

$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$csproj = Join-Path $scriptDir "src\TropasComGeneroMisto.csproj"

if (-not (Test-Path $csproj)) {
    Write-Host "Arquivo csproj nao encontrado: $csproj" -ForegroundColor Red
    exit 1
}

Write-Host "Compilando Tropas-com-Genero-Misto..." -ForegroundColor Cyan

$msbuild = Get-Command msbuild -ErrorAction SilentlyContinue
if (-not $msbuild) {
    $vsInstaller = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vsInstaller) {
        $vsPath = & $vsInstaller -latest -requires Microsoft.Component.MSBuild -property installationPath
        if ($vsPath) {
            $msbuildPath = Join-Path $vsPath "MSBuild\Current\Bin\MSBuild.exe"
            if (Test-Path $msbuildPath) {
                $msbuild = $msbuildPath
            }
        }
    }
}

if (-not $msbuild) {
    Write-Host "MSBuild nao encontrado. Instale Visual Studio Build Tools ou .NET SDK." -ForegroundColor Yellow
    Write-Host "Alternativa: abra src\TropasComGeneroMisto.csproj no Visual Studio." -ForegroundColor Yellow
    exit 1
}

& $msbuild $csproj /p:Configuration=Release /p:Platform=x64 /restore /v:minimal

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "Build concluido com sucesso." -ForegroundColor Green
} else {
    Write-Host "Build falhou (codigo $LASTEXITCODE)." -ForegroundColor Red
    exit $LASTEXITCODE
}
