using System;
using System.Collections.Generic;
using System.Linq;

namespace Lesson10
{
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }

        public override string ToString()
        {
            return $"{Title} | {Author} | {Genre} | {Year}";
        }
    }

    internal class Program
    {
        static List<Book> books = new();

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Book Management");
                Console.WriteLine("1. Add book");
                Console.WriteLine("2. Remove book by index");
                Console.WriteLine("3. Edit book");
                Console.WriteLine("4. Search books");
                Console.WriteLine("5. Insert book at beginning");
                Console.WriteLine("6. Insert book at end");
                Console.WriteLine("7. Insert book at position");
                Console.WriteLine("8. Remove book from beginning");
                Console.WriteLine("9. Remove book from end");
                Console.WriteLine("10. Remove book from position");
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddBook(); break;
                    case "2": RemoveByIndex(); break;
                    case "3": EditBook(); break;
                    case "4": SearchBooks(); break;
                    case "5": InsertAtBeginning(); break;
                    case "6": InsertAtEnd(); break;
                    case "7": InsertAtPosition(); break;
                    case "8": RemoveFromBeginning(); break;
                    case "9": RemoveFromEnd(); break;
                    case "10": RemoveFromPosition(); break;
                    case "0": return;
                }
            }
        }

        static Book CreateBook()
        {
            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Author: ");
            string author = Console.ReadLine();

            Console.Write("Genre: ");
            string genre = Console.ReadLine();

            Console.Write("Year: ");
            int year = int.Parse(Console.ReadLine());

            return new Book
            {
                Title = title,
                Author = author,
                Genre = genre,
                Year = year
            };
        }

        static void ShowBooks()
        {
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i}: {books[i]}");
            }
        }

        static void AddBook()
        {
            books.Add(CreateBook());
            Pause();
        }

        static void InsertAtBeginning()
        {
            books.Insert(0, CreateBook());
            Pause();
        }

        static void InsertAtEnd()
        {
            books.Add(CreateBook());
            Pause();
        }

        static void InsertAtPosition()
        {
            ShowBooks();
            Console.Write("Position: ");
            int index = int.Parse(Console.ReadLine());
            books.Insert(index, CreateBook());
            Pause();
        }

        static void RemoveByIndex()
        {
            ShowBooks();
            Console.Write("Index: ");
            int index = int.Parse(Console.ReadLine());
            books.RemoveAt(index);
            Pause();
        }

        static void RemoveFromBeginning()
        {
            if (books.Any())
                books.RemoveAt(0);
            Pause();
        }

        static void RemoveFromEnd()
        {
            if (books.Any())
                books.RemoveAt(books.Count - 1);
            Pause();
        }

        static void RemoveFromPosition()
        {
            ShowBooks();
            Console.Write("Position: ");
            int index = int.Parse(Console.ReadLine());
            books.RemoveAt(index);
            Pause();
        }

        static void EditBook()
        {
            ShowBooks();
            Console.Write("Index: ");
            int index = int.Parse(Console.ReadLine());
            books[index] = CreateBook();
            Pause();
        }

        static void SearchBooks()
        {
            Console.Write("Search text: ");
            string text = Console.ReadLine().ToLower();

            var results = books.Where(b =>
                b.Title.ToLower().Contains(text) ||
                b.Author.ToLower().Contains(text) ||
                b.Genre.ToLower().Contains(text) ||
                b.Year.ToString().Contains(text));

            foreach (var book in results)
            {
                Console.WriteLine(book);
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
    }
}
