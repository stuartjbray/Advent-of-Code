namespace AdventOfCode_2026;

public class Day05
{
    public static string folderPath = AdventOfCode.Inputs.Folder(2026);

    var actionTypes = new Array["A", "*A", "/A", "A->B", "oct", "bksp"];
    public static void Main()
    {
        // Load data
        var codeLine = File.ReadLine(folderPath + "Day05_1.txt");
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
        public process(int n)
        {
            switch (actionType)
            {
                case actionTypes[0]: Button_A(n,A);
                case actionTypes[1]: Button_StarA(n,A);
                case actionTypes[2]: Button_SlashA(n,A);
                case actionTypes[3]: Button_SwapAB(n,A,B);
                case actionTypes[4]: Button_Oct(n);
                case actionTypes[5]: Button_Bksp(n);
                default: Console.Error();
                break;
            }
            return n;
        }
    }


    int Button_A(int n, int a){
        return n += a;
    }
    int Button_StarA(int n, int a){
        return n *= a;
    }
    int Button_SlashA(int n, int a)
    {
        return s = Math.floor(n/a);
    }
    int Button_SwapAB(int n, int a, int b)
    {
        string s = n.ToString();
        s = s.Replace(a.ToString(),"_");
        s = s.Replace(b.ToString(),a.ToString());
        s = s.Replace("_",b.ToString());
        return int.Parse(s);
    }
    int Button_Oct(int n)
    {
        string s = n.ToString();
        int colMult = 1;
        int newNum = 0;
        for (int i=0; i<s.Length; s++)
        {
            newNum = int.Parse(s[s.Length-i]);
            colMult *= 8;
        }
        return s;
    }
    int Button_Bksp(int n)
    {
        String s = n.ToString();
        return int.Parse(s.Left(s.Length-1));
    }
}
