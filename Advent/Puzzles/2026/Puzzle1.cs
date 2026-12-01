using Advent.IO;

namespace Advent.Puzzles._2026
{
    internal class Puzzle1 : IPuzzle
    {
        public int Year { get; set; }

        // Objective: Get the three most common IDs and
        // multiply them together.
        public string SolvePuzzle1(string file)
        {
            // Read the input
            var lines = FileParser.ReadInputFileAsLines(file, Year);

            // Convert the input into a key-value list of numbers
            var numbers = ReadFileAsNumbers(lines);

            // Order the numbers by the number of times they appear in the input
            var ordered = numbers.OrderByDescending(number => number.Value);

            // Get the multiplied value of the three most occurring numbers
            var output = MultiplyFirstThreeValues(ordered);

            // Convert the number to a string
            return output.ToString();
        }

        // Objective: Get the three least common IDs and
        // multiply them together
        public string SolvePuzzle2(string file)
        {
            // Read the input
            var lines = FileParser.ReadInputFileAsLines(file, Year);

            // Convert the input into a key-value list of numbers
            var numbers = ReadFileAsNumbers(lines);

            // Order the numbers by the least number of times they appear in the input
            var ordered = numbers.OrderBy(number => number.Value);

            // Get the multiplied value of the three least occurring numbers
            var output = MultiplyFirstThreeValues(ordered);

            // Convert the number to a string
            return output.ToString();
        }

        private static Dictionary<int, int> ReadFileAsNumbers(List<string> lines)
        {
            // Create a key-pair of numbers with the number of times
            // they appear in the file
            var numbers = new Dictionary<int, int>();

            // Go through each line in the input
            foreach (var line in lines)
            {
                // If the line is a number
                if (int.TryParse(line, out var number))
                {
                    // If the number is in the key-pair list
                    if (numbers.TryGetValue(number, out int value))
                    {
                        // Increase the count
                        numbers[number] = value + 1;
                    }
                    else
                    {
                        // Add to the list
                        numbers.Add(number, 1);
                    }
                }
            }

            return numbers;
        }

        private static int MultiplyFirstThreeValues(IOrderedEnumerable<KeyValuePair<int, int>> ordered)
        {
            // Get the value of the most occurring number
            var output = ordered.First().Key;

            // For the next two numbers in the list
            for (var i=1; i<3; i++)
            {
                // Multiply the output by the numbers
                output *= ordered.ElementAt(i).Key;
            }

            return output;
        }

        /*
        The initial solution to puzzle 1 before unlocking puzzle 2.

        public string SolvePuzzle1(string file)
        {
            // Read the input
            var lines = FileParser.ReadInputFileAsLines(file, Year);

            // Create a key-pair of numbers with the number of times
            // they appear in the file
            var numbers = new Dictionary<int, int>();

            // Go through each line in the input
            foreach (var line in lines)
            {
                // If the line is a number
                if (int.TryParse(line, out var number))
                {
                    // If the number is in the key-pair list
                    if (numbers.TryGetValue(number, out int value))
                    {
                        // Increase the count
                        numbers[number] = value + 1;
                    }
                    else
                    {
                        // Add to the list
                        numbers.Add(number, 1);
                    }
                }
            }

            // Order the numbers by the number of times they appear in the input
            var ordered = numbers.OrderByDescending(number => number.Value);

            // Get the value of the most occurring number
            var output = ordered.First().Key;

            // For the next two numbers in the list
            for (var i=1; i<3; i++)
            {
                // Multiply the output by the numbers
                output *= ordered.ElementAt(i).Key;
            }

            // Convert the number to a string
            return output.ToString();
        }
        */
    }
}