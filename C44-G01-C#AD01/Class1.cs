using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_C_AD01
{
    internal class Range<T> where T: IComparable<T>
    {


        public T Min { get; }
        public T Max { get; }

        public Range(T min , T max) 
        {
            if (min.CompareTo(max)>0)
            {
                throw new ArgumentException("Min must be less than or equal to Max");
            }

            this.Min = min;
            this.Max = max;

        }

        public bool IsInRange(T value) 
        {
            if ( value.CompareTo(this.Min) >= 0 && value.CompareTo(Max) <= 0 )
            {
                return true;
            }

             return false;
        }

        public T length()
        {

            dynamic minval = this.Min;
            dynamic maxval = this.Max;

            return (maxval - minval);

        }



    }



    static class Helper 
    {
        public static void optimezed_bubblesort<T>(T[] arr) where T : IComparable<T>
        {
            int n = arr.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if ((arr[j].CompareTo(arr[j + 1])> 0))
                    {
                        // Swap
                        T temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        swapped = true;
                    }
                }

                // No swaps means the array is already sorted
                if (!swapped)
                    break;


            }
        }

        
    }
}
