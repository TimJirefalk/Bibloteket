namespace Library //TILLFÄLLIG KLASS FÖR ATT TESTA LIBRARYSERVICE
{
    public class BookRepo
    {
        private readonly List<Book> _books = new();

        public List<Book> GetAll()
        {
            return _books;
        }
        public void AddBook(Book book)
        {
            _books.Add(book);
        }
    }
}
