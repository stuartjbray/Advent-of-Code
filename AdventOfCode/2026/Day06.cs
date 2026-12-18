using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

namespace AdventOfCode_2026;

public class Day06
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static void Main()
    {
        // Unfold connections to deduce what is in the centre.

        // Load data
        var data = File.ReadAllLines(folderPath + "Day06_2.txt");
        
        List<Light> lights = new List<Light>();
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

        var answerCount = centreLight.id;
        Console.WriteLine("total: " + answerCount);
    }
    public class Light() {
        public int id;
        public List<int> links;
        public int dfe = -1; // distance from edge.
    }
}
