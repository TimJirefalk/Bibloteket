using System;
using System.Collections.Generic;
using System.Text;

namespace Library
{
    public class BookRepository
    {
        private readonly List<Book> books = new List<Book>();

        public void Add(Book book)
        {
            books.Add(book);
        }

        public List<Book> GetAll()
        {
            // Tillfälligt, inte klart
            return new List<Book>();
        }
    }
}
