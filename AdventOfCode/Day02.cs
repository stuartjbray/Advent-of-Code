namespace AdventOfCode;
using System.IO;

public class Day02
{
    public static string folderPath = "C:\\Users\\stuart.bray\\RiderProjects\\AdventOfCode\\AdventOfCode\\";

    public static void Main()
    {
        var invalidCount = 0;
        double invalidTotal = 0;
        var lineCount = 0;
        string lineData = File.ReadAllLines(folderPath + "Day02_2.txt")[0]; 
        
        foreach (string line in lineData.Split(","))
        {
            double fromNum = 0; 
            double toNum = 0;
            double.TryParse(line.Split('-')[0], out fromNum);
            double.TryParse(line.Split('-')[1], out toNum);

            for (double i = fromNum; i <= toNum; i++)
            {
                string str = i.ToString();
                int strLen = str.Length;
                
                // Part 1: Simple Method
                // // check if is composed of double string
                // if (strLen % 2 == 0)
                // {
                //     if (str.Substring(0, strLen / 2) == str.Substring(strLen / 2))
                //     {
                //         invalidCount++;
                //         invalidTotal += i;
                //     }
                // }
                
                // Part 2: https://adventofcode.com/2025/day/2#part2
                var halfStrLength = strLen / 2;
                var foundRepeatingPattern = false;
                for (int segLength = 1; segLength <= halfStrLength; segLength++) // For each different size segment length.
                {
                    if (strLen % segLength == 0)
                    {
                        // eg if segmentLength is 2, it repeats 3 times in a 6 long string.
                        var repeats = strLen / segLength;
                        // If you find a mismatch for EVERY seglength, then it has no repeating pattern
                        bool foundMismatchAtThisSegLength = false; 
                        for (int j = 2; j <= repeats; j++)
                        {
                            var strA = str.Substring(0, segLength);
                            var strB = str.Substring(segLength * (j - 1), segLength);
                            if (strA != strB)
                            {
                                // We found a mismatch for this SegLength, still could be a valid code, if other seg lengths also have mismatches.
                                foundMismatchAtThisSegLength = true;
                                break;
                            }
                        }
                        if (!foundMismatchAtThisSegLength)
                        {
                            // then it IS a repeating pattern, and therefore invalid.
                            foundRepeatingPattern = true;
                            invalidTotal += i;
                            break;
                        }
                    }
                }
                
            }
            
            lineCount++;
            // Console.WriteLine(" (" + invalidCount + " zeros)");
        }
        Console.WriteLine("Lines: " + lineCount + "  Total: " + invalidTotal);
    }
}