using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Text;
using Bibliotek;
using Library;

namespace Library.TestsMS
{
    [TestClass]
    public sealed class MainMenuLoanServiceTests
    {

        [TestMethod]
        public void MainMenuLoanService_ReturningBook_IncreasesAvailableBooks()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 3);

            book.Borrow();

            BookRepository bookRepository = new();
            bookRepository.Add(book);

            LibraryService libraryService = new();

            using StringReader input = new("4\nABC\n\n6\n");

            using StringWriter output = new();

            MainMenu mainMenu = new(
                input,
                output,
                bookRepository,
                libraryService);

            mainMenu.Run();

            Assert.AreEqual(3, book.AvailableCopies);
            Assert.AreEqual(0, book.BorrowedCopies);
        }

        [TestMethod]
        public void MainMenuLoanService_BorrowingBook_DecreasesAvailableBooks()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 3);
            BookRepository bookRepository = new();
            bookRepository.Add(book);
            LibraryService libraryService = new();
            using StringReader input = new("3\nABC");
            MainMenu mainMenu = new(input, Console.Out, bookRepository, libraryService);
            mainMenu.Run();

            Assert.AreEqual(2, book.AvailableCopies);
        }
        [TestMethod]
        public void MainMenuLoanService_WrongInput_DoesNotChangeAvailableBooks()
        {
            Book book = new("ABC", "AUTHOR", "ISBN1234567890", 3);
            BookRepository bookRepository = new();
            bookRepository.Add(book);
            LibraryService libraryService = new();
            using StringReader input = new("3\nACB");
            MainMenu mainMenu = new(input, Console.Out, bookRepository, libraryService);
            mainMenu.Run();

            Assert.AreEqual(3, book.AvailableCopies);
        }
    }
}