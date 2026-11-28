using Advent.IO;

namespace Advent.Puzzles._2025
{
    internal class Puzzle1 : IPuzzle
    {
        public int Year { get; set; }

        public string SolvePuzzle1(string file)
        {
            var input = FileParser.ReadInputFileAsLines(file, Year);

            var currentPosition = 50;

            var timesAtZero = 0;

            foreach (var line in input)
            {
                currentPosition = SpinDial(currentPosition, line, out _);

                if (currentPosition == 0)
                {
                    timesAtZero++;
                }
            }

            return timesAtZero.ToString();
        }

        public string SolvePuzzle2(string file)
        {
            var input = FileParser.ReadInputFileAsLines(file, Year);

            var currentPosition = 50;

            var timesAtZero = 0;

            foreach (var line in input)
            {
                currentPosition = SpinDial(currentPosition, line, out var clicks);

                timesAtZero += clicks;

                if (currentPosition == 0 && clicks > 0)
                {
                    timesAtZero++;
                }
            }

            return timesAtZero.ToString();
        }

        private static int SpinDial(int currentPosition, string line, out int clicks)
        {
            clicks = 0;

            var command = line[..1];

            var number = int.Parse(line[1..]);

            currentPosition = command == "L" ? currentPosition - number
                                : currentPosition + number;

            while (currentPosition < 0)
            {
                clicks++;
                currentPosition += 100;
            }

            while (currentPosition >= 100)
            {
                clicks++;
                currentPosition -= 100;
            }

            return currentPosition;
        }

        private static int SpinDial_Original(int currentPosition, string line)
        {
            var command = line[..1];

            var number = int.Parse(line[1..]);

            currentPosition = command == "L" ? currentPosition - number
                                : currentPosition + number;

            while (currentPosition < 0)
            {
                currentPosition += 100;
            }

            while (currentPosition >= 100)
            {
                currentPosition -= 100;
            }

            return currentPosition;
        }
    }
}
