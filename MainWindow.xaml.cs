using Lib_14;
using LibMass;
using Microsoft.Win32;
using System;
using System.Windows;


namespace практ1
{
    /// <summary>
    
   
    /// </summary>
    public partial class MainWindow : Window
    {
        // Поле для хранения массива
        private int[] mas = new int[0];

        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void FillRandomClick(object sender, RoutedEventArgs e)
        {
            mas = new int[10];
            ArrayHelper.FillRandom(mas, 0, 20);
            dataGrid.ItemsSource = VisualArray.ToDataTable(mas).DefaultView;
        }

        
        private void ClearClick(object sender, RoutedEventArgs e)
        {
            mas = new int[0];
            dataGrid.ItemsSource = null;
            resultBox.Text = string.Empty;
        }

        
        private void SaveClick(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Текстовый файл|*.txt";
            if (sfd.ShowDialog() == true)
            {
                ArrayHelper.SaveToFile(mas, sfd.FileName);
                MessageBox.Show("Массив сохранён в файл.");
            }
        }

        
        private void OpenClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Текстовый файл|*.txt";
            if (ofd.ShowDialog() == true)
            {
                mas = ArrayHelper.LoadFromFile(ofd.FileName);
                dataGrid.ItemsSource = VisualArray.ToDataTable(mas).DefaultView;
            }
        }

        
        private void SolveClick(object sender, RoutedEventArgs e)
        {
            if (mas.Length == 0)
            {
                MessageBox.Show("Массив пуст. Сначала заполните данные.");
                return;
            }
            int sum = Calculator14.SumLess8(mas);
            resultBox.Text = "Сумма чисел < 8: " + sum;
        }

        
        private void AboutClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Практическая работа №1\n" +
                "Вариант 14\n" +
                "Задание: Ввести n целых чисел. Найти сумму чисел < 8.\n\n" +
                "Разработчик: Черная Мария\n" +
                "Группа: ИСП-31",
                "О программе");
        }

        
        private void ExitClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}