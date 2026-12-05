<#
  DEVORA — scaffold DbContext + entity từ schema `devora` (DB-first).
  Chạy từ bất kỳ đâu:   ./be/scripts/scaffold-db.ps1
  Host / user lấy từ biến môi trường DEVORA_DB_HOST / DEVORA_DB_USER, nếu không có thì hỏi.
  Mật khẩu luôn hỏi khi chạy, không lưu ra file.
  Sau khi scaffold, tên schema "devora" bị bỏ khỏi code để search_path của tài khoản quyết định
  (mỗi người chạy app trên schema của mình; Leader/staging chạy trên devora).
#>
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')

$dbHost = if ($env:DEVORA_DB_HOST) { $env:DEVORA_DB_HOST } else { Read-Host 'DB host (IP VPS)' }
$dbUser = if ($env:DEVORA_DB_USER) { $env:DEVORA_DB_USER } else { Read-Host 'DB user' }
$secure = Read-Host "Password cho $dbUser" -AsSecureString
$bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
try { $plain = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr) }
finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr) }
$conn = "Host=$dbHost;Port=5432;Database=devora;Username=$dbUser;Password=$plain;SSL Mode=Require"

dotnet tool restore | Out-Null
dotnet build src/Devora.Api -nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

# Xoá entity cũ để bảng đã bị drop không còn sót lại
if (Test-Path src/Devora.Data/Entities) { Remove-Item src/Devora.Data/Entities -Recurse -Force }

dotnet ef dbcontext scaffold $conn Npgsql.EntityFrameworkCore.PostgreSQL `
  --project src/Devora.Data --startup-project src/Devora.Api `
  --schema devora --context DevoraDbContext --context-dir . --output-dir Entities `
  --namespace Devora.Data.Entities --context-namespace Devora.Data `
  --no-onconfiguring --force --no-build
if ($LASTEXITCODE -ne 0) { throw 'Scaffold failed' }

# Bỏ schema cố định "devora" (so khớp phân biệt hoa thường để không đụng namespace Devora.*)
$utf8 = New-Object Text.UTF8Encoding $false
Get-ChildItem src/Devora.Data -Recurse -Filter *.cs |
  Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' } |
  ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    $new = $text -creplace ',\s*"devora"\)', ')' -creplace '\bdevora\.', ''
    if ($new -ne $text) { [IO.File]::WriteAllText($_.FullName, $new, $utf8) }
  }

dotnet build src/Devora.Api -nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Build after scaffold failed' }
Write-Host 'Scaffold xong: be/src/Devora.Data/DevoraDbContext.cs + Entities/' -ForegroundColor Green
