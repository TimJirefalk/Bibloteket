using System;
using System.IO;
using Library;


namespace Bibliotek;


public class MainMenu
{
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly BookRepository _repository;
    private readonly LibraryService _libraryService;

    public MainMenu(TextReader input, TextWriter output, BookRepository? repository = null, LibraryService? libraryService = null)
    {
        _input = input;
        _output = output;
        _repository = repository ?? new BookRepository();
        _libraryService = libraryService ?? new LibraryService();
    }

    public void Run()
    {
        var running = true;

        while (running)
        {
            ShowMenu();
            var choice = _input.ReadLine();

            if (choice == null)
            {
                break;
            }

            switch (choice.Trim())
            {
                case "1":
                    Booklist.Show(_repository);

                    Console.WriteLine("Tryck på enter för att gå tillbaka till mennyn");
                    _input.ReadLine();
                    break;
                case "2":
                    SearchBook.Show(_repository);
                    break;
                case "3":
                    ShowFunction("Låna bok", loanService: true, isBorrowing: true);
                    break;
                case "4":
                    ShowFunction("Återlämna bok", loanService: true, isBorrowing: false);
                    break;
                case "5":
                    BorrowedBooksList.Show(_repository);
                    break;

                case "6":
                    _output.WriteLine("Hej då!");
                    running = false;
                    break;

                default:
                    _output.WriteLine("Ogiltigt val, försök igen.");
                    break;
            }
        }
    }

    private void ShowMenu()
    {
        _output.WriteLine("BIBLIOTEKET");
        _output.WriteLine("===========");
        _output.WriteLine("Huvudmeny");
        _output.WriteLine("");
        _output.WriteLine("1. Visa boklista");
        _output.WriteLine("2. Sök efter bok");
        _output.WriteLine("3. Låna bok");
        _output.WriteLine("4. Återlämna bok");
        _output.WriteLine("5. Visa utlånade böcker");
        _output.WriteLine("6. Avsluta");
        _output.Write("Välj: ");
    }

    private void ShowFunction(string title, bool loanService = false, bool isBorrowing = false)
    {
        _output.WriteLine();
        _output.WriteLine($"=== {title} ===");

        if (loanService == true) //la till denna biten för att integrera med LibraryService, testar i separat MStest/Mattias
        {
            _output.Write("Ange boktitel eller ISBN: ");
            string nameOrISBN = _input.ReadLine();
            string result = _libraryService.LoanService(nameOrISBN, _repository, isBorrowing);
            _output.WriteLine(result);
        }

        _output.WriteLine("Tryck Enter för att gå tillbaka till huvudmenyn.");
        _input.ReadLine();
        _output.WriteLine();
    }
}