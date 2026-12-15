# Документація до реалізованих E2E-тестів

## Короткий огляд

| Тест | Файл | Статус |
|---|---|---|
| `CreateUser_ValidData_UserAppearsInGrid` | `Tests/CreateUserTests.cs` | наданий приклад, **виправлено** |
| `CreateUser_InvalidEmail_ShowsValidationMessage` | `Tests/ValidationTests.cs` | **реалізовано** |
| `CreateUser_DuplicateEmail_ShowsError` | `Tests/DuplicateEmailTests.cs` | **реалізовано** |

Запуск усіх тестів:

```powershell
docker compose up -d postgres
dotnet build TestApplication.sln -c Debug
dotnet test tests/TestApplication.E2E -c Debug
```

> **Перший запуск на чистій базі:** таблицю `Users` створює API під час старту (`EnsureCreated`), а `E2EFixture` очищає її ще до запуску API. Тому на свіжому контейнері PostgreSQL потрібно один раз запустити API вручну (`dotnet run --project src/TestApplication.Api`, дочекатися `Now listening on`, зупинити Ctrl+C). Детальніше в розділі «Знайдені проблеми».

### Результат прогону

Усі тести пройшли успішно (14.12.2026):

```text
Test summary: total: 3; failed: 0; succeeded: 3; skipped: 0; duration: 22,0s
Build succeeded in 24,1s
```

| Тест | Результат |
|---|---|
| `CreateUser_ValidData_UserAppearsInGrid` | ✅ Passed |
| `CreateUser_InvalidEmail_ShowsValidationMessage` | ✅ Passed |
| `CreateUser_DuplicateEmail_ShowsError` | ✅ Passed |

**Середовище:** Windows, .NET 8 runtime (8.0.21), .NET SDK 10.0.404, xUnit 2.8.2, FlaUI/UIA3, PostgreSQL у Docker.

---

## Реалізовані тести

### 1. ValidationTests: некоректний email

**Файл:** `tests/TestApplication.E2E/Tests/ValidationTests.cs`

**Мета:** переконатися, що застосунок не створює користувача з невалідним email і показує зрозуміле повідомлення.

**Кроки:**
1. Натиснути **Add User**.
2. Заповнити форму з `invalidEmail`.
3. Натиснути **Save**.
4. Дочекатися повідомлення валідації.
5. Закрити діалог (**Cancel**).

**Очікуваний результат:**
- У діалозі (`ValidationText`) з'являється повідомлення `Email is invalid.`. Валідацію виконує API, WPF лише показує текст помилки з відповіді.
- Користувача з email `invalidEmail` немає в таблиці.

---

### 2. DuplicateEmailTests: повторний email

**Файл:** `tests/TestApplication.E2E/Tests/DuplicateEmailTests.cs`

**Мета:** переконатися, що застосунок не дозволяє створити двох користувачів з однаковим email.

**Кроки:**
1. Створити користувача з унікальним email `dup_<guid>@example.com`.
2. Дочекатися його появи в таблиці.
3. Знову натиснути **Add User** і заповнити форму **іншим** ім'ям та прізвищем, але **тим самим** email.
4. Натиснути **Save**.
5. Дочекатися повідомлення про помилку.
6. Закрити діалог (**Cancel**).

**Очікуваний результат:**
- У діалозі (`ValidationText`) з'являється повідомлення `A user with email '...' already exists.` (API повертає HTTP 409, WPF показує текст з поля `detail`).
- У таблиці рівно **один** користувач з цим email (`CountUsersWithEmail(email) == 1`).
- У таблиці загалом рівно **один** користувач (`GetUserCount() == 1`). Ця перевірка спирається на те, що `E2EFixture` очищає базу перед запуском тестового класу (див. «Знайдені проблеми», п. 3).

---

### 3. CreateUserTests: створення валідного користувача (виправлено)

**Файл:** `tests/TestApplication.E2E/Tests/CreateUserTests.cs`

Наданий приклад нестабільно падав (див. «Знайдені проблеми», п. 1). Логіку тесту не змінено, лише замінено миттєві перевірки на перевірки з очікуванням:

```csharp
Assert.True(MainWindow.WaitForUserWithEmail(email), ...);
Assert.True(MainWindow.WaitForStatusContaining("created"), ...);
```

---

## Що додано в інфраструктуру

| Файл | Що додано | Навіщо |
|---|---|---|
| `Infrastructure/Wait.cs` *(новий)* | `Wait.Until(condition, timeoutMs, pollMs)` | Спільний хелпер очікування умови з таймаутом (за замовчуванням 5 с, опитування кожні 200 мс). Тимчасові винятки UIA під час оновлення UI ігноруються. |
| `Pages/MainWindowPage.cs` | `WaitForUserWithEmail(email)` | Чекає, доки користувач з'явиться в таблиці після асинхронного збереження. |
| | `WaitForStatusContaining(text)` | Чекає потрібного тексту в рядку статусу. |
| | `CountUsersWithEmail(email)` | Рахує рядки з **точним** збігом email (без урахування регістру). Потрібен для перевірки «лише один користувач». |
| `Pages/CreateUserDialogPage.cs` | `WaitForValidationMessage()` | Обгортка над `GetValidationMessage()`, яка чекає, доки повідомлення стане непорожнім. |
| `.gitignore` | видалено шаблон `*.e2e` | Див. «Знайдені проблеми», п. 4. |

**Чому очікування, а не `Thread.Sleep`:** очікування завершується одразу, щойно умова виконана. Тому тести не повільніші, ніж потрібно, і не падають на повільнішій машині.

---

## Знайдені проблеми в наданому коді

### 1. Race condition у прикладі `CreateUserTests`
`ClickSave()` повертає керування одразу, а `SaveButton_Click` у WPF асинхронний: POST в API, закриття діалогу, повторне завантаження списку. Тест перевіряв таблицю миттєво, ще до оновлення, і падав (~1 с), хоча користувач фактично створювався.
Те саме стосується `GetValidationMessage()`: діалог спочатку очищає `ValidationText` і заповнює його лише після відповіді API. `WaitById` чекає появи **елемента**, а не тексту, тому повертав порожній рядок.
**Виправлення:** методи з очікуванням у Page Objects (див. таблицю вище).

### 2. Тести падають на чистій базі
`E2EFixture` викликає `ResetDatabase()` (`DELETE FROM "Users"`) **до** запуску API, а таблицю створює саме API. На свіжому контейнері: `42P01: relation "Users" does not exist`.
**Обхідний шлях:** один раз запустити API вручну.
**Рекомендоване виправлення:** викликати `ResetDatabase()` після `WaitForApi()`.

### 3. База очищається раз на клас, а не перед кожним тестом
README каже «чистить Users перед кожним тестом», але `E2EFixture` підключено через `IClassFixture`, тож очищення відбувається один раз на тестовий клас. Зараз у кожному класі по одному тесту, тому на результат це не впливає. Але тести в одному класі не будуть ізольовані.
**Рекомендоване виправлення:** викликати `E2EFixture.ResetDatabase()` у конструкторі `TestBase` (xUnit створює новий екземпляр класу для кожного тесту).

### 4. Проєкт тестів ігнорується git
Стандартний `dotnet new gitignore` містить шаблон `*.e2e`. Git на Windows не розрізняє регістр, тому під шаблон потрапляла вся папка `TestApplication.E2E`, і проєкт тестів не потрапляв у репозиторій. Шаблон видалено.
