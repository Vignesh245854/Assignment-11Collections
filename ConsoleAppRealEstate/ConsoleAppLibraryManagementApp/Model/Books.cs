using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLibraryManagementApp.Model
{
    public class Books
    {
        //properties
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime PublishedDate { get; set; }

        //Constructor
        public Books(string iSBN , string title,
            string author,DateTime publishedDate)
        {
            ISBN = iSBN;
            Title = title;
            Author = author;
            PublishedDate = publishedDate;
        }
    }
}
