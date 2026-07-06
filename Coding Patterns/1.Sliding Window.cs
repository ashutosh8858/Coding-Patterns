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

            //Trace the Algorithm Step - by - Step
            //Let's trace how the code works with arr = [2, 1, 5, 1, 3, 2] and k = 3:
            //Initial Window (first 3 elements): [2, 1, 5]. Sum = 2 + 1 + 5 = 8. maxSum = 8.
            //Slide 1 (add 1, remove 2): Window becomes [1, 5, 1]. Sum = 8 + 1 - 2 = 7. maxSum = Max(8, 7) = 8.
            //Slide 2 (add 3, remove 1): Window becomes [5, 1, 3]. Sum = 7 + 3 - 1 = 9. maxSum = Max(8, 9) = 9.
            //Slide 3 (add 2, remove 5): Window becomes [1, 3, 2]. Sum = 9 + 2 - 5 = 6. maxSum = Max(9, 6) = 9.
                
            //Analyze Algorithm ComplexityTime Complexity: O(N) — You only pass through the array exactly once, making it incredibly fast for large datasets.
            //Space Complexity: O(1) — No extra memory allocations or structures are required; the tracking variables use constant memory space.
        }
    }
}
