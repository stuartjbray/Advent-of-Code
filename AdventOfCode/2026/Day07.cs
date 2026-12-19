namespace AdventOfCode_2026;

public class Day07
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
/*
A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
*/


        // Shovel location data
        // Each fact is either, A) a location, B) an offset, C) Between.
        // Loop each fact, 
            // if an offset from a location, upgrade it to a location.
            // if between 2 locations, upgrade to a location.
            // Repeat until everything is a location.

        // Load data
        var data = File.ReadAllLines(folderPath + "Day07_2.txt");
        var facts = new List<Fact>();
        foreach(var line in data){
            // parse line into Fact object
            var fact = new Fact();
            if(line.Contains("is at")){
                fact.type = "location";
                var parts = line.Split(" is at ");
                fact.name = parts[0];
                var coords = parts[1].Split(",");
                fact.x = int.Parse(coords[0]);
                fact.y = int.Parse(coords[1]);
            } else if (line.Contains("is +") || line.Contains("is -")){
                fact.type = "offset";
                var parts = line.Split(" is ");
                fact.name = parts[0];
                var offsetParts = parts[1].Split(" from ");
                var offsetCoords = offsetParts[0].Split(",");
                fact.x = int.Parse(offsetCoords[0]);
                fact.y = int.Parse(offsetCoords[1]);
                fact.targetA = offsetParts[1];
            } else if (line.Contains("is between")){
                fact.type = "between";
                var parts = line.Split(" is between ");
                fact.name = parts[0];
                var targets = parts[1].Split(" and ");
                fact.targetA = targets[0];
                fact.targetB = targets[1];
            }
            facts.Add(fact);
        }

        // Loop until all facts are locations
        for(int i=0; i<100; i++) {

            foreach(var f in facts) {
                if(f.type == "offset") {
                    var targetFact = facts.FirstOrDefault(x => x.name == f.targetA);
                    if(targetFact != null && targetFact.type == "location") {
                        f.x += targetFact.x;
                        f.y += targetFact.y;
                        f.type = "location";
                    }
                } else if(f.type == "between") {
                    var targetAFact = facts.FirstOrDefault(x => x.name == f.targetA);
                    var targetBFact = facts.FirstOrDefault(x => x.name == f.targetB);
                    if(targetAFact != null && targetAFact.type == "location" && targetBFact != null && targetBFact.type == "location") {
                        f.x = (targetAFact.x + targetBFact.x) / 2;
                        f.y = (targetAFact.y + targetBFact.y) / 2;
                        f.type = "location";
                    }
                }
            }

            if(facts.All(x => x.type == "location")) {
                break;
            }
        }

        // Part Two: Find the big X???
        // Simplify the numbers by ordering then indexing.
        int aCount = 0;
        foreach(var a in facts.OrderBy(x => x.x)) {
            a.x2 = aCount++;
        }
        int bCount = 0;
        foreach(var b in facts.OrderBy(x => x.y)) {
            b.y2 = bCount++;
        }
        var xMin = facts.Min(x => x.x2);
        var xMax = facts.Max(x => x.x2);
        var yMin = facts.Min(x => x.y2);
        var yMax = facts.Max(x => x.y2);
        Console.WriteLine($"xMin: {xMin}, xMax: {xMax}, yMin: {yMin}, yMax: {yMax}");


        List<string> map = Enumerable.Repeat(new string('.', xMax + 50), xMax + 1).ToList();
        foreach(var f in facts) {
            map[f.y2] = map[f.y2].Remove(f.x2, f.name.Length).Insert(f.x2, f.name);
        }
        // Print map
        File.WriteAllLines(folderPath + "Day07_2_output.txt", map);
            


        // for(int y=0; y<map.GetLength(0); y++) {
        //     for(int x=0; x<map.GetLength(1); x++) {
        //         data2.Write( (map[y,x] == '\0' ? '.' : map[y,x]).ToString() );
        //     }
        //     data2.WriteLine();
        // }



        var shovelFact = facts.FirstOrDefault(x => x.name == "SHOVEL");
        Console.WriteLine("answer: " + shovelFact.x + "," + shovelFact.y);
    }
    public class Fact{
        public string name;
        public string type; // location, offset, between
        public string targetA; 
        public string targetB; 
        public int x;
        public int y;
        public int x2;
        public int y2;
    }
}
