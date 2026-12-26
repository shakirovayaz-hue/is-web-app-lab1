-- Схема бд для системы учета заявок на выдачу машины
-- Тема: Гаражная служба

-- Удаляем таблицы в обратном порядке зависимостей (для повторного запуска)
DROP TABLE IF EXISTS requests CASCADE;
DROP TABLE IF EXISTS cars CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- Таблица пользователей(создатель и исполнитель заявок)
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    login TEXT NOT NULL UNIQUE,
    role TEXT NOT NULL CHECK (role IN ('Manager', 'Dispatcher', 'Chief'))
);

-- Справочник автомобилей
CREATE TABLE cars (
    id SERIAL PRIMARY KEY,
    name TEXT NOT NULL UNIQUE  -- марка, модель и гос. номер
);

-- Главная таблица: заявки на выдачу автомобиля
CREATE TABLE requests (
    id SERIAL PRIMARY KEY,
    number TEXT NOT NULL UNIQUE,  -- человеческий номер(REQ-2026-001)
    title TEXT NOT NULL,
    description TEXT,
    car_id INTEGER NOT NULL REFERENCES cars(id),  -- внешний ключ на справочник
    status TEXT NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    created_by_user_id INTEGER NOT NULL REFERENCES users(id),
    assignee_user_id INTEGER NULL REFERENCES users(id)  -- может быть NULL для новых заявок
);

-- Индексы для ускорения частых запросов
CREATE INDEX requests_status_idx ON requests (status);
-- Ускоряет фильтр списка по статусу: WHERE status = 'New'

CREATE INDEX requests_car_id_idx ON requests (car_id);
-- Ускоряет JOIN со справочником автомобилей и фильтр по машине

CREATE INDEX requests_created_at_idx ON requests (created_at DESC);
-- Ускоряет сортировку по дате создания