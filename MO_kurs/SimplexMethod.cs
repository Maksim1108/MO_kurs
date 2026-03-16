using System;
using System.Collections.Generic;
using System.Linq;

namespace MO_kurs
{
    public class SimplexMethod
    {
        // Главная функция, реализующая метод Нелдера-Мида
        public static (OptimizationResultData result, List<SimplexIterationStep> steps) FindMaximumWithTrace(
            ObjectiveFunction objective, // Целевая функция для максимизации
            Constraint constraint,       // Ограничение, например: сумма <= ограничение
            double t1Min, double t1Max,  // Границы для переменной t1
            double t2Min, double t2Max,  // Границы для переменной t2
            double constraintValueForSum,// Значение ограничения по сумме
            double epsilon,              // Критерий остановки по точности
            int maxIterations = 2000,    // Максимальное количество итераций
            double alpha = 1.0,          // Коэффициент отражения
            double gamma = 2.0,          // Коэффициент растяжения
            double rho = 0.5,            // Коэффициент сжатия
            double sigma = 0.5)          // Коэффициент глобального сжатия
        {
            int n = 2;
            int numVertices = n + 1; // Размер симплекса: n + 1 точек
            List<double[]> simplex = new List<double[]>(numVertices); // Вершины симплекса
            List<double> fValues = new List<double>(numVertices);     // Значения функции в вершинах
            List<SimplexIterationStep> iterationSteps = new();        // Лог итераций
            Random rnd = new Random();

            // Генерация начального симплекса (n+1 точка)
            for (int i = 0; i < numVertices; i++)
            {
                double[] point = new double[n];
                bool validPoint = false;
                int attempts = 0;

                while (!validPoint && attempts < 10000)
                {
                    // Первая точка — случайная в пределах границ
                    if (i == 0)
                    {
                        point[0] = t1Min + rnd.NextDouble() * (t1Max - t1Min);
                        point[1] = t2Min + rnd.NextDouble() * (t2Max - t2Min);
                    }
                    // Остальные — рядом с первой
                    else
                    {
                        point[0] = simplex[0][0] + (rnd.NextDouble() - 0.5) * (t1Max - t1Min) * 0.1;
                        point[1] = simplex[0][1] + (rnd.NextDouble() - 0.5) * (t2Max - t2Min) * 0.1;
                    }

                    // Приведение к допустимым границам
                    point[0] = Math.Max(t1Min, Math.Min(t1Max, point[0]));
                    point[1] = Math.Max(t2Min, Math.Min(t2Max, point[1]));

                    // Проверка на выполнение ограничений
                    if (constraint(point, constraintValueForSum))
                    {
                        simplex.Add(point);
                        fValues.Add(objective(point));
                        validPoint = true;
                    }
                    attempts++;
                }

                // Если не удалось найти допустимую точку
                if (!validPoint)
                    throw new InvalidOperationException($"Не удалось сгенерировать начальную вершину симплекса {i + 1} в пределах ограничений.");
            }

            // Главный цикл оптимизации
            for (int iter = 0; iter < maxIterations; iter++)
            {
                // Сортировка по значению функции (от наилучшего к худшему)
                var sortedIndices = fValues.Select((value, index) => new { value, index })
                                           .OrderByDescending(x => x.value)
                                           .Select(x => x.index)
                                           .ToList();

                int bestIndex = sortedIndices[0];                // Лучшая вершина
                int worstIndex = sortedIndices[numVertices - 1]; // Худшая
                int secondWorstIndex = sortedIndices[numVertices - 2]; // Предхудшая

                // Расчет центра тяжести симплекса без худшей точки
                double[] centroid = new double[n];
                for (int i = 0; i < numVertices; i++)
                {
                    if (i != worstIndex)
                    {
                        centroid[0] += simplex[i][0];
                        centroid[1] += simplex[i][1];
                    }
                }
                centroid[0] /= n;
                centroid[1] /= n;

                // Подготовка данных текущей итерации
                SimplexIterationStep currentStep = new SimplexIterationStep
                {
                    IterationNumber = iter + 1,
                    SimplexVertices = simplex.Select(v => (double[])v.Clone()).ToList(),
                    FunctionValues = new List<double>(fValues),
                    Centroid = (double[])centroid.Clone(),
                    ConvergenceMetric = Math.Abs(fValues[bestIndex] - fValues[worstIndex])
                };

                // Критерий сходимости: разница между лучшим и худшим значением
                if (currentStep.ConvergenceMetric < epsilon)
                {
                    iterationSteps.Add(currentStep);
                    return (new OptimizationResultData
                    {
                        OptimalT1 = simplex[bestIndex][0],
                        OptimalT2 = simplex[bestIndex][1],
                        OptimalValue = fValues[bestIndex],
                        IterationsCount = iter + 1,
                        FinalPrecision = currentStep.ConvergenceMetric
                    }, iterationSteps);
                }

                // *** Отражение ***
                double[] reflectedPoint = new double[n];
                reflectedPoint[0] = centroid[0] + alpha * (centroid[0] - simplex[worstIndex][0]);
                reflectedPoint[1] = centroid[1] + alpha * (centroid[1] - simplex[worstIndex][1]);
                AdjustPointToBoundsAndConstraint(reflectedPoint, t1Min, t1Max, t2Min, t2Max, constraint, constraintValueForSum, centroid, sigma);
                double fReflected = objective(reflectedPoint);
                currentStep.Operation = "Отражение";

                if (fReflected > fValues[secondWorstIndex] && fReflected <= fValues[bestIndex])
                {
                    simplex[worstIndex] = reflectedPoint;
                    fValues[worstIndex] = fReflected;
                    iterationSteps.Add(currentStep);
                    continue;
                }

                // *** Растяжение ***
                if (fReflected > fValues[bestIndex])
                {
                    double[] expandedPoint = new double[n];
                    expandedPoint[0] = centroid[0] + gamma * (reflectedPoint[0] - centroid[0]);
                    expandedPoint[1] = centroid[1] + gamma * (reflectedPoint[1] - centroid[1]);
                    AdjustPointToBoundsAndConstraint(expandedPoint, t1Min, t1Max, t2Min, t2Max, constraint, constraintValueForSum, centroid, sigma);
                    double fExpanded = objective(expandedPoint);
                    currentStep.Operation = "Отражение + Растяжение";

                    if (fExpanded > fReflected)
                    {
                        simplex[worstIndex] = expandedPoint;
                        fValues[worstIndex] = fExpanded;
                    }
                    else
                    {
                        simplex[worstIndex] = reflectedPoint;
                        fValues[worstIndex] = fReflected;
                    }
                    iterationSteps.Add(currentStep);
                    continue;
                }

                // *** Сжатие ***
                double[] contractedPoint = new double[n];
                contractedPoint[0] = centroid[0] + rho * (simplex[worstIndex][0] - centroid[0]);
                contractedPoint[1] = centroid[1] + rho * (simplex[worstIndex][1] - centroid[1]);
                AdjustPointToBoundsAndConstraint(contractedPoint, t1Min, t1Max, t2Min, t2Max, constraint, constraintValueForSum, centroid, sigma);
                double fContracted = objective(contractedPoint);
                currentStep.Operation = "Сжатие";

                if (fContracted > fValues[worstIndex])
                {
                    simplex[worstIndex] = contractedPoint;
                    fValues[worstIndex] = fContracted;
                    iterationSteps.Add(currentStep);
                    continue;
                }

                // *** Глобальное сжатие *** — сдвигаем все, кроме лучшей точки, к ней
                currentStep.Operation = "Глобальное сжатие";
                for (int i = 0; i < numVertices; i++)
                {
                    if (i != bestIndex)
                    {
                        simplex[i][0] = simplex[bestIndex][0] + sigma * (simplex[i][0] - simplex[bestIndex][0]);
                        simplex[i][1] = simplex[bestIndex][1] + sigma * (simplex[i][1] - simplex[bestIndex][1]);

                        AdjustPointToBoundsAndConstraint(simplex[i], t1Min, t1Max, t2Min, t2Max, constraint, constraintValueForSum, simplex[bestIndex], 0.00001);
                        fValues[i] = objective(simplex[i]);
                    }
                }

                iterationSteps.Add(currentStep);
            }

            // Возврат результата при достижении максимального числа итераций
            var finalSortedIndices = fValues.Select((value, index) => new { value, index })
                                           .OrderByDescending(x => x.value)
                                           .Select(x => x.index)
                                           .ToList();
            int finalBestIndex = finalSortedIndices[0];

            return (new OptimizationResultData
            {
                OptimalT1 = simplex[finalBestIndex][0],
                OptimalT2 = simplex[finalBestIndex][1],
                OptimalValue = fValues[finalBestIndex],
                IterationsCount = maxIterations,
                FinalPrecision = Math.Abs(fValues[finalBestIndex] - fValues[finalSortedIndices[numVertices - 1]])
            }, iterationSteps);
        }

