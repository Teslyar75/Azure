# Скрипт для регистрации приложения в Azure AD через Azure CLI
# Использование: .\register-app.ps1 -AppName "MyApp" -RedirectUri "http://localhost:3000"

param(
    [Parameter(Mandatory=$true)]
    [string]$AppName,
    
    [Parameter(Mandatory=$false)]
    [string]$RedirectUri = "http://localhost:3000",
    
    [Parameter(Mandatory=$false)]
    [string]$TenantId = "",
    
    [Parameter(Mandatory=$false)]
    [switch]$CreateSecret = $true
)

Write-Host "=== Регистрация приложения в Azure AD ===" -ForegroundColor Cyan
Write-Host ""

# Проверка установки Azure CLI
try {
    $azVersion = az version --output json | ConvertFrom-Json
    Write-Host "Azure CLI установлен (версия: $($azVersion.'azure-cli'))" -ForegroundColor Green
} catch {
    Write-Host "ОШИБКА: Azure CLI не установлен!" -ForegroundColor Red
    Write-Host "Установите Azure CLI: https://aka.ms/installazurecliwindows" -ForegroundColor Yellow
    exit 1
}

# Вход в Azure (если не выполнен)
Write-Host "Проверка входа в Azure..." -ForegroundColor Yellow
try {
    $account = az account show --output json 2>$null | ConvertFrom-Json
    if (-not $account) {
        Write-Host "Выполняется вход в Azure..." -ForegroundColor Yellow
        az login
    } else {
        Write-Host "Уже выполнен вход как: $($account.user.name)" -ForegroundColor Green
    }
} catch {
    Write-Host "Выполняется вход в Azure..." -ForegroundColor Yellow
    az login
}

# Получение Tenant ID если не указан
if ([string]::IsNullOrEmpty($TenantId)) {
    $account = az account show --output json | ConvertFrom-Json
    $TenantId = $account.tenantId
    Write-Host "Используется Tenant ID: $TenantId" -ForegroundColor Green
}

# Регистрация приложения
Write-Host ""
Write-Host "Регистрация приложения '$AppName'..." -ForegroundColor Yellow

$appRegistration = az ad app create `
    --display-name $AppName `
    --web-redirect-uris $RedirectUri `
    --output json | ConvertFrom-Json

if ($appRegistration) {
    $appId = $appRegistration.appId
    Write-Host "✓ Приложение успешно зарегистрировано!" -ForegroundColor Green
    Write-Host "  Application (Client) ID: $appId" -ForegroundColor Cyan
    Write-Host "  Directory (Tenant) ID: $TenantId" -ForegroundColor Cyan
} else {
    Write-Host "ОШИБКА: Не удалось зарегистрировать приложение" -ForegroundColor Red
    exit 1
}

# Создание Service Principal
Write-Host ""
Write-Host "Создание Service Principal..." -ForegroundColor Yellow
try {
    $sp = az ad sp create --id $appId --output json | ConvertFrom-Json
    Write-Host "✓ Service Principal создан" -ForegroundColor Green
} catch {
    Write-Host "Предупреждение: Не удалось создать Service Principal (возможно, уже существует)" -ForegroundColor Yellow
}

# Создание секрета клиента
$clientSecret = ""
if ($CreateSecret) {
    Write-Host ""
    Write-Host "Создание секрета клиента..." -ForegroundColor Yellow
    
    $secretName = "$AppName-secret-$(Get-Date -Format 'yyyyMMdd')"
    $secretExpiry = (Get-Date).AddYears(1).ToString("yyyy-MM-dd")
    
    $secret = az ad app credential reset `
        --id $appId `
        --display-name $secretName `
        --end-date $secretExpiry `
        --output json | ConvertFrom-Json
    
    if ($secret) {
        $clientSecret = $secret.password
        Write-Host "✓ Секрет клиента создан" -ForegroundColor Green
        Write-Host "  ВАЖНО: Сохраните этот секрет! Он больше не будет показан." -ForegroundColor Red
    }
}

# Сохранение конфигурации в файл
Write-Host ""
Write-Host "Сохранение конфигурации..." -ForegroundColor Yellow

$config = @{
    AppName = $AppName
    ClientId = $appId
    TenantId = $TenantId
    RedirectUri = $RedirectUri
    ClientSecret = $clientSecret
    CreatedAt = (Get-Date).ToString("yyyy-MM-dd HH:mm:ss")
} | ConvertTo-Json -Depth 10

$configFile = "azure-app-config.json"
$config | Out-File -FilePath $configFile -Encoding UTF8

Write-Host "✓ Конфигурация сохранена в файл: $configFile" -ForegroundColor Green

# Вывод итоговой информации
Write-Host ""
Write-Host "=== Регистрация завершена ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Данные для подключения:" -ForegroundColor Yellow
Write-Host "  Tenant ID:      $TenantId" -ForegroundColor White
Write-Host "  Client ID:       $appId" -ForegroundColor White
Write-Host "  Redirect URI:    $RedirectUri" -ForegroundColor White
if ($clientSecret) {
    Write-Host "  Client Secret:   $clientSecret" -ForegroundColor White
    Write-Host ""
    Write-Host "⚠ ВАЖНО: Сохраните Client Secret в безопасном месте!" -ForegroundColor Red
}
Write-Host ""
Write-Host "Конфигурация также сохранена в файл: $configFile" -ForegroundColor Cyan
