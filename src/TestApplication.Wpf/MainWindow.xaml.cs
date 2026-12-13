using System.Collections.ObjectModel;
using System.Windows;
using TestApplication.Wpf.Models;
using TestApplication.Wpf.Services;

namespace TestApplication.Wpf;

public partial class MainWindow : Window
{
    private readonly ApiClient _api = new();
    private readonly ObservableCollection<User> _users = new();

    public MainWindow()
    {
        InitializeComponent();
        UsersGrid.ItemsSource = _users;
        Loaded += async (_, _) => await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        try
        {
            var users = await _api.GetUsersAsync();
            _users.Clear();
            foreach (var u in users) _users.Add(u);
            StatusText.Text = $"Loaded {users.Count} user(s).";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Load error: " + ex.Message;
        }
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e) =>
        await RefreshAsync();

    private async void AddUserButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new CreateUserDialog(_api) { Owner = this };
        if (dlg.ShowDialog() == true)
        {
            await RefreshAsync();
            StatusText.Text = "User created.";
        }
    }
}
