using TestApplication.E2E.Pages;
using Xunit;

namespace TestApplication.E2E.Infrastructure;

public abstract class TestBase : IClassFixture<E2EFixture>
{
    protected WpfDriver Driver { get; }
    protected MainWindowPage MainWindow { get; }
    protected CreateUserDialogPage CreateUserDialog { get; }

    protected TestBase(E2EFixture fixture)
    {
        Driver = fixture.Driver;
        MainWindow = new MainWindowPage(Driver);
        CreateUserDialog = new CreateUserDialogPage(Driver);
    }
}
