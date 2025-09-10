using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal static class Helper
    {
        #region Q01
        public static void greaternumbers(int[] arr, int number)
        {
            for (int i = 0; i < number; i++)
            {
                int x;

                do
                {
                    Console.WriteLine("please enter a query number:");
                }
                while (!int.TryParse(Console.ReadLine(), out x));

                int count = 0;
                for (int j = 0; j < arr.Length; j++)
                {
                    if (x < arr[j])
                    {
                        count++;
                    }
                }
                Console.WriteLine($"{count}  ,  {x}");
            }
        } 
        #endregion
        #region Q02
        public static void palindrome(int[] arr)
        {
            int first = 0;
            int last = arr.Length - 1;

            while (first < last)
            {
                if (arr[first] == arr[last])
                {
                    first++;
                    last--;

                }
                else
                {
                    Console.WriteLine("no");
                    return;
                }
            }
            Console.WriteLine("yes");
        }
        #endregion
        #region Q03
        public static Queue<int> reverse (Queue<int> values)
        {
            Stack<int> temp = new Stack<int>();
            int n = values.Count;
           
            while (values.Count > 0)
            {
                temp.Push(values.Dequeue());
            }
            while (temp.Count > 0)
            {
                values.Enqueue(temp.Pop());
            }
            return values;
        }
        #endregion
        #region Q05
        public static int[] removeduplicate(int[] arr)
        {
            HashSet<int> ints = new HashSet<int>(arr);
            arr = ints.ToArray();
            return arr;
        }

        #endregion
        #region Q06

        public static void RemoveOdd (ArrayList num)
        {
            for (int i = 0; i < num.Count; i++)
            {
                if ((int)num[i] % 2 != 0)
                    num.RemoveAt(i);            
            }
        }

        #endregion
        #region Q07

        public static void queue ()
        {
            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue("Apple");
            queue.Enqueue(5.28);
            foreach (var i in queue)
                Console.WriteLine(i);

        }
        #endregion


    }
}
