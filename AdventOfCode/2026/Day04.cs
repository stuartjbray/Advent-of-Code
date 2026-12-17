namespace AdventOfCode_2026;

public class Day04 {
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main() {
        // Load data
        var codeLines = File.ReadAllLines(folderPath + "Day04_2.txt");
        var totalCount = 0;

        var partTwo = true;

        if(!partTwo) {
            foreach (var c in codeLines) {
                totalCount += CountBarCode(c);
                // Console.WriteLine("...  " + totalCount);
            }
            Console.WriteLine("total: " + totalCount);
            return;
        }


        // what is the smallest starting set, which if repeated would match the rest.
        var s = "";
        foreach (var c in codeLines) {
            s += c;
        }
        totalCount += CountBarCode(s);

        Console.WriteLine("total: " + totalCount);
    }

    static int CountBarCode(string s) {
        for (int i = 1; i < s.Length; i++) {
            // if s was chopped into i length bits, would any non '?' clash?

            // put all j mod i chars into a list of strings.
            var chunks = Enumerable.Repeat("", i).ToList();
            for (int j = 0; j < s.Length; j++) {
                // Console.WriteLine("j: " + j + " i: " + i + " j mod i: " + (j % i) + " s.Substring(j, 1): " + s.Substring(j, 1));
                chunks[j % i] += s.Substring(j, 1);
            }
            // now check each chunk for more than one non '?'.
            var clash = false;
            foreach (var c in chunks) {
                var nonQ = c.Where(x => x != '?').Distinct().ToList();
                if (nonQ.Count > 1) {
                    clash = true;
                    break;
                }
            }

            if (!clash) {
                return i;
             }
           } 
        return s.Length; // return worst case.
    }
}
