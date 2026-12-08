namespace AdventOfCode_2025;
using System.IO;

public class Day01
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2025);

    public static void Main()
    {
        const int dialSize = 100;
        var dialPos = 50;
        var totalZeros = 0;
        var lineCount = 0;
        foreach (var line in File.ReadAllLines(folderPath + "Day01_2.txt"))
        {
            var dir = line.First() == 'L' ? -1 : 1;
            var startPos = dialPos;
            var distance = 0;
            
            int.TryParse(line.Substring(1), out distance);
            dialPos += distance * dir;
            while (dialPos < 0)
            {
                dialPos += dialSize;
                totalZeros++;
            }
            while (dialPos >= dialSize){
                dialPos -= dialSize;
                totalZeros++;
            }
            // Final position
            if (dialPos == 0)
            {
                totalZeros++;
            }
            lineCount++;
            Console.WriteLine(startPos + " " + line + " = " + dialPos + " (" + totalZeros + " zeros)");
        }
        Console.WriteLine("Lines: " + lineCount + "  Total zeros: " + totalZeros);
    }
}
