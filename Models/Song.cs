using SQLite;

namespace Parcial3_GaleriaMusical.Models;

[Table("songs")]
public class Song
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Artist { get; set; } = string.Empty;

    [MaxLength(100)]
    public string FileName { get; set; } = string.Empty;

    public int DurationSeconds { get; set; }
}