        // Вспомогательная функция: корректировка точки под границы и ограничения
        private static void AdjustPointToBoundsAndConstraint(
            double[] point, double t1Min, double t1Max, double t2Min, double t2Max,
            Constraint constraintFunc, double sumLimit, double[] referencePoint, double shrinkFactor)
        {
            int attempts = 0;
            while (attempts < 10)
            {
                bool adjusted = false;

                // Приведение к допустимым границам
                if (point[0] < t1Min) { point[0] = t1Min; adjusted = true; }
                if (point[0] > t1Max) { point[0] = t1Max; adjusted = true; }
                if (point[1] < t2Min) { point[1] = t2Min; adjusted = true; }
                if (point[1] > t2Max) { point[1] = t2Max; adjusted = true; }

                if (!constraintFunc(point, sumLimit))
                {
                    adjusted = true;
                    if (referencePoint != null && shrinkFactor > 0)
                    {
                        // Сдвигаем точку ближе к referencePoint
                        point[0] = referencePoint[0] + shrinkFactor * (point[0] - referencePoint[0]);
                        point[1] = referencePoint[1] + shrinkFactor * (point[1] - referencePoint[1]);

                        point[0] = Math.Max(t1Min, Math.Min(t1Max, point[0]));
                        point[1] = Math.Max(t2Min, Math.Min(t2Max, point[1]));
                    }
                    else
                    {
                        // Пробуем заново сгенерировать допустимую точку
                        Random rnd = new Random();
                        point[0] = t1Min + rnd.NextDouble() * (t1Max - t1Min);
                        point[1] = t2Min + rnd.NextDouble() * (t2Max - t2Min);
                    }
                }

                if (constraintFunc(point, sumLimit) &&
                    point[0] >= t1Min && point[0] <= t1Max &&
                    point[1] >= t2Min && point[1] <= t2Max)
                {
                    return;
                }

                attempts++;
            }

            // Фолбэк: если не удалось привести точку — пробуем случайную
            Random fallbackRnd = new Random();
            point[0] = t1Min + fallbackRnd.NextDouble() * (t1Max - t1Min);
            point[1] = t2Min + fallbackRnd.NextDouble() * (t2Max - t2Min);
            int fallbackAttempts = 0;

            while (!constraintFunc(point, sumLimit) && fallbackAttempts < 100)
            {
                point[0] = t1Min + fallbackRnd.NextDouble() * (t1Max - t1Min);
                point[1] = t2Min + fallbackRnd.NextDouble() * (t2Max - t2Min);
                fallbackAttempts++;
            }

            // Последняя попытка — центр области
            if (!constraintFunc(point, sumLimit))
            {
                point[0] = (t1Min + t1Max) / 2;
                point[1] = (t2Min + t2Max) / 2;

                if (!constraintFunc(point, sumLimit))
                {
                    if (t1Min + t2Min <= sumLimit) { point[0] = t1Min; point[1] = t2Min; }
                    else throw new InvalidOperationException("Невозможно найти допустимую точку даже для отката.");
                }
            }
        }
    }
}
