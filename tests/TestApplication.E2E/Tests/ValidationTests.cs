using TestApplication.E2E.Infrastructure;
using Xunit;

namespace TestApplication.E2E.Tests;

public sealed class ValidationTests : TestBase
{
    public ValidationTests(E2EFixture fixture) : base(fixture) { }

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
        Assert.False(MainWindow.ContainsUserWithEmail(invalidEmail));
    }
}
