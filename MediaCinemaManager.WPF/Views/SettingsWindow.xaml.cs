// WPF/Views/SettingsWindow.xaml.cs
using MediaCinemaManager.WPF.ViewModels;
using System.Windows;

namespace MediaCinemaManager.WPF.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}