namespace AdventOfCode_2026;

public class Day10
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
        // Load map
        var mazeLines = File.ReadAllLines(folderPath + "Day10_1.txt");
        var mazes = new List<Maze>();

        var maze = new Maze(); // there will always be at least one.
        // load into an array.
        foreach(var line in mazeLines){
            if(line == ""){
                mazes.Add(maze);
                maze = new Maze();
            }
            else{
                maze.lines.Add(line);
            }
        }
        var totalCount = 0;
        foreach(var maze in mazes){
            totalCount += maze.Solve();
        }

        Console.WriteLine("day 3: " + totalCount);
    }

    public class Maze
    {
        int rowCount = 0;
        int colCount = 0;
        List<string> lines;
        public int Solve(){
            rowCount = lines.length;
            colCount = lines[0].length;

            // --- Djikstra
            List<string> distanceToExit = new List<string>();




        }
    }

}
