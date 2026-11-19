using System;
using System.Collections.Generic;
using System.Text;

namespace Library
{
    public static class Booklist
    {
        public static void Show(BookRepository repository)
        {
            var books = repository.GetAll();

            if (books.Count == 0)
            {
                Console.WriteLine("Det finns inga registrerade böcker.");
                return;
            }

            Console.WriteLine("Titel | Författare | ISBN");

            foreach (Book book in books)
            {
                Console.WriteLine($"{book.Title} | {book.Author} | {book.ISBN} | " + $"{ book.TotalCopies} | { book.AvailableCopies} | {book.BorrowedCopies}");
            }
        }
    }
}
