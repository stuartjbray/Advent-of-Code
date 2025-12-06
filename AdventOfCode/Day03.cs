namespace AdventOfCode;
using System.IO;

public class Day03
{
    public static string folderPath = "C:\\Users\\stuart.bray\\RiderProjects\\AdventOfCode\\AdventOfCode\\";

    public static void Main()
    {
        List<int> biggestPerRow = new List<int>();
        
        // find biggest joltage from bank of batteries
        foreach (var line in File.ReadAllLines(folderPath + "Day03_2.txt"))
        {
            List<char> chars = line.ToCharArray().ToList();

            var simple = false;
            if (simple) {
                var biggestTen = chars[0];
                var biggestTenPos = 0;
                // find biggest 'tens' column - from all but the last
                for (int i = 0; i <= chars.Count-2; i++)
                {
                    if (chars[i] > biggestTen)
                    {
                        biggestTenPos = i;
                        biggestTen = chars[i];
                    }
                }
                // find biggest 'unit' to the right of 'tens'
                var startPos = biggestTenPos + 1;
                var biggestUnit = chars[startPos];
                var biggestUnitPos = startPos;
                for (int j = startPos; j < chars.Count; j++)
                {
                    if (chars[j] > biggestUnit)
                    {
                        biggestUnit = chars[j];
                        biggestUnitPos = j;
                    }
                }
                // final number
                var finalNumber = int.Parse(biggestTen.ToString() + biggestUnit.ToString());
                biggestPerRow.Add(finalNumber);
                Console.WriteLine("Num: " + finalNumber);
            }
            
            // Method 2
            // From 100 pick 12.
            
            
        }
        Console.WriteLine("Total: " + biggestPerRow.Sum());
    }
}