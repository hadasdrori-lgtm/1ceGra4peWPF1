using System;
using System.Windows;
using System.Windows.Controls;
using _1ceGra4peWPF.Models;
using _1ceGra4peWPF.Services;
namespace _1ceGra4peWPF;
public partial class SignUpPage : Page
{
    private readonly ApiClient api = new();
    public SignUpPage() => InitializeComponent();
    private void LoginLink_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e) => NavigationService?.Navigate(new LoginPage());
    private async void SignUpButton_Click(object sender, RoutedEventArgs e)
    {
        var name = NameTextBox.Text.Trim(); var email = EmailTextBox.Text.Trim(); var password = PasswordBox.Password;
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) { MessageBox.Show("Please fill in all fields."); return; }
        if (!email.Contains('@') || !email.Contains('.')) { MessageBox.Show("Please enter a valid email address."); return; }
        if (password.Length < 6) { MessageBox.Show("Your password must contain at least 6 characters."); return; }
        if (password != ConfirmPasswordBox.Password) { MessageBox.Show("The passwords do not match."); return; }
        var button = sender as Button; if (button != null) button.IsEnabled = false;
        try
        {
            var people = await api.GetPeopleAsync();
            if (people.Exists(p => string.Equals(p.Email, email, StringComparison.OrdinalIgnoreCase))) { MessageBox.Show("An account with this email already exists."); return; }
            if (await api.RegisterAsync(new Person { Name = name, Email = email, Passw = password }))
            { MessageBox.Show("Account created. You can now log in.", "Welcome to IceGrape"); NavigationService?.Navigate(new LoginPage()); }
            else MessageBox.Show("The API did not confirm account creation.");
        }
        catch (Exception ex) { MessageBox.Show($"Could not create your account. Check that the API is running.\n\n{ex.Message}", "Registration error", MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally { if (button != null) button.IsEnabled = true; }
    }
}
