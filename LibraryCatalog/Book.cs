using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCatalog
{
    public class Book
    {
        private int yearPublished;
        private int copiesAvailable;

        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int YearPublished
        {
            get { return yearPublished; }
            set
            {
                if (value < 1450 || value > DateTime.Now.Year)
                {
                    yearPublished = 1450;
                    else
                    {
                        yearPublished = value;
                    }
                }
                yearPublished = value;
            }
        }

        public int CopiesAvailable
        {
            get { return copiesAvailable; }
            set
            {
                if (value < 0)
                {
                    copiesAvailable = 0;
                }
                else
                {
                    copiesAvailable = value;
                }
            }
        }

        public Book()
        {
            ISBN = "000-00000000000";
            Title = "Unknown";
            Author = "Unknown";
            YearPublished = 1450;
            CopiesAvailable = 0;
        }

        public Book(string isbn, string title, string author, int yearPublished, int copiesAvailable)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            YearPublished = yearPublished;
            CopiesAvailable = copiesAvailable;
        }

        public string GetDetails()
        {
            return $"ISBN: {ISBN}, Title: {Title}, Author: {Author}, Year Published: {YearPublished}, Copies Available: {CopiesAvailable}";
        }

        public bool BorrowCopy()
        {
            if (CopiesAvailable > 0)
            {
                CopiesAvailable--;
                return true;
            }
            return false;
        }

        public bool ReturnCopy()
        {
            CopiesAvailable++;
            return true;
        }
    }
}
