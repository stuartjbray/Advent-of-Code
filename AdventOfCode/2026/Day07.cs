namespace AdventOfCode_2026;

public class Day07
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
        // Shovel location data
        // Each fact is either, A) a location, B) an offset, C) Between.
        // Loop each fact, 
            // if an offset from a location, upgrade it to a location.
            // if between 2 locations, upgrade to a location.
            // Repeat until everything is a location.



        // Load data
        var data = File.ReadAllLines(folderPath + "Day07_1.txt");
        var totalCount = 0;
        Console.WriteLine("total: " + totalCount);
    }
}
