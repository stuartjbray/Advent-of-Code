namespace AdventOfCode;
using System.IO;

public class Day03
{
    // public static string folderPath = "C:\\Users\\stuart.bray\\RiderProjects\\AdventOfCode\\AdventOfCode\\";
    public static string folderPath = "C:\\Source_GitHub\\Advent-of-Code\\Advent-of-Code\\AdventOfCode\\";
    

    public static void Main()
    {
        List<double> biggestPerRow = new List<double>();
        
        // find biggest joltage from bank of batteries
        foreach (var line in File.ReadAllLines(folderPath + "Day03_2.txt"))
        {
            List<char> chars = line.ToCharArray().ToList();

            var simple = false;
            if (simple) {
                // var biggestTen = chars[0];
                // var biggestTenPos = 0;
                // // find biggest 'tens' column - from all but the last
                // for (int i = 0; i <= chars.Count-2; i++)
                // {
                //     if (chars[i] > biggestTen)
                //     {
                //         biggestTenPos = i;
                //         biggestTen = chars[i];
                //     }
                // }
                // // find biggest 'unit' to the right of 'tens'
                // var startPos = biggestTenPos + 1;
                // var biggestUnit = chars[startPos];
                // var biggestUnitPos = startPos;
                // for (int j = startPos; j < chars.Count; j++)
                // {
                //     if (chars[j] > biggestUnit)
                //     {
                //         biggestUnit = chars[j];
                //         biggestUnitPos = j;
                //     }
                // }
                // // final number
                // var finalNumber = int.Parse(biggestTen.ToString() + biggestUnit.ToString());
                // biggestPerRow.Add(finalNumber);
                // Console.WriteLine("Num: " + finalNumber);
                // // Console.WriteLine("Total: " + biggestPerRow.Sum());
            }
            
            // Method 2
            // From 100 pick 12.
            List<int> chosenArr = new List<int>();
            string chosenString = "";
            const int chosenLength = 12;
            int charLength = chars.Count;

            int iBiggest = 0; 
            int iBiggestPos = -1; // (this gets +1 at the start of each sweep, and should begin at 0)
            int startPos = 0;
            int endPos = 0;

            for(int j=0; j<chosenLength; j++){ // for the 12 digits of the answer
                startPos = iBiggestPos + 1; // start at 0, or the big thing chosen last sweep.
                iBiggestPos = startPos; // and where it is
                iBiggest = chars[startPos]; // search for biggest
                endPos = charLength - (chosenLength-j-1); // stop before the end, else no space.
                for(int i=startPos; i<endPos; i++){ // for this sweep
                    if(chars[i] > iBiggest){
                        iBiggest = chars[i];
                        iBiggestPos = i;
                        if(chars[i] == 57){ // ascii of 9.
                            break; // optimise.
                        }
                    }
                };
                // Biggest number found in this sweep
                chosenString += Convert.ToChar(iBiggest);
            }
            // Full string found for this line.
            Console.WriteLine(chosenString);
            biggestPerRow.Add(double.Parse(chosenString));
        }
        Console.WriteLine("Total: " + biggestPerRow.Sum());
    }
}