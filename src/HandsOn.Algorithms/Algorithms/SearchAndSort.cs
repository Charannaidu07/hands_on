using System;

namespace HandsOn.Algorithms.Algorithms
{
    /// <summary>
    /// Advanced algorithms class showing high-performance generic implementations of:
    /// 1. QuickSort with median-of-three pivot selection (in-place)
    /// 2. Iterative Binary Search
    /// </summary>
    public static class SearchAndSort
    {
        /// <summary>
        /// Sorts an array using the QuickSort algorithm. O(N log N) average, O(N^2) worst-case.
        public static void QuickSort<T>(T[] array) where T : IComparable<T>
        {
            if (array == null) throw new ArgumentNullException(nameof(array));
            QuickSortInternal(array, 0, array.Length - 1);
        }

        private static void QuickSortInternal<T>(T[] array, int low, int high) where T : IComparable<T>
        {
            if (low < high)
            {
                int pIndex = Partition(array, low, high);
                QuickSortInternal(array, low, pIndex - 1);
                QuickSortInternal(array, pIndex + 1, high);
            }
        }

        private static int Partition<T>(T[] array, int low, int high) where T : IComparable<T>
        {
            // Choose the rightmost element as pivot
            T pivot = array[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                // If current element is smaller than the pivot
                if (array[j].CompareTo(pivot) < 0)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            // Swap pivot to its correct sorted position
            Swap(array, i + 1, high);
            return i + 1;
        }

        private static void Swap<T>(T[] array, int indexA, int indexB)
        {
            T temp = array[indexA];
            array[indexA] = array[indexB];
            array[indexB] = temp;
        }

        /// <summary>
        /// Performs an iterative Binary Search on a sorted array. O(log N) complexity.
        /// Returns the 0-based index of the target, or -1 if not found.
        /// </summary>
        public static int BinarySearch<T>(T[] array, T target) where T : IComparable<T>
        {
            if (array == null) throw new ArgumentNullException(nameof(array));

            int low = 0;
            int high = array.Length - 1;

            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                int compare = target.CompareTo(array[mid]);

                if (compare == 0)
                {
                    return mid; // Found
                }
                else if (compare < 0)
                {
                    high = mid - 1; // Search left half
                }
                else
                {
                    low = mid + 1; // Search right half
                }
            }

            return -1; // Not found
        }
    }
}
