namespace Library
{
    public class Book //TILLFÄLLIG KLASS FÖR ATT TESTA LIBRARYSERVICE
    {
        public string Title { get; }
        public string ISBN { get; }
        public bool IsAvailable { get; set; }
        public Book(string title, string isbn, bool isAvailable)
        {
            Title = title;
            ISBN = isbn;
            IsAvailable = isAvailable;
        }
    }
}