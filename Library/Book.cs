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

        public int TotalCopies { get; }
        public int BorrowedCopies { get; private set; }

        // Tillgängliga exemplar är "totalt" minus "Utlånade"
        public int AvailableCopies => TotalCopies - BorrowedCopies;
        public bool IsAvailable => AvailableCopies > 0;
        public void Borrow()
        {
            BorrowedCopies++;
        }
        public void Return()
        {
            BorrowedCopies--;
        }

        public Book(string title, string author, string isbn, int totalCopies = 1)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            TotalCopies = totalCopies;
        }
    }
}
