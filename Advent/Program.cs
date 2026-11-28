
using Advent;
using Advent.Puzzles;

const string solutionFormat = "The solution to the {0} puzzle is {1}.";

int day = 1;

int year = 2025;

IPuzzle puzzle = PuzzleFactory.GetPuzzle(day, year, out string file);

try
{
    Console.WriteLine(string.Format(solutionFormat, "first", puzzle.SolvePuzzle1(file)));
    Console.WriteLine(string.Format(solutionFormat, "second", puzzle.SolvePuzzle2(file)));
}
catch (Exception exception)
{
    Console.WriteLine($"An exception occurred: {exception.Message}");
}

Console.ReadLine();