
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using _1ceGra4peWPF.Models;
using _1ceGra4peWPF.Services;

namespace _1ceGra4peWPF;

public partial class SongPage : Page
{
    private readonly ApiClient api = new();
    private readonly Song song;

    private DispatcherTimer timer = new DispatcherTimer();

    private List<SongLine> songLines = new();
    private List<ChordEvent> songChords = new();

    private double durationSeconds = 0;
    private bool updatingSlider = false;
    private bool mediaReady = false;

    public SongPage() :
        this(new Song { Title = "Select a song" })
    {
    }

    public SongPage(Song selectedSong)
    {
        InitializeComponent();

        song = selectedSong;

        timer.Interval = TimeSpan.FromMilliseconds(100);
        timer.Tick += Timer_Tick;

        Loaded += SongPage_Loaded;
        Unloaded += SongPage_Unloaded;
    }

    private async void SongPage_Loaded(
        object sender, RoutedEventArgs e)
    {
        SongTitleTextBlock.Text = song.Title ?? "Untitled";
        ArtistTextBlock.Text =
            song.Artist?.Artistname ?? "Unknown artist";

        KeyTextBlock.Text =
            string.IsNullOrWhiteSpace(song.Songkey)
            ? "Not specified" : song.Songkey;

        CapoTextBlock.Text = song.Capo.ToString();

        try
        {
            var allLines = await api.GetSongLinesAsync();
            var allChords = await api.GetChordEventsAsync();

            songLines = allLines
                .Where(x => x.Songid?.Id == song.Id)
                .OrderBy(x => x.Starttime)
                .ToList();

            songChords = allChords
                .Where(x => x.Songid?.Id == song.Id)
                .OrderBy(x => x.Timeseconds)
                .ToList();

            LyricsItemsControl.ItemsSource = songLines;

            ChordsItemsControl.ItemsSource = songChords
                .Select(x => x.Chord)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            LoadAudio();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load song information:\n" + ex.Message);
        }
    }

    private void LoadAudio()
    {
        string audioPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Audio",
            song.Id + ".mp3");

        if (!File.Exists(audioPath))
        {
            MessageBox.Show(
                "Audio file not found:\n" + audioPath +
                "\n\nAdd an MP3 named " + song.Id + ".mp3 " +
                "to the Audio folder.");
            return;
        }

        AudioPlayer.Source = new Uri(audioPath);
    }

    private void AudioPlayer_MediaOpened(
        object sender, RoutedEventArgs e)
    {
        if (!AudioPlayer.NaturalDuration.HasTimeSpan)
            return;

        durationSeconds =
            AudioPlayer.NaturalDuration.TimeSpan.TotalSeconds;

        SeekBar.Maximum = durationSeconds;

        DurationTextBlock.Text =
            FormatTime(durationSeconds);

        mediaReady = true;

        timer.Start();
        AudioPlayer.Play();
    }

    private void PlayButton_Click(
        object sender, RoutedEventArgs e)
    {
        if (!mediaReady)
            return;

        AudioPlayer.Play();
        timer.Start();
    }

    private void PauseButton_Click(
        object sender, RoutedEventArgs e)
    {
        AudioPlayer.Pause();
        timer.Stop();
    }

    private void RestartButton_Click(
        object sender, RoutedEventArgs e)
    {
        if (!mediaReady)
            return;

        AudioPlayer.Position = TimeSpan.Zero;
        AudioPlayer.Play();
        timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (!mediaReady)
            return;

        double currentTime =
            AudioPlayer.Position.TotalSeconds;

        updatingSlider = true;
        SeekBar.Value = currentTime;
        updatingSlider = false;

        CurrentTimeTextBlock.Text =
            FormatTime(currentTime);

        UpdateChord(currentTime);
        UpdateLyrics(currentTime);
    }

    private void UpdateChord(double currentTime)
    {
        var currentChord = songChords
            .Where(x => x.Timeseconds <= currentTime)
            .LastOrDefault();

        CurrentChordTextBlock.Text =
            currentChord?.Chord ?? "—";
    }

    private void UpdateLyrics(double currentTime)
    {
        var currentLine = songLines
            .Where(x => x.Starttime <= currentTime)
            .LastOrDefault();

        CurrentLyricsTextBlock.Text =
            currentLine?.Lyrics ?? "♪";
    }

    private void SeekBar_Seek(
        object sender, RoutedEventArgs e)
    {
        if (!mediaReady || updatingSlider)
            return;

        AudioPlayer.Position =
            TimeSpan.FromSeconds(SeekBar.Value);

        UpdateChord(SeekBar.Value);
        UpdateLyrics(SeekBar.Value);
    }

    private void AudioPlayer_MediaEnded(
        object sender, RoutedEventArgs e)
    {
        timer.Stop();

        CurrentChordTextBlock.Text = "—";
        CurrentLyricsTextBlock.Text = "Song finished.";
    }

    private static string FormatTime(double seconds)
    {
        return TimeSpan.FromSeconds(
            Math.Max(0, seconds)).ToString(@"mm\:ss");
    }

    private void SongPage_Unloaded(
        object sender, RoutedEventArgs e)
    {
        timer.Stop();
        AudioPlayer.Stop();
        mediaReady = false;
    }

    private void Back_Click(
        object sender, RoutedEventArgs e)
    {
        timer.Stop();
        AudioPlayer.Stop();

        NavigationService?.Navigate(new SearchPage());
    }
}
