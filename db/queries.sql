-- Обязательные запросы для ЛР9

-- 1. Фильтр и сортировка: все новые заявки, отсортированные по дате создания
SELECT number, title, status, created_at
FROM requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN: заявки с названием автомобиля
SELECT r.number, r.title, c.name AS car_name, r.status, r.created_at
FROM requests AS r
JOIN cars AS c ON c.id = r.car_id
ORDER BY r.created_at DESC;

-- 3. GROUP BY: количество заявок в каждом статусе (сводка для руководителя)
SELECT status, COUNT(*) AS count
FROM requests
GROUP BY status
ORDER BY status;

-- 4. Проверка CHECK: попытка вставить недопустимый статус
-- Этот запрос НЕ должен успешно выполниться!
INSERT INTO requests (number, title, description, car_id, status, created_by_user_id)
VALUES ('REQ-2026-999', 'Тестовая заявка', 'Проверка ограничения CHECK', 1, 'Done', 1);
-- Ожидаемая ошибка: new row for relation "requests" violates check constraint "requests_status_check"