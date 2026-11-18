using System;
using System.Collections.Generic;
using System.Text;

namespace Library
{
    public class Book
    {
        public string Title { get; }
        public string Author { get; }
        
        public string ISBN { get; }

        public Book(string title, string author, string ISBN)
        {
            Title = title;
            Author = author;
            ISBN = ISBN;
        }
    }
}
