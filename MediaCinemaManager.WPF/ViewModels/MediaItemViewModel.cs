// WPF/ViewModels/MediaItemViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using MediaCinemaManager.Shared.Models.Base;
using System.Diagnostics;
using System.Windows.Media.Imaging;

namespace MediaCinemaManager.WPF.ViewModels;

public partial class MediaItemViewModel : ObservableObject
{
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _filePath = string.Empty;
    [ObservableProperty] private long _sizeBytes;
    [ObservableProperty] private DateTime _dateModified;
    [ObservableProperty] private string? _description;
    [ObservableProperty] private BitmapImage? _preview;
    [ObservableProperty] private string _typeDisplay = string.Empty;
    [ObservableProperty] private string _specificInfo = string.Empty; // Длительность, разрешение и т.д.

    public List<string> Tags { get; set; } = new();

    public void OpenInExplorer()
    {
        try
        {
            Process.Start("explorer.exe", $"/select,\"{FilePath}\"");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка открытия в проводнике: {ex.Message}");
        }
    }

    public void Launch()
    {
        try
        {
            Process.Start(new ProcessStartInfo(FilePath) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка запуска файла: {ex.Message}");
        }
    }
}