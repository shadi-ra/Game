using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step1
{
    public delegate bool IsMatch(int number);
    public class Class1
    {
        public static List<int> GetNumbers(IEnumerable<int> numbers, IsMatch filter)
        {
            if (numbers is null)
                return new List<int>();

            return numbers.Where(x => filter(x)).ToList();

        }
    }

}
