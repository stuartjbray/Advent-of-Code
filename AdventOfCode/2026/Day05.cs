namespace AdventOfCode_2026;

public class Day05
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);
    public static bool partTwo = true;

    public static String[] actionTypes = {"A", "*A", "/A", "A->B", "oct", "bksp"};
    public static void Main()
    {
        // RunTest();

        // return;


        // Load data
        var codeLine = File.ReadAllLines(folderPath + "Day05_2.txt")[0];
        var totalCount = 0;

        // Make list of all numbers you can reach with 3 button presses.
        // [A] [A->B] [*A] [/A] [oct] [bksp]
        // Parse input into array of actions - including 'type' 'A' and 'B'.
        var allowedActions = new List<MWAction>();
        foreach(string actionDesc in codeLine.Split(" "))
        {
            // Run through each unique action.
            // ?? which is it
            string actionType = actionDesc.Contains("->") ? "A->B" : 
                actionDesc.Contains("*") ? "*A" :
                actionDesc.Contains("/") ? "/A" :
                actionDesc.Contains("oct") ? "oct" :
                actionDesc.Contains("bksp") ? "bksp" : "A";
            MWAction thisMWAction = new MWAction();
            thisMWAction.actionType = actionType;
            var actionDesc2 = actionDesc.Replace("[","").Replace("]","").ToString();
            switch(actionType)
            {
                case "A":
                    thisMWAction.A = int.Parse(actionDesc2[0].ToString());
                    break;
                case "*A":
                    thisMWAction.A = int.Parse(actionDesc2[1].ToString());
                    break;
                case "/A":
                    thisMWAction.A = int.Parse(actionDesc2[1].ToString());
                    break;
                case "A->B":
                    // Assume single digit.
                    var parts = actionDesc2.Split("->");
                    thisMWAction.A = int.Parse(parts[0]);
                    thisMWAction.B = int.Parse(parts[1]);
                    break;
                case "oct":
                case "bksp":
                    // no params
                    break;
            }
            allowedActions.Add(thisMWAction);
        }

        // Now brute force 3 * allowedActions permutations and create a list of outputs.
        var possibleOutputs = new List<int>();
        for (int i=0; i<allowedActions.Count; i++)
        {
            for (int j=0; j<allowedActions.Count; j++)
            {
                for (int k=0; k<allowedActions.Count; k++)
                {
                    int n = 0;
                    n = allowedActions[i].process(n);
                    possibleOutputs.Add(n);
                    n = allowedActions[j].process(n);
                    possibleOutputs.Add(n);
                    n = allowedActions[k].process(n);
                    possibleOutputs.Add(n);
                }
            }
        }

        // unique the list.
        var uniqueOutputs = possibleOutputs.Distinct().ToList();
        // add up the list.
        totalCount = uniqueOutputs.Sum();

        Console.WriteLine("total: " + totalCount);
    }


    public class MWAction
    {
        public string actionType = "";
        public int A;
        public int B;
        public int process(int n)
        {
            var oldN = n;
            //"A", "*A", "/A", "A->B", "oct", "bksp"};
            switch (actionType)
            {
                case "A": n = Button_A(n,A); break;
                case "*A": n = Button_StarA(n,A);break;
                case "/A": n = Button_SlashA(n,A);break;
                case "A->B": n = Button_SwapAB(n,A,B);break;
                case "oct": n = Button_Oct(n);break;
                case "bksp": n = Button_Bksp(n);break;

                default: throw new Exception("Unknown action");
            }
            if(partTwo && n > 9999){ n = oldN; } // ignore if > 9999
            return n;
        }
        public static int Button_A(int n, int a){
            // Append A to the end of n.  e.g. 123 + 4 = 1234
            return n = int.Parse(n.ToString() + a.ToString());
        }
        public static int Button_StarA(int n, int a){
            return n *= a;
        }
        public static int Button_SlashA(int n, int a)
        {
            return n / a ;
        }
        public static int Button_SwapAB(int n, int a, int b)
        {
            string s = n.ToString();
            // s = s.Replace(a.ToString(),"_");
            // s = s.Replace(b.ToString(),a.ToString());
            // s = s.Replace("_",b.ToString());
            s = s.Replace(a.ToString(), b.ToString());
            return int.Parse(s);
        }
        public static int Button_Oct(int n)
        {
            // string s = n.ToString();
            // int colMult = 1;
            // int newNum = 0;
            // for (int i=0; i<s.Length; i++)
            // {
            //     var reversedIndex = s.Length-1-i;
            //     newNum += int.Parse( s[reversedIndex].ToString() );
            //     colMult *= 8;
            // }
            // return newNum;

            // Boo - built in methods!
            return int.Parse(Convert.ToString(n, 8));
        }
        public static int Button_Bksp(int n)
        {
            String s = n.ToString();
            return int.Parse(0 + s.Substring(0,s.Length-1));
        }
    }

    static void RunTest() {
        Console.WriteLine("Running test...");
        Console.WriteLine("Button_A(123,4) = " + MWAction.Button_A(123,4));
        Console.WriteLine("Button_StarA(123,4) = " + MWAction.Button_StarA(123,4));
        Console.WriteLine("Button_SlashA(123,4) = " + MWAction.Button_SlashA(123,4));
        Console.WriteLine("Button_SwapAB(123,1,2) = " + MWAction.Button_SwapAB(123,1,2));
        Console.WriteLine("Button_Oct(123) = " + MWAction.Button_Oct(123));
        Console.WriteLine("Button_Bksp(123) = " + MWAction.Button_Bksp(123));

    }
}

