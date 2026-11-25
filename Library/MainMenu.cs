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

    public MainMenu(
        TextReader input,
        TextWriter output,
        BookRepository? repository = null,
        LibraryService? libraryService = null)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));
        _repository = repository ?? new BookRepository();
        _libraryService = libraryService ?? new LibraryService();
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            ShowMenu();

            string? choice = _input.ReadLine();

            if (choice == null)
                break;

            switch (choice.Trim())
            {
                case "1":
                    Booklist.Show(_repository);
                    Pause();
                    break;

                case "2":
                    SearchBook.Show(_repository);
                    Pause();
                    break;

                case "3":
                    ShowFunction("Låna bok", isBorrowing: true);
                    break;

                case "4":
                    ShowFunction("Återlämna bok", isBorrowing: false);
                    break;

                case "5":
                    BorrowedBooksList.Show(_repository);
                    Pause();
                    break;

                case "6":
                    _output.WriteLine();
                    _output.WriteLine("========================================");
                    _output.WriteLine("           TACK FÖR BESÖKET!");
                    _output.WriteLine("========================================");
                    running = false;
                    break;

                default:
                    _output.WriteLine();
                    _output.WriteLine("Ogiltigt val! Försök igen.");
                    Pause();
                    break;
            }
        }
    }

    private void ShowMenu()
    {
        _output.WriteLine();
        _output.WriteLine("========================================");
        _output.WriteLine("              BIBLIOTEKET");
        _output.WriteLine("========================================");
        _output.WriteLine();
        _output.WriteLine("              HUVUDMENY");
        _output.WriteLine("----------------------------------------");
        _output.WriteLine("  1. Visa boklista");
        _output.WriteLine("  2. Sök efter bok");
        _output.WriteLine("  3. Låna bok");
        _output.WriteLine("  4. Återlämna bok");
        _output.WriteLine("  5. Visa utlånade böcker");
        _output.WriteLine("  6. Avsluta");
        _output.WriteLine("----------------------------------------");
        _output.WriteLine();
        _output.Write("  Välj ett alternativ: ");
    }

    private void ShowFunction(string title, bool isBorrowing)
    {
        _output.WriteLine();
        _output.WriteLine("========================================");
        _output.WriteLine($"              {title.ToUpper()}");
        _output.WriteLine("========================================");
        _output.WriteLine();

        _output.Write("Ange boktitel eller ISBN: ");

        string nameOrISBN = _input.ReadLine() ?? string.Empty;

        string result = _libraryService.LoanService(
            nameOrISBN,
            _repository,
            isBorrowing);

        _output.WriteLine();
        _output.WriteLine(result);

        Pause();
    }

    private void Pause()
    {
        _output.WriteLine();
        _output.WriteLine("========================================");
        _output.WriteLine("             [ TRYCK ENTER ]");
        _output.WriteLine("          Återgå till huvudmenyn");
        _output.WriteLine("========================================");

        _input.ReadLine();
    }
}

// Lano - Jag har lagt till improvments på UI och lagt ihop förbättringarna från Mattias för loanService