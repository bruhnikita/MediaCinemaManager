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
        // The selector may receive either the full MainViewModel (when Content is bound to the VM)
        // or a ViewMode value (when Content is bound to CurrentViewMode). In the latter case
        // the container's DataContext will still be the MainViewModel, so we can resolve it.
        if (item is MediaCinemaManager.WPF.ViewModels.MainViewModel vm)
        {
            return vm.CurrentViewMode switch
            {
                ViewMode.List => ListTemplate,
                ViewMode.Grid => GridTemplate,
                _ => GridTemplate
            };
        }

        if (item is ViewMode mode)
        {
            // Try to obtain the view model from the container's DataContext
            if (container is FrameworkElement fe && fe.DataContext is MediaCinemaManager.WPF.ViewModels.MainViewModel vm2)
            {
                return mode switch
                {
                    ViewMode.List => ListTemplate,
                    ViewMode.Grid => GridTemplate,
                    _ => GridTemplate
                };
            }

            // Fall back to choosing template by mode alone
            return mode == ViewMode.List ? ListTemplate : GridTemplate;
        }

        return base.SelectTemplate(item, container);
    }
}