using System;

namespace DZ_10.Classes
{
    // Вернёт: отрицательное число - левая книга "меньше", 0 - равны, положительное - "больше"
    internal delegate int BookComparison(Book left, Book right);

    internal class Book
    {
        public string Title;
        public string Author;
        public string Publisher;

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        public override string ToString()
        {
            return $"«{Title}» — {Author} ({Publisher})";
        }
    }
}
