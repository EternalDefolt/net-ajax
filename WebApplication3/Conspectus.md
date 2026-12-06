Конспект: ASP.NET Core Заказы

1. ETag реализация
   - GET /api/orders/{id} возвращает ETag в заголовке
   - If-None-Match → 304 Not Modified, тело не отдается
   - Отмена требует If-Match: без него 428, чужой ETag → 412, верный → 204 + новый ETag
   - Хелпер ETagHelper: SHA256 хеш из JSON, нормализация кавычек

2. Swagger/OpenAPI
   - Program.cs: AddSwaggerGen с Title Description Contact License
   - Добавлены UseSwagger и UseSwaggerUI middleware
   - Схема открыта по адресу /swagger/v1/swagger.json
   - Пути API: /api/orders, /api/orders/{id}, /api/orders/{id}/cancel

3. Фоновые задачи через Channel
   - IBackgroundTaskQueue интерфейс: QueueAsync (производитель), DequeueAsync (потребитель)
   - BackgroundTaskQueue: bounded channel с FullMode Wait, SingleReader True
   - QueueConsumerService: BackgroundService, циклический consumer в ExecuteAsync
   - Queue регистрируется как singleton, BackgroundService как hosted service

4. ThinClient HTTP-клиент
   - ApiResult<T>: IsSuccess Data Error StatusCode
   - ApiErrorKind: Network Timeout Http Parse Canceled
   - HttpTransport: унифицированный клиент Get/Put/Post/Patch/Delete
   - UsersApi: обертка для работы с API пользователей
   - Program: имитация 3 веб-запросов с задержкой 1 сек + ожидание 4 сек

5. Git Branch orders-ajax
   - Содержит: ETag Swagger Channel Queue ThinClient
   - Remote: https://github.com/EternalDefolt/net-ajax
   - Коммиты видны через git log