using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adv_c_1
{
    public class FixedSizeList<T>
    {
        private T[] items;
        private int count;

        public int Capacity { get; }

        public FixedSizeList(int capacity)
        {
            Capacity = capacity;
            items = new T[capacity];
            count = 0;
        }

        public string Add(T item)
        {
            if (count >= Capacity)
                return "Cannot add: List is full.";
            items[count++] = item;
            return "Item added successfully.";
        }

        public string Get(int index, out T value)
        {
            if (index < 0 || index >= count)
            {
                value = default(T);
                return "Invalid index.";
            }
            value = items[index];
            return "Item retrieved successfully.";
        }

        public override string ToString()
        {
            return $"[{string.Join(", ", items[..count])}] (Capacity: {Capacity})";
        }
    }
}