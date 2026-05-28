using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace OAIP_Laboratory_Work_9_Nabiev_Timur
{
    public class Context
    {
        public ISStrategy ContextStrategy;
        public static int[] array;
        public Context (ISStrategy Strategy)
        {
            this.ContextStrategy = Strategy;
        }
        public void ExecuteAlgorithm(bool flag = true, TextBlock Output = null!)
        {
            ContextStrategy.Algorithm(array, flag,Output);
        }
    }
}