# TestApplication — WPF тестове завдання

Демо-застосунок складається з WPF-клієнта, ASP.NET Core API та PostgreSQL. Тести керують WPF через FlaUI/UIA3.

## Вимоги

- Windows 10/11
- .NET 8 SDK
- Docker Desktop (або встановлений PostgreSQL)
- Visual Studio 2022+ або Rider

## Структура

WpfDriver / WpfElement — Appium-подібний API (FindById, WaitById, Click, Type).
E2EFixture — сама запускає WPF перед класом і чистить Users перед кожним тестом.
MainWindowPage, CreateUserDialogPage — AutomationId локатори вже виставлені згідно з ТЗ.
Tests/CreateUserTests.cs — приклад повністю робочого тесту.

## Документація

Підготувати коротку документацію до реалізованих тестів.

Формат: README.md або інший зручний формат.

## Запуск

1. Запустити PostgreSQL:

```powershell
docker compose up -d postgres
```

або встановити з сайту за посиланням https://www.postgresql.org/download/windows/

2. Зібрати solution:

```powershell
dotnet build TestApplication.sln -c Debug
```

3. Запустити E2E-тести:

```powershell
dotnet test tests/TestApplication.E2E -c Debug
```

E2E fixture автоматично запускає API та WPF. Окремо API запускати не потрібно.

Для ручної перевірки API:

```powershell
dotnet run --project src/TestApplication.Api
```

Swagger: http://localhost:5080/swagger

## Реалізовані тести

- `CreateUserTests` — створення валідного користувача та перевірка появи в таблиці.
- `ValidationTests` — невалідний email, повідомлення про помилку та відсутність користувача в таблиці. (Необхідно реалізувати)
- `DuplicateEmailTests` — повторне створення з тим самим email, повідомлення про конфлікт і наявність лише одного користувача. (Необхідно реалізувати)

## Структура

```text
TestApplication.sln
├── src/TestApplication.Api
├── src/TestApplication.Wpf
└── tests/TestApplication.E2E
    ├── Infrastructure
    ├── Pages
    └── Tests
```

## Неймінг інтерактивних об'єктів

Головне вікно

1	Status				StatusText				TextBlock
2	Users list			UsersGrid				Datagrid
3	Add User			AddUserButton			Button

Діалогове вікно створення користувача

1	First Name			FirstNameTextBox		TextBox
2	Last Name			LastNameTextBox			TextBox
3	Email				EmailTextBox			TextBox
4	Role				RoleComboBox			ComboBox
5	Active				ActiveCheckBox			CheckBox
6	Validation message	ValidationText			TextBlock
7	Save				SaveButton				Button
8	Cancel				CancelButton			Button


## Важливо
Docker потрібен лише для PostgreSQL.

**PostgreSQL:**
`Host=localhost;Port=5432;Database=e2e_test;Username=postgres;Password=postgres`

**API / Swagger:**
`http://localhost:5080/swagger`

## Документація до тестів
Див. [TESTS_DOCUMENTATION.md](TESTS_DOCUMENTATION.md)