using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adv_c_1
{
    public static class StringHelper
    {
        public static int FirstNonRepeatedIndex(string input)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            for (int i = 0; i < input.Length; i++)
            {
                if (freq[input[i]] == 1)
                    return i;
            }

            return -1; 
        }
    }
}


