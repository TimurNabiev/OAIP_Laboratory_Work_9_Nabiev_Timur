using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace OAIP_Laboratory_Work_9_Nabiev_Timur
{
    public interface ISStrategy
    {
        public int[] Algorithm(int[] array, bool flag = true, TextBlock Output = null);
    }
}
