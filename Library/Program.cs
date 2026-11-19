using Bibliotek;
using Library;


var repository = new BookRepository();

// Tillfällig, ta bort senare
repository.Add(
    new Book("Första boken", "Författare A", "970019", 5));

new MainMenu(Console.In, Console.Out, repository).Run();