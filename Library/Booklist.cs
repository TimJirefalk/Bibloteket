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

            Console.WriteLine("==============================================================");
            Console.WriteLine("                         BOKLISTA");
            Console.WriteLine("==============================================================");

            Console.WriteLine(
        $"{"Titel",-30} {"Författare",-22} {"ISBN",-8} {"Totalt",-8} {"Lediga",-8} {"Utlånade",-8}");

            Console.WriteLine("--------------------------------------------------------------");

            foreach (Book book in books)
            {
                Console.WriteLine(
                    $"{book.Title,-30} {book.Author,-22} {book.ISBN,-8} {book.TotalCopies,-8} {book.AvailableCopies,-8} {book.BorrowedCopies,-8}");
            }
        }
    }
}
