using DataStructuresUtilities;
using System.Diagnostics.CodeAnalysis;

namespace Week5DALab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tenNums = RandomUtilities.GenerateRandomArray(10, 1, 10);
            int[] hundredNums = RandomUtilities.GenerateRandomArray(100,1, 100);
            int[] thousandNums = RandomUtilities.GenerateRandomArray(1000,1, 1000);

            Console.WriteLine($"Bubble sort tests:");

            Console.WriteLine("Unsorted 10 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(tenNums[i]); }

            TimeSpan ts = new TimeSpan();

            ts = TimeUtilities.RunWithStopwatch(() => BubbleSort(tenNums));

            Console.WriteLine("Sorted 10 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(tenNums[i]); }

            Console.WriteLine($"Sorted 10 numbers time taken: {ts}");

            Console.WriteLine("Unsorted 100 numbers (first ten):");

            for (int i = 0; i < 10; i++) { Console.WriteLine(hundredNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => BubbleSort(hundredNums));

            Console.WriteLine("Sorted 100 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(hundredNums[i]); }

            Console.WriteLine($"Sorted 100 numbers time taken: {ts}");

            Console.WriteLine("Unsorted 1000 numbers (first ten):");

            for (int i = 0; i < 10; i++) { Console.WriteLine(thousandNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => BubbleSort(thousandNums));

            Console.WriteLine("Sorted 1000 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(thousandNums[i]); }

            Console.WriteLine($"Sorted 1000 numbers time taken: {ts}");

            tenNums = RandomUtilities.GenerateRandomArray(10, 1, 10);
            tenNums = RandomUtilities.GenerateRandomArray(100, 1, 100);
            tenNums = RandomUtilities.GenerateRandomArray(1000, 1, 1000);

            Console.WriteLine($"Merge sort tests:");

            Console.WriteLine("Unsorted 10 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(tenNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => MergeSort(tenNums));

            Console.WriteLine("Sorted 10 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(tenNums[i]); }

            Console.WriteLine($"Sorted 10 numbers time taken: {ts}");

            Console.WriteLine("Unsorted 100 numbers (first ten):");

            for (int i = 0; i < 10; i++) { Console.WriteLine(hundredNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => MergeSort(hundredNums));

            Console.WriteLine("Sorted 100 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(hundredNums[i]); }

            Console.WriteLine($"Sorted 100 numbers time taken: {ts}");

            Console.WriteLine("Unsorted 1000 numbers (first ten):");

            for (int i = 0; i < 10; i++) { Console.WriteLine(thousandNums[i]); }

            ts = TimeUtilities.RunWithStopwatch(() => MergeSort(thousandNums));

            Console.WriteLine("Sorted 1000 numbers:");

            for (int i = 0; i < 10; i++) { Console.WriteLine(thousandNums[i]); }

            Console.WriteLine($"Sorted 1000 numbers time taken: {ts}");





        }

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
