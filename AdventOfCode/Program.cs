// Runs one day's solution: the class Day<NN> in namespace AdventOfCode_<year> (folder <year>\).
// Usage: dotnet run -- <year> <day>     e.g. dotnet run -- 2025 3
// With no arguments, the defaults below are used.

int year = 2026;
int day = 6;

if (args.Length >= 2)
{
    year = int.Parse(args[0]);
    day = int.Parse(args[1]);
}

// Optional third argument picks a different method, e.g. dotnet run -- 2026 1 Main_AI
string method = args.Length >= 3 ? args[2] : "Main";

var typeName = $"AdventOfCode_{year}.Day{day:00}";
var main = Type.GetType(typeName)?.GetMethod(method, Type.EmptyTypes);

if (main == null)
{
    Console.Error.WriteLine($"No solution found: expected a public static {method}() on {typeName}");
    return 1;
}

Console.WriteLine($"--- {year} Day {day:00} ---");
// DoNotWrapExceptions: errors surface at the real line in DayNN.cs, not here.
main.Invoke(null, System.Reflection.BindingFlags.DoNotWrapExceptions, null, null, null);
return 0;
