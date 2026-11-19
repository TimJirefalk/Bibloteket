using Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Library.Tests
{
    [TestClass]
    public sealed class LibraryServiceTests
    {
        [TestMethod]
        public void BorrowBook_AvailableBook_BecomesUnavailable()
        {
            Book book = new("ABC", "ISDN1234567890", true); //true = boken ska finnas
            LibraryService library = new();

            bool result = library.BorrowBook(book);

            Assert.IsTrue(result);
            Assert.IsFalse(book.IsAvailable);
        }
        [TestMethod]
        public void BorrowBook_UnavailableBook_RemainsUnavailable()
        {
            Book book = new("ABC", "ISBN1234567890", false); //false = boken är utlånad
            LibraryService library = new();

            bool result = library.BorrowBook(book);

            Assert.IsFalse(result);
            Assert.IsFalse(book.IsAvailable);
        }
        [TestMethod]
        public void SearchBook_ExistingBook_ReturnsBook()
        {
            Book bookA = new("ABC", "ISBN1234567890", true);
            Book bookB = new("DEF", "ISBN0987654321", true);
            BookRepo bookRepo = new();
            bookRepo.AddBook(bookA);
            bookRepo.AddBook(bookB);
            LibraryService library = new();

            Book result = library.SearchBook("ABC", "ISBN1234567890", bookRepo);

            Assert.AreEqual(bookA.Title, result.Title);
            Assert.AreEqual(bookA.ISBN, result.ISBN);
        }
        [TestMethod]
        public void SearchBook_OnlyTitle_ReturnsBook()
        {
            Book bookA = new("ABC", "ISBN1234567890", true);
            Book bookB = new("DEF", "ISBN0987654321", true);
            BookRepo bookRepo = new();
            bookRepo.AddBook(bookA);
            bookRepo.AddBook(bookB);
            LibraryService library = new();

            Book result = library.SearchBook("DEF", "", bookRepo);

            Assert.AreEqual(bookB.Title, result.Title);
        }
        [TestMethod]
        public void SearchBook_OnlyISBN_ReturnsBook()
        {
            Book bookA = new("ABC", "ISBN1234567890", true);
            Book bookB = new("DEF", "ISBN0987654321", true);
            BookRepo bookRepo = new();
            bookRepo.AddBook(bookA);
            bookRepo.AddBook(bookB);

            LibraryService library = new();

            Book result = library.SearchBook("", "ISBN1234567890", bookRepo);

            Assert.AreEqual(bookA.ISBN, result.ISBN);
        }
    }
}