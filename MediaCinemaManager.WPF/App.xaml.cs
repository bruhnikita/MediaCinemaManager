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

        // Регистрируем DbContext как Scoped через factory
        services.AddScoped<MediaDbContext>(sp =>
        {
            var currentSettings = settingsService.Load();
            MediaDbContext context;
            
            if ((currentSettings.DatabaseType == "Server" || currentSettings.DatabaseType == "PostgreSQL") 
                && !string.IsNullOrWhiteSpace(currentSettings.DatabaseConnection))
            {
                context = new MediaDbContext(currentSettings.DatabaseType, currentSettings.DatabaseConnection);
            }
            else
            {
                // По умолчанию используем локальную SQLite БД
                var dbPath = string.IsNullOrWhiteSpace(currentSettings.DatabaseConnection)
                    ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "media.db")
                    : currentSettings.DatabaseConnection;
                context = new MediaDbContext(dbPath);
            }
            
            return context;
        });

        // Выполняем миграции при первом создании контекста
        try
        {
            using var scope = services.BuildServiceProvider().CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<MediaDbContext>();
            dbContext.Database.Migrate();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ошибка подключения к базе данных:\n\n{ex.Message}\n\n" +
                "Проверьте настройки подключения в меню Настройки.\n" +
                "Приложение будет использовать локальную SQLite базу данных по умолчанию.",
                "Ошибка подключения к БД",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            
            // Fallback на SQLite - пересоздаем коллекцию сервисов
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "media.db");
            var newServices = new ServiceCollection();
            newServices.AddScoped<MediaDbContext>(_ => new MediaDbContext(dbPath));
            newServices.AddSingleton<PreviewGenerator>();
            newServices.AddSingleton<SettingsService>(settingsService);
            newServices.AddScoped<IVideoRepository, VideoRepository>();
            newServices.AddScoped<IAudioRepository, AudioRepository>();
            newServices.AddScoped<IPhotoRepository, PhotoRepository>();
            newServices.AddScoped<IApplicationRepository, ApplicationRepository>();
            newServices.AddScoped<ITagRepository, TagRepository>();
            newServices.AddScoped<IMediaService, MediaService>();
            newServices.AddSingleton<IFileWatcherService, FileWatcherService>();
            newServices.AddTransient<MainViewModel>();
            services = newServices;
            
            try
            {
                using var scope = services.BuildServiceProvider().CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<MediaDbContext>();
                dbContext.Database.Migrate();
            }
            catch (Exception fallbackEx)
            {
                MessageBox.Show(
                    $"Критическая ошибка: не удалось создать базу данных:\n\n{fallbackEx.Message}\n\n" +
                    "Приложение будет закрыто.",
                    "Критическая ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown();
                return;
            }
        }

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