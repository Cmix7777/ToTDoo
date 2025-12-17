# ToTDoo

Приложение для управления задачами (To-Do), построенное на ASP.NET Core MVC с использованием Entity Framework Core и SQLite.

## Описание

Простое веб-приложение для создания, редактирования и управления списком задач.

## Технологии

- **.NET 9.0**
- **ASP.NET Core MVC**
- **Entity Framework Core 9.0**
- **SQLite** (база данных)

## Запуск

1. Убедитесь, что установлен [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
2. Восстановите зависимости:
   ```bash
   dotnet restore
   ```
3. Запустите приложение:
   ```bash
   dotnet run
   ```
4. Откройте браузер и перейдите по адресу `https://localhost:5001` или `http://localhost:5000`

## Структура проекта

- `Controllers/` - контроллеры приложения
- `Models/` - модели данных
- `Views/` - представления (Razor Pages)
- `Services/` - бизнес-логика
- `Repositories/` - слой доступа к данным
- `Data/` - контекст базы данных
- `App_Data/` - файлы базы данных SQLite

## Лицензия

MIT

