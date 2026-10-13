using System.Drawing;

namespace StackByMassive
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StackByMassive stack = new StackByMassive();

            stack.Push(5);
            stack.Push(6);
            stack.Push(7);

            Console.WriteLine(stack.Peek());
        }
        public class StackByMassive
        {
            private int[] _array { get; set; } = new int[4];
            public int count { get; private set; } = 0;

            public bool IsEmpty()
            {
                return count == 0;
            }
            private void IncreaseArray()
            {
                int newCount = count * 2;
                int[] newArray = new int[newCount];

                for (int i = 0; i < count; i++)
                {
                    newArray[i] = _array[i];
                }

                _array = newArray;
            }

            public void Push(int value)
            {
                if (count == _array.Length)
                {
                    IncreaseArray();
                }

                _array[count] = value;
                count++;
            }

            public int Pop()
            {
                if (count == 0)
                {
                    throw new Exception("пустой стек");
                }

                var last = _array[count - 1];
                count--;

                return last;
            }

            public int Peek()
            {
                return _array[count - 1];
            }

            public void Clear()
            {
                count = 0;
            }
        }
    }
}