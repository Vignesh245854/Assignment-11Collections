using ConsoleAppLibraryManagementApp.Model;
using ConsoleAppLibraryManagementApp.Repositories;
using System.Text.RegularExpressions;

namespace ConsoleAppLibraryManagementApp
{
    public class Program
    {
        static void Main(string[] args)

        {
            //initialize library crud
            ILibrary library = new LibraryCrud();

            while (true)
            {
                Console.WriteLine("\nMENU ");
                Console.WriteLine("1.List all books");
                Console.WriteLine("2.Add a book");
                Console.WriteLine("3.Edit book");
                Console.WriteLine("4.Remove books");
                Console.WriteLine("5.Search book by author");
                Console.WriteLine("6.Search book by title");
                Console.WriteLine("7.EXIT");

                Console.WriteLine();
                Console.Write("ENTER YOUR CHOICE");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        library.ListAllBooks();
                        break;

                    case "2":
                        //isbn,title,author,published date
                        string isbn = string.Empty;//preventing garbage

                        do
                        {
                            Console.Write("ENTER ISBN :");
                            isbn = Console.ReadLine();

                            //check regex pattern
                            if (!Regex.IsMatch(isbn, @"^\d{10}-\d{3}$"))
                            {
                                Console.WriteLine("invalid isbn");
                            }

                        } while (!Regex.IsMatch(isbn, @"^\d{10}-\d{3}$"));

                        //title
                        string title = string.Empty;
                        do
                        {
                            Console.Write("Enter title: ");
                            title = Console.ReadLine();

                            if (!Regex.IsMatch(title, @"^[A-Za-z0-9][A-Za-z0-9 ]*$"))
                            {
                                Console.WriteLine("Invalid title!");
                            }
                        } while (!Regex.IsMatch(title, @"^[A-Za-z0-9][A-Za-z0-9 ]*$"));

                        //author
                        Console.Write("Enter Auhor: ");
                        string author = Console.ReadLine();

                        //Published Date
                        Console.Write("Enter published Date (YYYY-MM_D);");
                        DateTime publishedDate = DateTime.Parse(Console.ReadLine());

                        Books newBook = new Books(isbn, title, author, publishedDate);
                        library.AddBook(newBook);
                        break;
                }
            }
        }
    }
}
