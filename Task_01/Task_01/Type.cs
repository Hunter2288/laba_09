using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_01
{
    class Type<T> : IComparable<Type<T>> where T : IComparable<T>
    {
        public T type { get; set; }
        public Type(T type)
        {
            this.type = type;
        }
        public int CompareTo(Type<T>? other)
        {
            if (other == null) return 1;
            return type.CompareTo(other.type);
        }
        public override string ToString()
        {
            return $"{type.GetType().FullName}: {type}";
        }
        public static int CountGreaterThan(List<Type<T>> list, Type<T> element)
        {
            int count = 0;
            foreach (var item in list)
            {
                if (item.CompareTo(element) > 0)
                    count++;
            }
            return count;
        }
    }
}
