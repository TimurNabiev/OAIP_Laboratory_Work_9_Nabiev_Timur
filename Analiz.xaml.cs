using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace OAIP_Laboratory_Work_9_Nabiev_Timur
{
    /// <summary>
    /// Логика взаимодействия для Analiz.xaml
    /// </summary>
    public partial class Analiz : Window
    {
        private Context _context;
        public Analiz()
        {
            InitializeComponent();
        }

        private void StartAnaliz_Click(object sender, RoutedEventArgs e)
        {
            List<Analizdata> rows = new List<Analizdata>();
            int[] array10 = new int[10];
            int[] array100 = new int[100];
            int[] array150 = new int[150];
            Random rnd = new Random();
            for (int i = 0; i < array10.Length; i++) 
            { 
                array10[i] = rnd.Next(0, 101); 
            }
            for (int i = 0; i < array100.Length; i++)
            {
                array100[i] = rnd.Next(0, 101);
            }
            for (int i = 0; i < array150.Length; i++)
            {
                array150[i] = rnd.Next(0, 101);
            }
            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";
            Context.array = array10;
            _context = new Context(new TimSort());
            _context.ExecuteAlgorithm();
            int timComp10 = SortDat.comparison;
            int timPerm10 = SortDat.permutation;
            string timTime10 = SortDat.time;
            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";

            Context.array = array100;
            _context = new Context(new TimSort());
            _context.ExecuteAlgorithm();
            int timComp100 = SortDat.comparison;
            int timPerm100 = SortDat.permutation;
            string timTime100 = SortDat.time;
            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";

            Context.array = array150;
            _context = new Context(new TimSort());
            _context.ExecuteAlgorithm();
            int timComp150 = SortDat.comparison;
            int timPerm150 = SortDat.permutation;
            string timTime150 = SortDat.time;

            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";
            Context.array = array10;
            _context = new Context(new GnomeSort());
            _context.ExecuteAlgorithm();
            int GnomeComp10 = SortDat.comparison;
            int GnomePerm10 = SortDat.permutation;
            string GnomeTime10 = SortDat.time;
            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";

            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";
            Context.array = array100;
            _context = new Context(new GnomeSort());
            _context.ExecuteAlgorithm();
            int GnomeComp100 = SortDat.comparison;
            int GnomePerm100 = SortDat.permutation;
            string GnomeTime100 = SortDat.time;
            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";

            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";
            Context.array = array150;
            _context = new Context(new GnomeSort());
            _context.ExecuteAlgorithm();
            int GnomeComp150 = SortDat.comparison;
            int GnomePerm150 = SortDat.permutation;
            string GnomeTime150 = SortDat.time;
            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";

            rows.Add(new Analizdata { Count = 10, TimComparison = timComp10, TimPermutation = timPerm10, TimTime = timTime10, GnomeComparison = GnomeComp10, GnomePermutation = GnomePerm10, GnomeTime = GnomeTime10 });
            rows.Add(new Analizdata { Count = 100, TimComparison = timComp100, TimPermutation = timPerm100, TimTime = timTime100, GnomeComparison = GnomeComp100, GnomePermutation = GnomePerm100, GnomeTime = GnomeTime100 });
            rows.Add(new Analizdata { Count = 150, TimComparison = timComp150, TimPermutation = timPerm150, TimTime = timTime150, GnomeComparison = GnomeComp150, GnomePermutation = GnomePerm150, GnomeTime = GnomeTime150 });
            ResultGrid.ItemsSource = rows;
        }
    }
}
