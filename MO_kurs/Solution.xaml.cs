using OxyPlot;
using OxyPlot.Wpf;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;
using System.Collections.ObjectModel;
using OxyPlot.Axes;
using OxyPlot.Series;
using System.Windows.Media;
using System.Linq;
using System.Diagnostics;
using OxyPlot.Legends;
using Microsoft.Win32;
using System.IO;
using System.Text;

namespace MO_kurs
{
    public partial class Solution : Window
    {
        private readonly OptimizationResultData _resultData;
        private readonly List<IterationStep> _boxIterationSteps;
        private readonly List<SimplexIterationStep> _simplexIterationSteps; // Для будущего Симплекс-метода
        private readonly double _overallMinT1, _overallMaxT1, _overallMinT2, _overallMaxT2;
        private readonly string _usedMethodName;
        private readonly string _variantNumber;

        public Solution(OptimizationResultData resultData,
                        List<IterationStep> boxIterationSteps,
                        List<SimplexIterationStep> simplexIterationSteps,
                        double overallMinT1, double overallMaxT1,
                        double overallMinT2, double overallMaxT2,
                        string usedMethodName, string variantNumber)
        {
            InitializeComponent();

            _resultData = resultData;
            _boxIterationSteps = boxIterationSteps;
            _simplexIterationSteps = simplexIterationSteps;
            _variantNumber = variantNumber;
            _usedMethodName = usedMethodName;

            _overallMinT1 = Math.Min(overallMinT1, _resultData.OptimalT1 - Math.Abs(overallMaxT1 - overallMinT1) * 0.1);
            _overallMaxT1 = Math.Max(overallMaxT1, _resultData.OptimalT1 + Math.Abs(overallMaxT1 - overallMinT1) * 0.1);
            _overallMinT2 = Math.Min(overallMinT2, _resultData.OptimalT2 - Math.Abs(overallMaxT2 - overallMinT2) * 0.1);
            _overallMaxT2 = Math.Max(overallMaxT2, _resultData.OptimalT2 + Math.Abs(overallMaxT2 - overallMinT2) * 0.1);

            if (Math.Abs(_overallMinT1 - _overallMaxT1) < 1e-6) { _overallMinT1 -= 0.5; _overallMaxT1 += 0.5; }
            if (Math.Abs(_overallMinT2 - _overallMaxT2) < 1e-6) { _overallMinT2 -= 0.5; _overallMaxT2 += 0.5; }

            DisplayResults();
            SetupTable();
            GenerateHeatMap();
            GenerateSurfacePlot();
        }

        private void DisplayResults()
        {
            textBoxComp.Text = Math.Round(_resultData.OptimalValue, 3).ToString();
            string methodSpecificInfo;
            string taskInfo = $"Вариант: {_variantNumber}\n";

            methodSpecificInfo = $"Метод: {_usedMethodName}.\n";
            if (_usedMethodName == "Метод Бокса")
            {
                methodSpecificInfo += $"Итераций: {_resultData.IterationsCount}.\nТочность (разброс F): {_resultData.FinalPrecision:F5}.";
            }
            else if (_usedMethodName == "Симплекс-метод")
            {
                methodSpecificInfo += $"Итераций: {_resultData.IterationsCount}.\nТочность (критерий): {_resultData.FinalPrecision:F5}.";
            }

            TextBlockT1.Text = "T1 (опт.):";
            TextBlockT2.Text = "T2 (опт.):";
            textBoxT1Comp.Text = Math.Round(_resultData.OptimalT1, 2).ToString();
            textBoxT2Comp.Text = Math.Round(_resultData.OptimalT2, 2).ToString();

            textBoxResult.Text = $"{taskInfo}{methodSpecificInfo}\nНайденная максимальная прибыль: {Math.Round(_resultData.OptimalValue * 100, 2)} у. е.";
        }

