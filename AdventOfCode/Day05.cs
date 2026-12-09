namespace AdventOfCode;

using System.Diagnostics;
using System.IO;

public class Day05
{
    // public static string folderPath = "C:\\Users\\stuart.bray\\RiderProjects\\AdventOfCode\\AdventOfCode\\";
    // public static string folderPath = "C:\\Source_GitHub\\Advent-of-Code\\Advent-of-Code\\AdventOfCode\\";
    public static string folderPath = "C:\\Source_GitHub\\Advent-Of-Code\\AdventOfCode\\";

    public static void Main()
    {
        var answerTotal = 0;
        List<Range> ranges = new List<Range>();
        bool loadingRanges = true;
        bool simple = false;
        foreach (var line in File.ReadAllLines(folderPath + "Day05_2.txt"))
        {
            // load ranges
            if(loadingRanges)
            {
                if(line == "")
                {
                    loadingRanges = false;
                    continue;
                }
                var parts = line.Split('-');
                var range = new Range();
                range.fromNum = double.Parse(parts[0]);
                range.toNum = double.Parse(parts[1]);
                ranges.Add(range);
                continue;
            }

            if (simple)
            {
                // count how many ingredients are in any range
                if(!loadingRanges){
                    foreach(var r in ranges)
                    {
                        var num = double.Parse(line);
                        if(r.IsInRange(num))
                        {
                            answerTotal++;
                            break;
                        }
                    }
                }
            }
        }

        // count ingredients from ranges but handle the overlapping ranges.
        var r1Count = 0; var r2Count = 0;
        foreach(Range r1 in ranges)
        {
            r1Count++;
            r2Count = 0;
            foreach(Range r2 in ranges)
            {
                r2Count++;
                if(r1 != r2 && !r2.isDeleted && !r1.isDeleted )
                {
                    // check for overlap
                    // Debug.Print("Comparing R1: " + r1.fromNum + "-" + r1.toNum + " with R2: " + r2.fromNum + "-" + r2.toNum);
                    if(r2.IsInRange(r1.fromNum) || r2.IsInRange(r1.toNum))
                    {
                        // merge ranges
                        // Debug.Print("Merging R1: " + r1.fromNum + "-" + r1.toNum + " with R2: " + r2.fromNum + "-" + r2.toNum);
                        r1.fromNum = Math.Min(r1.fromNum, r2.fromNum);
                        r1.toNum = Math.Max(r1.toNum, r2.toNum);
                        r2.isDeleted = true;
                        r2.fromNum = 0;
                        r2.toNum = 0;
                        break;
                    }
                }
            }
        } 

        foreach(Range r in ranges)
        {
            // Debug.Print("Final Range: " + r.fromNum + "-" + r.toNum + " Deleted: " + r.isDeleted);
        }

        Console.WriteLine("Final:" + ranges.Sum(x => x.isDeleted ? 0 : x.size()));

        // 342470514026755 is too high.
    }

    class Range()
    {
        public double fromNum { get; set; }    
        public double toNum { get; set; }
        public bool isDeleted { get; set; } = false;
        public bool IsInRange(double num)
        {
            return num >= fromNum && num <= toNum;
        }
        public double size(){
            return (toNum - fromNum) +1;
        }
    }
}