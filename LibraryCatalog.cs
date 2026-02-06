using System;
using System.Collections.Generic;

namespace LibraryCatalog
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Library Catalog System!");
            Console.WriteLine("Manage your library easily with our simple interface.");

            Library library = new Library("City Library", "123 Main St.");
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\nLibrary Catalog System");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Remove Book");
                Console.WriteLine("3. Add Media Item");
                Console.WriteLine("4. Remove Media Item");
                Console.WriteLine("5. Print Catalog");
                Console.WriteLine("6. Search");
                Console.WriteLine("7. Exit");
                Console.Write("Choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AddBook(library);
                        break;
                    case "2":
                        RemoveBook(library);
                        break;
                    case "3":
                        AddMediaItem(library);
                        break;
                    case "4":
                        RemoveMediaItem(library);
                        break;
                    case "5":
                        library.PrintCatalog();
                        break;
                    case "6":
                        SearchItems(library);
                        break;
                    case "7":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private static void AddBook(Library library)
        {
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter Author: ");
            string author = Console.ReadLine();
            Console.Write("Enter ISBN: ");
            string isbn = Console.ReadLine();
            Console.Write("Enter Publication Year: ");
            if (!int.TryParse(Console.ReadLine(), out int publicationYear))
            {
                Console.WriteLine("Invalid year. Book not added.");
                return;
            }

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("Title, Author, and ISBN cannot be empty. Book not added.");
                return;
            }

            Book book = new Book(title, author, isbn, publicationYear);
            library.AddBook(book);
            Console.WriteLine("Book added successfully.");
        }

        private static void RemoveBook(Library library)
        {
            Console.Write("Enter ISBN of the book to remove: ");
            string isbn = Console.ReadLine();
            Book bookToRemove = library.Books.Find(b => b.ISBN == isbn);
            if (bookToRemove != null)
            {
                library.RemoveBook(bookToRemove);
                Console.WriteLine("Book removed successfully.");
            }
            else
            {
                Console.WriteLine("Book not found.");
            }
        }

        private static void AddMediaItem(Library library)
        {
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter Media Type (DVD/CD): ");
            string mediaType = Console.ReadLine();
            Console.Write("Enter Duration (in minutes): ");
            if (!int.TryParse(Console.ReadLine(), out int duration))
            {
                Console.WriteLine("Invalid duration. Media item not added.");
                return;
            }

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(mediaType))
            {
                Console.WriteLine("Title and Media Type cannot be empty. Media item not added.");
                return;
            }

            MediaItem mediaItem = new MediaItem(title, mediaType, duration);
            library.AddMediaItem(mediaItem);
            Console.WriteLine("Media item added successfully.");
        }

        private static void RemoveMediaItem(Library library)
        {
            Console.Write("Enter Title of the media item to remove: ");
            string title = Console.ReadLine();
            MediaItem itemToRemove = library.MediaItems.Find(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            if (itemToRemove != null)
            {
                library.RemoveMediaItem(itemToRemove);
                Console.WriteLine("Media item removed successfully.");
            }
            else
            {
                Console.WriteLine("Media item not found.");
            }
        }

        private static void SearchItems(Library library)
        {
            Console.Write("Enter search term (title/author/media type): ");
            string searchTerm = Console.ReadLine().ToLower();

            Console.WriteLine("\nSearch Results:");
            foreach (var book in library.Books)
            {
                if (book.Title.ToLower().Contains(searchTerm) || book.Author.ToLower().Contains(searchTerm))
                {
                    Console.WriteLine($"Book - Title: {book.Title}, Author: {book.Author}, ISBN: {book.ISBN}, Year: {book.PublicationYear}");
                }
            }
            foreach (var media in library.MediaItems)
            {
                if (media.Title.ToLower().Contains(searchTerm) || media.MediaType.ToLower().Contains(searchTerm))
                {
                    Console.WriteLine($"Media Item - Title: {media.Title}, Media Type: {media.MediaType}, Duration: {media.Duration} minutes");
                }
            }
        }
    }

    public class Library
    {
        public string Name { get; private set; }
        public string Address { get; private set; }
        public List<Book> Books { get; private set; }
        public List<MediaItem> MediaItems { get; private set; }

        public Library(string name, string address)
        {
            Name = name;
            Address = address;
            Books = new List<Book>();
            MediaItems = new List<MediaItem>();
        }

        public void AddBook(Book book) => Books.Add(book);
        public void RemoveBook(Book book) => Books.Remove(book);
        public void AddMediaItem(MediaItem item) => MediaItems.Add(item);
        public void RemoveMediaItem(MediaItem item) => MediaItems.Remove(item);

        public void PrintCatalog()
        {
            Console.WriteLine("\nLibrary Catalog:");
            Console.WriteLine("Books:");
            foreach (var book in Books)
            {
                Console.WriteLine($"\tTitle: {book.Title}, Author: {book.Author}, ISBN: {book.ISBN}, Year: {book.PublicationYear}");
            }
            Console.WriteLine("Media Items:");
            foreach (var item in MediaItems)
            {
                Console.WriteLine($"\tTitle: {item.Title}, Type: {item.MediaType}, Duration: {item.Duration} minutes");
            }
        }
    }

    public class Book
    {
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string ISBN { get; private set; }
        public int PublicationYear { get; private set; }

        public Book(string title, string author, string isbn, int publicationYear)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationYear = publicationYear;
        }
    }

    public class MediaItem
    {
        public string Title { get; private set; }
        public string MediaType { get; private set; }
        public int Duration { get; private set; }  // Duration in minutes

        public MediaItem(string title, string mediaType, int duration)
        {
            Title = title;
            MediaType = mediaType;
            Duration = duration;
        }
    }
}