        private void SetupTable()
        {
            GraphsTabControl.SelectedItem = TabItem2DGraph;
            if (_usedMethodName == "Метод Бокса" && _boxIterationSteps != null)
            {
                GroupBoxTable.Header = "Трассировка метода (Бокс)";
                PopulateBoxIterationTable();
            }
            else if (_usedMethodName == "Симплекс-метод" && _simplexIterationSteps != null)
            {
                GroupBoxTable.Header = "Трассировка метода (Симплекс)";
                PopulateSimplexIterationTable();
            }
            else
            {
                GroupBoxTable.Header = "Данные метода";
                table_result.ItemsSource = null;
                table_result.Columns.Clear();
            }
        }

        private void PopulateBoxIterationTable()
        {
            table_result.ItemsSource = null;
            table_result.Columns.Clear();
            if (_boxIterationSteps == null || !_boxIterationSteps.Any()) return;

            table_result.AutoGenerateColumns = false;
            table_result.Columns.Add(new DataGridTextColumn { Header = "Итер. №", Binding = new Binding("IterationNumber") });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T1(лучш)", Binding = new Binding("T1_Best") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T2(лучш)", Binding = new Binding("T2_Best") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "F(лучш)", Binding = new Binding("Value_Best") { StringFormat = "F3" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T1(худш)", Binding = new Binding("T1_Worst") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T2(худш)", Binding = new Binding("T2_Worst") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "F(худш)", Binding = new Binding("Value_Worst") { StringFormat = "F3" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T1(центр)", Binding = new Binding("T1_Centroid") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T2(центр)", Binding = new Binding("T2_Centroid") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "Разброс F", Binding = new Binding("FunctionSpread") { StringFormat = "F5" } });
            table_result.ItemsSource = new ObservableCollection<IterationStep>(_boxIterationSteps);
        }

