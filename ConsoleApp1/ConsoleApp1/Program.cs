using ConsoleApp1.Context;
using ConsoleApp1.Models;
using System;
using System.Drawing;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class Program
{

    public static void Main(string[] args)
    {
        var dbContext = new AppDbContext();
        int IsEven(object? number)
        {
            if (number as int? % 2 != 0)
            {
                Console.WriteLine("bu eded cut deyil!!!");
                return -1;
            }
            else
            {
                Console.WriteLine("bu eded cut ededdir...");
                return 0;
            }
        }
        int IsPolindrom(object? number)
        {
            int originalNum = Convert.ToInt32(number);
            int temp = originalNum;
            int reverse = 0;
            while (temp > 0)
            {
                int digit = temp % 10;
                reverse = reverse * 10 + digit;
                temp/=10;
            }
            if(originalNum == reverse)
            {
                Console.WriteLine("bu polindromdur...");


                return 0;
            }
            else
            {
                Console.WriteLine("bu polindrom deyil!!!");
                return 0;
            }
        }
        void PrintAuthors()
        {
            List<Authors> list = dbContext.Authors
            .Select(x => new Authors
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName
            })
            .ToList();

            foreach (var item in list)
            {
                Console.WriteLine($"{item.Id} | {item.FirstName} {item.LastName}");
            }

        }
        void ChangeAuthorFirstName(object? idd)
        {
            int id = Convert.ToInt32(idd);
            var author = dbContext.Authors.FirstOrDefault(x => x.Id == id);
            if (author == null)
            {
                Console.WriteLine("Bu Id de Author tapilmadi!!!");
                return;
            }
            Console.WriteLine($"Cari FirstName: {author.FirstName}");
            Console.Write("Yeni FirstNameni daxil et: ");
            string newFirstName = Console.ReadLine()!;
            author.FirstName = newFirstName;
            dbContext.SaveChanges();
            Console.WriteLine("FirstName ugurla deyistirildi...");
        }
        string[] options = {
            "1. int qebul eden funskiya yazin, Cutolub olmadigini geriye qaytarsin",
            "2. Ededin polindrom olmasini yoxlayan funksiya",
            "3. Library DB-den Authorlari geri qaytaran Funksiya yazin Task ile",
            "4. Library DB-de Authorlari Firstname-i deyisdirmek ucun Funksiya yazin",
            "5. Library DB-den Authorlari Categoriyasi ile bir yerde geri qaytaran funksiya yazin",
            "6. Library DB-den Books ve Categoriyalari geri qaytaran funskiya yazin",
        };

        int selectedIndex = 0;
        ConsoleKey key;
        do
        {
            Console.Clear();

            for (int i = 0; i < options.Length; i++)
            {
                if (i == selectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("-> " + options[i]);
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("   " + options[i]);
                }
            }

            key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.UpArrow)
            {
                selectedIndex = (selectedIndex == 0) ? options.Length - 1 : selectedIndex - 1;
            }
            else if (key == ConsoleKey.DownArrow)
            {
                selectedIndex = (selectedIndex + 1) % options.Length;
            }

        } while (key != ConsoleKey.Enter);
        if (selectedIndex == 0)
        {
            Console.Write("Eded daxil et: ");
            int number = int.Parse(Console.ReadLine()!);
            Task.Run(() => IsEven(number));
        }
        else if (selectedIndex == 1)
        {
            Console.Write("Eded daxil et: ");
            int number = int.Parse(Console.ReadLine()!);
            Task.Run(() => IsPolindrom(number));
        }
        else if(selectedIndex == 2)
        {
            Task.Run(() => PrintAuthors());
        }
        else if(selectedIndex == 3)
        {
            Console.WriteLine("Deyismek isdediyin muellifin ID-sini daxil et: ");
            int id = int.Parse(Console.ReadLine()!);
            Task.Run(() => ChangeAuthorFirstName(id));


        }
        else if(selectedIndex == 4)
        {

        }
        else if(selectedIndex == 5)
        {

        }

    }
}