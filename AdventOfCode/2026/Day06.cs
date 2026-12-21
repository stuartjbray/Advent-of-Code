using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

namespace AdventOfCode_2026;

public class Day06
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);
    public static List<Light> lights;
    public static void Main()
    {
        // Unfold connections to deduce what is in the centre.

        // Load data
        var data = File.ReadAllLines(folderPath + "Day06_2.txt");
        
        lights = new List<Light>();
        foreach(var d in data) {
            var lig = new Light();
            var dSplit = d.Split("-");
            lig.id = int.Parse( dSplit[0] );
            lig.links = dSplit[1].Split(",").Select(x => int.Parse(x)).ToList();
            lights.Add(lig);
        }
        // now flesh out the rest
        for(var i=0; i<lights.Count; i++) {
            Light l = lights[i];
            foreach(var k in l.links) {
                // does link exist as a light? if not add it
                var myLink = lights.SingleOrDefault(x => x.id == k);
                if(myLink == null) {
                    lights.Add(new Light(){ id = k, links = new List<int>(){ l.id }});
                } else {
                    // does it have ME on it as a return link? if not add it.
                    if (!myLink.links.Exists(x => x == l.id)) {
                        myLink.links.Add(l.id);
                    }
                }
            }
        }

        int lightsMeasured = 0;
        foreach(var l in lights.Where(x => x.links.Count() <= 3)){
            l.dfe = 0;
            lightsMeasured++;
        }
        int level = 0;
        while (level < 100) {
            foreach(var l in lights.Where(x => x.dfe == level)){
                foreach(var k in l.links) {
                    var myLink = lights.Single(x => x.id == k);
                    if(myLink.dfe == -1){
                        myLink.dfe = level+1; 
                        lightsMeasured++;
                    }
                }
            }
            if(lightsMeasured >= lights.Count() ){ level=101; }
            level++;
        }
        var centreLight = lights.OrderByDescending(x => x.dfe).First();



        
        // First square root the number of lights to determine square width.
        // Then fill in the bi-directional links 
            // for each light
                // find each link of yours and put yourself on it.

        // For each node give it a 'distanceFromEdge' upper and lower bound.
        // If 3 links then dfe 0.
        // If it links to a dfe 0 and has no dfe, it is dfe + 1
        // If it links to a dfe n and has no dfe, it is n + 1

        // At each pass expect 4w-2 links, then deduct 2 from w.
        // Last pass is 1 node - which is the answer.


        // Part Two
        // output put the guessed xy coords of nodes 1 2 3 2026
        // Pin the tiles into an arbitrary grid, which may later need to be flipped/rotated.
        var cornerLights = lights.Where(x => x.links.Count == 2);
        var edgeLights = lights.Where(x => x.links.Count == 3);
        var centreLights = lights.Where(x => x.links.Count == 4);
        int width = (edgeLights.Count()/4)+2;

        Light lastLight = cornerLights.First(); // 1 in 4 choice
        for(var r = 0; r<width; r++) {
            for(var c = 0; c<width; c++) {

                if(r == 0) {
                    // Top row has a few degrees of freedom
                    if(c == 0) {
                        // already picked
                    }else if( c < width - 1) {
                        lastLight = lastLight.GetLinks().First(x => x.links.Count() == 3 && x.row == -1); // 1 in 2 choice.
                    }else if( c == width - 1) {
                        lastLight = lastLight.GetLinks().First(x => x.links.Count() == 2); // top right corner
                    }
                    lastLight.setRC(r,c);
                } else {
                    // subsquent rows only have one dangling link to the locked down parent row above. Deterministic!
                    var parentLight = lights.FirstOrDefault(x => x.row == r-1 && x.col == c);
                    lastLight = parentLight.GetLinks().FirstOrDefault(x => x.row == -1);
                    if(lastLight != null) {
                        lastLight.setRC(r,c);                        
                    }
                }

            }
        }

        // output pos of the 4 specials
        List<Light> answerLights = new List<Light>();
        answerLights.Add(lights.First(x => x.id == 1));
        answerLights.Add(lights.First(x => x.id == 2));
        answerLights.Add(lights.First(x => x.id == 3));
        answerLights.Add(lights.First(x => x.id == 2026));
        Console.WriteLine("lights: 1 2 3 2026");
        foreach(var al in answerLights) {
            Console.WriteLine(al.id + " " + al.row + " " + al.col);            
        }

        /*
         Then in excel work out the flip/rotating, and the offset.
         By starting on the first corner, by chance X was correct, and Y was minus.
         So if i do x+20 and -y+66 it converts from my arbitrary row/cols to the correct row/cols
         So light 2026 in my coords is (21,-13), and in the correct coords is (41,53)
        */


        var answerCount = centreLight.id;
        Console.WriteLine("total: " + answerCount);
    }
    public class Light() {
        public int id;
        public List<int> links;
        public int dfe = -1; // distance from edge.
        public int row = -1;
        public int col = -1;
        public void setRC(int r, int c) {
            row = r; col = c;
        }
        public List<Light> GetLinks() {
            return lights.Where(x => links.Contains(x.id) ).ToList();
        }
    }
}
