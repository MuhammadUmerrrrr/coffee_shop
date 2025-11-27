using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeeShop
{
    public class Order
    {
        public List<string> OrderedItems { get; set; }

        public Order()
        {
            OrderedItems = new List<string>();
        }

        public void AddItem(string item)
        {
            OrderedItems.Add(item);
        }

        public decimal CalculateTotal(Menu menu)
        {
            decimal total = 0.0m;
            foreach (var item in OrderedItems)
            {
                if (menu.Items.ContainsKey(item))
                {
                    total += menu.Items[item];
                }
            }
            return total;
        }
    }
}