// WPF/App.xaml.cs
using MediaCinemaManager.Core.FileWatching;
using MediaCinemaManager.Core.Repositories;
using MediaCinemaManager.Database.Context;
using MediaCinemaManager.Infrastructure.Interfaces;
using MediaCinemaManager.Infrastructure.Parsers;
using MediaCinemaManager.Shared.Interfaces;
using MediaCinemaManager.WPF.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace MediaCinemaManager.WPF;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // DbContext
        services.AddDbContext<MediaDbContext>(options =>
            options.UseSqlite("Data Source=media.db"));

        // Репозитории
        services.AddScoped<IVideoRepository, VideoRepository>();
        services.AddScoped<IAudioRepository, AudioRepository>();
        services.AddScoped<IPhotoRepository, PhotoRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<ITagRepository, TagRepository>();

        // Сервисы
        services.AddScoped<IMediaService, MediaService>();
        services.AddSingleton<IFileWatcherService, FileWatcherService>();

        // ViewModel
        services.AddTransient<MainViewModel>();

        var serviceProvider = services.BuildServiceProvider();

        // Получаем MainViewModel и передаём в MainWindow
        var mainViewModel = serviceProvider.GetRequiredService<MainViewModel>();

        var mainWindow = new MainWindow
        {
            DataContext = mainViewModel
        };

        mainWindow.Show();
    }
}