$ErrorActionPreference = "Stop"

Set-Location (Join-Path $PSScriptRoot "..")

function New-PeerMockSecret {
    param([int]$Length)

    $bytes = New-Object byte[] $Length
    $generator = [System.Security.Cryptography.RandomNumberGenerator]::Create()

    try {
        $generator.GetBytes($bytes)
    }
    finally {
        $generator.Dispose()
    }

    return [BitConverter]::ToString($bytes).Replace("-", "").ToLowerInvariant()
}

if (-not (Test-Path ".env")) {
    $dbPassword = New-PeerMockSecret 24
    $jwtKey = New-PeerMockSecret 48

    $content = Get-Content ".env.example" -Raw

    $content = $content -replace '(?m)^POSTGRES_PASSWORD=\r?$', "POSTGRES_PASSWORD=$dbPassword"
    $content = $content -replace '(?m)^JWT_KEY=\r?$', "JWT_KEY=$jwtKey"

    Set-Content -Path ".env" -Value $content -Encoding ASCII

    Write-Host "Environment file created successfully."
}
else {
    Write-Host "Existing environment file preserved."
}

docker compose config --quiet

if ($LASTEXITCODE -ne 0) {
    throw "Docker Compose configuration failed."
}

docker compose up --build -d

if ($LASTEXITCODE -ne 0) {
    throw "Docker startup failed."
}

docker compose ps

Write-Host "PeerMock containers started."
Write-Host "Test the readiness endpoint in Postman."