Конспект по файлу тонкий, chanel.md

1. Channel Queue (System.Threading.Channels)
   - IBackgroundTaskQueue: QueueAsync (производитель), DequeueAsync (потребитель)
   - BackgroundTaskQueue: bounded channel, FullMode Wait, SingleReader True, SingleWriter False
   - QueueConsumerService: BackgroundService, цикл в ExecuteAsync, деqueue через Reader.ReadAsync
   - Регистрация: singleton для очереди, hosted service для consumer

2. ThinClient HTTP
   - ApiResult<T>: IsSuccess, Data, Error, StatusCode
   - ApiErrorKind: Network, Timeout, Http, Parse, Canceled
   - ApiError: Kind, Message, StatusCode?, Code, Details
   - HttpTransport: unified client, методы Get/Put/Post/Patch/Delete, SharedClient с таймаутом 30 сек
   - UsersApi: обертка для API пользователей, List/Get/Create/Update/Delete
   - Program: имитация 3 запросов с задержкой 1 сек + ожидание 4 сек перед остановкой