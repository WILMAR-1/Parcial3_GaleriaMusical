namespace Parcial3_GaleriaMusical.Drawables;

public class VisualizerDrawable : IDrawable
{
    public float Progress { get; set; }
    public float Volume { get; set; } = 0.5f;
    public string CurrentTitle { get; set; } = string.Empty;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        // Fondo
        canvas.FillColor = Color.FromArgb("#1A1A2E");
        canvas.FillRectangle(dirtyRect);

        // Decoracion con PathF
        var path = new PathF();
        path.MoveTo(0, dirtyRect.Height * 0.3f);
        path.CurveTo(
            dirtyRect.Width * 0.25f, dirtyRect.Height * 0.1f,
            dirtyRect.Width * 0.75f, dirtyRect.Height * 0.5f,
            dirtyRect.Width, dirtyRect.Height * 0.3f);
        canvas.StrokeColor = Color.FromArgb("#1DB954");
        canvas.StrokeSize = 2;
        canvas.DrawPath(path);

        // Indicador de volumen (3 circulos)
        float volumeRadius = 20 * Volume;
        float centerY = dirtyRect.Height * 0.45f;

        canvas.FillColor = Color.FromArgb("#1DB954");
        canvas.FillCircle(dirtyRect.Width * 0.25f, centerY, volumeRadius);

        canvas.FillColor = Color.FromArgb("#1ED760");
        canvas.FillCircle(dirtyRect.Width * 0.5f, centerY, volumeRadius * 0.7f);

        canvas.FillColor = Color.FromArgb("#1DB954");
        canvas.FillCircle(dirtyRect.Width * 0.75f, centerY, volumeRadius * 0.5f);

        // Titulo de cancion actual
        if (!string.IsNullOrEmpty(CurrentTitle))
        {
            canvas.FontColor = Colors.White;
            canvas.FontSize = 14;
            canvas.DrawString(CurrentTitle, 10, dirtyRect.Height * 0.65f,
                dirtyRect.Width - 20, 20, HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        // Barra de progreso
        float barY = dirtyRect.Height - 12;
        float barHeight = 8;

        // Fondo de barra
        canvas.FillColor = Color.FromArgb("#404040");
        canvas.FillRoundedRectangle(10, barY, dirtyRect.Width - 20, barHeight, 4);

        // Progreso
        float progressWidth = (dirtyRect.Width - 20) * Progress;
        if (progressWidth > 0)
        {
            canvas.FillColor = Color.FromArgb("#1DB954");
            canvas.FillRoundedRectangle(10, barY, progressWidth, barHeight, 4);
        }
    }
}
