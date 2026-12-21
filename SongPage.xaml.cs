using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using _1ceGra4peWPF.Models;
using _1ceGra4peWPF.Services;
namespace _1ceGra4peWPF;
public partial class SongPage : Page
{
    private readonly ApiClient api = new(); private readonly Song song;
    public SongPage() : this(new Song { Title = "Select a song from search" }) { }
    public SongPage(Song selectedSong) { InitializeComponent(); song = selectedSong; Loaded += SongPage_Loaded; }
    private async void SongPage_Loaded(object sender, RoutedEventArgs e)
    {
        SongTitleTextBlock.Text = song.Title ?? "Untitled"; ArtistTextBlock.Text = song.Artist?.Artistname ?? "Unknown artist";
        KeyTextBlock.Text = string.IsNullOrWhiteSpace(song.Songkey) ? "Not specified" : song.Songkey; CapoTextBlock.Text = song.Capo.ToString();
        try
        {
            var lines = await api.GetSongLinesAsync(); var chords = await api.GetChordEventsAsync();
            var selectedLines = lines.Where(x => x.Songid?.Id == song.Id).OrderBy(x => x.Linenumber).ToList();
            var selectedChords = chords.Where(x => x.Songid?.Id == song.Id).Select(x => x.Chord).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (selectedLines.Count == 0) selectedLines.Add(new SongLine { Lyrics = "No lyrics have been added for this song yet." });
            LyricsItemsControl.ItemsSource = selectedLines; ChordsItemsControl.ItemsSource = selectedChords;
        }
        catch (Exception ex) { MessageBox.Show($"Could not load lyrics and chords.\n\n{ex.Message}", "IceGrape connection", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
    private void Back_Click(object sender, RoutedEventArgs e) => NavigationService?.Navigate(new SearchPage());
}
