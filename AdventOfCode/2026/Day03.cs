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

        bool partTwo = true;

        int boxCount = 0;
        for(int row=0; row<rowCount-1; row++){
            for(int col=0; col<colCount-1; col++){
                if(targets[row][col] == '#') { // check if tree.

                    if (!partTwo)
                    {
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
                    else
                    {

                        // We have 1 tree selected. This is the first of a top-right pair to check.
                        // find all subsequent trees in the ENTIRE forest to the right+down.
                        for(int row2=row; row2<rowCount; row2++){
                            for(int col2=col+1; col2<colCount; col2++){
                                if(targets[row2][col2] == '#') { // check if tree.

                                    // Dumb case - if on the same row
                                    if(row2 == row){
                                        var width = col2 - col;
                                        if(row+width < rowCount){
                                            if(targets[row+width][col] == '#' && targets[row+width][col2] == '#'){
                                                boxCount++;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        // Fancy diagonal case.
                                        // we now have a pair of trees, maybe on a slant... The topMost and rightMost. 
                                        // TopMost is row/col. RightMost is row2/col2.
                                        // Search for a matching pair beneath. BottomMost and LeftMost.
                                        var width = col2 - col;
                                        var height = row2 - row;
                                        var furthestDist = width + height; // diagonal dist.

                                        int foundOthers = 0;
                                        // Find the bottomMost.
                                        if(row+furthestDist < rowCount && col2-height >= 0){
                                            if(targets[row+furthestDist][col2-height] == '#'){
                                                foundOthers++;
                                            }
                                        }
                                        // Find the leftMost
                                        if(row + width < rowCount && col2-furthestDist >= 0){
                                            if(targets[row + width][col2-furthestDist] == '#'){
                                                foundOthers++;
                                            }
                                        }
                                        if (foundOthers == 2){
                                            boxCount++;
                                        }
                                    }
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
