using System;

namespace Movies
{

    class Movie
    {
        public string title;
        public int year;
        public int runtime;


        public Movie()
        {
            Console.WriteLine("Enter the title: ");
            title = Console.ReadLine() ?? "";


            Console.WriteLine("Enter the year: ");
            year = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Enter the runtime: ");
            runtime = Convert.ToInt32(Console.ReadLine());

        }

        public bool InRange(int min, int max)
        {
            return runtime >= min && runtime <= max;
        }

        static void Main(string[] args)
        {
            Movie[] movies = new Movie[4];

            for (int i = 0; i < 4; i++)
            {
                movies[i] = new Movie();
            }

            Console.WriteLine("Enter minimum runtime: ");
            int min = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter maximum runtime: ");
            int max = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < 4; i++)
            {
                if (movies[i].InRange(min, max))
                {
                    Console.WriteLine("Movie: " + movies[i].title);
                    break;
                }
            }
        }
    }
}
