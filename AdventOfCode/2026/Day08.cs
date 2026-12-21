using System.Text;

namespace AdventOfCode_2026;

public class Day08
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
        // Load data
        // var data = File.ReadAllLines(folderPath + "Day08_1.txt");


        // var seed = "abcde";
        // var start = 60;
        // var pLen = 8;

        // Seed: mrsnwqfb
        // Password start: 1631
        // Password length: 16

        var seed = "mrsnwqfb";
        var start = 1631;
        var pLen = 16;


        var body = new StringBuilder();
        body.Append(seed);
        var step = 0;
        // while(body.Length < start + pLen) {
        //     var extract = body.ToString().Substring(step,step+1).ToCharArray();
        //     Array.Reverse(extract);
        //     body.Append(new String(extract));
        //     step++;
        // }
        // // read off final result
        // var answer = body.ToString().Substring(start-1,pLen);



        // part two - start with 100,000,000,000,000

        var watch = System.Diagnostics.Stopwatch.StartNew();

        // mag 6 = 0 seconds
        // mag 7 = 13 seconds
        // mag 8 = 223 seconds. 97Mb file.
        // mag 9 =  seconds
        // mag 9 =  seconds
        start = 1000000;
        while(body.Length < start + pLen) {

            // optimise by cutting off the start character??
            // ??????????
            // Still won't be enough. There may be a looping pattern i can look for?

            var extract = body.ToString().Substring(step,step+1).ToCharArray();
            Array.Reverse(extract);
            body.Append(new String(extract));
            step++;
        }
        File.WriteAllText(folderPath + "Day08_1_output.txt", body.ToString());

        watch.Stop();
        var elapsedMs = watch.ElapsedMilliseconds;

        // read off final result
        var answer = body.ToString(); 

        Console.WriteLine("finished after " + (elapsedMs/1000) );
    }
}
