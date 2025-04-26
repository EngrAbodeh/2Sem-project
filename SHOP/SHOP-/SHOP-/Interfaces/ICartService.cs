using System.ComponentModel;

namespace SHOP.Interfaces;

public interface ICartService : INotifyPropertyChanged
{
    int ItemCount { get; } // Read-only property for the count
    // Add other methods like AddItem(product), RemoveItem(product), ClearCart() etc.
}