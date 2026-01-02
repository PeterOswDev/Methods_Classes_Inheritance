using System;
namespace Methods;

class Methods 
{
    static void Main(string[] args) 
    {
        int a = 23;
        int b = 212;
        int score;
        FindingTheLargerNumber ftln = new FindingTheLargerNumber();
        score = ftln.LargerNumber(a, b);
        Console.WriteLine("The larger number is: {0} ", score);
        Console.ReadKey();
    }
    class FindingTheLargerNumber 
    {
        public int LargerNumber(int a, int b)
        {
            int score_exit;
            if (a > b)
                score_exit = a;
            else
                score_exit = b;
            return score_exit;



        }
    }

}
