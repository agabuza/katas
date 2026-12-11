using System.Linq;
using System.Collections.Generic;

namespace katas.AOC2026.Day1
{
    class Day1
    {
        public static int Top3Occurance(int[] ids)
        {
            var dict = new Dictionary<int, int>();

            foreach(var id in ids)
            {
                if (dict.ContainsKey(id))
                    dict[id]++;
                else 
                    dict.Add(id,1);
            }

            var result = dict.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToArray();

            return result[0]*result[1]*result[2];
        }

        public static int Bottom3Occurance(int[] ids)
        {
            var dict = new Dictionary<int, int>();

            foreach(var id in ids)
            {
                if (dict.ContainsKey(id))
                    dict[id]++;
                else 
                    dict.Add(id,1);
            }

            var result = dict.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToArray();

            return result[0]*result[1]*result[2];
        }
    }
}
