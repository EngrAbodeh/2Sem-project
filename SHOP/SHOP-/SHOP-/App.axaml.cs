using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SHOP;
using SHOP.Data;
using SHOP.Factories;

using SHOP.ViewModels;
using SHOP.ViewModels.SubCategories;
using SHOP.Views;

namespace SHOP_;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        
        var collection = new ServiceCollection();
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<HomePageViewModel>();
        collection.AddSingleton<ProductsPageViewModel>();
        collection.AddSingleton<ProductPageViewModel>();
        collection.AddSingleton<NavigationBarViewModel>();
        collection.AddSingleton<CategoryViewModel>();
        
        
        
        
        
        collection.AddSingleton<PageFactory>();

        collection.AddSingleton<Func<ApplicationPageNames, PageViewModel>>(x => name => name switch
        {
            ApplicationPageNames.Home=> x.GetRequiredService<HomePageViewModel>(),
            ApplicationPageNames.Products => new ProductsPageViewModel("Monitor", 
                x.GetRequiredService<MainWindowViewModel>()),
            ApplicationPageNames.Product => x.GetRequiredService<ProductPageViewModel>(),
           
            _ => throw new InvalidCastException(),
        });
        
        var services = collection .BuildServiceProvider();
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindowView
            {
                DataContext = services.GetRequiredService<MainWindowViewModel>()
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainWindowView()
            {
                DataContext = services.GetRequiredService<MainWindowViewModel>()
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}
