// Runs one day's solution: the class Day<NN> in namespace AdventOfCode_<year> (folder <year>\).
// Usage: dotnet run -- <year> <day>     e.g. dotnet run -- 2025 3
// With no arguments, the defaults below are used.

int year = 2026;
int day = 1;

if (args.Length >= 2)
{
    year = int.Parse(args[0]);
    day = int.Parse(args[1]);
}

var typeName = $"AdventOfCode_{year}.Day{day:00}";
var main = Type.GetType(typeName)?.GetMethod("Main", Type.EmptyTypes);

if (main == null)
{
    Console.Error.WriteLine($"No solution found: expected a public static Main() on {typeName}");
    return 1;
}

Console.WriteLine($"--- {year} Day {day:00} ---");
main.Invoke(null, null);
return 0;
