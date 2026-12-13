using System.Windows;
using System.Windows.Controls;
using TestApplication.Wpf.Models;
using TestApplication.Wpf.Services;

namespace TestApplication.Wpf;

public partial class CreateUserDialog : Window
{
    private readonly ApiClient _api;

    public CreateUserDialog(ApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        ValidationText.Text = "";
        SaveButton.IsEnabled = false;
        try
        {
            var role = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "User";
            var req = new CreateUserRequest(
                FirstNameTextBox.Text.Trim(), LastNameTextBox.Text.Trim(),
                EmailTextBox.Text.Trim(), role, ActiveCheckBox.IsChecked == true);

            var (ok, error) = await _api.CreateUserAsync(req);
            if (ok)
            {
                DialogResult = true;
                Close();
                return;
            }
            ValidationText.Text = error ?? "Unknown error.";
        }
        catch (Exception ex)
        {
            ValidationText.Text = "Request failed: " + ex.Message;
        }
        finally
        {
            SaveButton.IsEnabled = true;
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
