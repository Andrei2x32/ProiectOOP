# PowerShell Script pentru Rularea Aplicației OOP de Management Livrări
# ========================================================================

# Configurări
$projectPath = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectName = "ProiectOOP"
$projectDir = Join-Path $projectPath $projectName

# Culori pentru output
$successColor = "Green"
$errorColor = "Red"
$warningColor = "Yellow"
$infoColor = "Cyan"

# Funcția pentru afișarea mesajelor
function Write-Log {
    param(
        [Parameter(Mandatory=$true)]
        [string]$Message,
        [Parameter(Mandatory=$false)]
        [ValidateSet("Success", "Error", "Warning", "Info")]
        [string]$Type = "Info"
    )
    
    switch ($Type) {
        "Success" { Write-Host "✓ $Message" -ForegroundColor $successColor }
        "Error" { Write-Host "❌ $Message" -ForegroundColor $errorColor }
        "Warning" { Write-Host "⚠ $Message" -ForegroundColor $warningColor }
        "Info" { Write-Host "ℹ $Message" -ForegroundColor $infoColor }
    }
}

# Funcția pentru verificare cerințe
function Test-Requirements {
    Write-Host "`n╔════════════════════════════════════╗" -ForegroundColor $infoColor
    Write-Host "║   VERIFICARE CERINȚE SISTEM       ║" -ForegroundColor $infoColor
    Write-Host "╚════════════════════════════════════╝`n" -ForegroundColor $infoColor
    
    # Verifică .NET SDK
    try {
        $dotnetVersion = dotnet --version 2>$null
        Write-Log "✓ .NET SDK găsit: $dotnetVersion" "Success"
    }
    catch {
        Write-Log "❌ .NET SDK nu este instalat! Instalează-l de la https://dotnet.microsoft.com/download" "Error"
        return $false
    }
    
    # Verifică PowerShell versiune
    if ($PSVersionTable.PSVersion.Major -ge 5) {
        Write-Log "✓ PowerShell versiune: $($PSVersionTable.PSVersion)" "Success"
    }
    else {
        Write-Log "⚠ Se recomandă PowerShell 5.0 sau mai nou pentru cea mai bună compatibilitate" "Warning"
    }
    
    # Verifică dacă directorul de proiect există
    if (Test-Path $projectDir) {
        Write-Log "✓ Directorul proiectului găsit: $projectDir" "Success"
    }
    else {
        Write-Log "❌ Directorul proiectului nu găsit la: $projectDir" "Error"
        return $false
    }
    
    # Verifică dacă fișierul .csproj există
    $csprojFile = Get-ChildItem -Path $projectDir -Filter "*.csproj" -ErrorAction SilentlyContinue
    if ($csprojFile) {
        Write-Log "✓ Fișier de proiect găsit: $($csprojFile.Name)" "Success"
    }
    else {
        Write-Log "❌ Niciun fișier .csproj găsit în $projectDir" "Error"
        return $false
    }
    
    return $true
}

# Funcția pentru compilare
function Build-Project {
    Write-Host "`n╔════════════════════════════════════╗" -ForegroundColor $infoColor
    Write-Host "║   COMPILARE PROIECT               ║" -ForegroundColor $infoColor
    Write-Host "╚════════════════════════════════════╝`n" -ForegroundColor $infoColor
    
    Push-Location $projectDir
    
    try {
        Write-Log "Compilare în progres..." "Info"
        $buildOutput = dotnet build -c Debug 2>&1
        
        if ($LASTEXITCODE -eq 0) {
            Write-Log "Compilare finalizată cu succes!" "Success"
            Pop-Location
            return $true
        }
        else {
            Write-Log "Eroare la compilare!" "Error"
            Write-Host $buildOutput
            Pop-Location
            return $false
        }
    }
    catch {
        Write-Log "Excepție la compilare: $_" "Error"
        Pop-Location
        return $false
    }
}

