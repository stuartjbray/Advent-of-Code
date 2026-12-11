namespace AdventOfCode_2026;

public class Day04
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
        // Load data
        var codeLines = File.ReadAllLines(folderPath + "Day10_1.txt");
        var totalCount = 0;

        // what is the smallest starting set, which if repeated would match the rest.
        foreach (var c in codeLines)
        {
            totalCount += CountBarCode(c);
        }


        Console.WriteLine("total: " + totalCount);
    }
    int CountBarCode(string s)
    {
        for(int i=1; i<s.length; i++)
        {
            // if s was chopped into i length bits, would any non '?' clash?
        }
        return s.length;
    }
}
