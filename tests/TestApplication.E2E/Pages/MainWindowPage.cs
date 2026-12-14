using FlaUI.Core.AutomationElements;
using TestApplication.E2E.Infrastructure;

namespace TestApplication.E2E.Pages;

public sealed class MainWindowPage
{
    private readonly WpfDriver _driver;
    private const string UsersGrid = "UsersGrid";
    private const string AddUserButton = "AddUserButton";
    private const string StatusText = "StatusText";

    public MainWindowPage(WpfDriver driver) => _driver = driver;
    public void ClickAddUser() => _driver.WaitById(AddUserButton).Click();
    public string GetStatus() => _driver.WaitById(StatusText).Text;

    public bool ContainsUserWithEmail(string email)
    {
        var grid = _driver.WaitById(UsersGrid).Raw.AsDataGridView();
        return grid.Rows.Any(row => row.Cells.Any(cell =>
            cell.Value?.ToString()?.Contains(email, StringComparison.OrdinalIgnoreCase) == true));
    }

    public int GetUserCount() => _driver.WaitById(UsersGrid).Raw.AsDataGridView().Rows.Length;

    public bool WaitForUserWithEmail(string email, int timeoutMs = 5000) =>
        Wait.Until(() => ContainsUserWithEmail(email), timeoutMs);

    public bool WaitForStatusContaining(string text, int timeoutMs = 5000) =>
        Wait.Until(() => GetStatus().Contains(text, StringComparison.OrdinalIgnoreCase), timeoutMs);
    
    public int CountUsersWithEmail(string email)
    {
        var grid = _driver.WaitById(UsersGrid).Raw.AsDataGridView();
        return grid.Rows.Count(row => row.Cells.Any(cell =>
            string.Equals(cell.Value?.ToString(), email, StringComparison.OrdinalIgnoreCase)));
    }
}
