using MAS_32_Laskowski_Michał_s27642.Models;

namespace MAS_32_Laskowski_Michał_s27642
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();
                //Data(context);
                //Console.WriteLine(context.Users.FirstOrDefault().Orders.FirstOrDefault().Status);
                Application.Run(new OrderForm(context));
            }
        }
        public static void Data(AppDbContext context)
        {
            var user1 = User.Register(
            "michaljarek@gmail.com",
            "Michal",
            "Jarek",
            false,
            "12345678901",
            UserType.Employee,
            Permission.Manager
            );
            var user2 = User.Register(
                "jan.kowalski@example.com",
                "Jan",
                "Kowalski",
                false,
                "98765432109",
                UserType.Employee,
                Permission.Employee
                );
            var order1 = new Order
            {
                OrderDate = DateTime.Now,
                Status = OrderStatus.Registered,
                User = user1
            };
            var order2 = new Order
            {
                OrderDate = DateTime.Now,
                Status = OrderStatus.Registered,
                User = user1
            };
            var order3 = new Order
            {
                OrderDate = DateTime.Now,
                Status = OrderStatus.Registered,
                User = user1
            };
            var order4 = new Order
            {
                OrderDate = DateTime.Now,
                Status = OrderStatus.Registered,
                User = user2
            };
            var order5 = new Order
            {
                OrderDate = DateTime.Now,
                Status = OrderStatus.Registered,
                User = user2
            };
            var product1 = new Card
            {
                Name = "Pikachu",
                Quantity = 10,
                Price = 1.25f,
                Series = "Scarlet",
                ReleaseDate = DateTime.Now.AddYears(-3),
                CardNumber = "15433",
            };
            var product2 = new Card
            {
                Name = "Sparky",
                Quantity = 8,
                Price = 1.2f,
                Series = "Scarlet",
                ReleaseDate = DateTime.Now.AddYears(-3),
                CardNumber = "18833",
            };
            var productOrder1 = new ProductOrder
            {
                Product = product1,
                Order = order1,
                Quantity = 15,
            };
            var productOrder2 = new ProductOrder
            {
                Product = product2,
                Order = order1,
                Quantity = 15,
            };
            var productOrder3 = new ProductOrder
            {
                Product = product1,
                Order = order2,
                Quantity = 10,
            };
            var productOrder4 = new ProductOrder
            {
                Product = product2,
                Order = order2,
                Quantity = 5
            };

            var productOrder5 = new ProductOrder
            {
                Product = product1,
                Order = order3,
                Quantity = 3
            };

            var productOrder6 = new ProductOrder
            {
                Product = product2,
                Order = order4,
                Quantity = 7
            };

            var productOrder7 = new ProductOrder
            {
                Product = product1,
                Order = order5,
                Quantity = 6
            };

            var productOrder8 = new ProductOrder
            {
                Product = product2,
                Order = order5,
                Quantity = 4
            };
            context.Users.AddRange(user1, user2);
            context.Cards.AddRange(product1, product2);
            context.Orders.AddRange(order1, order2, order3, order4, order5);
            context.ProductOrders.AddRange(
                productOrder1, productOrder2, productOrder3,
                productOrder4, productOrder5, productOrder6,
                productOrder7, productOrder8
            );
            context.SaveChanges();
        }
    }
}