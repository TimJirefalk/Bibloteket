namespace Library
{
    public class BorrowedBooksList
    {
        public static void Show(BookRepository repository)
        {
           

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
                   
                    totalBorrowed += book.BorrowedCopies;
                }
            }

            if (totalBorrowed == 0)
            {
                Console.WriteLine("Inga utlånade böcker.");
            }
            Console.WriteLine("Totalt utlånade exemplar: " + totalBorrowed);
        }
    }
}