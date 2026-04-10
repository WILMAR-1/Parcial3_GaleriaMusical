using Parcial3_GaleriaMusical.Drawables;
using Parcial3_GaleriaMusical.ViewModels;

namespace Parcial3_GaleriaMusical.Views;

public partial class MainPage : ContentPage
{
    private readonly MusicPlayerViewModel _viewModel;

    public MainPage()
    {
        InitializeComponent();

        _viewModel = new MusicPlayerViewModel();
        BindingContext = _viewModel;

        // Asignar el drawable al GraphicsView
        MusicVisualizer.Drawable = _viewModel.VisualizerDrawable;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Configurar MediaElement desde code-behind (patron recomendado)
        _viewModel.SetMediaElement(Player);
        _viewModel.SetGraphicsView(MusicVisualizer);
        _viewModel.StartProgressTimer(Dispatcher);

        await _viewModel.LoadSongsAsync();
    }
}
