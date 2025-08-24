using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adv_c_1
{
    public class Range<T> where T : IComparable<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T min, T max)
        {
            if (min.CompareTo(max) <= 0)
            {
                Min = min;
                Max = max;
            }
            else
            {
                // Swap if given in reverse order
                Min = max;
                Max = min;
            }
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public dynamic Length()
        {
            try
            {
                return (dynamic)Max - (dynamic)Min;
            }
            catch
            {
                return "Length not supported for this type";
            }
        }

        public override string ToString()
        {
            return $"Range: [{Min}, {Max}]";
        }
    }
}
