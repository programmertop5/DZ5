using System;

namespace DZ_5
{
    internal class BookIsNotExist : Exception
    {
        public BookIsNotExist() : base("Such a book does not exist!") { }
    }


    internal class Program
    {
        static void Main()
        {
            ManagerBooks manager = new ManagerBooks();

            while (true)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1 — Add book");
                Console.WriteLine("2 — Delete book");
                Console.WriteLine("3 — Delete the last book (--)");
                Console.WriteLine("4 — Show all books");
                Console.WriteLine("0 — Exit");
                Console.Write("Your choice: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Title: ");
                        string title = Console.ReadLine();

                        Console.Write("Author: ");
                        string author = Console.ReadLine();

                        Console.Write("Year: ");
                        int year = int.Parse(Console.ReadLine());

                        manager += new Book(title, author, year);
                        break;

                    case 2:
                        Console.Write("Name of the book to delete: ");
                        string t = Console.ReadLine();

                        Console.Write("Author: ");
                        string a = Console.ReadLine();

                        Console.Write("Year: ");
                        int y = int.Parse(Console.ReadLine());

                        try
                        {
                            manager = manager - new Book(t, a, y);
                        }
                        catch (BookIsNotExist ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 3:
                        try
                        {
                            manager--;
                        }
                        catch (BookIsNotExist ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 4:
                        manager.PrintAll();
                        break;

                    case 0:
                        return;
                }
            }
        }
    }
}
            
        
    



