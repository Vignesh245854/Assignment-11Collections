using ConsoleAppLibraryManagementApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLibraryManagementApp.Repositories
{
    public class LibraryCrud : ILibrary
    {
        //StorageContainer
        private Dictionary<string, Books> books;
        //Constructor
        public LibraryCrud()
        {

            books = new Dictionary<string, Books>();

        }

        public void AddBook(Books book)
        {
            if (books.ContainsKey(book.ISBN))
            {
                Console.WriteLine("Book with same SBN already Exist");
                // throw new Exception("Duplicate");
            }
            else
            {
                books.Add(book.ISBN, book);
                Console.WriteLine("Book added successfully.");
                //throw new NotImplementedException();
            }
        }

        public void EditBook(string isbn)
        {
            throw new NotImplementedException();
        }

        public void ListAllBooks()
        {
            throw new NotImplementedException();
        }

        public void RemoveBook(string isbn)
        {
            throw new NotImplementedException();
        }

        public void SearchByAuthor(string author)
        {
            throw new NotImplementedException();
        }

        public void SearchByTitle(string title)
        {
            throw new NotImplementedException();
        }
    }

}