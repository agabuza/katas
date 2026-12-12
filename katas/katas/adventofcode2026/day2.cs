using System.Linq;
using System.Collections.Generic;

namespace katas.AOC2026.Day2
{
    /// <summary>
    /// https://adventofcode.com/2026/day/2
    /// </summary>
    class Day2
    {
        public static int RobotPath(string map, string program)
        {
            var currentPosition = 0;
            var totalDistance = 0;
            foreach (var instruction in program)
            {
                if (map[currentPosition] == instruction)
                { 
                    currentPosition++;
                    if (currentPosition == map.Length)
                    {
                        totalDistance+=currentPosition;
                        currentPosition = 0;
                    }
                }

                while(currentPosition <= map.Length && map[currentPosition] != instruction)
                {
                    currentPosition++;

                    if (currentPosition == map.Length)
                    {
                        totalDistance+=currentPosition;
                        currentPosition = 0;
                    }
                }
            }

            return totalDistance + currentPosition;
        }
    }
}
