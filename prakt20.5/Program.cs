using System;
using System.Collections.Generic;

public class BookAlreadyTakenException : Exception
{
    public string BookName { get; }
    public string ReaderName { get; }

    public BookAlreadyTakenException(string bookName, string readerName)
        : base($"Книга \"{bookName}\" уже выдана читателю: {readerName}")
    {
        BookName = bookName;
        ReaderName = readerName;
    }
}

public class Library
{
    private Dictionary<string, string> takenBooks = new Dictionary<string, string>();

    public void TakeBook(string bookName, string reader)
    {
        if (takenBooks.ContainsKey(bookName))
        {
            throw new BookAlreadyTakenException(bookName, takenBooks[bookName]);
        }

        takenBooks[bookName] = reader;
        Console.WriteLine($"Книга \"{bookName}\" выдана читателю: {reader}");
    }

    public void ReturnBook(string bookName)
    {
        if (!takenBooks.ContainsKey(bookName))
        {
            throw new ArgumentException($"Книга \"{bookName}\" не была выдана");
        }

        takenBooks.Remove(bookName);
        Console.WriteLine($"Книга \"{bookName}\" возвращена");
    }
}