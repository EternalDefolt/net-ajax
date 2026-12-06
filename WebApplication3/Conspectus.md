CONSPECTUS

AbortController + fetch

1. Создаём контроллер: const controller = new AbortController()
2. Передаём signal в fetch: fetch('/api/users', { signal: controller.signal })
3. Отменяем запрос: controller.abort()
4. Встроенный таймер: AbortSignal.timeout(ms) — не нужен ручной controller
5. React хук useFetch: useReducer + useEffect + cleanup return () => controller.abort()
6. safeFetch: поддержка timeout и signal, возвращает { aborted: true } при отмене

Паттерны отмены

- Cancel old request перед новым: if (activeController) activeController.abort()
- Проверка error.name === 'AbortError' — отмена — не ошибка, игнорируем
- useEffect cleanup всегда возвращает функцию отмены
- AbortSignal.any([s1, s2]) — сработает первый сигнал

Файлы в репозитории:

- fetch-abortcontroller.md — оригинальный файл из задания
- Conspectus.md — краткие заметки по теме