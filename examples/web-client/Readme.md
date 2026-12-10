# Web Demo

Клиент для API заметок. Запуск:

```bash
cd examples/web-demo
python -m http.server 5500
```

Открыть: http://localhost:5500

- **С бэкендом:** API на `http://localhost:5000` (адрес меняется на экране входа), на сервере должен быть включён CORS.
- **Без бэкенда:** кнопка «Демо-режим» — встроенный симулятор API.