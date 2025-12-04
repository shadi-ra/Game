using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IEnumerable<int> lst = new List<int> { 10, 45, 1, 8, 2, 15, 4, 20, 3, 0, 6 };


            foreach (var item in Class1.GetBiggerThanFive(lst))
            {
                Console.WriteLine(item);
            }
        }
    }
}
