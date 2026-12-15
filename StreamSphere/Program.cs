using StreamSphere.Data;

namespace StreamSphere
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello! Welcome to our Library. \n" +
                "Plese select what you want to see by pressing the correct menu number");

            Console.WriteLine("1. Search Movies");
            Console.WriteLine("2. Search Series");
            Console.WriteLine("3. Search Actors");
            Console.WriteLine("4. End Program");



            bool isRunning = true;

            while (isRunning)
            {
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        MovieMenu();
                        break;
                    case "2":
                        SerieMenu();
                        break;
                    case "3":
                        ActorMenu();
                        break;
                    case "4":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("incorrect option");
                        break;
                }
            }

            using StreamSphereDB context = new StreamSphereDB();

            var allTitels = context.Libraries.ToList();

            foreach (var title in allTitels)
            {
                Console.WriteLine(title.Title);
            }

            var allTitels2 = context.Libraries.Where(t => t.TypeId == 2).ToList();

            foreach (var title in allTitels2)
            {
                Console.WriteLine(title.Title);
            }

        }
        public static void MovieMenu()
        {
            using StreamSphereDB context = new StreamSphereDB();

            var allMovies = context.Libraries.ToList();

            Console.WriteLine("\n--- Movie Menu ---");
            Console.WriteLine("1. Show all movies");
            Console.WriteLine("2. Search movie by title");
            Console.WriteLine("3. Order movies by release year");
            Console.WriteLine("4. Back to main menu");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    allMovies = context.Libraries.Where(t => t.TypeId == 1).ToList();
                    break;
                case "2":
                    Console.WriteLine("Write the name of a movie");
                    allMovies = context.Libraries.Where(t => t.Title == Console.ReadLine()).ToList();
                    // Search by title
                    break;
                case "3":
                    allMovies = context.Libraries.OrderBy(t => t.ReleaseYear).ToList();
                    // Search by release year
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Incorrect option");
                    break;
            }
        }
            
        private static void SerieMenu()
        {
            Console.WriteLine("\n--- Series Menu ---");
            Console.WriteLine("1. Show all series");
            Console.WriteLine("2. Search series by title");
            Console.WriteLine("3. Search series by release year");
            Console.WriteLine("4. Back to main menu");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    // Show all movies
                    break;
                case "2":
                    // Search by title
                    break;
                case "3":
                    // Search by release year
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Incorrect option");
                    break;
            }
        }

        private static void ActorMenu()
        {
            Console.WriteLine("\n--- Actor Menu ---");
            Console.WriteLine("1. Show all actors");
            Console.WriteLine("2. Search actor by name");
            Console.WriteLine("3. Back to main menu");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    // Show all movies
                    break;
                case "2":
                    // Search by title
                    break;
                case "3":
                    // Search by release year
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Incorrect option");
                    break;
            }

        }


    }
}

//Data Source=LAPTOP-57F32K6J Database = StreamSphereDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;