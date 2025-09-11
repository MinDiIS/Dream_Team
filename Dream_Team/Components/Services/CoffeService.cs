using CoffeeRoast.Models;
using System.Linq;

namespace Dream_Team.Components.Services;

public class CoffeService
{
    private List<Coffee> _coffees = new()
    {
        new Coffee { Id = 1, Variety ="Арабика", Name = "Арабика Бразилия", Description = "Насыщенный вкус с шоколадными нотками", Price = 899, OldPrice = 1099, Rating = 4, ReviewsCount = 156, ImageUrl = "https://via.placeholder.com/200x200?text=Арабика", InStock = true },
        new Coffee { Id = 2, Variety ="Арабика", Name = "Арабика Вьетнам", Description = "Крепкий кофе с горьковатым послевкусием", Price = 699, OldPrice = 899, Rating = 5, ReviewsCount = 89, ImageUrl = "https://via.placeholder.com/200x200?text=Робуста", InStock = true },
        new Coffee { Id = 3, Variety ="Эфиопия", Name = "Эфиопия Иргачефф", Description = "Цветочный аромат с фруктовыми нотами", Price = 1299, Rating = 4, ReviewsCount = 67, ImageUrl = "https://via.placeholder.com/200x200?text=Эфиопия", InStock = true },
        new Coffee { Id = 4, Variety ="Эфиопия", Name = "Эфиопия Супремо", Description = "Сбалансированный вкус с ореховыми тонами", Price = 949, OldPrice = 1199, Rating = 3, ReviewsCount = 234, ImageUrl = "https://via.placeholder.com/200x200?text=Колумбия", InStock = false },
        new Coffee { Id = 5, Variety ="Робуста", Name = "Робуста AA", Description = "Яркий вкус с ягодными акцентами", Price = 1599, Rating = 5, ReviewsCount = 45, ImageUrl = "https://via.placeholder.com/200x200?text=Кения", InStock = true },
        new Coffee { Id = 6, Variety ="Робуста", Name = "Робуста Антьгуа", Description = "Пряный кофе с дымными нотами", Price = 799, OldPrice = 999, Rating = 4, ReviewsCount = 178, ImageUrl = "https://via.placeholder.com/200x200?text=Гватемала", InStock = true }
    };

    public List<Coffee> GetCoffees(string? search/*bool? inStock*/)
    {
      
        if (string.IsNullOrEmpty(search))
            return _coffees;
    
        search = search.ToLower();
      
        return _coffees.Where(n => ContainsFuzzy(n.Name.ToLower(), search))
            .OrderByDescending(n => GetMatchScore(n.Name.ToLower(), search))
            .ToList();;
    }
    private bool ContainsFuzzy(string source, string search)
    {
        return source.Contains(search) || 
               search.Length > 2 && source.Intersect(search).Count() >= search.Length / 2;
    }

    private int GetMatchScore(string source, string search)
    {
        int score = 0;
        if (source == search) return 100;
    
        if (source.StartsWith(search)) score += 30;
    
        if (source.Contains(search)) score += 20;
    
        int commonChars = source.Intersect(search).Count();
        score += commonChars * 2;
    
        return score;
    }
    
    public void UpdateQuantity(int coffeeId, int quantity)
    {
        var coffee = _coffees.FirstOrDefault(c => c.Id == coffeeId);
        if (coffee != null)
        {
            coffee.Quantity = quantity;
        }
    }
}