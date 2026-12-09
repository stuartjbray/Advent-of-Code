namespace AdventOfCode_2026;

public class Day03
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
        // Find trees in a grid.
        var targets = File.ReadAllLines(folderPath + "Day03_1.txt");
        // load into an array.
        var rowCount = targets.Length;
        var colCount = targets[0].Length;

        int boxCount = 0;
        for(int row=0; row<rowCount-1; row++){
            for(int col=0; col<colCount-1; col++){
                if(targets[row][col] == '#') { // check if tree.
                    // find all subsequent trees in this row.
                    for(int col2=col+1; col2<colCount; col2++){
                        if(targets[row][col2] == '#') { // check if tree.
                            // we now have a pair of trees in the same row. Search for a matching pair beneath.
                            var width = col2 - col;
                            if(row+width < rowCount){
                                if(targets[row+width][col] == '#' && targets[row+width][col2] == '#'){
                                    boxCount++;
                                }
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine("day 3: " + boxCount);
    }
}
