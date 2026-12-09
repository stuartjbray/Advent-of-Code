namespace AdventOfCode;
using System.IO;

public class Day04
{
    // public static string folderPath = "C:\\Users\\stuart.bray\\RiderProjects\\AdventOfCode\\AdventOfCode\\";
    public static string folderPath = "C:\\Source_GitHub\\Advent-of-Code\\Advent-of-Code\\AdventOfCode\\";
    

    public static void Main()
    {
        // find which cell has <4 neighs active.
        
        var grid = new List<List<int>>();
        var grid2 = new List<List<int>>(); // analysis grid

        // load up map
        int x = 0; int y = 0;
        foreach (var line in File.ReadAllLines(folderPath + "Day04_1.txt"))
        {
            grid.Add(new List<int>());
            grid2.Add(new List<int>());
            for(x=0; x<line.Length; x++)
            {
                grid[y].Add(line[x].ToString() == "." ? 0 : 1);
                grid2[y].Add(0);
            }
            y++;
        }

        int removedRolls = 0;
        int removedRollsTotal = 0;
        do {
            // count neighs
            for(y=0; y<grid.Count; y++)
            {
                for(x=0; x<grid[y].Count; x++)
                {
                    // count neighs
                    var neighs = countNeighs(grid, x, y);
                    grid2[y][x] = neighs;
                }
            }

            var totalSub4 = 0;
            for(y=0; y<grid.Count; y++)
            {
                for(x=0; x<grid[y].Count; x++)
                {
                    // if you are active
                    if(grid[y][x] == 1)
                    {
                        // count neighs                
                        if(grid2[y][x] < 4) totalSub4++;
                    }
                    else
                    {
                        grid2[y][x] = 0;
                    }
                }
            }

            // print grid2
            for(y=0; y<grid.Count; y++)
            {
                for(x=0; x<grid[y].Count; x++)
                {
                    // count neighs                
                    Console.Write(grid2[y][x]);
                }
                Console.WriteLine("--------------");
            }

            // Apply grid2 to grid1 - remove accessible rolls
            removedRolls = 0;
            for(y=0; y<grid.Count; y++)
            {
                for(x=0; x<grid[y].Count; x++)
                {
                    
                    if(grid2[y][x] < 4)
                    {
                        removedRolls++;                    
                        grid[y][x] = 0;
                    } 
                }
            }
            removedRollsTotal += removedRolls;
        } while (removedRolls > 0);

        Console.WriteLine("Grid2:" + removedRollsTotal);
    }

    public static int countNeighs(List<List<int>> grid, int x, int y)
    {
        var neighs = 0;
        if(x > 0 && grid[y][x-1] == 1) neighs++;
        if(x < grid[y].Count-1 && grid[y][x+1] == 1) neighs++;
        if(y > 0 && grid[y-1][x] == 1) neighs++;
        if(y < grid.Count-1 && grid[y+1][x] == 1) neighs++;
        if(x > 0 && y > 0 && grid[y-1][x-1] == 1) neighs++;
        if(x < grid[y].Count-1 && y > 0 && grid[y-1][x+1] == 1) neighs++;
        if(x > 0 && y < grid.Count-1 && grid[y+1][x-1] == 1) neighs++;
        if(x < grid[y].Count-1 && y < grid.Count-1 && grid[y+1][x+1] == 1) neighs++;
        return neighs;
    }
}