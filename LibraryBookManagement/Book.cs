using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookManagement
{
    internal class Book
    {
        private string title;
        private string author;
        private string isbn;

        public Book(string title, string author, string isbn)
        {
            this.title = title;
            this.author = author;
            this.isbn = isbn;
        }

        public string DisplayDetails(string detail)
        {
            if (detail.ToLower() == "title")
            {
                return title;
            }
            else if (detail.ToLower() == "author")
            {
                return author;
            }
            else if (detail.ToLower() == "isbn")
            {
                return isbn;
            }
            else
            {
                return "Invalid detail requested.";
            }
        }
    }
}
