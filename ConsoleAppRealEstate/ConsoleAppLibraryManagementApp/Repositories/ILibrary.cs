using ConsoleAppLibraryManagementApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLibraryManagementApp.Repositories
{
    public interface ILibrary
    {
        //all book/library related RUD operations
        void ListAllBooks();
        void AddBook(Books book);
        void EditBook(string isbn);
        void RemoveBook(string isbn);
        void SearchByAuthor(string author);
        void SearchByTitle(string title);

    }
}
