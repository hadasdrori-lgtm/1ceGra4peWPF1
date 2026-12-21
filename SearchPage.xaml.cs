using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using _1ceGra4peWPF.Models;
using _1ceGra4peWPF.Services;
namespace _1ceGra4peWPF;
public partial class SearchPage : Page
{
    private readonly ApiClient api = new(); private List<Song> allSongs = new();
    public SearchPage() { InitializeComponent(); Loaded += SearchPage_Loaded; }
    private async void SearchPage_Loaded(object sender, RoutedEventArgs e)
    {
        StatusTextBlock.Text = "Loading...";
        try { allSongs = await api.GetSongsAsync(); ShowSongs(allSongs); StatusTextBlock.Text = $"{allSongs.Count} song(s)"; }
        catch (Exception ex) { StatusTextBlock.Text = "API unavailable"; MessageBox.Show($"Could not load songs. Start the API at {ApiClient.BaseUrl}.\n\n{ex.Message}", "IceGrape connection", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
    private void ShowSongs(IEnumerable<Song> songs) => SongsItemsControl.ItemsSource = songs.ToList();
    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        var term = SearchTextBox.Text.Trim(); var matches = allSongs.Where(s => (s.Title?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) || (s.Artist?.Artistname?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
        ShowSongs(matches); StatusTextBlock.Text = $"{matches.Count} result(s)";
    }
    private void Song_Click(object sender, RoutedEventArgs e) { if ((sender as Button)?.Tag is Song song) NavigationService?.Navigate(new SongPage(song)); }
    private void Logout_Click(object sender, RoutedEventArgs e) => NavigationService?.Navigate(new LoginPage());
}
