using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SHOP.ViewModels
{
    public partial class BasketViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool searchVisible;

        public ObservableCollection<BasketItem> BasketItems { get; set; } = new();

        public decimal TotalPrice => ComputeTotalPrice();

        public IRelayCommand ToggleSearchVisibilityCommand { get; }
        public IRelayCommand CheckoutCommand { get; }
        public IRelayCommand ContinueShoppingCommand { get; }
        public IRelayCommand<BasketItem> RemoveItemCommand { get; }
        public IRelayCommand BasketButtonRedirectCommand { get; }
     

        public BasketViewModel()
        {
            ToggleSearchVisibilityCommand = new RelayCommand(ToggleSearchVisibility);
            CheckoutCommand = new RelayCommand(Checkout);
            ContinueShoppingCommand = new RelayCommand(ContinueShopping);
            RemoveItemCommand = new RelayCommand<BasketItem>(RemoveItem);
            BasketButtonRedirectCommand = new RelayCommand(BasketButtonRedirect);
            BasketItems = new ObservableCollection<BasketItem>
            {
                new BasketItem { ProductName = "Laptop", Price = 1200.99m, Quantity = 1 },
                new BasketItem { ProductName = "Mouse", Price = 25.50m, Quantity = 2 }
            };
        }

        private void ToggleSearchVisibility() => SearchVisible = !SearchVisible;

        private void Checkout() { /* Implement Checkout Logic for future developing of the system to be able to check out */ }

        private void ContinueShopping() { /* Implement Continue Shopping Logic */ }

        private void RemoveItem(BasketItem item)
        {
            if (item != null) BasketItems.Remove(item);
            
        }

        private decimal ComputeTotalPrice()
        {
            decimal total = 0;
            foreach (var item in BasketItems)
            {
                total += item.Price * item.Quantity;
            }
            return total;
        }
        private void BasketButtonRedirect()
        {
            var basketWindow = new BasketGUI();
            basketWindow.Show();
            
        
        }
    }

    public class BasketItem : ObservableObject
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }

        private int quantity;
        public int Quantity
        {
            get => quantity;
            set => SetProperty(ref quantity, value);
        }
    }
}