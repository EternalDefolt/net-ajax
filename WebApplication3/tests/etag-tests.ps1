# Тест ETag через curl
# Перед запуском: приложение слушает http://localhost:5208

# чтобы русский текст и кириллица из json читались правильно
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$OutputEncoding = [System.Text.Encoding]::UTF8

$base = "http://localhost:5208"

# id товара берём со страницы создания заказа
$createPage = (& curl.exe -s "$base/Orders/Create") -join "`n"
$productId = [regex]::Match($createPage, 'value="([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12})"').Groups[1].Value
# первый guid на странице - товар (до него только email клиента)
if (-not $productId) { throw "Не нашёл товар на /Orders/Create" }
"Товар: $productId"

function Show($title, $command, $raw) {
    "=== $title"
    "`$ $command"
    ($raw -join "`n")
    ""
}

# 1. создаём заказ
$body = '{"customerEmail":"student@example.com","items":[{"productId":"' + $productId + '","quantity":1}]}'
# тело через файл: powershell при передаче аргумента съедает кавычки в json
$bodyFile = Join-Path $env:TEMP "etag-order.json"
[System.IO.File]::WriteAllText($bodyFile, $body)
$createRaw = & curl.exe -s -i -X POST "$base/api/orders" -H "Content-Type: application/json" --data-binary "@$bodyFile"
$createText = $createRaw -join "`n"
$id = [regex]::Match($createText, '"id":"([0-9a-f\-]{36})"').Groups[1].Value
Show "1. создание заказа" ("curl -i -X POST " + $base + "/api/orders -H `"Content-Type: application/json`" -d '" + $body + "'") $createRaw

# 2. GET отдаёт ETag
$getRaw = & curl.exe -s -i "$base/api/orders/$id"
$getText = $getRaw -join "`n"
$etag = [regex]::Match($getText, 'ETag: (.*)').Groups[1].Value.Trim()
Show "2. GET заказа, сервер вернул ETag" ("curl -i " + $base + "/api/orders/" + $id) $getRaw

# 3. повторный GET с If-None-Match
$noneRaw = & curl.exe -s -i "$base/api/orders/$id" -H "If-None-Match: $etag"
Show "3. повторный GET с If-None-Match: 304, тело не передаётся" ("curl -i " + $base + "/api/orders/" + $id + " -H 'If-None-Match: " + $etag + "'") $noneRaw

# 4. отмена без If-Match
$noMatchRaw = & curl.exe -s -i -X POST "$base/api/orders/$id/cancel"
Show "4. отмена без If-Match: 428 Precondition Required" ("curl -i -X POST " + $base + "/api/orders/" + $id + "/cancel") $noMatchRaw

# 5. отмена с устаревшим If-Match
$staleRaw = & curl.exe -s -i -X POST "$base/api/orders/$id/cancel" -H 'If-Match: "deadbeefdeadbeef"'
Show "5. отмена с чужим ETag: 412 Precondition Failed" ("curl -i -X POST " + $base + "/api/orders/" + $id + "/cancel -H 'If-Match: `"deadbeefdeadbeef`"'") $staleRaw

# 6. отмена с верным If-Match
$okRaw = & curl.exe -s -i -X POST "$base/api/orders/$id/cancel" -H "If-Match: $etag"
Show "6. отмена с верным If-Match: 204 No Content" ("curl -i -X POST " + $base + "/api/orders/" + $id + "/cancel -H 'If-Match: " + $etag + "'") $okRaw

# 7. после отмены ETag другой
$afterRaw = & curl.exe -s -i "$base/api/orders/$id"
Show "7. GET после отмены: новый ETag, Status = Cancelled" ("curl -i " + $base + "/api/orders/" + $id) $afterRaw
