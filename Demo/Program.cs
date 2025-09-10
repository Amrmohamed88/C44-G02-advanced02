using System.Collections;
using System.Collections.ObjectModel;

namespace Demo
{
    internal class Program
    {
        public static int sum (List<int>? list)
        {
            int sum = 0;
            if (list is not null)
            {
                for (int i = 0; i < list.Count; i++)
                    sum += list[i];
               
            }
            return sum;
        }
        static void Main(string[] args)
        {
            #region ArrayList

            //ArrayList arrayList = new ArrayList();
            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            //arrayList.Add(1); 


            //Console.WriteLine("after ================================");
            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            //arrayList.AddRange(new int[] { 2, 3, 4 });
            //Console.WriteLine("after ================================");
            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            //arrayList.Add(5);

            //Console.WriteLine("after ================================");
            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            #endregion
            #region insert elements 
            //Console.WriteLine("    After insert    ");
            //ArrayList arrayList = new ArrayList();
            //arrayList.Add(1);

            //arrayList.AddRange(new int[] { 2, 3, 4 });

            //arrayList.Add(5);
            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            //foreach (var item in arrayList)
            //    Console.WriteLine(item);

            //arrayList.Insert(2, 10);
            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            //foreach (var item in arrayList)
            //    Console.WriteLine(item);

            //Console.WriteLine("after trim ");
            //arrayList.TrimToSize();
            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            //foreach (var item in arrayList)
            //    Console.WriteLine(item);

            //Console.WriteLine("after remove");
            //arrayList.Remove(10);
            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            //foreach (var item in arrayList)
            //    Console.WriteLine(item);


            //#endregion
            //#region Access elememt like array using indexer 

            //Console.WriteLine("\n ======Access elememt like array using indexer=======");

            //Console.WriteLine($"capcity = {arrayList.Capacity} ,  count = {arrayList.Count}");

            //foreach (var item in arrayList)
            //    Console.WriteLine(item);

            //int? firstelement = (int?) arrayList[0];  // CASTING 
            //Console.WriteLine(firstelement);

            //Console.WriteLine("use indexer to change value");

            //arrayList[0] = 100; // boxing
            //foreach(var item in arrayList)
            //    Console.WriteLine(item);
            #region Check if elements exists 

            // Console.WriteLine("Check if elements exists ");




            #endregion
            #endregion
            #region List <T>

            #region Adding list 
            //List<int> list = new List<int>();
            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");

            //list.Add(1);

            //Console.WriteLine("after adding list 1 ");

            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");

            //list.AddRange(2, 3, 4);
            //Console.WriteLine("after adding 2nd , 3nd , 4th in list ");

            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");

            //list.Add(5);
            //Console.WriteLine("after adding 5th");
            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");
            #endregion
            #region insert elements 

            // Console.WriteLine("================= insert elements ================");

            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");
            //Console.WriteLine("list");

            //foreach(var i in list)
            //Console.WriteLine(i);

            //list.Insert(5,10);
            //Console.WriteLine("after inserting 5 index 10");
            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");
            //Console.WriteLine("list");

            //foreach (var i in list)
            //Console.WriteLine(i);
            //#endregion
            //#region Trim space 

            //Console.WriteLine("================= Trim space ================");

            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");
            //Console.WriteLine("list");

            //list.TrimExcess();
            //Console.WriteLine("after triming");
            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");

            //list.Add(100);
            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");
            //foreach (var i in list)
            //Console.WriteLine(i);


            //#region Access elements in trim 
            //Console.WriteLine("Access elements in trim");
            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");

            //int firstelement = list[0];
            //Console.WriteLine(firstelement);

            //Console.WriteLine("\n\n");
            //Console.WriteLine("using indexer to change value ");
            //list[0] = 100;
            //Console.WriteLine($"capicty of list = {list.Capacity} \n count of list = {list.Count}");
            //foreach (var i in list)
            //Console.WriteLine(i);


            #region check          
            //bool flag = list.Contains(100);
            //Console.WriteLine(flag);
            #endregion
            #endregion
            #region type safety 

            //List<int> ints = new List<int>() { 10, 20, 30, 40 };



            #endregion
            #endregion
            #region List methods 

            //List<int> numbers = new List<int>(5)
            //{
            //    1 , 2 , 3 , 4 , 5
            //};

            //numbers.EnsureCapacity(40);
            //Console.WriteLine(numbers.Capacity);

            //numbers.Add(6);
            //Console.WriteLine($"{numbers.Capacity}\n{numbers.Count}");  // 10 , 6 

            //numbers.AddRange(10, 20, 30, 40, 50);
            //Console.WriteLine($"{numbers.Capacity}\n{numbers.Count}");  // 20 , 11 

            //ReadOnlyCollection<int> readingnum =numbers.AsReadOnly<int>();
            //foreach (var i in readingnum)
            //    Console.WriteLine(i);

            //// readingnum[0] = 100; // invaild because it is reading not changing 

            //numbers[0] = 100; // vaild 

            //Console.WriteLine("after changing ");
            //foreach (var i in readingnum)
            //    Console.WriteLine(i);

            //int index = numbers.BinarySearch(3);
            //Console.WriteLine(index);  // 2 

            //index = numbers.BinarySearch(100); 
            //Console.WriteLine(index); // -12

            //Console.WriteLine($"======================\n");
            //List<int> ints = numbers.GetRange(1,5);
            //foreach(var i in ints)
            //    Console.WriteLine(i);

            //int findex = numbers.IndexOf(5);
            //int lindex = numbers.LastIndexOf(5);  










            #endregion








        }
    }
}
