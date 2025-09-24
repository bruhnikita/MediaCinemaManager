// WPF/App.xaml.cs
using MediaCinemaManager.Core.FileWatching;
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Core.Services;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Interfaces;
using MediaCinemaManager.WPF.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.IO;

namespace MediaCinemaManager.WPF;

public partial class App : Application
{
    private IServiceProvider _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // DbContext
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "media.db");
        services.AddDbContext<MediaDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        services.AddSingleton<PreviewGenerator>();

        // Репозитории
        services.AddScoped<IVideoRepository, VideoRepository>();
        services.AddScoped<IAudioRepository, AudioRepository>();
        services.AddScoped<IPhotoRepository, PhotoRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<ITagRepository, TagRepository>();

        // Сервисы
        services.AddSingleton<SettingsService>();
        services.AddScoped<IMediaService, MediaService>();
        services.AddSingleton<IFileWatcherService, FileWatcherService>();

        // ViewModel
        services.AddTransient<MainViewModel>();

        _serviceProvider = services.BuildServiceProvider();

        var mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();
        var mainWindow = new MainWindow { DataContext = mainViewModel };
        mainWindow.Show();
    }
}