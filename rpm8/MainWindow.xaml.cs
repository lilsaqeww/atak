using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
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

namespace rpm8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Country[] countries = new Country[5];
        int count = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (count >= 5)
            {
                MessageBox.Show("Уже введено 5 стран");
                return;
            }

            bool isError = false;

            foreach (char c in TbName.Text)
            {
                if (!((c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' '))
                    isError = true;
            }
            foreach (char c in TbCapital.Text)
            {
                if (!((c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' '))
                    isError = true;
            }
            foreach (char c in TbCurrency.Text)
            {
                if (!((c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' '))
                    isError = true;
            }

            if (isError)
            {
                MessageBox.Show("Разрешены только буквы и пробелы (кроме населения)");
                return;
            }

            long pop;
            if (!long.TryParse(TbPopulation.Text, out pop) || pop < 0)
            {
                MessageBox.Show("Население должно быть положительным числом");
                return;
            }

            countries[count].Name = TbName.Text;
            countries[count].Population = pop;
            countries[count].Capital = TbCapital.Text;
            countries[count].Currency = TbCurrency.Text;

            count++;

            TbName.Clear();
            TbPopulation.Clear();
            TbCapital.Clear();
            TbCurrency.Clear();
            TbName.Focus();
        }
        private void BtnShow_Click(object sender, RoutedEventArgs e)
        {
            string report = "";
            long total = 0;

            for (int i = 0; i < count; i++)
            {
                report += (i + 1) + ") " + countries[i].Name + " - " +
                          countries[i].Capital + " - " +
                          countries[i].Currency + " - " +
                          countries[i].Population + " чел\n";

                total += countries[i].Population;
            }

            report += "\nВсего населения: " + total + " чел";

            TextBox1.Text = report;
        }

        private void BtnInf_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Практическая работа №8\n" +
                "Вариант 8:\nЗаполнить таблицу со списком  5 стран мира с полями:\nстрана, народонаселение, столица, денежная единица. \nВывести результат на экран. Вывести общее население всех стран. \n" +
                "Потапова\n" +
                "ИСП-31",
                "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void BtnOut_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}