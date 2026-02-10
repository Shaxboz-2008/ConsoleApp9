using System;


namespace ConsoleApp9
{
    public class Product
    {
        public int Id;
        public string Name;
        public decimal Price;
    }

    class TechProduct : Product
    {
        public int WarrantyMonths;
    }

    public class Cart
    {
        private List<Product> products = new List<Product>();

        public void Add(Product p) => products.Add(p);

        public void Add(Product p, int quantity)
        {
            for (int i = 0; i < quantity; i++)
                products.Add(p);
        }

        public void Add(TechProduct p)
        {
            products.Add(p);
            Console.WriteLine("Гарантия: " + p.WarrantyMonths + " мес.");
        }

        public decimal TotalPrice
        {
            get
            {
                decimal sum = 0;
                foreach (var p in products)
                    sum += p.Price;
                return sum;
            }
        }
    }

}
