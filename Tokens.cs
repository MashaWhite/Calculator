namespace Masha
{
    internal class Tokens
    {
        public static ArrayList ToTokens(string input)
        {
            ArrayList Result = new ArrayList();
            string Buffer = "";

            for (int i = 0; i < input.Length; i++)
            {
                char Element = input[i];

                //Якщо поточний елемент це цифра, записуємо в буфер
                //Якщо це від'ємна цифра, то або вона записаний в дужках або це перший елемент і==0 
                if (Char.IsDigit(Element) || (Element == '.') || ((Element == '-') && (i==0 || (input[i-1] == '('))))
                {
                    Buffer += Element.ToString();
                }
                //Якщо це буква - перевіряємо чи це функція
                else if (Char.IsLetter(Element))
                {
                    string Function = "";
                    for (; i < input.Length && Char.IsLetter(input[i]); i++)
                    {
                        Element = input[i];
                        Function += Element;
                    }
                    if (IsTextFunction(Function))
                    {
                        Result.Add(Function);
                        //повернути індекс, щоб не втратився один елемент
                        i--;
                        continue;
                    }
                    else
                    {
                        Console.WriteLine(Function);
                        throw new Exception("unknown function");
                    }
                }
                //Якщо це кома - припускаємо, що це функція max(x,y) - додаємо буфер в результат
                else if (Element == ',' && (Buffer != ""))
                {
                    Result.Add(Buffer);
                    Buffer = "";
                }
                //Якщо це пробіл- пропускаємо
                else if (Element == ' ')
                {
                    continue;
                }
                //Якщо це не цифра і не пробіл додаємо до результату як самостійний токен
                else
                {
                    //додаю попереднє число, що лежить у буфері, якщо буфер не пустий
                    if (Buffer != "")
                    {
                        Result.Add(Buffer);
                        Buffer = "";
                    }
                    //додаю поточний символ
                    Result.Add(Element.ToString());
                }
                //Якщо ми на останньому елементі і буфер не пустий, додати число, що лежить у буфері
                if (i == input.Length - 1)
                {
                    if (Buffer != "")
                    {
                        Result.Add(Buffer);
                    }
                }

            }
            return Result;
        }

        public static bool IsCorrect(ArrayList Tokens)
        {
            //для перевірки на дужки потім
            int LeftBracketsCounter = 0;
            int RightBracketsCounter = 0;

            for (int i = 0; i < (Tokens.Count() - 1); i++)
            {
                string Token = Tokens.GetAt(i);
                string NextToken = Tokens.GetAt(i + 1);
                //Якщо перший елемент це операція - false
                if ((i == 0) && (IsTextOperation(Token)) && (Token != "(") && (Token != "-"))
                {
                    Console.WriteLine("First element can't be an operation");
                    return false;
                }
                //Якщо останній елемент це операція і це не "=" - false
                if ((i == (Tokens.Count() - 2)) && (NextToken != "=") && (IsTextOperation(NextToken)) && (NextToken != ")"))
                {
                    Console.WriteLine("Last element can't be an operation");
                    return false;
                }
                if (IsTextOperation(Token) && (IsTextOperation(NextToken)))
                {
                    if ((Token != ")") && (Token != "(") && (NextToken != ")") && (NextToken != "("))
                    {
                        Console.WriteLine($"Two operarions staight is incorrect - {Token}, {NextToken}");
                        return false;
                    }
                }
                if (IsTextLetter(Token) && !IsTextFunction(Token))
                {
                    Console.WriteLine($"Letters are invalid: {Token}");
                    return false;
                }
                if (!IsTextNumber(Token) && !IsTextOperation(Token) && !IsTextFunction(Token))
                {
                    Console.WriteLine("Unknown symbol: ", Token);
                    return false;
                }
                //Чи закриті дужки
                
                if (Token == "(" || ((i == (Tokens.Count() - 2)) && NextToken == "("))
                {
                    LeftBracketsCounter++;
                }
                if (i == (Tokens.Count() - 2) && NextToken == ")")
                {
                    RightBracketsCounter++;
                }
                if (Token == ")")
                {
                    RightBracketsCounter++;
                }
            }
            if (LeftBracketsCounter != RightBracketsCounter)
            {
                Console.WriteLine($"right brackets: {RightBracketsCounter.ToString()}");
                Console.WriteLine($"left brackets:  {LeftBracketsCounter.ToString()} ");
                Console.WriteLine("unclosed brackets");
                return false;
            }
            return true;
        }
        public static bool IsTextNumber(string Text)
        {
            for (int i = 0; i < Text.Length; i++)
            {
                char Element = Text[i];
                if ((Char.IsDigit(Element)) || (Element == '.'))
                {
                    continue;
                }
                if (Text.Length > 1 && Element == '-')
                {
                    continue;
                }
                return false;
            }
            return true;
        }
        public static bool IsTextOperation(string Text)
        {
            string[] Operations = { "+", "-", "=", "*", "/", ":", "(", ")", "^", "%", "^", "@"};
            for (int i = 0;i< Operations.Length; i++)
                {
                    if (Text == Operations[i])
                    {
                        return true;
                    }
                }
            return false;
        }
        public static bool IsTextFunction(string Text)
        {
            string[] Functions = { "sin", "cos", "max"};
            for (int i = 0; i < Functions.Length; i++)
            {
                if (Text == Functions[i])
                {
                    return true;
                }
            }
            return false;
        }


        public static bool IsTextLetter(string Text)
        {
            for (int i = 0; i < Text.Length; i++)
            {
                char Element = Text[i];
                if (Char.IsLetter(Element))
                {
                    continue;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

    }
}
