# CrossApp — Система обліку бібліотечних видач та каталогу книг

Кросплатформний застосунок на **.NET 10** для управління бібліотечним фондом і видачами книг, що складається зі спільного доменного ядра (`Core`), консольного клієнта (`Cli`) та REST API (`Api`) з підтримкою типізованої ієрархічної конфігурації, безпечного зберігання секретів, атомарної персистентності та документації OpenAPI / Scalar.

## Структура проєкту

- `src/Core` — доменні моделі (`Book`, `BookCopy`, `Reader`, `Loan`), DTO, типізована конфігурація (`AppOptions`), сервіси (`LendingService`) та сховища (`FileLoanStore`, `InMemoryLoanStore`, `InMemoryBookStore`).
- `src/Cli` — консольний застосунок, збирання конфігурації (`ConfigurationBuilder`), команди `import` та `export`.
- `src/Api` — ASP.NET Core Minimal API (`/api/books`, `/health`), валідація запитів, стандартизовані помилки RFC 9457 (`ProblemDetails`) та інтерактивна специфікація Scalar UI.
- `tests/Core.Tests` — модульні тести (`xUnit`) для перевірки доменних інваріантів, серіалізації та сховищ.

---

## REST API (`src/Api`)

### Запуск сервера та документація

Порт сервісу зафіксовано на **`http://localhost:5080`** (через `launchSettings.json` або прапорець `--urls`).


# Запуск API у профілі Development
dotnet run --project src/Api --urls http://localhost:5080
У режимі Development доступні:Scalar UI: http://localhost:5080/scalar/v1OpenAPI JSON: http://localhost:5080/openapi/v1.jsonПеревірка стану: http://localhost:5080/healthМаршрути /api/booksМетодМаршрутОписКоди відповідейGET/api/booksОтримати список усіх книг (підтримує фільтр ?author=...)200 OKGET/api/books/{id}Отримати книгу за ідентифікатором200 OK, 404 Not FoundPOST/api/booksСтворити нову книгу201 Created, 400 Bad RequestPUT/api/books/{id}Повністю оновити дані наявної книги200 OK, 400 Bad Request, 404 Not FoundDELETE/api/books/{id}Видалити книгу за ідентифікатором204 No Content, 404 Not FoundПриклади запитів curl (CRUD-цикл)Bash / Linux / macOSBash# 1. Перевірка стану API
curl -i http://localhost:5080/health

# 2. Створення книги (201 Created + заголовок Location)
curl -i -X POST http://localhost:5080/api/books \
  -H "Content-Type: application/json" \
  -d '{"isbn":"978-966-03-8945-8","title":"Захар Беркут","author":"Іван Франко","year":1883,"copies":5}'

# 3. Перевірка валідації (400 Bad Request + ValidationProblemDetails)
curl -i -X POST http://localhost:5080/api/books \
  -H "Content-Type: application/json" \
  -d '{"isbn":"","title":"","author":"","year":1200,"copies":-2}'

# 4. Отримання списку книг та пошук за автором
curl -i http://localhost:5080/api/books
curl -i "http://localhost:5080/api/books?author=Франко"

# 5. Отримання, оновлення та видалення за ID (підставте реальний id замість <id>)
curl -i http://localhost:5080/api/books/<id>

curl -i -X PUT http://localhost:5080/api/books/<id> \
  -H "Content-Type: application/json" \
  -d '{"isbn":"978-966-03-8945-8","title":"Захар Беркут (перевидання)","author":"Іван Франко","year":2020,"copies":8}'

