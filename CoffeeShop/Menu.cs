using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeeShop
{
    public class Menu
    {
        public Dictionary<string, decimal> Items { get; set; }

        public Menu()
        {
            Items = new Dictionary<string, decimal>
            {
                { "Coffee", 5.00m },     
                { "Sandwich", 4.50m }    
            };
        }

        public void UpdateItemPrice(string item, decimal newPrice)
        {
            if (Items.ContainsKey(item))
            {
                Items[item] = newPrice;
            }
        }
    }
}