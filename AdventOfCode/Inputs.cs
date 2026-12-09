namespace AdventOfCode;

public static class Inputs
{
    /// <summary>Folder holding a year's input files, e.g. ...\AdventOfCode\2025\ (with trailing separator).</summary>
    public static string Folder(int year)
    {
        // Walk up from bin\Debug\net10.0 to the folder containing the .csproj.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && dir.GetFiles("*.csproj").Length == 0)
            dir = dir.Parent;

        if (dir == null)
            throw new DirectoryNotFoundException("Could not find the project folder above " + AppContext.BaseDirectory);

        return Path.Combine(dir.FullName, year.ToString()) + Path.DirectorySeparatorChar;
    }
}