        private void PopulateSimplexIterationTable()
        {
            table_result.ItemsSource = null;
            table_result.Columns.Clear();
            if (_simplexIterationSteps == null || !_simplexIterationSteps.Any()) return;

            table_result.AutoGenerateColumns = false;
            table_result.Columns.Add(new DataGridTextColumn { Header = "Итер. №", Binding = new Binding("IterationNumber") });
            table_result.Columns.Add(new DataGridTextColumn { Header = "Операция", Binding = new Binding("Operation") });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T1(лучш)", Binding = new Binding("BestVertexT1") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T2(лучш)", Binding = new Binding("BestVertexT2") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "F(лучш)", Binding = new Binding("BestValue") { StringFormat = "F3" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T1(худш)", Binding = new Binding("WorstVertexT1") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T2(худш)", Binding = new Binding("WorstVertexT2") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "F(худш)", Binding = new Binding("WorstValue") { StringFormat = "F3" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T1(центр)", Binding = new Binding("CentroidT1") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "T2(центр)", Binding = new Binding("CentroidT2") { StringFormat = "F2" } });
            table_result.Columns.Add(new DataGridTextColumn { Header = "Сходимость", Binding = new Binding("ConvergenceMetric") { StringFormat = "F5" } });

            var displayableSteps = _simplexIterationSteps.Select(s => new
            {
                s.IterationNumber,
                s.Operation,
                BestVertexT1 = s.SimplexVertices.Any() ? s.SimplexVertices[s.FunctionValues.IndexOf(s.FunctionValues.Max())][0] : double.NaN, // Max for maximization of P
                BestVertexT2 = s.SimplexVertices.Any() ? s.SimplexVertices[s.FunctionValues.IndexOf(s.FunctionValues.Max())][1] : double.NaN,
                BestValue = s.FunctionValues.Any() ? s.FunctionValues.Max() : double.NaN,
                WorstVertexT1 = s.SimplexVertices.Any() ? s.SimplexVertices[s.FunctionValues.IndexOf(s.FunctionValues.Min())][0] : double.NaN, // Min for maximization of P
                WorstVertexT2 = s.SimplexVertices.Any() ? s.SimplexVertices[s.FunctionValues.IndexOf(s.FunctionValues.Min())][1] : double.NaN,
                WorstValue = s.FunctionValues.Any() ? s.FunctionValues.Min() : double.NaN,
                CentroidT1 = s.Centroid != null && s.Centroid.Length > 0 ? s.Centroid[0] : double.NaN,
                CentroidT2 = s.Centroid != null && s.Centroid.Length > 1 ? s.Centroid[1] : double.NaN,
                s.ConvergenceMetric
            }).ToList();

            table_result.ItemsSource = new ObservableCollection<object>(displayableSteps);
        }


        private void GenerateHeatMap()
        {
            var plotModel = new PlotModel { Title = "Линии уровня F(T1, T2)" };
            int numPointsX = 50; int numPointsY = 50;

            double currentOverallMinT1 = _overallMinT1;
            double currentOverallMaxT1 = _overallMaxT1;
            double currentOverallMinT2 = _overallMinT2;
            double currentOverallMaxT2 = _overallMaxT2;

            if (_resultData.OptimalT1 < currentOverallMinT1) currentOverallMinT1 = _resultData.OptimalT1 - Math.Abs(currentOverallMaxT1 - _resultData.OptimalT1) * 0.1 - 0.1;
            if (_resultData.OptimalT1 > currentOverallMaxT1) currentOverallMaxT1 = _resultData.OptimalT1 + Math.Abs(_resultData.OptimalT1 - currentOverallMinT1) * 0.1 + 0.1;
            if (_resultData.OptimalT2 < currentOverallMinT2) currentOverallMinT2 = _resultData.OptimalT2 - Math.Abs(currentOverallMaxT2 - _resultData.OptimalT2) * 0.1 - 0.1;
            if (_resultData.OptimalT2 > currentOverallMaxT2) currentOverallMaxT2 = _resultData.OptimalT2 + Math.Abs(_resultData.OptimalT2 - currentOverallMinT2) * 0.1 + 0.1;

            if (Math.Abs(currentOverallMinT1 - currentOverallMaxT1) < 1e-6) { currentOverallMinT1 -= 0.5; currentOverallMaxT1 += 0.5; }
            if (Math.Abs(currentOverallMinT2 - currentOverallMaxT2) < 1e-6) { currentOverallMinT2 -= 0.5; currentOverallMaxT2 += 0.5; }

            double stepX = (currentOverallMaxT1 > currentOverallMinT1) ? (currentOverallMaxT1 - currentOverallMinT1) / (numPointsX - 1) : 0.1;
            double stepY = (currentOverallMaxT2 > currentOverallMinT2) ? (currentOverallMaxT2 - currentOverallMinT2) / (numPointsY - 1) : 0.1;
            if (numPointsX <= 1 || stepX <= 1e-9) stepX = Math.Abs(currentOverallMaxT1 - currentOverallMinT1) > 1e-6 ? Math.Abs(currentOverallMaxT1 - currentOverallMinT1) / Math.Max(1, numPointsX - 1) : 0.1;
            if (numPointsY <= 1 || stepY <= 1e-9) stepY = Math.Abs(currentOverallMaxT2 - currentOverallMinT2) > 1e-6 ? Math.Abs(currentOverallMaxT2 - currentOverallMinT2) / Math.Max(1, numPointsY - 1) : 0.1;

            double[,] dataS = new double[numPointsX, numPointsY];
            for (int i = 0; i < numPointsX; i++)
            {
                for (int j = 0; j < numPointsY; j++)
                {
                    double t1val = currentOverallMinT1 + i * stepX;
                    double t2val = currentOverallMinT2 + j * stepY;
                    if (i == numPointsX - 1) t1val = currentOverallMaxT1;
                    if (j == numPointsY - 1) t2val = currentOverallMaxT2;
                    dataS[i, j] = BoxMethod.CalculateObjective(new double[] { t1val, t2val });
                }
            }
            var heatMapSeries = new HeatMapSeries { X0 = currentOverallMinT1, X1 = currentOverallMaxT1, Y0 = currentOverallMinT2, Y1 = currentOverallMaxT2, Data = dataS, Interpolate = true };
            plotModel.Series.Add(heatMapSeries);

            if (!(double.IsNaN(_resultData.OptimalT1) || double.IsNaN(_resultData.OptimalT2) ||
                double.IsInfinity(_resultData.OptimalT1) || double.IsInfinity(_resultData.OptimalT2)))
            {
                var scatterSeries = new ScatterSeries
                {
                    MarkerType = MarkerType.Cross,
                    MarkerSize = 10,
                    MarkerStroke = OxyColors.Red,
                    MarkerStrokeThickness = 3,
                    Title = "Точка экстремума"
                };
                scatterSeries.Points.Add(new ScatterPoint(_resultData.OptimalT1, _resultData.OptimalT2));
                plotModel.Series.Add(scatterSeries);
            }

            plotModel.Axes.Add(new LinearColorAxis { Position = AxisPosition.Right, Palette = OxyPalettes.Jet(200) });
            plotModel.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "T1, ºС", Minimum = currentOverallMinT1, Maximum = currentOverallMaxT1 });
            plotModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "T2, ºС", Minimum = currentOverallMinT2, Maximum = currentOverallMaxT2 });

