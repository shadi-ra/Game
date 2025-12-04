using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step1
{
    public  class EvenAndGreaterThan10Filter : INumberFilter
    {
        public  bool IsMatch(int number) => number > 10 && number%2 == 0 ? true : false;



    }
}
