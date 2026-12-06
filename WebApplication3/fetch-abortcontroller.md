// AbortController + fetch пример из задания

// 1. Создаём контроллер
const controller = new AbortController();

// 2. Передаём signal в fetch
fetch('/api/users', { signal: controller.signal })
  .then(response => {
    if (!response.ok) throw new Error('HTTP ' + response.status);
    return response.json();
  })
  .then(data => {
    console.log('Данные:', data);
  })
  .catch(error => {
    // Проверяем: отмена или настоящая ошибка?
    if (error.name === 'AbortError') {
      console.log('Запрос отменён — это не ошибка');
    } else {
      console.error('Настоящая ошибка:', error);
    }
  });

// 3. Отменяем через время (например, 300 мс)
setTimeout(() => controller.abort(), 300);

// 4. Встроенный timeout (без создания controller)
async function fetchWithTimeout(url, ms = 5000) {
  try {
    const response = await fetch(url, { signal: AbortSignal.timeout(ms) });
    if (!response.ok) throw new Error('HTTP ' + response.status);
    return await response.json();
  } catch (error) {
    if (error.name === 'TimeoutError') {
      throw new Error('Запрос превысил лимит ' + ms + ' мс');
    }
    throw error;
  }
}

// 5. Объединение сигналов: сработает первый из них
const timeoutSignal = AbortSignal.timeout(8000);
const combinedSignal = AbortSignal.any([userSignal, timeoutSignal]);

return fetch(url, { signal: combinedSignal });