using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Step1
{
    public delegate bool IsMatch <T>(T number);
    public static class Numbers
    {
        public static IEnumerable<T> GetNumbersByGeneric<T>(this IEnumerable<T> numbers, IsMatch<T> filter)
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
