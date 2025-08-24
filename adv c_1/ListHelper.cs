using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adv_c_1
{
    public static class ListHelper
    {
        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evens = new List<int>();
            foreach (var num in numbers)
            {
                if (num % 2 == 0)
                    evens.Add(num);
            }
            return evens;
        }
    }
}
