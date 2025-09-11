using System.Text.RegularExpressions;
using CoffeeRoast.Models;

namespace Dream_Team.Components.Services;

public class CartService
{
    public List<CartItem> Items { get; set; } = new List<CartItem>();
    
    public event Action? OnChange;

    public CartService()
    {
        
    }
    
    public void AddItem(CartItem item)
    {
        var existingItem = Items.FirstOrDefault(x => x.Id == item.Id);
        if (existingItem != null)
        {
            existingItem.Quantity += item.Quantity;
        }
        else
        {
            Items.Add(item);
        }
        NotifyStateChanged();
    }
    
    public void RemoveItem(int id)
    {
        var item = Items.FirstOrDefault(x => x.Id == id);
        if (item != null)
        {
            Items.Remove(item);
            NotifyStateChanged();
        }
    }
    
    public void UpdateQuantity(int id, int quantity)
    {
        var item = Items.FirstOrDefault(x => x.Id == id);
        if (item != null)
        {
            item.Quantity = quantity;
            if (item.Quantity <= 0)
            {
                RemoveItem(id);
            }
            else
            {
                NotifyStateChanged();
            }
        }
    }
    
    public decimal GetTotal()
    {
        return Items.Sum(x => x.Price * x.Quantity);
    }
    
    public int GetItemsCount()
    {
        return Items.Sum(x => x.Quantity);
    }
    
    public void ClearCart()
    {
        Items.Clear();
        NotifyStateChanged();
    }
    
    private void NotifyStateChanged() => OnChange?.Invoke();
}