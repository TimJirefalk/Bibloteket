using Library;

var repository = new BookRepository();

// Två exempel, ta bort senare

repository.Add(new Book("Första Boken", "Författare A", "9003"));

BookListView.Show(repository);