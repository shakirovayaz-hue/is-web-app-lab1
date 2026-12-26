-- Тестовые данные для системы учета заявок на выдачу машины

-- Пользователи
INSERT INTO users (login, role) VALUES
    ('manager_ivanov', 'Manager'),      -- Руководитель отдела(создает заявки)
    ('dispatcher_petrov', 'Dispatcher'), -- Диспетчер гаража(назначает и меняет статус)
    ('chief_sidorov', 'Chief');          -- Начальник гаража(смотрит сводку)

-- Справочник автомобилей
INSERT INTO cars (name) VALUES
    ('Toyota Camry А123АА 777'),
    ('Ford Transit В456ВВ 777'),
    ('Lada Vesta С789СС 777');

-- Заявки во всех четырёх статусах(чтобы GROUP BY показал все группы)
INSERT INTO requests (number, title, description, car_id, status, created_by_user_id, assignee_user_id) VALUES
    ('REQ-2026-001', 'Поездка в аэропорт', 'Забрать делегацию, 5 человек, багаж', 1, 'New', 1, NULL),
    ('REQ-2026-002', 'Доставка документов в офис', 'Срочные договоры на подпись', 2, 'InProgress', 1, 2),
    ('REQ-2026-003', 'Встреча с клиентом', 'Переговоры по контракту, центр города', 3, 'Closed', 1, 2),
    ('REQ-2026-004', 'Отмененная поездка', 'Поездка отменена из-за болезни сотрудника', 1, 'Cancelled', 1, NULL);