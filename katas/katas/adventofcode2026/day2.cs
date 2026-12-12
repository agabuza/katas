using System.Linq;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Xml.Schema;

namespace katas.AOC2026.Day2
{
    /// <summary>
    /// https://adventofcode.com/2026/day/2
    /// </summary>
    class Day2
    {

        public static int MaxDistProgram(string map, string program)
        {
            var newProgram = MaxDistProgramRearrange(map, program);
            return RobotPath(map, newProgram);
        }

        public static string MaxDistProgramRearrange(string map, string program)
        {
            var mapDist = LongestPathMap(map);
            var newProgram = string.Empty;
            var currentElement = 'r';
            while(program.Length > 0)
            {
                var sourceElementMap = mapDist[currentElement];
                var longestDist = sourceElementMap
                    .OrderByDescending(x => x.Value)
                    .First(x => program.Contains(x.Key));
                newProgram += longestDist.Key;
                currentElement = longestDist.Key;

                program = program.Remove(program.IndexOf(longestDist.Key), 1);
            }

            return newProgram;
        }

        public static Dictionary<char, Dictionary<char, int>> LongestPathMap(string map)
        {
            var sourceMap = new Dictionary<char, Dictionary<char, int>>();
            foreach (var sourceFlag in map)
            {
                var targetMap = new Dictionary<char, int>();
                sourceMap.Add(sourceFlag, targetMap);
                foreach (var targetFlag in map)
                {
                    var distance = RobotPath(map, targetFlag.ToString());
                    sourceMap[sourceFlag].Add(targetFlag, distance);
                }
            }

            return sourceMap;
        }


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
                        totalDistance += currentPosition;
                        currentPosition = 0;
                    }
                }

                while (currentPosition <= map.Length && map[currentPosition] != instruction)
                {
                    currentPosition++;

                    if (currentPosition == map.Length)
                    {
                        totalDistance += currentPosition;
                        currentPosition = 0;
                    }
                }
            }

            return totalDistance + currentPosition;
        }
    }
}
