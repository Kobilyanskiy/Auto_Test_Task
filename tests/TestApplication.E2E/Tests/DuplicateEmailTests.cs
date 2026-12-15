using TestApplication.E2E.Infrastructure;
using Xunit;

namespace TestApplication.E2E.Tests;

public sealed class DuplicateEmailTests : TestBase
{
    public DuplicateEmailTests(E2EFixture fixture) : base(fixture) { }

    [Fact]
    public void CreateUser_DuplicateEmail_ShowsError()
    {
        var email = $"dup_{Guid.NewGuid():N}@example.com";
        MainWindow.ClickAddUser();
        CreateUserDialog.FillForm("Andrii", "Petrenko", email);
        CreateUserDialog.ClickSave();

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
