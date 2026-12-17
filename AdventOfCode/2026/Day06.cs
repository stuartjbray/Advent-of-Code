namespace AdventOfCode_2026;

public class Day06
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
        // Unfold connections to deduce what is in the centre.
        
        // First square root the number of lights to determine square width.
        // Then fill in the bi-directional links 
            // for each light
                // find each link of yours and put yourself on it.

        // For each node give it a 'distanceFromEdge' upper and lower bound.
        // If 3 links then dfe 0.
        // If it links to a dfe 0 and has no dfe, it is dfe + 1
        // If it links to a dfe n and has no dfe, it is n + 1

        // At each pass expect 4w-2 links, then deduct 2 from w.
        // Last pass is 1 node - which is the answer.

        // Load data
        var data = File.ReadAllLines(folderPath + "Day06_1.txt");
        var totalCount = 0;
        Console.WriteLine("total: " + totalCount);
    }
}
