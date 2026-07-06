using System;
using System.Collections.Generic;
using System.Text;

namespace Coding_Patterns
{
    internal class SlidingWindow
    {
        public static int FindMaxSumSubarray(int[] arr, int k)
        {
            // Edge case: if array is smaller than the required window size
            if (arr == null || arr.Length < k || k <= 0)
            {
                throw new ArgumentException("Invalid input parameters.");
            }

            int maxSum = 0;
            int windowSum = 0;

            // 1. Calculate the sum of the first 'K' elements
            for (int i = 0; i < k; i++)
            {
                windowSum += arr[i];
            }

            maxSum = windowSum;

            // 2. Slide the window from index 'K' to the end of the array
            for (int i = k; i < arr.Length; i++)
            {
                // Add the next element and remove the first element of the previous window
                windowSum += arr[i] - arr[i - k];

                // Track the maximum sum encountered
                maxSum = Math.Max(maxSum, windowSum);
            }

            return maxSum;
        }
    }
}
