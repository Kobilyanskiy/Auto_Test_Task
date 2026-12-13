using TestApplication.E2E.Infrastructure;
using Xunit;

namespace TestApplication.E2E.Tests;

public sealed class DuplicateEmailTests : TestBase
{
    public DuplicateEmailTests(E2EFixture fixture) : base(fixture) { }

    // TODO: Реалізуйте сценарій «Дубльований email».
    //
    // Кроки:
    //   1. Створити користувача з email = $"dup_{Guid.NewGuid():N}@example.com".
    //      (як у CreateUserTests.cs)
    //   2. Перевірити, що він є в сітці (MainWindow.ContainsUserWithEmail).
    //   3. Відкрити діалог знову (MainWindow.ClickAddUser()).
    //   4. Заповнити іншими ім'ям/прізвищем, але ТИМ САМИМ email.
    //   5. Натиснути Save.
    //   6. Перевірити, що в CreateUserDialog.GetValidationMessage() є згадка про email/duplicate/conflict.
    //   7. Перевірити, що в сітці лише один користувач з цим email:
    //      у CreateUserDialog відкритий — закрийте його (ClickCancel) і перевірте MainWindow.
    [Fact]
    
    public void CreateUser_DuplicateEmail_ShowsError()
    {
        throw new NotImplementedException("TODO: реалізуйте сценарій.");
    }
}
