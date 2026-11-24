namespace Library
{
    public class LibraryService
    {
        private string BorrowBook(Book book)
        {
            if (book.AvailableCopies > 0)
            {
                book.Borrow();
                return "Du har lånat boken: " + book.Title;
            }
            else
            {
                return "Tyvärr, boken är utlånad.";
            }
        }

        private string ReturnBook(Book book)
        {
            if (book.BorrowedCopies == 0)
            {
                return "Du kan inte lämna tillbaka boken: " + book.Title + " eftersom den inte är utlånad.";
            }
            else
            {
                book.Return();
                return "Du har lämnat tillbaka boken: " + book.Title;
            }
        }

        public string LoanService(string input, BookRepository bookList, bool borrow)
        {
            foreach (var book in bookList.GetAll())
            {
                if ((book.Title == input || book.ISBN == input) && borrow)
                {
                    return BorrowBook(book);
                }
                else if ((book.Title == input || book.ISBN == input) && !borrow)
                {
                    return ReturnBook(book);
                }
            }
            return "Boken finns inte i biblioteket.";
        }
    }
}