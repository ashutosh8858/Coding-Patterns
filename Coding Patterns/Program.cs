namespace Coding_Patterns
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //SlidingWindow Problem - Start

            int[] arr = { 2, 1, 5, 1, 3, 2 };
            int k = 3;
            SlidingWindow.FindMaxSumSubarray(arr, k);

            //SlidingWindow Problem - End
        }
    }
}
