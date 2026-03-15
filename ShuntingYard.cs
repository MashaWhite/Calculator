namespace Masha
{
    public class ShuntingYard
    {
        public static Queue ToPostFix(ArrayList Expression)
        {
            Queue Result = new Queue();
            Queue Queue = ListToQueue(Expression);
            Stack<string> Operations = new Stack<string>();
            while (!Queue.IsEmpty())
            {
                string Element = Queue.Dequeue();
                if (Tokens.IsTextNumber(Element))
                {
                    Result.Enqueue(Element);
                    continue;
                }
                if (Tokens.IsTextFunction(Element))
                {
                    Operations.Push(Element);
                    continue;
                }

                string Operation = Element;
                if (Operation == "(")
                {

                    Operations.Push(Operation);
                    continue;
                }

                if (Operation == ")")
                {
                    while (!Operations.IsEmpty() && Operations.Peak() != "(")
                    {
                        Result.Enqueue(Operations.Pull());
                    }

                    Operations.Pull();
                    if (!Operations.IsEmpty() && Tokens.IsTextFunction(Operations.Peak()))
                    {
                        Result.Enqueue(Operations.Pull());
                    }
                    continue;
                }

                while (!Operations.IsEmpty() && (((Priority(Operation) < Priority(Operations.Peak())) ||
                                                  ((Priority(Operation) == Priority(Operations.Peak())) &&
                                                   IsLeftAssosiative(Operation)))))
                {
                    Result.Enqueue(Operations.Pull());
                }

                Operations.Push(Operation);



            }

            while (!Operations.IsEmpty())
            {
                if (Operations.Peak() == "(")
                {
                    Operations.Pull();
                    continue;
                }

                Result.Enqueue(Operations.Pull());
            }

            return Result;
        }

        public static bool IsLeftAssosiative(string Operation)
        {
            if (Operation == "^")
            {
                return false;
            }

            return true;
        }

        public static int Priority(string operation)
        {
            int result = -1;
            string[] Priority0 = { "+", "-" };
            int Length0 = Priority0.Length;
            for (int i = 0; i < Length0; i++)
            {
                if (operation == Priority0[i])
                {
                    result = 0;
                }
            }

            string[] Priority1 = { "*", "/", "%" };
            int Length1 = Priority1.Length;
            for (int i = 0; i < Length1; i++)
            {
                if (operation == Priority1[i])
                {
                    result = 1;
                }
            }

            string[] Priority2 = { "^" };
            int Length2 = Priority2.Length;
            for (int i = 0; i < Length2; i++)
            {
                if (operation == Priority2[i])
                {
                    result = 2;
                }
            }

            return result;
        }

        public static Queue ListToQueue(ArrayList List)
        {
            Queue Queue = new Queue();
            int ListLenght = List.Count();
            for (int i = 0; i < ListLenght; i++)
            {
                Queue.Enqueue(List.GetAt(i));
            }

            return Queue;
        }
    }
}