using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Tests
{
    [TestClass]
    public class BookListTest
    {
        [TestMethod]
        public void GetAll_TwoRegisteredBooks_ReturnBothBooks()
        {
            // Skapa ett register och lägg till två böcker.
            var repository = new BookRepository();

            var book1 = new Book("Första bok", "Författare A", "9780");
            var book2 = new Book("Andra bok", "Författare B", "9181");

            repository .Add(book1);
            repository .Add(book2);

            var result = repository.GetAll();

            // Kontrollera att böckerna finns med.

            Assert.AreEqual(2, result.Count);
            CollectionAssert.Contains(result, book1);
            CollectionAssert.Contains(result, book2);

        }

        [TestMethod]
        public void NewBook_FiveCopies_AllCopiesAreAvailable()
        {
            // Skapa en bok med fem exemplar.
            var book = new Book("Första boken", "Författare A", "9780", 5);

            // Kontrollera antalet exemplar.
            Assert.AreEqual(5, book.TotalCopies);
            Assert.AreEqual(5, book.AvailableCopies);
            Assert.AreEqual(0, book.BorrowedCopies);
        }


    }
}
