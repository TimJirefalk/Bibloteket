
using Xunit;

namespace Library.Tests;

public class BookStatusTests
{
    [Fact]
    public void NewBook_IsAvailable()
    {
        var book = new Book("Sagan om ringen", "J.R.R. Tolkien", "34004");

        Assert.True(book.IsAvailable);
        Assert.Equal(1, book.AvailableCopies);
        Assert.Equal(0, book.BorrowedCopies);
    }

    [Fact]
    public void Borrow_IncreasesBorrowedCopies()
    {
        var book = new Book("Sagan om ringen", "J.R.R. Tolkien", "34004");

        book.Borrow();

        Assert.Equal(1, book.BorrowedCopies);
        Assert.Equal(0, book.AvailableCopies);
        Assert.False(book.IsAvailable);
    }

    [Fact]
    public void Return_DecreasesBorrowedCopies()
    {
        var book = new Book("Sagan om ringen", "J.R.R. Tolkien", "34004");
        book.Borrow();

        book.Return();

        Assert.Equal(0, book.BorrowedCopies);
        Assert.Equal(1, book.AvailableCopies);
        Assert.True(book.IsAvailable);
    }

    [Fact]
    public void Borrow_MultipleCopies_TracksAvailabilityCorrectly()
    {
        
        var book = new Book("Sagan om ringen", "J.R.R. Tolkien", "34004", 3);

        book.Borrow();
        book.Borrow();

        Assert.Equal(3, book.TotalCopies);
        Assert.Equal(2, book.BorrowedCopies);
        Assert.Equal(1, book.AvailableCopies);
        Assert.True(book.IsAvailable);
    }

    [Fact]
    public void Borrow_AllCopies_MakesBookUnavailable()
    {
        var book = new Book("Sagan om ringen", "J.R.R. Tolkien", "34004", 2);

        book.Borrow();
        book.Borrow();

        Assert.Equal(0, book.AvailableCopies);
        Assert.False(book.IsAvailable);
    }
}
