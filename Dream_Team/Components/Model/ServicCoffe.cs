namespace CoffeeRoast.Models;
using System;
using System.Collections.Generic;
using System.Linq;

public class CartItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string ImageClass { get; set; }
}