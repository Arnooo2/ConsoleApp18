using System;
using System.Linq;

namespace ConsoleApp17
{
    class Phone
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }

        public string ToString()
        {
            return $"{Name} by {Manufacturer}, Price: {Price:C}, Released on: {ReleaseDate:MMMM dd, yyyy}";
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Phone[] phones =
        {
            new Phone { Name = "Galaxy S23", Manufacturer = "Samsung", Price = 600, ReleaseDate = new DateTime(2021, 3, 25) },
            new Phone { Name = "iPhone 17", Manufacturer = "Apple", Price = 800, ReleaseDate = new DateTime(2025, 9, 20) },
            new Phone { Name = "Redmi Note 10", Manufacturer = "Xiaomi", Price = 250, ReleaseDate = new DateTime(2021, 3, 4) },
            new Phone { Name = "Nokia 3310", Manufacturer = "Nokia", Price = 90, ReleaseDate = new DateTime(1998, 4, 10) },
            new Phone { Name = "Pixel 6", Manufacturer = "Google", Price = 700, ReleaseDate = new DateTime(2021, 5, 23) },
            new Phone { Name = "Redmi Note 15", Manufacturer = "Xiaomi", Price = 700, ReleaseDate = new DateTime(2021, 3, 23) },
            new Phone { Name = "Galaxy A36", Manufacturer = "Samsung", Price = 650, ReleaseDate = new DateTime(2022, 3, 23) },
            new Phone { Name = "iPhone 14", Manufacturer = "Apple", Price = 750, ReleaseDate = new DateTime(2021, 9, 20) }
        };
            int totalPhones = phones.Count();
            Console.WriteLine(totalPhones);

            int priceMore100 = phones.Count(p => p.Price > 100);
            Console.WriteLine(priceMore100);

            int price400to700 = phones.Count(p => p.Price >= 400 && p.Price <= 700);
            Console.WriteLine(price400to700);

            string manufacturerSamsung = phones.Count(p => p.Manufacturer == "Samsung").ToString();
            Console.WriteLine(manufacturerSamsung);

            Phone minPricePhone = phones.OrderBy(p => p.Price).First();
            Console.WriteLine(minPricePhone.ToString());

            Phone maxPricePhone = phones.OrderByDescending(p => p.Price).First();
            Console.WriteLine(maxPricePhone.ToString());

            Phone oldestPhone = phones.OrderBy(p => p.ReleaseDate).First();
            Console.WriteLine(oldestPhone.ToString());

            Phone newestPhone = phones.OrderByDescending(p => p.ReleaseDate).First();
            Console.WriteLine(newestPhone.ToString());

            int avaragePrice = (int)phones.Average(p => p.Price);
            Console.WriteLine(avaragePrice);

            Console.WriteLine("Most expensive: ");
            var mostExpensive = phones
                .OrderByDescending(p => p.Price)
                .Take(5);

            foreach (var phone in mostExpensive)
            {
                Console.WriteLine(phone.ToString());
            }
            Console.WriteLine("Cheapest:");
            var cheapest = phones
                .OrderBy(p => p.Price)
                .Take(5);

            foreach (var phone in cheapest)
            {
                Console.WriteLine(phone.ToString());
            }
            Console.WriteLine("Oldest:");
            var oldestThree = phones
                .OrderBy(p => p.ReleaseDate)
                .Take(3);

            foreach (var phone in oldestThree)
            {
                Console.WriteLine(phone.ToString());
            }
            Console.WriteLine("Newest: ");
            var newestThree = phones
                .OrderByDescending(p => p.ReleaseDate)
                .Take(3);

            foreach (var phone in newestThree)
            {
                Console.WriteLine(phone.ToString());
            }
        }
    }
}