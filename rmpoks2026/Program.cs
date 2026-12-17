using rmpoks2026.Lab7;
using rmpoks2026.Lab8;
using rmpoks2026.Lab9.Classes;

namespace rmpoks2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Lab9Control();
        }

        public static void Lab1Control()
        {
            Lab1.Input("Lab 1 input");
            Lab1.Sum();
            Lab1.Multiply();
            Lab1.Output();
        }

        public static void Lab2Control()
        {
            Console.WriteLine(Lab2.Sum(Inputs.Int("intsum1 int1: "), Inputs.Int("intsum1 int2: ")));
            Console.WriteLine("------");
            Console.WriteLine(Lab2.Sum(Inputs.Int("intsum2 int1: "), Inputs.Int("intsum2 int2: "), Inputs.Int("intsum2 int3: ")));
            Console.WriteLine("------");
            Console.WriteLine(Lab2.Sum(Inputs.Int("intdoublesum int1: "), Inputs.Int("intdoublesum int2: "), Inputs.Double("intdoublesum double:")));
            Console.WriteLine("------");
            Console.WriteLine(Lab2.Sum(Inputs.Double("doublesum double1: "), Inputs.Double("doublesum double2: ")));
            Console.WriteLine("------");
            Console.WriteLine(Lab2.Sum(Inputs.String("stringsum string1: "), Inputs.String("stringsum string2: ")));
        }

        public static void Lab3Control()
        {
            Lab3.For();
            Console.WriteLine("------");
            Lab3.While();
            Console.WriteLine("------");
            Lab3.DoWhile();
            Console.WriteLine("------");
            Lab3.ForEach();
        }

        public static void Lab4Control()
        {
            Lab4.PositiveSum();
            Console.WriteLine("------");
            Lab4.Average();
            Console.WriteLine("------");
            Lab4.ZeroCount();
            Console.WriteLine("------");
            Lab4.Index();
            Console.WriteLine("------");
            Lab4.RangeCount();
        }

        public static void Lab7Control()
        {
            List<IPayment> payments = new List<IPayment>();
            payments.Add(new CashPayment());
            payments.Add(new CardPayment());
            foreach (IPayment payment in payments)
            {
                payment.Pay(200);
            }
        }

        public static void Lab8Control()
        {
            Book book1 = new Book("Hell Screen", "Ryunosuke Akutagawa", 1918);
            Book book2 = new Book("The Stranger", "Albert Camus", 1942);
            Book book3 = new Book("La Nausee", "Jean-Paul Sartre", 1938);
            book1.ShowInfo();
            Console.WriteLine("------");
            book2.ShowInfo();
            Console.WriteLine("------");
            book3.ShowInfo();
        }

        public static void Lab9Control()
        {
            Shop shop = new Shop();
            Admin admin = new Admin("admin");
            Manager manager = new Manager("manager");
            shop.AddProduct(manager, new Product("headphones", 1500, 2));
            shop.AddProduct(manager, new Product("book", 700, 3));
            shop.EditProduct(manager, "book", 750, -1);
            shop.AddCustomer(admin, new Customer("Anne", 3000));
            Customer anne = shop.Customers.Find(cust => cust.Name == "Anne");
            anne.AddToCart(shop.Products.Find(prod => prod.Name == "book"));
            anne.AddToCart(shop.Products.Find(prod => prod.Name == "headphones"));
            Console.WriteLine(anne.CartSum());
            anne.Checkout();
            Console.WriteLine(anne.Balance.ToString(), anne.Cart.Count);
        }
    }
}
