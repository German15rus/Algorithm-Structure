namespace StackByLinkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }

        public class StackByMassive
        {
            public class StackOnLinkedList
            {
                private LinkedList<int> items = new LinkedList<int>();

                public void Push(int item)
                {
                    items.AddLast(item);
                }

                public int Pop()
                {
                    if (items.Count == 0)
                    {
                        throw new Exception("пустой стек");
                    }

                    int lastItem = items.Last.Value;

                    items.RemoveLast();
                    return lastItem;
                }

                public int Peek()
                {
                    if (items.Count == 0)
                    {
                        throw new Exception("стек пустой");
                    }

                    return items.Last.Value;
                }

                public string Print()
                {
                    string result = "";

                    foreach (var item in items)
                    {
                        result += item + " ";
                    }

                    return result;
                }

                public bool Empty()
                {
                    return items.Count == 0;
                }
            }
        }
    }
}