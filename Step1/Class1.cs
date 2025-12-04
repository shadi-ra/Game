using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step1
{
    public static class Class1
    {
        public static List<int> GetBiggerThanFive(List<int> numbers)
        {
            if (numbers is null)
                return new List<int>();

            return numbers.Where(x => x > 5).ToList();
        }
        public static List<int> GetBiggerThanFive(int[] numbers)
        {
            if (numbers is null)
                return new List<int>();

            return numbers.Where(x => x > 5).ToList();
        }
        public static List<int> GetBiggerThanFive(IEnumerable<int> numbers)
        {
            if (numbers is null)
                return new List<int>();

            return numbers.Where(x => x > 5).ToList();
        }
    }
}
