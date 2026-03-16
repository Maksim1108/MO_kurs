using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MO_kurs
{
    public partial class WinUser : Window
    {
        Context db = new Context();

        public WinUser()
        {
            InitializeComponent();
            Fill_CBTask();
            Fill_CBMethod();

            T1minInput.Value = -2;
            T1maxInput.Value = 15;
            T2minInput.Value = -2;
            T2maxInput.Value = 12;
            SumConstraintInput.Value = 12;
            textBox_Sol.Text = "0,01";

            ShowRelevantPanels();
        }

        public void Fill_CBTask()
        {
            db = new Context();
            var columnData = db.Variants.Select(item => item.Number).ToList();
            comboBoxTask.Items.Clear();
            foreach (var item in columnData)
            {
                comboBoxTask.Items.Add(item);
            }
            if (comboBoxTask.Items.Count > 0)
            {
                var targetVariant = columnData.FirstOrDefault(v => v == "Вариант 10");
                if (targetVariant != null)
                {
                    comboBoxTask.SelectedItem = targetVariant;
                }
                else
                {
                    comboBoxTask.SelectedIndex = 0;
                }
            }
        }

        public void Fill_CBMethod()
        {
            db = new Context();
            var columnData = db.Methods
                               .Where(m =>
                                   m.Name == "Метод Бокса" ||
                                   m.Name == "Симплекс-метод" ||
                                   m.Name == "Метод сканирования")
                               .Select(item => item.Name)
                               .ToList();
            comboBoxMethod.Items.Clear();
            foreach (var item in columnData)
            {
                comboBoxMethod.Items.Add(item);
            }
            if (comboBoxMethod.Items.Count > 0)
                comboBoxMethod.SelectedIndex = 0;
        }

        private void ShowRelevantPanels()
        {
            if (comboBoxMethod.SelectedItem == null) return;
            string selectedMethod = comboBoxMethod.SelectedItem.ToString();

            if (AccuracyTextBlock == null || textBox_Sol == null) return;

            AccuracyTextBlock.Text = "Точность решения (ε):";
            AccuracyTextBlock.Visibility = Visibility.Visible;
            textBox_Sol.Visibility = Visibility.Visible;
        }

        private void ComboBoxMethod_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowRelevantPanels();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (comboBoxTask.SelectedItem == null || comboBoxMethod.SelectedItem == null)
            {
                MessageBox.Show("Необходимо выбрать задание и метод.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double accuracy = 0.01;
            if (!double.TryParse(textBox_Sol.Text.Replace('.', ','), out accuracy) || accuracy <= 0)
            {
                MessageBox.Show("Некорректное значение точности. Точность должна быть положительным числом.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string selectedMethodName = comboBoxMethod.SelectedItem.ToString();
            string currentVariantNumber = comboBoxTask.SelectedItem?.ToString() ?? "Неизвестный вариант";

            double t1Min, t1Max, t2Min, t2Max, sumConstraint;
            try
            {
                t1Min = Convert.ToDouble(T1minInput.Value ?? -2);
                t1Max = Convert.ToDouble(T1maxInput.Value ?? 15);
                t2Min = Convert.ToDouble(T2minInput.Value ?? -2);
                t2Max = Convert.ToDouble(T2maxInput.Value ?? 12);
                sumConstraint = Convert.ToDouble(SumConstraintInput.Value ?? 12);

                if (t1Min >= t1Max || t2Min >= t2Max)
                {
                    MessageBox.Show("Минимальное значение температуры не может быть больше или равно максимальному.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (t1Min < -2 || t1Max > 15 || t2Min < -2 || t2Max > 12)
                {
                    MessageBox.Show("Введенные диапазоны температур выходят за пределы регламента (-2≤T1≤15, -2≤T2≤12). Пожалуйста, исправьте.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в общих параметрах: {ex.Message}", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (selectedMethodName == "Метод Бокса")
            {
                try
                {
                    var (optimizationResult, iterationSteps) = BoxMethod.FindMaximumWithTrace(
                        BoxMethod.CalculateObjective,
                        BoxMethod.CheckConstraints,
                        t1Min, t1Max,
                        t2Min, t2Max,
                        sumConstraint,
                        accuracy
                    );

                    Solution solWindow = new Solution(optimizationResult, iterationSteps, null, t1Min, t1Max, t2Min, t2Max, selectedMethodName, currentVariantNumber);
                    solWindow.Owner = this;
                    solWindow.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка при расчете методом Бокса: {ex.Message}", "Ошибка расчета", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else if (selectedMethodName == "Симплекс-метод")
            {
                try
                {
                    var (optimizationResult, iterationSteps) = SimplexMethod.FindMaximumWithTrace(
                       BoxMethod.CalculateObjective,
                       BoxMethod.CheckConstraints,
                       t1Min, t1Max,
                       t2Min, t2Max,
                       sumConstraint,
                       accuracy
                   );
                    Solution solWindow = new Solution(optimizationResult, null, iterationSteps, t1Min, t1Max, t2Min, t2Max, selectedMethodName, currentVariantNumber);
                    solWindow.Owner = this;
                    solWindow.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка при расчете Симплекс-методом: {ex.Message}", "Ошибка расчета", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else if (selectedMethodName == "Метод сканирования")
            {
                try
                {
                    var optimizationResult = ScanMethod.FindMaximumByScan(
                        BoxMethod.CalculateObjective,
                        BoxMethod.CheckConstraints,
                        t1Min, t1Max,
                        t2Min, t2Max,
                        sumConstraint,
                        accuracy
                    );

                    Solution solWindow = new Solution(optimizationResult, null, null,
                        t1Min, t1Max, t2Min, t2Max, selectedMethodName, currentVariantNumber);
                    solWindow.Owner = this;
                    solWindow.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка при расчете методом сканирования: {ex.Message}", "Ошибка расчета", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Выбранный метод пока не реализован.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void comboBoxTask_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboBoxTask.SelectedItem == null)
            {
                textBox_task.Text = string.Empty;
                return;
            }

            string selectedTaskNumber = comboBoxTask.SelectedItem.ToString();
            var variant = db.Variants.FirstOrDefault(v => v.Number == selectedTaskNumber);
            if (variant != null)
            {
                textBox_task.Text = variant.Task ?? "Описание для выбранного задания отсутствует.";
            }
            else
            {
                textBox_task.Text = "Описание для выбранного задания не найдено.";
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}