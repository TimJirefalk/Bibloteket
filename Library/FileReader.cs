using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Library
{
    public static class FileReader
    {
        public static List<Book> Load(string filePath)
        {
            var books = new List<Book>();

            foreach (string line in File.ReadLines(filePath))
            {
                // Hoppar över tomma rader i txt filen. Finns kanske något bättre sätt
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(";");

                if (!int.TryParse(parts[3], out int totalCopies));

                var book = new Book(parts[0].Trim(), parts[1].Trim(), parts[2].Trim(), totalCopies);

                books.Add(book);
            }

            return books;
        }
    }
}
