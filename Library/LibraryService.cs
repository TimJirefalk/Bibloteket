namespace Library
{
    public class LibraryService
    {
        public bool BorrowBook(Book book)
        {
            if (book.IsAvailable)
            {
                book.IsAvailable = false;
                return true;
            }
            return false;
        }

        public Book SearchBook(string title, string isbn, BookRepo bookList)
        {
            foreach (var book in bookList.GetAll())
            {
                if (book.Title == title || book.ISBN == isbn)
                {
                    return book;
                }
            }
            return null; //fixa detta sen
        }
    }
}