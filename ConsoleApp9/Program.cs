using System;
using System.Drawing;
using System.Numerics;

namespace ConsoleApp9
{
    class Program
    {
        static void Main(string[] args) 
        {
            //Задание 11.
            var e1 = new CalendarEvent("Прошедшее", DateTime.Now.AddHours(-5), 60);
            var e2 = new CalendarEvent("Сегодня", DateTime.Now.AddHours(2), 30);
            var e3 = new CalendarEvent("Будущее", DateTime.Now.AddDays(1), 45);

            foreach (var e in new[] { e1, e2, e3 })
            {
                Console.WriteLine($"{e.EventName} | Сегодня: {e.IsToday} | До события: {e.TimeUntilEvent}");
            }

            //Задание 12.
            Wallet w = new Wallet();
            w.AddMoney(new Money(100, Currency.RUB));
            w.AddMoney(new Money(10, Currency.USD));
            w.AddMoney(new Money(5, Currency.EUR));

            Console.WriteLine("Всего в рублях: " + w.TotalInRub);

            //Задание 13.
            AppSettings s = new AppSettings();

            s.Theme = "Blue";
            s.FontSize = 100;

            Console.WriteLine(s.Theme);     
            Console.WriteLine(s.FontSize); 

            s.ResetToDefault();
            Console.WriteLine("Сброс выполнен");


            //Задание 14.
            Cart cart = new Cart();

            Product p1 = new Product { Id = 1, Name = "Мышка", Price = 500 };
            TechProduct p2 = new TechProduct { Id = 2, Name = "Ноутбук", Price = 50000, WarrantyMonths = 24 };

            cart.Add(p1);
            cart.Add(p1, 2);
            cart.Add(p2);

            Console.WriteLine("Итого: " + cart.TotalPrice);

            //Задание 15.
            Player pl = new Player("Игрок", 0);

            pl.GainExperience(1200);
            Console.WriteLine(pl.Rank);

            pl.GainExperience(4000);
            Console.WriteLine(pl.Rank);

            pl.GainExperience(6000);
            Console.WriteLine(pl.Rank);

            //Задание 16.
            MovieLibrary lib1 = new MovieLibrary();
            MovieLibrary lib2 = new MovieLibrary();

            lib1.AddMovie(new Movie("Film1", "Action", 120, 8.5));
            lib2.AddMovie(new Movie("Film2", "Drama", 90, 9.1));

            Console.WriteLine("Всего фильмов: " + MovieLibrary.TotalMoviesCount);

            var top = MovieLibrary.GetGlobalTopRated(1);
            Console.WriteLine("Топ фильм: " + top[0].Title);

            //Задание 17.
            Temperature t1 = new Temperature();
            Temperature t2 = new Temperature(25);
            Temperature t3 = new Temperature("77 F");

            Console.WriteLine(t1);
            Console.WriteLine(t2);
            Console.WriteLine(t3);

            t2.Fahrenheit = 100;
            Console.WriteLine(t2);

            //Задание 18.
            Reservation r = new Reservation(1, "Иван", 5, DateTime.Now);

            r.Confirm();
            Console.WriteLine(r.Status);

            r.MarkAsCompleted();
            Console.WriteLine(r.Status);

            r.Cancel();
            Console.WriteLine(r.Status);

            //Задание 19.
            List<Shape> shapes = new List<Shape>();
            shapes.Add(new Circle(5));
            shapes.Add(new Rectangle(4, 6));

            foreach (var s in shapes)
                s.PrintInfo();

            //Задание 20.
            SocialNetwork sn = new SocialNetwork();

            UserProfile u1 = new UserProfile("Alex", new DateTime(2000, 1, 1));
            u1.AddFriend();
            u1.AddPost();
            u1.AddPost();

            UserProfile u2 = new UserProfile("Bob", new DateTime(1995, 5, 5));
            u2.AddFriend();

            sn.Users.Add(u1);
            sn.Users.Add(u2);

            Console.WriteLine(u1.GetPublicInfo());

            var active = sn.FindMostActiveUser();
            Console.WriteLine("Самый активный: " + active.Username);

        }
    }
}