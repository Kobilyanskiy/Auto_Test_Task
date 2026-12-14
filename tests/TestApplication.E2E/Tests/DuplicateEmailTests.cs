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
        var email = $"dup_{Guid.NewGuid():N}@example.com";
        MainWindow.ClickAddUser();
        CreateUserDialog.FillForm("Andrii", "Petrenko", email);
        CreateUserDialog.ClickSave();;
        
        Assert.True(MainWindow.WaitForUserWithEmail(email));

        MainWindow.ClickAddUser();
        CreateUserDialog.FillForm("Yana", "Pashchenko", email);
        CreateUserDialog.ClickSave();

        var message = CreateUserDialog.WaitForValidationMessage();
        var expectedKeywords = new[] { "email", "duplicate", "conflict", "already exists" };
        Assert.Contains(expectedKeywords, k => message.Contains(k, StringComparison.OrdinalIgnoreCase));

        CreateUserDialog.ClickCancel();
        Assert.Equal(1, MainWindow.CountUsersWithEmail(email));
        Assert.Equal(1, MainWindow.GetUserCount());
    }
}
