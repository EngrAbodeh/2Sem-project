using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Models;

namespace SHOP.ViewModels;

public partial class CategoryViewModel() : PageViewModel(ApplicationPageNames.Category )
{
    
        private CategoryModel _categoryModel;
        // Reference to the main VM or a navigation service (injected)
        // This is needed if the CategoryViewModel itself handles navigation
        private readonly MainWindowViewModel _mainViewModel; // Or a dedicated INavigationService
        

        [ObservableProperty] private ObservableCollection<string> _categories;
    
       

        // Constructor
        public CategoryViewModel(MainWindowViewModel mainViewModel) : this()
        {
            
            _mainViewModel = mainViewModel;
            _categoryModel = new CategoryModel();
            Categories = new ObservableCollection<string> (_categoryModel.GetSampleCategories());

        }

        
        // --- Command for Navigation ---
        // This command will be triggered when the category card is clicked
        [RelayCommand]
        public void NavigateToProducts(string categoryName)
        {
            // Tell the MainWindowViewModel (or navigation service) to navigate
            // to the Products page, passing this category's ID.
             _mainViewModel.NavigateToProductsCommand.Execute(categoryName);
        }
        
        

        
    }
