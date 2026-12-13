using TestApplication.E2E.Infrastructure;

namespace TestApplication.E2E.Pages;

public sealed class CreateUserDialogPage
{
    private readonly WpfDriver _driver;
    private const string FirstNameTextBox = "FirstNameTextBox";
    private const string LastNameTextBox = "LastNameTextBox";
    private const string EmailTextBox = "EmailTextBox";
    private const string RoleComboBox = "RoleComboBox";
    private const string ActiveCheckBox = "ActiveCheckBox";
    private const string ValidationText = "ValidationText";
    private const string SaveButton = "SaveButton";
    private const string CancelButton = "CancelButton";

    public CreateUserDialogPage(WpfDriver driver) => _driver = driver;

    public void FillForm(string firstName, string lastName, string email, string role = "User", bool active = true)
    {
        _driver.WaitById(FirstNameTextBox).Type(firstName);
        _driver.WaitById(LastNameTextBox).Type(lastName);
        _driver.WaitById(EmailTextBox).Type(email);
        _driver.WaitById(RoleComboBox).SelectComboBoxItem(role);
        _driver.WaitById(ActiveCheckBox).SetChecked(active);
    }

    public void ClickSave() => _driver.WaitById(SaveButton).Click();
    public void ClickCancel() => _driver.WaitById(CancelButton).Click();
    public string GetValidationMessage() => _driver.WaitById(ValidationText).Text;

        public string WaitForValidationMessage(int timeoutMs = 5000)
    {
        var message = "";
        Wait.Until(() => !string.IsNullOrWhiteSpace(message = GetValidationMessage()), timeoutMs);
        return message;
    }
}
