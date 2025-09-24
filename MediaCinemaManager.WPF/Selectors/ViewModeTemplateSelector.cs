// WPF/Selectors/ViewModeTemplateSelector.cs
using MediaCinemaManager.Shared.Enums;
using MediaCinemaManager.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MediaCinemaManager.WPF.Selectors;

public class ViewModeTemplateSelector : DataTemplateSelector
{
    public DataTemplate? ListTemplate { get; set; }
    public DataTemplate? GridTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object item, DependencyObject container)
    {
        if (item is MainViewModel vm)
        {
            return vm.CurrentViewMode switch
            {
                ViewMode.List => ListTemplate,
                ViewMode.Grid => GridTemplate,
                _ => GridTemplate
            };
        }

        return base.SelectTemplate(item, container);
    }
}