using System;
using System.ComponentModel.DataAnnotations;

namespace Masha
{
    public class Calculator
    {
        public static double Calculate(Queue Expression)
        {
            Stack<double> NumStack = new Stack<double>();
            while (!Expression.IsEmpty())
            {
                string Element = Expression.Dequeue();
                if (Tokens.IsTextNumber(Element))
                {
                    NumStack.Push(StrToDouble(Element));
                    continue;
                }
                if (Tokens.IsTextFunction(Element))
                {
                    if (Element == "sin")
                    {
                        double Num = NumStack.Pull();
                        NumStack.Push(Math.Sin(Num));
                    }
                    else if (Element == "cos")
                    {
                        double Num = NumStack.Pull();
                        NumStack.Push(Math.Cos(Num));
                    }
                    else if (Element == "max")
                    {
                        double Num_1 = NumStack.Pull();
                        if (!Expression.IsEmpty())
                        {
                            double Num_2 = NumStack.Pull();
                            NumStack.Push(Math.Max(Num_1, Num_2));
                        }
                        else
                        {
                            NumStack.Push(Num_1);
                        }
                        
                    }
                    continue;
                }
                string Operarion = Element;
                double Num1 = NumStack.Pull();
                double Num2 = NumStack.Pull();
                double NumResult = Eval(Num2, Num1, Operarion);
                NumStack.Push(NumResult);
            }
            double result = NumStack.Pull();
            return result;
        }
            public static double Eval(double Num1, double Num2, string Operation)
        {
            switch (Operation)
            {
                case "+":
                    return Num1 + Num2;
                case "-":
                    return Num1 - Num2;
                case "*":
                    return Num1 * Num2;
                case "/":
                    return Num1 / Num2;
                case "%":
                    return Num1 % Num2;
                case "^":
                    return Math.Pow(Num1, Num2);
                //additinal practical assigment
                case "@":
                    return Min(Num1, Num2);

            }
            return 0;
        }
        public static double StrToDouble(string str)
        {
            double result = 0;
            bool ReachedComa = false;
            int ComaPointer = 0;
            bool IsNegative = false;
            int Counter = 0;

            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == '.' || str[i] == ',')
                {
                    ComaPointer = i;
                }
            }

            for (int i = 0; i < str.Length; i++)
            {
                int x = 0;
                switch (str[i])
                {
                    case '1':
                        x = 1;
                        break;
                    case '2':
                        x = 2;
                        break;
                    case '3':
                        x = 3;
                        break;
                    case '4':
                        x = 4;
                        break;
                    case '5':
                        x = 5;
                        break;
                    case '6':
                        x = 6;
                        break;
                    case '7':
                        x = 7;
                        break;
                    case '8':
                        x = 8;
                        break;
                    case '9':
                        x = 9;
                        break;
                    case '.':
                        ReachedComa = true;
                        break;
                    case '-':
                        IsNegative = true;
                        break;
                }
                
                if (ReachedComa)
                {
                    
                    result += x * Math.Pow(10, -Counter);
                    Counter++;
                }
                else
                {
                    int Pow10 = str.Length - i - 1;
                    if (ComaPointer != 0)
                    {
                        Pow10 = ComaPointer - i - 1;
                    }
                    result += x * Math.Pow(10, Pow10);
                }
            }

            if (IsNegative)
            {
                result *= -1;
            }
            return result;
        }

        public static double Min(double Num1, double Num2)
        {
            if (Num1 < Num2)
            {
                return Num1;
            }

            if (Num1 > Num2)
            {
                return Num2;
            } 
            return Num1;
        }
        /*public static double ToPower(double Num, double Power)
        {
            double result = 1;
            for (int i = 0; i < Power; i++)
            {
                result *= Power;
            }
            return result;
        }*/
    }
    
}