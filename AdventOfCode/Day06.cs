namespace AdventOfCode;

using System.Diagnostics;
using System.IO;

public class Day06
{
    // public static string folderPath = "C:\\Users\\stuart.bray\\RiderProjects\\AdventOfCode\\AdventOfCode\\";
    // public static string folderPath = "C:\\Source_GitHub\\Advent-of-Code\\Advent-of-Code\\AdventOfCode\\";
    public static string folderPath = "C:\\Source_GitHub\\Advent-Of-Code\\AdventOfCode\\";

    public static void Main()
    {
        double answerTotal = 0;
        List<List<double>> vals = new List<List<double>>();
        List<string> operations = new List<string>();

        List<Column> columns = new List<Column>();
        foreach (var line in File.ReadAllLines(folderPath + "Day06_2.txt"))
        {
            if(columns.Count == 0)
            {
                // initialize columns
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                for(int i = 0; i < parts.Length; i++)
                {
                    columns.Add(new Column());
                }
            }
            var colIndex = 0;
            foreach(var val in line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var col = columns[colIndex];
                if(val == "+" || val == "*")
                {
                    col.operation = val;
                }
                else
                {
                    col.values.Add(double.Parse(val));
                }
                colIndex++;
            }
        }


        foreach(var col in columns)
        {
            var d = col.ApplyOperation();
            Debug.Print("col: " + col.operation + " new total: " + d);
            answerTotal += d;
        }
  
        Console.WriteLine("Final:" + answerTotal);

    }

    class Column()
    {
        public List<double> values = new List<double>();
        public string operation = "";
        public double ApplyOperation()
        {
            switch(operation)
            {
                case "+":
                    return values.Sum();
                case "*":
                    double total = 1;
                    for(int i=0; i< values.Count; i++)
                    {
                        total *= values[i];
                    }
                    return total;
            }
            return 0;
        }
    }
}