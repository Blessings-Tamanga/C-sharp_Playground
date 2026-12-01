using System;

namespace Albums
{

    class Album
    {
        public string title;
        public string artist;
        public string genre;


        public Album()
        {
            Console.WriteLine("Enter the title: ");
            title = Console.ReadLine() ?? "";


            Console.WriteLine("Enter the artist: ");
            artist = Console.ReadLine() ?? "";


            Console.WriteLine("Enter the genre: ");
            genre = Console.ReadLine() ?? "";

        }

        public bool MatchesGenre(string g)
        {
            return genre.Equals(g, StringComparison.OrdinalIgnoreCase);
        }

        static void Main(string[] args)
        {
            Album[] albums = new Album[6];

            for (int i = 0; i < 6; i++)
            {
                albums[i] = new Album();
            }

            Console.WriteLine("Enter a genre to search for: ");
            string g = Console.ReadLine() ?? "";

            bool found = false;
            for (int i = 0; i < 6; i++)
            {
                if (albums[i].MatchesGenre(g))
                {
                    Console.WriteLine("Album: " + albums[i].title + " by " + albums[i].artist);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No albums found for that genre");
            }
        }
    }
}
