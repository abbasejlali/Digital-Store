using System;
using SubApp;

namespace AppMain
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("please import Quantity Producs :");
            int Number = Convert.ToInt32(Console.ReadLine());
            Product[] Products = new Product[Number];
            double TotlalProducts = 0;

            for (int i = 0; i < Number; i++)
            {
                Console.WriteLine("please import Name Product :");
                string Name = Console.ReadLine();

                Console.WriteLine("please import Price Product :");
                int Price = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("please import Quantity Product :");
                int Quantity = Convert.ToInt32(Console.ReadLine());

                Product p = new Product(Name, Price, Quantity);
                Products[i] = p;
            }

            Console.WriteLine("**********************************************");
            double mostExpensive = Products[0].Price;

            foreach (Product p in Products)
            {
                TotlalProducts += p.Price * p.Quantity;

                Console.WriteLine(p.Name + " " + p.Price + " " + p.Quantity + " ");

                if (p.Price > mostExpensive)
                {
                    mostExpensive = p.Price;
                }
            }

            Console.WriteLine("MostExpensive" + " " + mostExpensive);
            Console.WriteLine("TotlalProducts" + " " + TotlalProducts);
        }
    }
}
