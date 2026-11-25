namespace Library
{
    public class LibraryService
    {
        private string BorrowBook(Book book)
        {
            if (!book.IsAvailable)
            {
                return "Tyvärr, boken är utlånad.";
            }

            book.Borrow();

            return "Du har lånat boken: " + book.Title;
        }

        private string ReturnBook(Book book)
        {
            if (book.BorrowedCopies <= 0)
            {
                return "Det finns inga utlånade exemplar av boken.";
            }

            book.Return();

            return "Du har lämnat tillbaka boken: " + book.Title;
        }

        public string LoanService(string input, BookRepository bookList, bool borrow)
        {
            foreach (var book in bookList.GetAll())
            {
                if (book.Title.Equals(input, System.StringComparison.OrdinalIgnoreCase)
                    || book.ISBN == input)
                {
                    if (borrow)
                    {
                        return BorrowBook(book);
                    }

                    return ReturnBook(book);
                }
            }

            return "Boken finns inte i biblioteket.";
        }
    }
}