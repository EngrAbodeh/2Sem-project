using System;
using System.Globalization;
using Avalonia.Data.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;
using SHOP.ViewModels.SubCategories;

namespace SHOP.ViewModels;

public partial class MainWindowViewModel: ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;
    
    private PageFactory _pageFactory;

    
    public NavigationBarViewModel NavigationBarVm { get; } // Public property
    
    
    

    public MainWindowViewModel(PageFactory pageFactory)
    {
        _pageFactory= pageFactory;
        CurrentPage = new HomePageViewModel(this);
        NavigationBarVm = new NavigationBarViewModel(this);

    }
    
    
    public void NavigateToCart() 
    {
        CurrentPage = new CartViewModel(this);
    }
    

    
    
    
    public void NavigateToProduct() 
    {
        CurrentPage = new ProductPageViewModel(this);
    }
    
    [RelayCommand]
    public void GoToHome() => CurrentPage =_pageFactory.GetPageViewModel(ApplicationPageNames.Home);
    
    [RelayCommand]
    public void NavigateToProducts(string category)
    {
        CurrentPage =_pageFactory.GetPageViewModel(ApplicationPageNames.Products);
    }
    
    public class IntToBoolConverter : IValueConverter
    {
        /// <summary>
        /// Converts an integer value to a boolean.
        /// Returns true if the integer is greater than 0, otherwise returns false.
        /// </summary>
        /// <param name="value">The integer value (e.g., CartItemCount).</param>
        /// <param name="targetType">The target property type (expected to be boolean).</param>
        /// <param name="parameter">Optional converter parameter (not used here).</param>
        /// <param name="culture">The culture to use (not used here).</param>
        /// <returns>True if value > 0, False otherwise.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // Check if the input value is an integer
            if (value is int count)
            {
                // Return true (visible) if count is greater than 0, otherwise false (hidden)
                return count > 0;
            }

            // Handle null or non-integer input - return false (hidden)
            return false;
        }

        /// <summary>
        /// ConvertBack is not needed for this one-way binding scenario.
        /// </summary>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // This converter is only used for one-way binding (ViewModel to View),
            // so converting back is not supported.
            throw new NotImplementedException("IntToBoolConverter is a one-way converter.");
        }
    }
}