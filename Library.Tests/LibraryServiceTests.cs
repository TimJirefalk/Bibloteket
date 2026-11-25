using Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Library.TestsMS
{
    [TestClass]
    public sealed class LibraryServiceTests
    {
        [TestMethod]
        public void BorrowBook_AvailableBook_DecreasesAvailableCopies()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 1);
            LibraryService library = new();
            BookRepository bookRepo = new();
            bookRepo.Add(book);

            library.LoanService("ABC", bookRepo, true);

            Assert.AreEqual(0, book.AvailableCopies);
        }
        [TestMethod]
        public void LoanService_BorrowBook_UnavailableBook_RemainsUnavailable()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 0);
            LibraryService library = new();
            BookRepository bookRepo = new();
            bookRepo.Add(book);

            library.LoanService("ABC", bookRepo, true);

            Assert.AreEqual(0, book.AvailableCopies);
        }
        [TestMethod]
        public void LoanService_ReturnBook_IncreasesAvailableCopies()
        {
            Book book = new("ABC", "AUTHOR", "123", 2);
            book.Borrow();

            BookRepository repository = new();
            repository.Add(book);

            LibraryService service = new();

            service.LoanService("ABC", repository, false);

            Assert.AreEqual(2, book.AvailableCopies);
            Assert.AreEqual(0, book.BorrowedCopies);
        }
        [TestMethod]
        public void LoanService_BorrowBook_ReturnsSuccessMessage()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 1);
            BookRepository bookRepository = new();
            bookRepository.Add(book);
            LibraryService library = new();

            string result = library.LoanService("ABC", bookRepository, true);

            Assert.AreEqual("Du har lånat boken: ABC", result);
        }

        [TestMethod]
        public void LoanService_ReturnBook_ReturnsSuccessMessage()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 1);

            book.Borrow(); 

            BookRepository bookRepository = new();
            bookRepository.Add(book);

            LibraryService library = new();

            string result = library.LoanService("ABC", bookRepository, false);

            Assert.AreEqual("Du har lämnat tillbaka boken: ABC", result);
        }
        [TestMethod]
        public void LoanService_BookNotFound_ReturnsErrorMessage()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 1);
            BookRepository bookRepository = new();
            bookRepository.Add(book);
            LibraryService library = new();

            string result = library.LoanService("XYZ", bookRepository, true);

            Assert.AreEqual("Boken finns inte i biblioteket.", result);
        }
        [TestMethod]
        public void LoanService_BorrowWithISBN_ReturnsSuccessMessage()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 1);
            BookRepository bookRepository = new();
            bookRepository.Add(book);
            LibraryService library = new();

            string result = library.LoanService("ISBN1234567890", bookRepository, true);

            Assert.AreEqual("Du har lånat boken: ABC", result);
        }
        [TestMethod]
        public void LoanService_BorrowBookLateInList_ReturnsSuccessMessage()
        {
            Book bookA = new("ABC", "AUTHOR", "ISBN1234567890", 1);
            Book bookB = new("DEF", "AUTHOR", "ISBN0987654321", 1);
            Book bookC = new("GHI", "AUTHOR", "ISBN5678901234", 1);
            BookRepository bookRepository = new();
            bookRepository.Add(bookA);
            bookRepository.Add(bookB);
            bookRepository.Add(bookC);

            LibraryService library = new();
            string result = library.LoanService("GHI", bookRepository, true);
            Assert.AreEqual("Du har lånat boken: GHI", result);
        }
    }
}