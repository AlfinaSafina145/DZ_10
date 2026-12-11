using System;

namespace DZ_10.Classes
{
    internal class BookContainer
    {
        private Book[] books; // массив книг
        private int count;    // сколько книг реально лежит

        public BookContainer(int capacity)
        {
            books = new Book[capacity];
            count = 0;
        }

        public void Add(Book book)
        {
            if (count >= books.Length)
            {
                Console.WriteLine("Ошибка: контейнер полон!");
                return;
            }
            books[count] = book;
            count++;
        }

        public void Sort(BookComparison compare)
        {
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - 1 - i; j++)
                {
                    if (compare(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }

        public void Print(string title)
        {
            Console.WriteLine($"\n--- {title} ---");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(books[i]);
            }
        }
    }
}