namespace Library
{
    public class BorrowedBooksList
    {
        public static void Show(BookRepository repository)
        {
            bool found = false;

            Console.WriteLine("Utlånade böcker:");
            int totalBorrowed = 0;

            foreach (Book book in repository.GetAll())
            {
                if (book.BorrowedCopies > 0)
                {
                    Console.WriteLine("Titel: " + book.Title);
                    Console.WriteLine("Författare: " + book.Author);
                    Console.WriteLine("ISBN: " + book.ISBN);
                    Console.WriteLine("Utlånade exemplar: "
                        + book.BorrowedCopies);

                    Console.WriteLine();
                    found = true;
                    totalBorrowed += book.BorrowedCopies;
                }
            }

            if (!found)
            {
                Console.WriteLine("Inga utlånade böcker.");
            }
            Console.WriteLine("Totalt utlånade exemplar: " + totalBorrowed);
        }
    }
}