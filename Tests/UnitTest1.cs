using NUnit.Framework;
using CoffeeShop;
using System;

namespace Tests
{
    public class OrderTests
    {
        private Menu _menu;
        private Order _order;

        [SetUp]
        public void Setup()
        {
            _menu = new Menu();
            _order = new Order();
        }

        [Test]
        public void CalculateTotal_OneCoffee_ReturnsCorrectAmount()
        {
            _order.AddItem("Coffee");
            decimal total = _order.CalculateTotal(_menu);
            Assert.AreEqual(5.00m, total, "The total for one coffee should be 5.00");
        }

       [Test]
        public void CalculateTotal_OneSandwich_ReturnsCorrectAmount()
        {
            _order.AddItem("Sandwich");
            decimal total = _order.CalculateTotal(_menu);
            Assert.AreEqual(4.50m, total, "The total for one sandwich should be 4.50");
        }

        [Test]
        public void CalculateTotal_CoffeeAndSandwich_ReturnsCorrectAmount()
        {
            _order.AddItem("Coffee");
            _order.AddItem("Sandwich");
            decimal total = _order.CalculateTotal(_menu);
            Assert.AreEqual(9.50m, total, "The total for one coffee and one sandwich should be 9.50");
        }

        [Test]
        public void CalculateTotal_InvalidItem_ReturnsZero()
        {
            _order.AddItem("InvalidItem");
            decimal total = _order.CalculateTotal(_menu);
            Assert.AreEqual(0.00m, total, "The total should be 0 if an invalid item is added");
        }

        [Test]
        public void CalculateTotal_EmptyOrder_ReturnsZero()
        {
            decimal total = _order.CalculateTotal(_menu);
            Assert.AreEqual(0.00m, total, "The total should be 0 if no items are added to the order");
        }

        [Test]
        public void CalculateTotal_AfterMenuUpdate_ReturnsCorrectAmount()
        {
            _menu.UpdateItemPrice("Coffee", 6.00m);

            _order.AddItem("Coffee");
            decimal total = _order.CalculateTotal(_menu);
            Assert.AreEqual(6.00m, total, "The total should reflect the updated price of coffee (6.00)");
        }
    }
}
