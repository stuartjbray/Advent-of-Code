namespace AdventOfCode_2026;

public class Day04 {
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main() {
        // Load data
        var codeLines = File.ReadAllLines(folderPath + "Day04_1.txt");
        var totalCount = 0;

        // what is the smallest starting set, which if repeated would match the rest.
        // foreach (var c in codeLines) {
        //     totalCount += CountBarCode(c);
        // }

        totalCount = CountBarCode("rgbrgbrgb");

        Console.WriteLine("total: " + totalCount);
    }
    static int CountBarCode(string s) {
        for (int i = 1; i < s.Length; i++) {
            // if s was chopped into i length bits, would any non '?' clash?

// TODO - rethink the below.


            var usedChar = "";     
            for (int j = 0; j < s.Length; j += i) {
                if (s[j] != '?') {
                    if (usedChar == "") {
                        usedChar = s[j].ToString(); // first non? found.
                    } else {
                        if (s[j].ToString() != usedChar) {
                            // this i does not work! Move to next i and try that
                            continue;
                        }
                    }
                }
                // if reached the end without a 'continue' fail. then success!
                if(j >= s.Length)
                {
                    return (i);                    
                }
            }
        }
        return s.Length; // return worst case.
    }
}
