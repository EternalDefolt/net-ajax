Конспект по файлу fetch, abortcontroller.md

1. AbortController + fetch
   - const controller = new AbortController()
   - fetch('/api/users', { signal: controller.signal })
   - setTimeout(() => controller.abort(), 300) — отмена через время

2. Отличие AbortError от настоящей ошибки
   - if (error.name === 'AbortError') — отмена, не показываем пользователю
   - иначе console.error('Настоящая ошибка:', error)
   - AbortSignal.timeout(ms) — встроенный таймер, не нужен ручной controller

3. Объединение сигналов
   - AbortSignal.any([userSignal, timeoutSignal]) — сработает первый
   - requestWithCancelAndTimeout(url, userSignal, timeoutMs)

4. Паттерн "последний запрос побеждает"
   - currentController.abort() перед новым запросом
   - requestId или id Counter: если id старый — игнорируем результат
   - createLatestOnly(): возвращает функцию, которая отменяет старые вызовы

5. React хуки useFetch
   - reducer: status 'idle' | 'loading' | 'success' | 'error', data, error
   - useEffect: создает controller, dispatch start, fetch с signal
   - cleanup: return () => controller.abort() — спасает от утечек
   - UserProfile: показывает spinner/ошибку/данные по статусу

6. safeFetch обертка
   - поддерживает timeout и сигнал
   - AbortError возвращает { aborted: true }
   - TypeError — сетевая ошибка, другое — пробрасываем
   - проверка content-type: json или text

7. Обработка событий
   - '#search' input: debounce + abort предыдущего запроса
   - form submit: блокировка кнопки + controller abort
   - гонка双击: submitController + isSubmitting флаг

Ключевые моменты:
- AbortController отменяет запрос, не завершает его мгновенно
- Всегда проверяйте error.name === 'AbortError' перед обработкой ошибок
- useEffect cleanup — обязателен для предотвращения гонок
- AbortSignal.timeout и AbortSignal.any — удобные способы объединения условий