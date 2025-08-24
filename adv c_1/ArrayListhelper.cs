using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adv_c_1
{
    public static class ArrayListHelper
    {
        public static void Reverse(ArrayList list)
        {
            int left = 0, right = list.Count - 1;
            while (left < right)
            {
                var temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }
    }
}
