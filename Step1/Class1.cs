using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Step1
{
    public delegate bool IsMatch <T>(T number);
    public class Class1
    {
        public static IEnumerable<T> GetNumbersByGeneric<T>(IEnumerable<T> numbers, IsMatch<T> filter)
        {
            if (numbers is null)
                return new List<T>();

            return numbers.Where(x => filter(x)).ToList();

        }

        public static object GetNumbersByObject(object obj, IsMatch<int> filter)
        {
            if (obj is IEnumerable<int> numbers)
            {
                return numbers.Where(x => filter(x)).ToList();
            }
            return new List<int>();
        }
    }

}
