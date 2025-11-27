using System;

namespace CoffeeShop
{
    class Program
    {
        static void Main(string[] args)
        {
            var menu = new Menu();
            var order = new Order();
            var paymentProcessor = new PaymentProcessor();

            Console.WriteLine("Welcome to the Coffee Shop!");
            bool isOrdering = true;

            while (isOrdering)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Coffee - $5.00");
                Console.WriteLine("2. Sandwich - $4.50");
                Console.WriteLine("Enter the number of the item you would like to order, or type 'done' to finish:");

                string input = Console.ReadLine();

                if (input.ToLower() == "done")
                {
                    isOrdering = false;
                }
                else
                {
                    switch (input)
                    {
                        case "1":
                            order.AddItem("Coffee");
                            Console.WriteLine("Added Coffee to your order.");
                            break;
                        case "2":
                            order.AddItem("Sandwich");
                            Console.WriteLine("Added Sandwich to your order.");
                            break;
                        default:
                            Console.WriteLine("Invalid input. Please enter 1 for Coffee or 2 for Sandwich.");
                            break;
                    }
                }
            }

            decimal total = order.CalculateTotal(menu);
            Console.WriteLine($"\nYour total is: ${total}");

            Console.WriteLine("\nPlease enter payment amount:");
            decimal paymentAmount = decimal.Parse(Console.ReadLine());

            if (paymentProcessor.ProcessPayment(paymentAmount))
            {
                if (paymentAmount >= total)
                {
                    decimal change = paymentAmount - total;
                    Console.WriteLine($"Payment successful! Your change is: ${change}");
                }
                else
                {
                    Console.WriteLine("Insufficient payment. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("Payment failed. Please try again.");
            }

            Console.WriteLine("Thank you for visiting the Coffee Shop!");
        }
    }
}
