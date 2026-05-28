using System.Diagnostics;
using System.Windows.Controls;

namespace OAIP_Laboratory_Work_9_Nabiev_Timur
{
    class TimSort : ISStrategy
    {
        private const int RUN = 32;
        private void PrintStep(int[] array, int i, int j, TextBlock Output)
        {
            if (Output == null) return;
            string line = "";
            for (int k = 0; k < array.Length; k++)
            {
                if (k == i || k == j)
                    line += "[" + array[k] + "] ";
                else
                    line += array[k] + " ";
            }
            Output.Text += "\n" + line;
        }
        private void InsertionSort(int[] array, int left, int right, TextBlock Output)
        {
            for (int i = left + 1; i <= right; i++)
            {
                int temp = array[i];
                int j = i - 1;
                PrintStep(array, j, j + 1, Output);
                while (j >= left && array[j] > temp)
                {
                    SortDat.comparison++;
                    array[j + 1] = array[j];
                    SortDat.permutation++;
                    j--;
                }
                SortDat.comparison++;
                array[j + 1] = temp;
            }
        }

        private void Merge(int[] array, int left, int mid, int right, TextBlock Output)
        {
            int[] leftArr = new int[mid - left + 1];
            int[] rightArr = new int[right - mid];

            Array.Copy(array, left, leftArr, 0, leftArr.Length);
            Array.Copy(array, mid + 1, rightArr, 0, rightArr.Length);

            int i = 0, j = 0, k = left;
            while (i < leftArr.Length && j < rightArr.Length)
            {
                SortDat.comparison++;
                if (leftArr[i] <= rightArr[j])
                    array[k++] = leftArr[i++];
                else
                    array[k++] = rightArr[j++];
                SortDat.permutation++;
            }
            while (i < leftArr.Length) array[k++] = leftArr[i++];
            while (j < rightArr.Length) array[k++] = rightArr[j++];
        }

        public int[] Algorithm(int[] array, bool flag = true, TextBlock Output = null)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();

            int n = array.Length;

            for (int i = 0; i < n; i += RUN)
                InsertionSort(array, i, Math.Min(i + RUN - 1, n - 1), Output);

            for (int size = RUN; size < n; size *= 2)
            {
                for (int left = 0; left < n; left += 2 * size)
                {
                    int mid = Math.Min(left + size - 1, n - 1);
                    int right = Math.Min(left + 2 * size - 1, n - 1);
                    if (mid < right)
                        Merge(array, left, mid, right, Output);
                }
            }

            timer.Stop();
            var t = timer.Elapsed;
            SortDat.time = string.Format("{0:00}:{1:00}:{2:00}:{3:000}", t.Hours, t.Minutes, t.Seconds, t.Microseconds);

            return array;
        }
    }

}