curl -i -X DELETE http://localhost:5080/api/books/<id>
Windows (PowerShell)PowerShell# 1. Створення книги (201 Created)
curl.exe -i -X POST http://localhost:5080/api/books `
  -H "Content-Type: application/json" `
  -d '{\"isbn\":\"978-966-03-8945-8\",\"title\":\"Захар Беркут\",\"author\":\"Іван Франко\",\"year\":1883,\"copies\":5}'

# 2. Перевірка валідації (400 Bad Request)
curl.exe -i -X POST http://localhost:5080/api/books `
  -H "Content-Type: application/json" `
  -d '{\"isbn\":\"\",\"title\":\"\",\"author\":\"\",\"year\":1200,\"copies\":-2}'

# 3. Список книг та пошук за автором
curl.exe -i http://localhost:5080/api/books
curl.exe -i "http://localhost:5080/api/books?author=Франко"

# 4. Отримання, оновлення та видалення за ID (підставте реальний id замість <id>)
curl.exe -i http://localhost:5080/api/books/<id>

curl.exe -i -X PUT http://localhost:5080/api/books/<id> `
  -H "Content-Type: application/json" `
  -d '{\"isbn\":\"978-966-03-8945-8\",\"title\":\"Захар Беркут (перевидання)\",\"author\":\"Іван Франко\",\"year\":2020,\"copies\":8}'

curl.exe -i -X DELETE http://localhost:5080/api/books/<id>
Консольний клієнт (src/Cli) та конфігураціяПрофілі середовища (Development та Production)Активний профіль задається змінною середовища CROSSAPP_ENVIRONMENT (за замовчуванням використовується Development).Development (appsettings.Development.json) — детальний рівень логування (Debug), окремий файл даних library-dev.json, стандартний термін видачі 7 днів.Production (appsettings.json) — мінімальне логування (Warning), основний файл даних library.json, стандартний термін видачі 14 днів.Базовий каталог для збереження даних будується відносно каталогу скомпільованого застосунку (AppContext.BaseDirectory), що гарантує незалежність від поточного робочого каталогу (cwd).Таблиця ключів конфігураціїКлюч конфігураціїЗмінна середовищаЗа замовчуванням (Production)Профіль DevelopmentОписEnvironmentNameCROSSAPP_ENVIRONMENTProductionDevelopmentНазва активного профілю середовищаStorage:DataPathCROSSAPP_Storage__DataPath або CROSSAPP_DATA_PATHdatadataШлях до каталогу збереження JSON-файлівStorage:FileNameCROSSAPP_Storage__FileNamelibrary.jsonlibrary-dev.jsonІм'я файлу сховища видачLibrary:LoanDaysCROSSAPP_Library__LoanDays147Стандартний термін видачі книги у дняхLogging:MinimumLevelCROSSAPP_Logging__MinimumLevelWarningDebugМінімальний рівень логування застосункуIntegration:ApiKeyCROSSAPP_Integration__ApiKey (або user-secrets)(не задано)(через user-secrets)Конфіденційний ключ інтеграції (не зберігається у Git)Налаштування секретів (user-secrets)Bashdotnet user-secrets init --project src/Cli
dotnet user-secrets set "Integration:ApiKey" "your-secret-key" --project src/Cli
Приклади запуску CLIWindows (PowerShell)PowerShell# Збірка та запуск модульних тестів
dotnet build
dotnet test

# Базовий запуск (профіль Development)
dotnet run --project src/Cli -- export
dotnet run --project src/Cli -- import --file data/sample.json

# Перевизначення каталогу збереження та терміну видачі
$env:CROSSAPP_DATA_PATH = "C:\Temp\CrossAppTest"
$env:CROSSAPP_Library__LoanDays = "21"
dotnet run --project src/Cli -- export
Remove-Item Env:\CROSSAPP_DATA_PATH
Remove-Item Env:\CROSSAPP_Library__LoanDays

# Запуск у профілі Production
$env:CROSSAPP_ENVIRONMENT = "Production"
dotnet run --project src/Cli -- export
Remove-Item Env:\CROSSAPP_ENVIRONMENT
Linux / macOS (bash)Bash# Збірка та запуск модульних тестів
dotnet build
dotnet test

# Базовий запуск (профіль Development)
dotnet run --project src/Cli -- export
dotnet run --project src/Cli -- import --file data/sample.json

# Тимчасове перевизначення змінних середовища
CROSSAPP_DATA_PATH="/tmp/crossapp-test" CROSSAPP_Library__LoanDays=21 dotnet run --project src/Cli -- export

# Запуск у профілі Production
CROSSAPP_ENVIRONMENT="Production" dotnet run --project src/Cli -- export
