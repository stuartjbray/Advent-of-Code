namespace AdventOfCode_2026;

public class Day01
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {

        var dict = new Dictionary<int,int>();
        foreach (var line in File.ReadAllLines(folderPath + "Day01_2.txt")){
            int i;
            if (int.TryParse(line, out i)){
                if(!dict.ContainsKey(i)){
                    dict.TryAdd(i,1);
                }
                else
                {
                    dict[i]++;
                }
            }
        }

        int t = 1;
        // foreach(var d in dict.OrderBy(kv => -kv.Value).Take(3)) // PART ONE
        foreach(var d in dict.OrderBy(kv => kv.Value).Take(3))
        {
            t *= (int) d.Key;
            Console.WriteLine(d.Key + " " + d.Value);
        }
        Console.WriteLine("day 1: " + t);
    }

    public static void Main_AI()
    {
        // Count how often each number appears (non-numeric lines are skipped).
        var counts = File.ReadLines(folderPath + "Day01_2.txt")
            .Where(line => int.TryParse(line, out _))
            .GroupBy(int.Parse)
            .Select(g => (Number: g.Key, Count: g.Count()))
            .ToList();

        // Product of the three numbers at the front of an ordering.
        static long ProductOfFirst3(IEnumerable<(int Number, int Count)> ordered) =>
            ordered.Take(3).Aggregate(1L, (product, x) => product * x.Number);

        Console.WriteLine("day 1 part one: " + ProductOfFirst3(counts.OrderByDescending(x => x.Count)));
        Console.WriteLine("day 1 part two: " + ProductOfFirst3(counts.OrderBy(x => x.Count)));
    }
}
