using TestApplication.E2E.Infrastructure;
using Xunit;

namespace TestApplication.E2E.Tests;

public sealed class CreateUserTests : TestBase
{
    public CreateUserTests(E2EFixture fixture) : base(fixture) { }

    [Fact]
    public void CreateUser_ValidData_UserAppearsInGrid()
    {
        var email = $"user_{Guid.NewGuid():N}@example.com";

        MainWindow.ClickAddUser();
        CreateUserDialog.FillForm("Ivan", "Petrenko", email);
        CreateUserDialog.ClickSave();

        Assert.True(MainWindow.WaitForUserWithEmail(email),
            $"User {email} did not appear in the list.");
        Assert.True(MainWindow.WaitForStatusContaining("created"),
            $"Unexpected status: '{MainWindow.GetStatus()}'");
    }
}
