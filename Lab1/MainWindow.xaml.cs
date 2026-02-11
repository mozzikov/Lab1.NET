using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Lab1
{
    public partial class MainWindow : Window
    {
        const int precision = 6;
        private Dictionary<string, double> linearRatios = new Dictionary<string, double> {
            {"мм", 0.001}, {"см", 0.01}, {"м", 1.0}, {"км", 1000.0},
            {"дюймы (in)", 0.0254}, {"футы (ft)", 0.3048}, {"ярды (yd)", 0.9144}, {"Модуль (М)", 0.1}
        };

        private Dictionary<string, double> areaRatios = new Dictionary<string, double> {
            {"кв. метры (м²)", 1.0}, {"гектары (га)", 10000.0}, {"акры", 4046.86}, {"сотки", 100.0}
        };

        private Dictionary<string, double> volumeRatios = new Dictionary<string, double> {
            {"куб. метры (м³)", 1.0}, {"литры (л)", 0.001}, {"куб. футы (ft³)", 0.0283168}, {"баррели", 0.158988}
        };

        private Dictionary<string, double> massRatios = new Dictionary<string, double> {
            {"кг", 1.0}, {"тонны (т)", 1000.0}, {"фунты (lb)", 0.453592}, {"унции (oz)", 0.0283495}
        };

        private Dictionary<string, double> densityRatios = new Dictionary<string, double> {
            {"кг/м³", 1.0}, {"т/м³", 1000.0}, {"г/см³", 1000.0}, {"lb/ft³", 16.0185}
        };

        private Dictionary<string, double> flowRatios = new Dictionary<string, double> {
            {"кг/м²", 1.0}, {"г/м²", 0.001}, {"т/м²", 1000.0}, {"кг/м³", 1.0}
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CategoryTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FromComboBox.Items.Clear();
            ToComboBox.Items.Clear();

            Dictionary<string, double> activeDictionary = GetActiveDictionary();

            if (activeDictionary != null)
            {
                foreach (var unit in activeDictionary.Keys)
                {
                    FromComboBox.Items.Add(unit);
                    ToComboBox.Items.Add(unit);
                }
                FromComboBox.SelectedIndex = 0;
                ToComboBox.SelectedIndex = 0;
            }
        }

        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsInputValid(InputTextBox.Text, out double inputVal)) return;

            if (FromComboBox.SelectedItem == null || ToComboBox.SelectedItem == null) return;

            string fromUnit = FromComboBox.SelectedItem.ToString();
            string toUnit = ToComboBox.SelectedItem.ToString();

            var ratios = GetActiveDictionary();

            double baseValue = inputVal * ratios[fromUnit];
            double result = baseValue / ratios[toUnit];

            string finalResult = Math.Round(result, precision).ToString();
            ResultTextBlock.Text = finalResult;

            string category = ((TabItem)CategoryTabs.SelectedItem).Header.ToString();
            HistoryListBox.Items.Insert(0, $"{DateTime.Now.ToShortTimeString()} | {category}: {inputVal} {fromUnit} → {finalResult} {toUnit}");
        }

        private Dictionary<string, double> GetActiveDictionary()
        {
            switch (CategoryTabs.SelectedIndex)
            {
                case 0: return linearRatios;
                case 1: return areaRatios;
                case 2: return volumeRatios;
                case 3: return massRatios;
                case 4: return densityRatios;
                case 5: return flowRatios;
                default: return null;
            }
        }

        private bool IsInputValid(string text, out double value)
        {
            string normalizedText = text.Replace('.', ',');

            if (!double.TryParse(normalizedText, out value))
            {
                MessageBox.Show("Ошибка: Введите корректное числовое значение.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (value < 0)
            {
                MessageBox.Show("Ошибка: Значения не могут быть отрицательными.", "Ошибка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (double.IsInfinity(value))
            {
                MessageBox.Show("Ошибка: Число слишком велико", "Переполнение", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }
    }
}