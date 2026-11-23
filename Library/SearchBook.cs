namespace Library
{
    public class SearchBook
    {
        public static void Show(BookRepository repository)
    {
        Console.WriteLine("Sök på titel, författare eller ISBN:");
        string search = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(search))
        {
            Console.WriteLine("Ange ett sökord.");
            return;
        }

        bool found = false;

        foreach (Book book in repository.GetAll())
        {
            if (book.Title.ToLower().Contains(search.ToLower()) ||
                book.Author.ToLower().Contains(search.ToLower()) ||
                book.ISBN == search)
            {
                Console.WriteLine("Titel: " + book.Title);
                Console.WriteLine("Författare: " + book.Author);
                Console.WriteLine("ISBN: " + book.ISBN);

                if (book.AvailableCopies > 0)
                {
                    Console.WriteLine("Tillgänglig");
                }
                else
                {
                    Console.WriteLine("Inte tillgänglig");
                }

                Console.WriteLine();
                found = true;
            }
        }

            if (!found)
            {
                Console.WriteLine("Ingen bok hittades.");
            }
        }
    }
}