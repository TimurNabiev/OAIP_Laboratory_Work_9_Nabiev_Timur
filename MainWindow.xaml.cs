using Microsoft.Win32;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.DirectoryServices.ActiveDirectory;

namespace OAIP_Laboratory_Work_9_Nabiev_Timur
{
    public partial class MainWindow : Window
    {
        private Context _context;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void GenerArray_Click(object sender, RoutedEventArgs e)
        {
            Output.Text = String.Empty;
            Random rand = new Random();
            int Count = int.Parse(ArrayCount.Text);
            int[] Array = new int[Count];
            for (int i = 0; i < Count; i++) 
            {
                Array[i] += rand.Next(0, 101);
            }
            Context.array = Array;
            Output.Text+= "Исходный массив: ";
            for (int i = 0; i < Count; i++) 
            {
                Output.Text += Array[i] + "," + " ";
            }
        }

        private void FileArray_Click(object sender, RoutedEventArgs e)
        {
            var opf = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
            };
            if (opf.ShowDialog() == true)
            {
                try
                {
                    Context.array = File.ReadAllText(opf.FileName)
                    .Split([' ', ',', ';'])
                    .Where(s  => !string.IsNullOrWhiteSpace(s))
                    .Select(int.Parse).ToArray();
                    Output.Text = "Массив: " + string.Join(",", Context.array);
                }
                catch
                {
                    MessageBox.Show("!!!Файл содержит буквы!!!");
                }
                
            }
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (Context.array != null)
            {
                if (RTimSort.IsChecked == true)
                {
                    _context = new Context(new TimSort());
                    _context.ExecuteAlgorithm(true, Output);
                    CountCompr.Text = "Количество сравнений: " + SortDat.comparison;
                    CountPer.Text = "Количество перестановок: " + SortDat.permutation;
                    CountTime.Text = "Время сортировки: " + SortDat.time;

                }
                else if (RGnomeSort.IsChecked == true)
                {
                    _context = new Context(new GnomeSort());
                    _context.ExecuteAlgorithm(true, Output);
                    CountCompr.Text = "Количество сравнений: " + SortDat.comparison;
                    CountPer.Text = "Количество перестановок: " + SortDat.permutation;
                    CountTime.Text = "Время сортировки: " + SortDat.time;
                }
                else MessageBox.Show("Пожалуйста, выберите метод сортировки");

            }
            else MessageBox.Show("Пожалyйста, создайте массив");
            Output.Text += "\nОтсортированный массив: " + string.Join(", ", Context.array);
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Context.array = null;
            Output.Text = String.Empty;
            SortDat.comparison = 0;
            SortDat.permutation = 0;
            SortDat.time = "0";
        }

        private void FileSave_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt",
            };
            if (saveDialog.ShowDialog() == true) 
            {
                File.WriteAllText(saveDialog.FileName, Output.Text);
            }
        }

        private void MethodAnaliz_Click(object sender, RoutedEventArgs e)
        {
            Analiz analiz = new();
            analiz.Show();
        }
    }
}