using Advent.IO;

namespace Advent.Puzzles._2026
{
    internal class Puzzle2 : IPuzzle
    {
        public int Year { get; set; }

        // The pattern that the robot must follow
        // red->orange->yellow->green->blue->violet
        private const string waypointPattern = "roygbv";

        // Objective: Calculate the total distance travelled
        public string SolvePuzzle1(string file)
        {
            // Get the input as a single line
            var input = FileParser.ReadInputFile(file, Year);

            // Get the distance travelled
            var distanceTravelled = GetDistanceTravelled(input);

            // Convert the distance to a string
            return distanceTravelled.ToString();
        }

        // Objective: Rearrange the input to travel the furthest
        // distance and return the distance
        public string SolvePuzzle2(string file)
        {
            // Get the input as a single line
            var input = FileParser.ReadInputFile(file, Year);

            // Rearrange the inputs to travel the maximum distance
            var rearranged = RearrangeInputs(input);

            // Get the distance travelled
            int distanceTravelled = GetDistanceTravelled(rearranged);

            // Convert the distance to a string
            return distanceTravelled.ToString();
        }

        private static string ShiftPattern(string currentPattern, char character)
        {
            // Get the index of the character in the pattern
            var index = currentPattern.IndexOf(character);

            // Return a new pattern starting with the character, and shifting
            // everything before the character to the end
            return currentPattern.Substring(index) + currentPattern.Substring(0, index);
        }

        private static int GetDistanceTravelled(string input)
        {
            // Track the distance travelled
            int distanceTravelled = 0;

            // Set the upcoming pattern to the base pattern
            var upcomingPattern = waypointPattern;

            // Go through each character in the input
            for (var i=0; i<input.Length; i++)
            {
                // Set the next waypoint as the current character
                var nextWaypoint = input[i];

                // If the pattern starts with the waypoint
                if (upcomingPattern.StartsWith(nextWaypoint))
                {
                    // Travel forward a full pattern until the next instance
                    // of that waypoint
                    distanceTravelled += waypointPattern.Length;
                }
                else
                {
                    // Travel forward to the point in the pattern where
                    // the waypoint occurs
                    distanceTravelled += upcomingPattern.IndexOf(nextWaypoint);

                    // Shift the pattern to begin at the current waypoint
                    upcomingPattern = ShiftPattern(upcomingPattern, nextWaypoint);
                }
            }

            // Return the distance travelled
            return distanceTravelled;
        }

        private static string RearrangeInputs(string input)
        {
            // Store the rearranged characters of the input
            var rearranged = string.Empty;

            // Set the most optimal root as the waypoint pattern but reversed,
            // and with red first
            // When starting at red, red is furthest distance followed by
            // violet, blue, green, yellow then orange
            var optimalRoute = "rvbgyo";

            // While there are still characters in the optimal route and
            // the input (these are shortened as data is parsed)
            while (optimalRoute.Length > 0 && input.Length > 0)
            {
                // Get the most optimal character
                var character = optimalRoute.First();

                // Find the next instance of the character in the input
                var index = input.IndexOf(character);

                // If the character is in the input
                while (index >= 0)
                {
                    // Add the character to the end of the rearranged pattern
                    rearranged += character;

                    // Remove the character from the input
                    input = input.Remove(index, 1);

                    // Find the next instance of the character in the input
                    index = input.IndexOf(character);
                }

                // Remove the first character from the optimal route
                optimalRoute = optimalRoute.Remove(0, 1);
            }

            // Return the rearranged input
            return rearranged;
        }

        /*
        The initial solution to puzzle 1 before unlocking puzzle 2.

        // Objective: Calculate the total distance travelled
        public string SolvePuzzle1(string file)
        {
            // Get the input as a single line
            var input = FileParser.ReadInputFile(file, Year);

            // Track the distance travelled
            int distanceTravelled = 0;

            // Set the upcoming pattern to the base pattern
            var upcomingPattern = waypointPattern;

            // Go through each character in the input
            for (var i=0; i<input.Length; i++)
            {
                // Set the next waypoint as the current character
                var nextWaypoint = input[i];

                // If the pattern starts with the waypoint
                if (upcomingPattern.StartsWith(nextWaypoint))
                {
                    // Travel forward a full pattern until the next instance
                    // of that waypoint
                    distanceTravelled += waypointPattern.Length;
                }
                else
                {
                    // Travel forward to the point in the pattern where
                    // the waypoint occurs
                    distanceTravelled += upcomingPattern.IndexOf(nextWaypoint);

                    // Shift the pattern to begin at the current waypoint
                    upcomingPattern = ShiftPattern(upcomingPattern, nextWaypoint);
                }
            }

            // Convert the distance to a string
            return distanceTravelled.ToString();
        }
        */
    }
}