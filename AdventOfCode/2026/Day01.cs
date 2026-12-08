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
}
