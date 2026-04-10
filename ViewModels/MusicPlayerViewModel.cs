using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Maui.Views;
using Parcial3_GaleriaMusical.Drawables;
using Parcial3_GaleriaMusical.Models;
using Parcial3_GaleriaMusical.Services;

namespace Parcial3_GaleriaMusical.ViewModels;

public class MusicPlayerViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _databaseService;
    private MediaElement? _mediaElement;
    private IDispatcherTimer? _progressTimer;

    public ObservableCollection<Song> Songs { get; set; } = [];

    private Song? _currentSong;
    public Song? CurrentSong
    {
        get => _currentSong;
        set
        {
            if (_currentSong != value)
            {
                _currentSong = value;
                OnPropertyChanged();
                if (value != null)
                    PlaySelectedSong(value);
            }
        }
    }

    private bool _isPlaying;
    public bool IsPlaying
    {
        get => _isPlaying;
        set { _isPlaying = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlayPauseIcon)); }
    }

    public string PlayPauseIcon => IsPlaying ? "⏸" : "▶";

    private string _statusText = "Selecciona una cancion";
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    private VisualizerDrawable? _visualizerDrawable;
    public VisualizerDrawable? VisualizerDrawable
    {
        get => _visualizerDrawable;
        set { _visualizerDrawable = value; OnPropertyChanged(); }
    }

    private GraphicsView? _graphicsView;

    private bool _isDarkTheme;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set { _isDarkTheme = value; OnPropertyChanged(); OnPropertyChanged(nameof(ThemeIcon)); }
    }

    public string ThemeIcon => IsDarkTheme ? "☀️" : "🌙";

    public ICommand PlayPauseCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand NextCommand { get; }
    public ICommand DeleteSongCommand { get; }
    public ICommand ToggleThemeCommand { get; }

    public MusicPlayerViewModel()
    {
        _databaseService = new DatabaseService();
        VisualizerDrawable = new VisualizerDrawable();

        _isDarkTheme = Application.Current?.RequestedTheme == AppTheme.Dark;

        PlayPauseCommand = new Command(OnPlayPause);
        StopCommand = new Command(OnStop);
        NextCommand = new Command(OnNext);
        DeleteSongCommand = new Command<Song>(async (song) => await OnDeleteSong(song));
        ToggleThemeCommand = new Command(OnToggleTheme);
    }

    public void SetMediaElement(MediaElement mediaElement)
    {
        _mediaElement = mediaElement;
        _mediaElement.MediaEnded += OnMediaEnded;
    }

    public void SetGraphicsView(GraphicsView graphicsView)
    {
        _graphicsView = graphicsView;
    }

    public void StartProgressTimer(IDispatcher dispatcher)
    {
        _progressTimer = dispatcher.CreateTimer();
        _progressTimer.Interval = TimeSpan.FromMilliseconds(500);
        _progressTimer.Tick += (s, e) => UpdateProgress();
        _progressTimer.Start();
    }

    public async Task LoadSongsAsync()
    {
        var songs = await _databaseService.GetSongsAsync();

        if (songs.Count == 0)
        {
            var defaultSongs = new List<Song>
            {
                new() { Title = "Melodia Electronica", Artist = "DJ Synth", FileName = "song1.mp3", DurationSeconds = 180 },
                new() { Title = "Rock Clasico", Artist = "The Guitars", FileName = "song2.mp3", DurationSeconds = 210 },
                new() { Title = "Jazz Nocturno", Artist = "Smooth Trio", FileName = "song3.mp3", DurationSeconds = 195 }
            };

            foreach (var song in defaultSongs)
                await _databaseService.SaveSongAsync(song);

            songs = await _databaseService.GetSongsAsync();
        }

        Songs.Clear();
        foreach (var song in songs)
            Songs.Add(song);
    }

    private void PlaySelectedSong(Song song)
    {
        if (_mediaElement == null) return;

        _mediaElement.Source = MediaSource.FromResource(song.FileName);
        _mediaElement.Play();
        IsPlaying = true;
        StatusText = $"Reproduciendo: {song.Title} - {song.Artist}";

        if (VisualizerDrawable != null)
        {
            VisualizerDrawable.CurrentTitle = $"{song.Title} - {song.Artist}";
            VisualizerDrawable.Progress = 0;
            _graphicsView?.Invalidate();
        }
    }

    private void OnPlayPause()
    {
        if (_mediaElement == null) return;

        if (IsPlaying)
        {
            _mediaElement.Pause();
            IsPlaying = false;
            StatusText = "Pausado";
        }
        else
        {
            if (CurrentSong == null && Songs.Count > 0)
                CurrentSong = Songs[0];
            else
            {
                _mediaElement.Play();
                IsPlaying = true;
                StatusText = $"Reproduciendo: {CurrentSong?.Title} - {CurrentSong?.Artist}";
            }
        }
    }

    private void OnStop()
    {
        if (_mediaElement == null) return;

        _mediaElement.Stop();
        IsPlaying = false;
        StatusText = "Detenido";

        if (VisualizerDrawable != null)
        {
            VisualizerDrawable.Progress = 0;
            _graphicsView?.Invalidate();
        }
    }

    private void OnNext()
    {
        if (Songs.Count == 0) return;

        int currentIndex = CurrentSong != null ? Songs.IndexOf(CurrentSong) : -1;
        int nextIndex = (currentIndex + 1) % Songs.Count;

        _currentSong = null;
        OnPropertyChanged(nameof(CurrentSong));
        CurrentSong = Songs[nextIndex];
    }

    public void OnMediaEnded(object? sender, EventArgs e)
    {
        OnNext();
    }

    private async Task OnDeleteSong(Song? song)
    {
        if (song == null) return;

        if (CurrentSong?.Id == song.Id)
            OnStop();

        await _databaseService.DeleteSongAsync(song);
        Songs.Remove(song);
    }

    private void UpdateProgress()
    {
        if (_mediaElement == null || VisualizerDrawable == null || !IsPlaying) return;

        var duration = _mediaElement.Duration;
        var position = _mediaElement.Position;

        if (duration.TotalSeconds > 0)
        {
            VisualizerDrawable.Progress = (float)(position.TotalSeconds / duration.TotalSeconds);
            VisualizerDrawable.Volume = IsPlaying ? 0.8f : 0.2f;
            _graphicsView?.Invalidate();
        }
    }

    private void OnToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        if (Application.Current != null)
            Application.Current.UserAppTheme = IsDarkTheme ? AppTheme.Dark : AppTheme.Light;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
