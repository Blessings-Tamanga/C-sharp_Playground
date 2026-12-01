using System;

namespace Book
{
    class Book
    {
        public string title;
        public string author_name;
        public string isbn;
        public string genre;

        public Book()
        {
            Console.WriteLine("Enter title of the book:");
            title = Console.ReadLine() ?? "";

            Console.WriteLine("Enter author name:");
            author_name = Console.ReadLine() ?? "";

            Console.WriteLine("Enter ISBN:");
            isbn = Console.ReadLine() ?? "";

            Console.WriteLine("Enter genre:");
            genre = Console.ReadLine() ?? "";
        }

        public bool Matches(string searchBy, string query)
        {
            switch (searchBy.ToLower())
            {
                case "title":
                    return title.Contains(query, StringComparison.OrdinalIgnoreCase);

                case "author":
                    return author_name.Contains(query, StringComparison.OrdinalIgnoreCase);

                case "isbn":
                    return isbn.Contains(query, StringComparison.OrdinalIgnoreCase);

                case "genre":
                    return genre.Contains(query, StringComparison.OrdinalIgnoreCase);

                default:
                    return false;
            }
        }
    }
}