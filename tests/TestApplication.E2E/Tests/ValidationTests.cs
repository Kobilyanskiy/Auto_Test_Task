using TestApplication.E2E.Infrastructure;
using Xunit;

namespace TestApplication.E2E.Tests;

public sealed class ValidationTests : TestBase
{
    public ValidationTests(E2EFixture fixture) : base(fixture) { }

    // TODO: Реалізуйте сценарій «Некоректний email».
    //
    // Кроки:
    //   1. Відкрити діалог: MainWindow.ClickAddUser();
    //   2. Заповнити форму з невалідним email (наприклад, "not-an-email"):
    //      CreateUserDialog.FillForm("Ivan", "Petrenko", "not-an-email");
    //   3. Натиснути Save: CreateUserDialog.ClickSave();
    //   4. Перевірити, що в CreateUserDialog.GetValidationMessage() є згадка про email
    //      (assert Contains "email" без урахування регістру).
    //   5. Перевірити, що користувач НЕ з'явився у сітці:
    //      Assert.False(MainWindow.ContainsUserWithEmail("not-an-email"));
    [Fact]
    public void CreateUser_InvalidEmail_ShowsValidationMessage()
    {
        const string invalidEmail = "not-an-email";

        MainWindow.ClickAddUser();
        CreateUserDialog.FillForm("Andrii", "Kobylianskyi", invalidEmail);
        CreateUserDialog.ClickSave();

        var message = CreateUserDialog.WaitForValidationMessage();
        Assert.Contains("email", message, StringComparison.OrdinalIgnoreCase);
        CreateUserDialog.ClickCancel();
        Assert.False(MainWindow.ContainsUserWithEmail("not-an-email"));
    }
}
