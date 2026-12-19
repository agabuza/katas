using System.Linq;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Xml.Schema;
using System.Reflection.Metadata.Ecma335;
using System.Runtime;

namespace katas.AOC2026.Day3
{
    /// <summary>
    /// https://adventofcode.com/2026/day/3
    /// </summary>
    public class Day3
    {
        public static int FoggyForrest(char[][] map)
        {
            var size = map[0].Length;

            var currentSquareSize = size;
            var totalCount = 0;

            while(currentSquareSize > 1)
            {
                for(int ltx = 0; ltx <= map[0].Length - currentSquareSize; ltx++)
                    for (int lty = 0; lty <= map[0].Length - currentSquareSize; lty++)
                {
                    if (map[ltx][lty] == '#'
                        && map[ltx + currentSquareSize - 1][lty] == '#'
                        && map[ltx][lty + currentSquareSize - 1] == '#'
                        && map[ltx + currentSquareSize - 1][lty + currentSquareSize - 1] == '#')
                        totalCount++;
                }

                currentSquareSize--;
            }

            return totalCount;
        }        
    }
}