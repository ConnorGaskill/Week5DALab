using DataStructuresUtilities;
using System.Diagnostics.CodeAnalysis;

namespace Week5DALab
{
    internal class Program
    {
        /// <summary>
        /// Entry point for the program.
        /// Demonstrates and benchmarks Bubble Sort and Merge Sort algorithms 
        /// on arrays of increasing sizes (10, 100, 1000 elements).
        /// Displays unsorted and sorted outputs, as well as execution times.
        /// </summary>
        /// <param name="args">Command-line arguments (not used).</param>
        static void Main(string[] args)
        {
            int[] tenNums = RandomUtilities.GenerateRandomArray(10, 1, 10);
            int[] hundredNums = RandomUtilities.GenerateRandomArray(100, 1, 100);
            int[] thousandNums = RandomUtilities.GenerateRandomArray(1000, 1, 1000);

            Console.WriteLine($"Bubble sort tests:");

            Console.WriteLine("Unsorted 10 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(tenNums[i]); }

            TimeSpan ts = new TimeSpan();

            ts = TimeUtilities.RunWithStopwatch(() => BubbleSort(tenNums));

            Console.WriteLine("Sorted 10 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(tenNums[i]); }

            Console.WriteLine($"Sorted 10 numbers time taken: {ts}\n");

            Console.WriteLine("Unsorted 100 numbers (first ten):");

            for (int i = 0; i < 10; i++) { Console.WriteLine(hundredNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => BubbleSort(hundredNums));

            Console.WriteLine("Sorted 100 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(hundredNums[i]); }

            Console.WriteLine($"Sorted 100 numbers time taken: {ts}\n");

            Console.WriteLine("Unsorted 1000 numbers (first ten):");

            for (int i = 0; i < 10; i++) { Console.WriteLine(thousandNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => BubbleSort(thousandNums));

            Console.WriteLine("Sorted 1000 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(thousandNums[i]); }

            Console.WriteLine($"Sorted 1000 numbers time taken: {ts}\n");

            tenNums = RandomUtilities.GenerateRandomArray(10, 1, 10);
            hundredNums = RandomUtilities.GenerateRandomArray(100, 1, 100);
            thousandNums = RandomUtilities.GenerateRandomArray(1000, 1, 1000);

            Console.WriteLine($"\nMerge sort tests:");

            Console.WriteLine("Unsorted 10 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(tenNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => MergeSort(tenNums));

            Console.WriteLine("Sorted 10 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(tenNums[i]); }

            Console.WriteLine($"Sorted 10 numbers time taken: {ts}\n");

            Console.WriteLine("Unsorted 100 numbers (first ten):");

            for (int i = 0; i < 10; i++) { Console.WriteLine(hundredNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => MergeSort(hundredNums));

            Console.WriteLine("Sorted 100 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(hundredNums[i]); }

            Console.WriteLine($"Sorted 100 numbers time taken: {ts}\n");

            Console.WriteLine("Unsorted 1000 numbers (first ten):");

            for (int i = 0; i < 10; i++) { Console.WriteLine(thousandNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => MergeSort(thousandNums));

            Console.WriteLine("Sorted 1000 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(thousandNums[i]); }

            Console.WriteLine($"Sorted 1000 numbers time taken: {ts}");
        }

        /// <summary>
        /// Sorts an integer array in ascending order using the Bubble Sort algorithm.
        /// Compares adjacent elements and swaps them if they are in the wrong order.
        /// </summary>
        /// <param name="arr">The array of integers to sort. The sorting is performed in-place.</param>
        /// <remarks>
        /// <b>Complexity:</b><br/>
        /// Best Case: O(n) — when array is already sorted.<br/>
        /// Average Case: O(n²)<br/>
        /// Worst Case: O(n²) — when array is sorted in reverse order.<br/>
        /// Space Complexity: O(1) — sorts in-place without extra memory.
        /// </remarks>
        public static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        /// <summary>
        /// Sorts an integer array in ascending order using the Merge Sort algorithm.
        /// This method recursively divides the array into halves, sorts each half,
        /// and merges the sorted halves back together.
        /// </summary>
        /// <param name="arr">The array of integers to sort. Sorting is performed in-place using temporary subarrays.</param>
        /// <remarks>
        /// <b>Complexity:</b><br/>
        /// Best Case: O(n log n)<br/>
        /// Average Case: O(n log n)<br/>
        /// Worst Case: O(n log n)<br/>
        /// Space Complexity: O(n) — requires additional space for subarrays during merging.
        /// </remarks>
        public static void MergeSort(int[] arr)
        {
            if (arr.Length <= 1) return;

            int mid = arr.Length / 2;
            int[] left = arr.Take(mid).ToArray();
            int[] right = arr.Skip(mid).ToArray();

            MergeSort(left);
            MergeSort(right);

            Merge(arr, left, right);
        }

        /// <summary>
        /// Merges two sorted subarrays (<paramref name="left"/> and <paramref name="right"/>)
        /// into a single sorted array (<paramref name="arr"/>).
        /// </summary>
        /// <param name="arr">The destination array where merged elements are stored.</param>
        /// <param name="left">The left sorted subarray.</param>
        /// <param name="right">The right sorted subarray.</param>
        /// <remarks>
        /// <b>Complexity:</b><br/>
        /// Best Case: O(n)<br/>
        /// Average Case: O(n)<br/>
        /// Worst Case: O(n)<br/>
        /// Space Complexity: O(1) — merging done in-place relative to provided arrays.
        /// </remarks>
        private static void Merge(int[] arr, int[] left, int[] right)
        {
            int i = 0, j = 0, k = 0;

            while (i < left.Length && j < right.Length)
            {
                if (left[i] <= right[j])
                    arr[k++] = left[i++];
                else
                    arr[k++] = right[j++];
            }

            while (i < left.Length) arr[k++] = left[i++];
            while (j < right.Length) arr[k++] = right[j++];
        }
    }
}
