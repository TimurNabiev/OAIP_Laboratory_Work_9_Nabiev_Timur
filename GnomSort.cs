using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Controls;

namespace OAIP_Laboratory_Work_9_Nabiev_Timur
{
    class GnomeSort : ISStrategy
    {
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
        public int[] Algorithm(int[] array, bool flag = true, TextBlock Output = null)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();

            int i = 1;
            int j = 2;
            while (i < array.Length)
            {
                PrintStep(array, i - 1, i, Output);
                SortDat.comparison++;
                if (array[i - 1] <= array[i])
                {
                    i = j;
                    j++;
                }
                else
                {
                    int temp = array[i - 1];
                    array[i - 1] = array[i];
                    array[i] = temp;
                    SortDat.permutation++;

                    i--;
                    if (i == 0)
                    {
                        i = j;
                        j++;
                    }
                }
            }

            timer.Stop();
            var t = timer.Elapsed;
            SortDat.time = string.Format("{0:00}:{1:00}:{2:00}.{3:000}", t.Hours, t.Minutes, t.Seconds, t.Microseconds);
            return array;
        }
    }

}
