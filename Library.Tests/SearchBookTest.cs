using Bibliotek;
using Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace Library.TestsMS;

[DoNotParallelize]
[TestClass]
public class SearchBookTests
{
    [TestMethod]
    public void SearchByTitle()
    {
        BookRepository repository = new BookRepository();
        repository.Add(new Book("Harry Potter", "Rowling", "123"));

        string result = RunSearch(repository, "Harry Potter");

        Assert.IsTrue(result.Contains("Titel: Harry Potter"));
    }

    [TestMethod]
    public void SearchByAuthor()
    {
        BookRepository repository = new BookRepository();
        repository.Add(new Book("Harry Potter", "Rowling", "123"));

        string result = RunSearch(repository, "Rowling");

        Assert.IsTrue(result.Contains("Titel: Harry Potter"));
    }

    [TestMethod]
    public void SearchByISBN()
    {
        BookRepository repository = new BookRepository();
        repository.Add(new Book("Harry Potter", "Rowling", "123"));

        string result = RunSearch(repository, "123");

        Assert.IsTrue(result.Contains("Titel: Harry Potter"));
    }

    [TestMethod]
    public void BookNotFound()
    {
        BookRepository repository = new BookRepository();

        string result = RunSearch(repository, "Batman");

        Assert.IsTrue(result.Contains("Ingen bok hittades."));
    }

    [TestMethod]
    public void BookIsAvailable()
    {
        BookRepository repository = new BookRepository();
        repository.Add(new Book("Harry Potter", "Rowling", "123"));

        string result = RunSearch(repository, "Harry Potter");

        Assert.IsTrue(result.Contains("Tillgänglig"));
    }

    private string RunSearch(BookRepository repository, string search)
    {
        var input = Console.In;
        var output = Console.Out;
        var writer = new StringWriter();

        try
        {
            Console.SetIn(new StringReader(search));
            Console.SetOut(writer);

            SearchBook.Show(repository);

            return writer.ToString();
        }
        finally
        {
            Console.SetIn(input);
            Console.SetOut(output);
        }
    }
}
