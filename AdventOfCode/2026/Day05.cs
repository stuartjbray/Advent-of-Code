namespace AdventOfCode_2026;

public class Day05
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    public static String[] actionTypes = {"A", "*A", "/A", "A->B", "oct", "bksp"};
    public static void Main()
    {
        // Load data
        var codeLine = File.ReadAllLines(folderPath + "Day05_1.txt")[0];
        var totalCount = 0;

        // Make list of all numbers you can reach with 3 button presses.
        // [*A] [A->B] [*A] [/A] [oct] [bksp]
        // Parse input into array of actions - including 'type' 'A' and 'B'.
        var allowedActions = new List<MWAction>();
        foreach(string actionDesc in codeLine.Split(" "))
        {
            // Run through each unique action.
            // ?? which is it
            string actionType = "A";
            MWAction thisMWAction = new MWAction();
            thisMWAction.A = 1;
            thisMWAction.B = 1;
            thisMWAction.actionType = "A";
            allowedActions.Add(thisMWAction);
        }

        // Now brute force 3 * allowedActions permutations and create a list of outputs.

        // unique the list.

        Console.WriteLine("total: " + totalCount);
    }


    public class MWAction
    {
        public string actionType;
        public int A;
        public int B;
        public int process(int n)
        {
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
            return n;
        }
        static int Button_A(int n, int a){
            return n += a;
        }
        static int Button_StarA(int n, int a){
            return n *= a;
        }
        static int Button_SlashA(int n, int a)
        {
            return n / a ;
        }
        static int Button_SwapAB(int n, int a, int b)
        {
            string s = n.ToString();
            s = s.Replace(a.ToString(),"_");
            s = s.Replace(b.ToString(),a.ToString());
            s = s.Replace("_",b.ToString());
            return int.Parse(s);
        }
        static int Button_Oct(int n)
        {
            string s = n.ToString();
            int colMult = 1;
            int newNum = 0;
            for (int i=0; i<s.Length; i++)
            {
                newNum = int.Parse( s[s.Length-i].ToString() );
                colMult *= 8;
            }
            return newNum;
        }
        static int Button_Bksp(int n)
        {
            String s = n.ToString();
            return int.Parse(s.Substring(s.Length-1));
        }
    }
}

