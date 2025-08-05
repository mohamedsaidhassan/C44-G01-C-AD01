namespace C44_G01_C_AD01
{
    internal class Program
    {
        // 1.	The Bubble Sort 
        /*  static void OptimizedBubbleSort(int[] arr)
          {
              int n = arr.Length;
              bool swapped;

              for (int i = 0; i < n - 1; i++)
              {
                  swapped = false;

                  for (int j = 0; j < n - i - 1; j++)
                  {
                      if (arr[j] > arr[j + 1])
                      {
                          // Swap
                          int temp = arr[j];
                          arr[j] = arr[j + 1];
                          arr[j + 1] = temp;

                          swapped = true;
                      }
                  }

                  // No swaps means the array is already sorted
                  if (!swapped)
                      break;
              }*/

        /*
                static void OptimizedBubbleSort(int[] arr)
                {
                    int n = arr.Length;


                    for (int i = 0; i < n ; i++)
                    {


                        for (int j = i; j < n - 1; j++)
                        {
                            if (arr[i] > arr[j + 1])
                            {
                                // Swap
                                int temp = arr[i];
                                arr[i] = arr[j + 1];
                                arr[j + 1] = temp;


                            }
                        }



                    }

                }*/
        static void Main(string[] args)
        {
            Range<int> range = new Range<int>(12,13);

            Console.WriteLine(range.IsInRange(12));
            Console.WriteLine(range.length());

            double[] arr = { 5, 4, 3, 2, 13, 16, 15.3, 15.2 };

            Helper.optimezed_bubblesort<double>(arr);

            foreach(double item in arr)
            {
                Console.WriteLine(item);
            }





        }
    }
}
