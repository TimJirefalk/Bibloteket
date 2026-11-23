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
            Book book = new("ABC", "Unknown", "ISBN1234567890", 1);
            LibraryService library = new();

            bool result = library.BorrowBook(book);

            Assert.IsTrue(result);
            Assert.IsFalse(book.IsAvailable);
        }
        [TestMethod]
        public void BorrowBook_UnavailableBook_RemainsUnavailable()
        {
            Book book = new("ABC", "Unknown", "ISBN1234567890", 0);
            LibraryService library = new();

            bool result = library.BorrowBook(book);

            Assert.IsFalse(result);
            Assert.IsFalse(book.IsAvailable);
        }
        [TestMethod]
        public void SearchBook_ExistingBook_ReturnsBook()
        {
            Book bookA = new("ABC", "Unknown", "ISBN1234567890", 1);
            Book bookB = new("DEF", "Unknown", "ISBN0987654321", 1);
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
            Book bookA = new("ABC", "Unknown", "ISBN1234567890", 1);
            Book bookB = new("DEF", "Unknown", "ISBN0987654321", 1);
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
            Book bookA = new("ABC", "Unknown", "ISBN1234567890");
            Book bookB = new("DEF", "Unknown", "ISBN0987654321");
            BookRepo bookRepo = new();
            bookRepo.AddBook(bookA);
            bookRepo.AddBook(bookB);

            LibraryService library = new();

            Book result = library.SearchBook("", "ISBN1234567890", bookRepo);

            Assert.AreEqual(bookA.ISBN, result.ISBN);
        }
    }
}