using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeeShop
{
    public class PaymentProcessor
    {
        public bool ProcessPayment(decimal amount)
        {
            if (amount <= 0)
                return false;  
            return true;
        }
    }
}