# Funcția pentru rulare
function Run-Application {
    Write-Host "`n╔════════════════════════════════════╗" -ForegroundColor $infoColor
    Write-Host "║   PORNIRE APLICAȚIE              ║" -ForegroundColor $infoColor
    Write-Host "╚════════════════════════════════════╝`n" -ForegroundColor $infoColor
    
    Push-Location $projectDir
    
    try {
        Write-Log "Aplicația se pornește..." "Info"
        Write-Log "Apasă CTRL+C pentru a opri aplicația" "Info"
        Write-Host ""
        
        dotnet run --no-build
        
        if ($LASTEXITCODE -eq 0) {
            Write-Log "Aplicația s-a închis normal" "Success"
        }
        else {
            Write-Log "Aplicația s-a închis cu cod de eroare: $LASTEXITCODE" "Warning"
        }
        
        Pop-Location
        return $true
    }
    catch {
        Write-Log "Excepție la rulare: $_" "Error"
        Pop-Location
        return $false
    }
}

# Funcția pentru curățare
function Clean-Build {
    Write-Host "`n╔════════════════════════════════════╗" -ForegroundColor $infoColor
    Write-Host "║   CURĂȚARE BUILD                 ║" -ForegroundColor $infoColor
    Write-Host "╚════════════════════════════════════╝`n" -ForegroundColor $infoColor
    
    Push-Location $projectDir
    
    try {
        Write-Log "Curățare în progres..." "Info"
        dotnet clean 2>&1 | Out-Null
        Write-Log "Curățare finalizată!" "Success"
        Pop-Location
        return $true
    }
    catch {
        Write-Log "Eroare la curățare: $_" "Error"
        Pop-Location
        return $false
    }
}

# Funcția pentru afișare meniu
function Show-Menu {
    Clear-Host
    Write-Host "`n╔════════════════════════════════════╗" -ForegroundColor Cyan
    Write-Host "║  MANAGER LIVRĂRI - LAUNCHER      ║" -ForegroundColor Cyan
    Write-Host "╚════════════════════════════════════╝`n" -ForegroundColor Cyan
    
    Write-Host "Alege o opțiune:" -ForegroundColor White
    Write-Host "1. Rulare directă (compilare + execuție)"
    Write-Host "2. Compilare doar"
    Write-Host "3. Curățare build și compilare"
    Write-Host "4. Afișare informații sistem"
    Write-Host "5. Iesire"
    Write-Host ""
}

# Program principal
function Main {
    # Setează encoding pentru UTF-8
    [Console]::OutputEncoding = [System.Text.Encoding]::UTF8
    
    # Verificare cerințe la început
    if (-not (Test-Requirements)) {
        Write-Log "Nu pot continua din cauza unor cerințe nesatisfăcute!" "Error"
        Read-Host "Apasă Enter pentru ieșire"
        exit 1
    }
    
    while ($true) {
        Show-Menu
        $choice = Read-Host "Opțiune"
        
        switch ($choice) {
            "1" {
                if (Build-Project) {
                    Run-Application
                }
                else {
                    Write-Log "Compilarea a eșuat! Aplicația nu poate fi executată." "Error"
                }
                Read-Host "`nApasă Enter pentru a continua"
            }
            "2" {
                Build-Project
                Read-Host "`nApasă Enter pentru a continua"
            }
            "3" {
                if (Clean-Build) {
                    Build-Project
                }
                Read-Host "`nApasă Enter pentru a continua"
            }
            "4" {
                Write-Host "`n╔════════════════════════════════════╗" -ForegroundColor Cyan
                Write-Host "║   INFORMAȚII SISTEM              ║" -ForegroundColor Cyan
                Write-Host "╚════════════════════════════════════╝`n" -ForegroundColor Cyan
                
                Write-Host "PowerShell:" $PSVersionTable.PSVersion
                Write-Host "Sistem Operativ:" $PSVersionTable.OS
                Write-Host "Cale Proiect:" $projectDir
                Write-Host "Utilizator:" $env:USERNAME
                Write-Host "Cale .NET SDK:" (dotnet --list-sdks)
                
                Read-Host "`nApasă Enter pentru a continua"
            }
            "5" {
                Write-Log "Aplicația se închide..." "Info"
                exit 0
            }
            default {
                Write-Log "Opțiune invalidă! Alege 1-5." "Warning"
                Read-Host "Apasă Enter pentru a continua"
            }
        }
    }
}

# Execută programul principal
Main

