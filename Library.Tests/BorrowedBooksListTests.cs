using Microsoft.VisualStudio.TestTools.UnitTesting;
using Library;
using System;
using System.IO;

namespace Library.TestsMS;

[TestClass]
[DoNotParallelize]
public class BorrowedBooksListTests
{
    [TestMethod]
    public void NoBorrowedBooks()
    {
        BookRepository repository = new BookRepository();

        string result = RunList(repository);

        Assert.IsTrue(result.Contains("Inga utlånade böcker."));
    }

    [TestMethod]
    public void AvailableBookIsNotDisplayed()
    {
        BookRepository repository = new BookRepository();
        repository.Add(new Book("Harry Potter", "Rowling", "123"));

        string result = RunList(repository);

        Assert.IsFalse(result.Contains("Harry Potter"));
    }
    [TestMethod]
    public void TotalBorrowedCopiesIsCorrect()
    {
        BookRepository repository = new BookRepository();

        Book book = new Book("Harry Potter", "Rowling", "123");
        repository.Add(book);

        book.Borrow();

        string result = RunList(repository);

        Assert.IsTrue(result.Contains("Totalt utlånade exemplar: 1"));
    }

    private string RunList(BookRepository repository)
    {
        var output = Console.Out;
        var writer = new StringWriter();

        try
        {
            Console.SetOut(writer);
            BorrowedBooksList.Show(repository);

            return writer.ToString();
        }
        finally
        {
            Console.SetOut(output);
        }
    }
}