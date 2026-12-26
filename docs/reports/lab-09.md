# Отчет по Лабораторной работе 9

## Тема: Схема PostgreSQL для системы учета заявок на выдачу автомобиля

### Структура базы данных
Создана учебная база данных `garage_requests` с тремя таблицами:
- `users` — пользователи системы (Manager, Dispatcher, Chief)
- `cars` — справочник автомобилей
- `requests` — заявки на выдачу автомобиля (главный объект)

### Проверка ограничений
| Ограничение | Как проверено | Результат |
|---|---|---|
| CHECK на статус | Попытка вставить статус 'Done' | Ошибка: нарушение check constraint |
| FOREIGN KEY на cars | Вставка заявки с несуществующим car_id | Ошибка: нарушение foreign key |
| NOT NULL на title | Попытка вставить заявку без темы | Ошибка: null value violates not-null constraint |
| UNIQUE на number | Дублирование номера заявки | Ошибка: duplicate key value |

### Результаты обязательных запросов
1. **Фильтр и сортировка:** запрос `WHERE status = 'New' ORDER BY created_at DESC` вернул 1 запись (REQ-2026-001).
2. **JOIN со справочником:** запрос с `JOIN cars ON cars.id = requests.car_id` показал название автомобиля (например, "Toyota Camry А123АА 777"), а не только `car_id`.
3. **GROUP BY:** запрос `SELECT status, COUNT(*) FROM requests GROUP BY status` вернул 4 строки — по одной на каждый статус (New, InProgress, Closed, Cancelled).

### Индексы
Созданы три индекса:
- `requests_status_idx` — ускоряет фильтр по статусу (частый запрос списка)
- `requests_car_id_idx` — ускоряет JOIN со справочником автомобилей
- `requests_created_at_idx` — ускоряет сортировку по дате создания

### Соответствие модели из ЛР2
Имена полей в SQL (snake_case) соответствуют модели из ЛР2:
- `car_id` вместо `carId`
- `created_by_user_id` вместо `createdByUserId`
- `assignee_user_id` вместо `assigneeUserId`
- Статусы строго: `New`, `InProgress`, `Closed`, `Cancelled` (CHECK ограничение)

### Безопасность
Пароль от PostgreSQL не записан в файлы проекта и не передан в Git. Для подключения используется интерактивный ввод пароля или локальная настройка pgAdmin.