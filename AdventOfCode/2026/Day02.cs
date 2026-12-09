namespace AdventOfCode_2026;

public class Day02
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
        var road = "roygbv";

        // -- part one
        // var targets = "roygbv"; // 11
        // var targets = "vbgyor"; // 30
        // var targets = "vvvvvv"; // 35
        // -- part two
        // var targets = "rybryb"; // 32
        // var targets = "vrvbvg"; // 33
        // var targets = "groovyyoyo"; // 55
        // var targets = "roygbvroygbvroygbv"; // 103

        var targets = File.ReadAllText(folderPath + "Day02_1.txt");

        var partTwo = true;
        if(partTwo)
        {
            // sort to maximise.
            var sortedRoad = "rvbgyo"; // worst case road.
            foreach(var c in sortedRoad)
            {
                // swap out for numbers - then sort.
                for(int i=0; i<sortedRoad.Length; i++)
                {
                    targets = targets.Replace(sortedRoad[i].ToString(), i.ToString());
                }
                // sort the string alphabetically.
                targets = new string(targets.OrderBy(c => c).ToArray());
                // swap back
                for(int i=0; i<sortedRoad.Length; i++)
                {
                    targets = targets.Replace(i.ToString(), sortedRoad[i].ToString());
                }
            }
        }
        Console.WriteLine($"targets: {targets}");

        // handle the first trip.
        targets = "r" + targets;

        // map all of the 7x7 routes and pre-calculate distances.
        var dict = new Dictionary<string,int>();
        for(int i = 0; i < road.Length; i++)
        {
            for(int j = 0; j < road.Length; j++)
            {
                string from = road[i].ToString();
                string to = road[j].ToString();
                var extraLap = i>=j ? road.Length : 0;
                int distance = (j+extraLap)-i;
                dict.Add(from + to, distance);
            }
        }
        // now go through the target pairs
        var totalDistance = 0;
        for(var i=0; i < targets.Length-1; i++){
            string from = targets[i].ToString();
            string to = targets[i+1].ToString();
            var key = from + to;
            dict.TryGetValue(key, out int dist);
            totalDistance += dist;
            // Console.WriteLine($"from {from} to {to} = {dist}");
        }

        Console.WriteLine("day 2: " + totalDistance);
    }
}
