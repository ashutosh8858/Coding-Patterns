namespace Coding_Patterns
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region SlidingWindow Problem - Start

            int[] arr = { 2, 1, 5, 1, 3, 2 };
            int k = 3;
            int result = SlidingWindow.FindMaxSumSubarray(arr, k);
            Console.WriteLine($"Maximum sum of a subarray of size {k} is: {result}");

            #endregion SlidingWindow Problem - End
        }
    }
}
