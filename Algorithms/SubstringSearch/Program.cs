namespace SubstringSearch {
    internal class Program {
        const string DefaultFilePath = "./input.txt";
        static void Main(string[] args) {
            Console.Write($"Enter path to the file input ['{DefaultFilePath}']:");

            string filePath = Console.ReadLine();
            filePath = string.IsNullOrWhiteSpace(filePath) ? DefaultFilePath : filePath;

            Console.WriteLine();
            Console.WriteLine($"Reading the file {filePath}...");

            string text = File.ReadAllText(filePath);

            Console.WriteLine("Text: " + text);
            Console.WriteLine();

            string? pattern = "";

            ConsoleKey consoleKey = ConsoleKey.A;
            do {
                Console.Write("Enter pattern: ");
                pattern = Console.ReadLine();
                pattern = pattern?.Trim();

                if (pattern == null || pattern.Length == 0) {
                    Console.WriteLine("Pattern is empty. Please enter a valid pattern.");
                    Console.WriteLine();

                    continue;
                }

                Console.WriteLine();

                int algorithm = 0;

                ISubstringSearch? search = null;

                do {
                    Console.Write("Choose the search algorithm [1 - KMP, 2 - BoyerMoore, 3 - Rabin-Karp]: ");
                    int.TryParse(Console.ReadLine(), out algorithm);

                    try {
                        search = SelectSearchAlgorithm((SubstrignSearchAlgorithm)algorithm, pattern);
                    } catch (Exception ex) {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                } while (search == null);

                Console.WriteLine();

                var res = search.Search(text);
                Console.WriteLine("Result index = " + res);

                if (res >= 0) {
                    Console.WriteLine("Result = " + text.Substring(res, (res + 20 < text.Length) ? 20 : pattern.Length));
                } else {
                    Console.WriteLine($"'{pattern}' was not found in the text");
                }

                Console.WriteLine("Press any key to continue or Esc to exit.");
                Console.WriteLine();
                consoleKey = Console.ReadKey().Key;
            } while (consoleKey != ConsoleKey.Escape);
        }

        private static ISubstringSearch SelectSearchAlgorithm(SubstrignSearchAlgorithm searchAlgorithm, string pattern) {
            switch (searchAlgorithm) {
                case SubstrignSearchAlgorithm.KMP: {
                    return new KMPSearch(pattern);
                }
                case SubstrignSearchAlgorithm.BoyerMoore: {
                    return new BoyerMooreSearch(pattern);
                }

                case SubstrignSearchAlgorithm.RabinKarp: {
                    return new RabinKarpSearch(pattern);
                }
                default: {
                    throw new ArgumentException("Unsuppored algorithm choice");
                }
            }
        }
    }
}
