// WPF/ViewModels/MediaItemViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediaCinemaManager.Shared.Interfaces;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Media.Imaging;

namespace MediaCinemaManager.WPF.ViewModels;

public partial class MediaItemViewModel : ObservableObject
{
    private readonly IMediaService _mediaService;

    [ObservableProperty] private int _id;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _filePath = string.Empty;
    [ObservableProperty] private long _sizeBytes;
    [ObservableProperty] private DateTime _dateModified;
    [ObservableProperty] private string? _description;
    [ObservableProperty] private BitmapImage? _preview;
    [ObservableProperty] private string _typeDisplay = string.Empty;
    [ObservableProperty] private string _specificInfo = string.Empty;
    [ObservableProperty] private bool _isLaunchAvailable;
    [ObservableProperty] private bool _isPhoto;

    [ObservableProperty] private string _editableDescription = string.Empty;
    [ObservableProperty] private string _editableTagsText = string.Empty;
    [ObservableProperty] private bool _isEditing;

    public List<string> Tags { get; set; } = new();

    public MediaItemViewModel(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    [RelayCommand]
    private void Edit()
    {
        EditableDescription = Description ?? "";
        EditableTagsText = string.Join(", ", Tags);
        IsEditing = true;
    }

    [RelayCommand]
    private async Task Save()
    {
        var newTags = EditableTagsText
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrEmpty(t))
            .ToList();

        await _mediaService.UpdateMetadataAsync(Id, EditableDescription, newTags);

        Description = EditableDescription;
        Tags = newTags;
        IsEditing = false;
    }

    [RelayCommand]
    private void Cancel()
    {
        EditableDescription = Description ?? "";
        EditableTagsText = string.Join(", ", Tags);
        IsEditing = false;
    }

    [RelayCommand]
    private void OpenInExplorer()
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

    [RelayCommand]
    private void Launch()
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