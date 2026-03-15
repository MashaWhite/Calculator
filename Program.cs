using Masha;
class Program
{

    static void Main()
    {
        do
        {
            ArrayList MyTokens;
            do
            {
                Console.WriteLine("Enter an expression: ");
                string Input = Console.ReadLine();
                MyTokens = Tokens.ToTokens(Input);
            } while (!Tokens.IsCorrect(MyTokens));

            Queue PostFixExpression = ShuntingYard.ToPostFix(MyTokens);
            PostFixExpression.Show();
            
            Console.WriteLine();
            double Result = Calculator.Calculate(PostFixExpression);
            Console.WriteLine(Result);
            Console.Write("Do you want to continue? (y/n) : ");
            string response = Console.ReadLine();
            if (response != "y")
            {
                break;
            }
        } while (true);
    }
}