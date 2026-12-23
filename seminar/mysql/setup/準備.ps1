$ErrorActionPreference = 'Stop'
$candidates = @(
    'C:\Program Files\MySQL\MySQL Server 8.4\bin\mysql.exe',
    'C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe',
    'C:\Program Files\MySQL\MySQL Server 5.7\bin\mysql.exe',
    'C:\xampp\mysql\bin\mysql.exe'
)
$mysql = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $mysql) {
    $cmd = Get-Command mysql -ErrorAction SilentlyContinue
    if ($cmd) { $mysql = $cmd.Source }
}
if (-not $mysql) {
    Write-Host 'mysql.exe が見つかりません。MySQL 8.0 か XAMPP を入れてから、もう一度実行してください。'
    exit 1
}

Write-Host "使う mysql: $mysql"
Write-Host 'root のパスワードを入力してください。XAMPP で空のときは、何も入力せず Enter です。'
$password = Read-Host 'root のパスワード'
$args = @(
    '--user=root',
    '--protocol=TCP',
    '--host=127.0.0.1',
    '--port=3306',
    '--default-character-set=utf8mb4'
)
if ([string]::IsNullOrEmpty($password)) {
    $args += '--password='
} else {
    $args += "--password=$password"
}

$sqlPath = Join-Path $PSScriptRoot 'setup.sql'
$sql = Get-Content -Raw -Encoding UTF8 $sqlPath
$sql | & $mysql @args
if ($LASTEXITCODE -ne 0) {
    Write-Host '準備に失敗しました。MySQL のサービスが起動しているか、root のパスワードを確認してください。'
    exit $LASTEXITCODE
}

Write-Host '準備できました。アプリは listmemo / listmemo で接続します。'
