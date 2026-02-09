# TimescaleAPI

Web API для обработки и хранения timescale данных из CSV-файлов. Реализовано на базе N-слойной архитектуры (Clean Architecture).

### Технологии
* .NET 10
* Entity Framework Core (PostgreSQL)
* CsvHelper
* Docker
* xUnit (Unit-тесты)

### Структура проекта
* **src/TimescaleAPI.Domain**: Сущности базы данных.
* **src/TimescaleAPI.Contracts**: Входные DTO (чистые классы без внешних зависимостей).
* **src/TimescaleAPI.Application**: Бизнес-логика, валидация и парсинг CSV.
* **src/TimescaleAPI.Infrastructure.Data**: Контекст БД и миграции.
* **src/TimescaleAPI.Web**: Контроллеры и конфигурация DI (Host).
* **tests/TimescaleAPI.Tests**: Юнит-тесты логики сервисов.

### Запуск

**Автоматический запуск (рекомендуется):**
```bash
chmod +x setup.sh
./setup.sh
```
**Ручной запуск:**
1. Поднять базу: `docker compose up -d`
2. Обновить БД: `dotnet ef database update --project src/TimescaleAPI.Infrastructure.Data --startup-project src/TimescaleAPI.Web`
3. Запустить: `dotnet run --project src/TimescaleAPI.Web`

Swagger доступен по адресу: `http://localhost:5076/swagger`

### Формат данных (CSV)
* Разделитель: `;`
* Формат даты: `yyyy-MM-ddTHH-mm-ss.ffffZ`
* Ограничения:
  * Кол-во строк: от 1 до 10 000.
  * Дата: от 01.01.2000 до текущей.
  * Значения: `ExecutionTime` и `Value` >= 0.

### Тестирование
Запуск юнит-тестов:
```bash
dotnet test
```
