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
            if (numbers == null)
                yield break;

            foreach (T number in numbers) {
                if (filter(number))
                {
                    yield return number;
                }
            }

        }

    }

}
