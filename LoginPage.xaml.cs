using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using _1ceGra4peWPF.Services;
namespace _1ceGra4peWPF;
public partial class LoginPage : Page
{
    private readonly ApiClient api = new();
    public LoginPage() => InitializeComponent();
    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        var identifier = UsernameTextBox.Text.Trim(); var password = PasswordBox.Password;
        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password)) { MessageTextBlock.Text = "Please enter your username/email and password."; return; }
        LoginButton.IsEnabled = false; MessageTextBlock.Text = "Signing in...";
        try
        {
            var people = await api.GetPeopleAsync();
            var person = people.FirstOrDefault(p => (string.Equals(p.Name, identifier, StringComparison.OrdinalIgnoreCase) || string.Equals(p.Email, identifier, StringComparison.OrdinalIgnoreCase)) && p.Passw == password);
            if (person == null) { MessageTextBlock.Text = "Incorrect username/email or password."; return; }
            MessageTextBlock.Text = ""; NavigationService?.Navigate(new SearchPage());
        }
        catch (Exception ex) { MessageTextBlock.Text = "Could not connect to the API."; MessageBox.Show($"Start the API at {ApiClient.BaseUrl}.\n\n{ex.Message}", "IceGrape connection", MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally { LoginButton.IsEnabled = true; }
    }
    private void SignUpButton_Click(object sender, RoutedEventArgs e) => NavigationService?.Navigate(new SignUpPage());
}