            plotModel.Legends.Add(new Legend
            {
                LegendTitle = "Легенда",
                LegendPosition = LegendPosition.RightTop,
                LegendBorder = OxyColors.Black,
                LegendBorderThickness = 1
            });

            plotView.Model = plotModel;
            plotView.InvalidatePlot(true);
        }

        private void GenerateSurfacePlot()
        {
            helixViewport.Children.Clear();
            helixViewport.Children.Add(new DefaultLights());
            int numPointsX = 30; int numPointsY = 30;

            double currentOverallMinT1 = _overallMinT1;
            double currentOverallMaxT1 = _overallMaxT1;
            double currentOverallMinT2 = _overallMinT2;
            double currentOverallMaxT2 = _overallMaxT2;
            if (_resultData.OptimalT1 < currentOverallMinT1) currentOverallMinT1 = _resultData.OptimalT1 - Math.Abs(currentOverallMaxT1 - _resultData.OptimalT1) * 0.1 - 0.1;
            if (_resultData.OptimalT1 > currentOverallMaxT1) currentOverallMaxT1 = _resultData.OptimalT1 + Math.Abs(_resultData.OptimalT1 - currentOverallMinT1) * 0.1 + 0.1;
            if (_resultData.OptimalT2 < currentOverallMinT2) currentOverallMinT2 = _resultData.OptimalT2 - Math.Abs(currentOverallMaxT2 - _resultData.OptimalT2) * 0.1 - 0.1;
            if (_resultData.OptimalT2 > currentOverallMaxT2) currentOverallMaxT2 = _resultData.OptimalT2 + Math.Abs(_resultData.OptimalT2 - currentOverallMinT2) * 0.1 + 0.1;
            if (Math.Abs(currentOverallMinT1 - currentOverallMaxT1) < 1e-6) { currentOverallMinT1 -= 0.5; currentOverallMaxT1 += 0.5; }
            if (Math.Abs(currentOverallMinT2 - currentOverallMaxT2) < 1e-6) { currentOverallMinT2 -= 0.5; currentOverallMaxT2 += 0.5; }

            double stepX = (currentOverallMaxT1 > currentOverallMinT1) ? (currentOverallMaxT1 - currentOverallMinT1) / (numPointsX - 1) : 0.1;
            double stepY = (currentOverallMaxT2 > currentOverallMinT2) ? (currentOverallMaxT2 - currentOverallMinT2) / (numPointsY - 1) : 0.1;
            if (numPointsX <= 1 || stepX <= 1e-9) stepX = Math.Abs(currentOverallMaxT1 - currentOverallMinT1) > 1e-6 ? Math.Abs(currentOverallMaxT1 - currentOverallMinT1) / Math.Max(1, numPointsX - 1) : 0.1;
            if (numPointsY <= 1 || stepY <= 1e-9) stepY = Math.Abs(currentOverallMaxT2 - currentOverallMinT2) > 1e-6 ? Math.Abs(currentOverallMaxT2 - currentOverallMinT2) / Math.Max(1, numPointsY - 1) : 0.1;

            MeshGeometry3D mesh = new MeshGeometry3D();
            for (int i = 0; i < numPointsX; i++)
            {
                for (int j = 0; j < numPointsY; j++)
                {
                    double t1 = currentOverallMinT1 + i * stepX;
                    double t2 = currentOverallMinT2 + j * stepY;
                    if (i == numPointsX - 1) t1 = currentOverallMaxT1;
                    if (j == numPointsY - 1) t2 = currentOverallMaxT2;
                    mesh.Positions.Add(new Point3D(t1, t2, BoxMethod.CalculateObjective(new double[] { t1, t2 })));
                }
            }
            for (int i = 0; i < numPointsX - 1; i++)
            {
                for (int j = 0; j < numPointsY - 1; j++)
                {
                    int p00 = i * numPointsY + j; int p10 = (i + 1) * numPointsY + j; int p01 = i * numPointsY + j + 1; int p11 = (i + 1) * numPointsY + j + 1;
                    mesh.TriangleIndices.Add(p00); mesh.TriangleIndices.Add(p10); mesh.TriangleIndices.Add(p01);
                    mesh.TriangleIndices.Add(p01); mesh.TriangleIndices.Add(p10); mesh.TriangleIndices.Add(p11);
                }
            }
            var materialGroup = new MaterialGroup();
            materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 66, 133, 244))));
            materialGroup.Children.Add(new SpecularMaterial(System.Windows.Media.Brushes.White, 30));
            GeometryModel3D surfaceModel = new GeometryModel3D(mesh, materialGroup) { BackMaterial = new DiffuseMaterial(System.Windows.Media.Brushes.LightGray) };
            helixViewport.Children.Add(new ModelVisual3D { Content = surfaceModel });

            double radius = Math.Max((currentOverallMaxT1 - currentOverallMinT1), (currentOverallMaxT2 - currentOverallMinT2)) / 50.0;
            if (radius <= 0.01 || double.IsNaN(radius) || double.IsInfinity(radius)) radius = 0.05;

            double optimalZ = _resultData.OptimalValue;

            if (!(double.IsNaN(_resultData.OptimalT1) || double.IsNaN(_resultData.OptimalT2) || double.IsNaN(optimalZ) ||
                double.IsInfinity(_resultData.OptimalT1) || double.IsInfinity(_resultData.OptimalT2) || double.IsInfinity(optimalZ)))
            {
                var optimalPointVisual = new SphereVisual3D { Center = new Point3D(_resultData.OptimalT1, _resultData.OptimalT2, optimalZ + radius * 2), Radius = radius, Fill = System.Windows.Media.Brushes.Red };
                helixViewport.Children.Add(optimalPointVisual);
            }

            double currentMinZ = mesh.Positions.Any() ? mesh.Positions.Min(p => p.Z) : 0;
            double currentMaxZ = mesh.Positions.Any() ? mesh.Positions.Max(p => p.Z) : 1;
            if (double.IsNaN(currentMinZ) || double.IsInfinity(currentMinZ)) currentMinZ = 0;
            if (double.IsNaN(currentMaxZ) || double.IsInfinity(currentMaxZ)) currentMaxZ = currentMinZ + ((currentMinZ == 0) ? 1 : Math.Abs(currentMinZ));
            if (currentMinZ == currentMaxZ) currentMaxZ = currentMinZ + 1;

            double labelH = Math.Max((currentOverallMaxT1 - currentOverallMinT1), (currentOverallMaxT2 - currentOverallMinT2)) / 20.0;
            if (labelH <= 0 || double.IsNaN(labelH) || double.IsInfinity(labelH)) labelH = 0.3;

            if (!(double.IsNaN(currentOverallMaxT1) || double.IsNaN(currentOverallMinT2) || double.IsNaN(currentMinZ)))
                helixViewport.Children.Add(new TextVisual3D { Text = "T1", Position = new Point3D(currentOverallMaxT1, currentOverallMinT2, currentMinZ), Foreground = System.Windows.Media.Brushes.Red, Height = labelH });
            if (!(double.IsNaN(currentOverallMinT1) || double.IsNaN(currentOverallMaxT2) || double.IsNaN(currentMinZ)))
                helixViewport.Children.Add(new TextVisual3D { Text = "T2", Position = new Point3D(currentOverallMinT1, currentOverallMaxT2, currentMinZ), Foreground = System.Windows.Media.Brushes.Green, Height = labelH });
            if (!(double.IsNaN(currentOverallMinT1) || double.IsNaN(currentOverallMinT2) || double.IsNaN(currentMaxZ)))
                helixViewport.Children.Add(new TextVisual3D { Text = "F", Position = new Point3D(currentOverallMinT1, currentOverallMinT2, currentMaxZ), Foreground = System.Windows.Media.Brushes.Blue, Height = labelH });

            Point3D camPos = new Point3D(
                currentOverallMinT1 - (currentOverallMaxT1 - currentOverallMinT1) * 0.7,
                currentOverallMinT2 - (currentOverallMaxT2 - currentOverallMinT2) * 1.2,
                currentMinZ + (currentMaxZ - currentMinZ) * 1.8);
            if (double.IsNaN(camPos.X) || double.IsInfinity(camPos.X)) camPos.X = -10;
            if (double.IsNaN(camPos.Y) || double.IsInfinity(camPos.Y)) camPos.Y = -10;
            if (double.IsNaN(camPos.Z) || double.IsInfinity(camPos.Z)) camPos.Z = (currentMinZ + currentMaxZ) / 2 + 10;

            Point3D lookAt = new Point3D((currentOverallMinT1 + currentOverallMaxT1) / 2, (currentOverallMinT2 + currentOverallMaxT2) / 2, (currentMinZ + currentMaxZ) / 2);
            if (double.IsNaN(lookAt.X) || double.IsInfinity(lookAt.X)) lookAt.X = 0;
            if (double.IsNaN(lookAt.Y) || double.IsInfinity(lookAt.Y)) lookAt.Y = 0;
            if (double.IsNaN(lookAt.Z) || double.IsInfinity(lookAt.Z)) lookAt.Z = (currentMinZ + currentMaxZ) / 2;

            Vector3D lookDir = lookAt - camPos;
            if (lookDir.LengthSquared < 1e-6) lookDir = new Vector3D(1, 1, -1);

            helixViewport.Camera = new PerspectiveCamera(camPos, lookDir, new Vector3D(0, 0, 1), 60);
            try { helixViewport.ZoomExtents(); } catch { }
        }

        private void Button_Click_SaveReport(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовый файл (*.txt)|*.txt|CSV файл (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog.FileName = $"Отчет_{_variantNumber}_{_usedMethodName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine($"ОТЧЕТ ПО РЕШЕНИЮ ЗАДАЧИ ОПТИМИЗАЦИИ");
                    sb.AppendLine($"Дата: {DateTime.Now}");
                    sb.AppendLine($"Вариант: {_variantNumber}");
                    using (var tempDb = new Context())
                    {
                        var variantInfo = tempDb.Variants.FirstOrDefault(v => v.Number == _variantNumber);
                        if (variantInfo != null && !string.IsNullOrWhiteSpace(variantInfo.Task))
                        {
                            sb.AppendLine("Описание задачи:");
                            sb.AppendLine(variantInfo.Task);
                            sb.AppendLine("------------------------------------------");
                        }
                    }
                    sb.AppendLine($"Использованный метод: {_usedMethodName}");
                    sb.AppendLine("------------------------------------------");
                    sb.AppendLine("Найденный экстремум (максимум):");
                    sb.AppendLine($"  Значение целевой функции (P): {Math.Round(_resultData.OptimalValue, 5)}");
                    sb.AppendLine($"  Оптимальное T1: {Math.Round(_resultData.OptimalT1, 4)} °C");
                    sb.AppendLine($"  Оптимальное T2: {Math.Round(_resultData.OptimalT2, 4)} °C");
                    sb.AppendLine($"  Количество итераций: {_resultData.IterationsCount}");
                    sb.AppendLine($"  Достигнутая точность: {_resultData.FinalPrecision:F5}");
                    sb.AppendLine($"  Прибыль от реализации: {Math.Round(_resultData.OptimalValue * 100, 2)} у. е.");
                    sb.AppendLine("------------------------------------------");

                    if (_usedMethodName == "Метод Бокса" && _boxIterationSteps != null && _boxIterationSteps.Any())
                    {
                        sb.AppendLine("Трассировка метода Бокса:");
                        sb.AppendLine("№; T1(лучш); T2(лучш); F(лучш); T1(худш); T2(худш); F(худш); T1(центр); T2(центр); Разброс F");
                        foreach (var step in _boxIterationSteps)
                        {
                            sb.AppendLine($"{step.IterationNumber}; {step.T1_Best:F4}; {step.T2_Best:F4}; {step.Value_Best:F5}; {step.T1_Worst:F4}; {step.T2_Worst:F4}; {step.Value_Worst:F5}; {step.T1_Centroid:F4}; {step.T2_Centroid:F4}; {step.FunctionSpread:F5}");
                        }
                    }
                    else if (_usedMethodName == "Симплекс-метод" && _simplexIterationSteps != null && _simplexIterationSteps.Any())
                    {
                        sb.AppendLine("Трассировка Симплекс-метода:");
                        sb.AppendLine("№; Операция; T1(лучш); T2(лучш); F(лучш); T1(худш); T2(худш); F(худш); T1(центр); T2(центр); Сходимость");
                        foreach (var s in _simplexIterationSteps)
                        {
                            double bestT1 = s.SimplexVertices.Any() ? s.SimplexVertices[s.FunctionValues.IndexOf(s.FunctionValues.Max())][0] : double.NaN;
                            double bestT2 = s.SimplexVertices.Any() ? s.SimplexVertices[s.FunctionValues.IndexOf(s.FunctionValues.Max())][1] : double.NaN;
                            double bestVal = s.FunctionValues.Any() ? s.FunctionValues.Max() : double.NaN;
                            double worstT1 = s.SimplexVertices.Any() ? s.SimplexVertices[s.FunctionValues.IndexOf(s.FunctionValues.Min())][0] : double.NaN;
                            double worstT2 = s.SimplexVertices.Any() ? s.SimplexVertices[s.FunctionValues.IndexOf(s.FunctionValues.Min())][1] : double.NaN;
                            double worstVal = s.FunctionValues.Any() ? s.FunctionValues.Min() : double.NaN;
                            double centT1 = s.Centroid != null && s.Centroid.Length > 0 ? s.Centroid[0] : double.NaN;
                            double centT2 = s.Centroid != null && s.Centroid.Length > 1 ? s.Centroid[1] : double.NaN;

                            sb.AppendLine($"{s.IterationNumber}; {s.Operation}; {bestT1:F4}; {bestT2:F4}; {bestVal:F5}; {worstT1:F4}; {worstT2:F4}; {worstVal:F5}; {centT1:F4}; {centT2:F4}; {s.ConvergenceMetric:F5}");
                        }
                    }

                    File.WriteAllText(saveFileDialog.FileName, sb.ToString());
                    MessageBox.Show($"Отчет успешно сохранен в файл: {saveFileDialog.FileName}", "Сохранение отчета", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении отчета: {ex.Message}", "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}