using Bibliotek;
using Library;
using System.IO;
using System;

var repository = new BookRepository();

string filePath = Path.Combine(AppContext.BaseDirectory, "books.txt");

try
{
    foreach (Book book in FileReader.Load(filePath))
    {
        repository.Add(book);
    }
}
catch (Exception error) when (error is IOException)
{
    Console.WriteLine($"Kunde inte läsa bokfilen:");
    return;
}
new MainMenu(Console.In, Console.Out, repository).Run();