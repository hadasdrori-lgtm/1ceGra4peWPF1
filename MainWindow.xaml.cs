using System.Windows;
namespace _1ceGra4peWPF;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); MainFrame.Navigate(new LoginPage()); }
    private void Login_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new LoginPage());
    private void SignUp_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new SignUpPage());
    private void Search_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new SearchPage());
}
