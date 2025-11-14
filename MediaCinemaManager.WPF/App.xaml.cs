// WPF/App.xaml.cs
using MediaCinemaManager.Core.FileWatching;
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Core.Services;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Infrastructure.PreviewGeneration;
using MediaCinemaManager.Shared.Interfaces;
using MediaCinemaManager.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Windows;

namespace MediaCinemaManager.WPF;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // Загружаем настройки
        var settingsService = new SettingsService();
        var settings = settingsService.Load();

        // Создаём и регистрируем DbContext в зависимости от типа БД
        MediaDbContext dbContext;
        if (settings.DatabaseType == "Server" && !string.IsNullOrWhiteSpace(settings.DatabaseConnection))
        {
            dbContext = new MediaDbContext("Server", settings.DatabaseConnection);
        }
        else
        {
            // По умолчанию используем локальную SQLite БД
            var dbPath = string.IsNullOrWhiteSpace(settings.DatabaseConnection)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "media.db")
                : settings.DatabaseConnection;
            dbContext = new MediaDbContext(dbPath);
        }

        dbContext.Database.Migrate();
        services.AddSingleton<MediaDbContext>(dbContext);

        // Остальные сервисы
        services.AddSingleton<PreviewGenerator>();
        services.AddSingleton<SettingsService>(settingsService);

        services.AddScoped<IVideoRepository, VideoRepository>();
        services.AddScoped<IAudioRepository, AudioRepository>();
        services.AddScoped<IPhotoRepository, PhotoRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IMediaService, MediaService>();
        services.AddSingleton<IFileWatcherService, FileWatcherService>();
        services.AddTransient<MainViewModel>();

        var serviceProvider = services.BuildServiceProvider();

        var mainViewModel = serviceProvider.GetRequiredService<MainViewModel>();
        var mainWindow = new MainWindow { DataContext = mainViewModel };
        mainWindow.Show();
    }
}