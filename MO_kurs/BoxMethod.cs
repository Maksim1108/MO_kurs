using System;
using System.Collections.Generic;
using System.Linq;

namespace MO_kurs
{
    public delegate double ObjectiveFunction(double[] variables);
    public delegate bool Constraint(double[] variables, double sumLimit);
    public delegate double OneVariableFunction(double x);

    public class BoxMethod
    {
        public static double CalculateObjective(double[] variables)
        {
            double T1 = variables[0];
            double T2 = variables[1];
            // (T1 - T2)^2 + (1/9)*(T1 + T2 - 10)^2
            return Math.Round(Math.Pow((T1 - T2), 2) + (1.0 / 9.0) * Math.Pow((T1 + T2 - 10.0), 2), 5);
        }

        // Проверка на выполнение ограничения: сумма переменных не должна превышать лимит
        public static bool CheckConstraints(double[] variables, double sumLimit)
        {
            double T1 = variables[0];
            double T2 = variables[1];
            return (T1 + T2) <= sumLimit;
        }

        // Основной метод поиска максимума методом Бокса
        public static (OptimizationResultData result, List<IterationStep> steps) FindMaximumWithTrace(
            ObjectiveFunction objective,
            Constraint constraint,
            double t1Min, double t1Max,
            double t2Min, double t2Max,
            double constraintValueForSum,
            double epsilon,
            int maxIterations = 1000)
        {
            int n = 2; // Размерность
            int N_complex_points = 2 * n; // Количество точек в комплексе

            List<double[]> complex = new List<double[]>();
            Random rnd = new Random();
            List<IterationStep> iterationSteps = new List<IterationStep>();

            // Генерация начального комплекса (N точек, удовлетворяющих ограничениям)
            for (int i = 0; i < N_complex_points; i++)
            {
                double[] point = new double[n];
                bool validPoint = false;
                int attempts = 0;
                while (!validPoint && attempts < 10000)
                {
                    // Случайное значение в допустимых пределах
                    point[0] = t1Min + rnd.NextDouble() * (t1Max - t1Min);
                    point[1] = t2Min + rnd.NextDouble() * (t2Max - t2Min);

                    // Проверка границ и ограничений
                    if (point[0] >= t1Min && point[0] <= t1Max &&
                        point[1] >= t2Min && point[1] <= t2Max &&
                        constraint(point, constraintValueForSum))
                    {
                        complex.Add(point);
                        validPoint = true;
                    }
                    attempts++;
                }

                // Ошибка, если не удалось найти допустимую точку
                if (!validPoint) throw new InvalidOperationException("Не удалось сгенерировать начальный комплекс в пределах ограничений за достаточное число попыток. Проверьте диапазоны и ограничения: T1=[" + t1Min + ";" + t1Max + "], T2=[" + t2Min + ";" + t2Max + "], T1+T2<=" + constraintValueForSum);
            }

            // Основной цикл итераций
            for (int iter = 0; iter < maxIterations; iter++)
            {
                // Вычисляем значения целевой функции для всех точек
                List<double> values = complex.Select(p => objective(p)).ToList();

                // Находим худшую и лучшую точки
                int worstIndex = values.IndexOf(values.Min());
                int bestIndex = values.IndexOf(values.Max());

                // Вычисляем центроид комплекса без учета худшей точки
                double[] centroid = new double[n];
                for (int i = 0; i < N_complex_points; i++)
                {
                    if (i != worstIndex)
                    {
                        centroid[0] += complex[i][0];
                        centroid[1] += complex[i][1];
                    }
                }
                centroid[0] /= (N_complex_points - 1);
                centroid[1] /= (N_complex_points - 1);

                // Проверка на сходимость (по разбросу значений функции)
                double functionSpread = values.Max() - values.Min();

                // Сохраняем информацию об итерации
                IterationStep currentStep = new IterationStep
                {
                    IterationNumber = iter + 1,
                    T1_Best = complex[bestIndex][0],
                    T2_Best = complex[bestIndex][1],
                    Value_Best = values[bestIndex],
                    T1_Worst = complex[worstIndex][0],
                    T2_Worst = complex[worstIndex][1],
                    Value_Worst = values[worstIndex],
                    T1_Centroid = centroid[0],
                    T2_Centroid = centroid[1],
                    FunctionSpread = functionSpread
                };
                iterationSteps.Add(currentStep);

                // Если достигнута точность — возвращаем результат
                if (functionSpread < epsilon)
                {
                    OptimizationResultData finalResult = new OptimizationResultData
                    {
                        OptimalT1 = complex[bestIndex][0],
                        OptimalT2 = complex[bestIndex][1],
                        OptimalValue = values[bestIndex],
                        IterationsCount = iter + 1,
                        FinalPrecision = functionSpread
                    };
                    return (finalResult, iterationSteps);
                }

                // Отражение худшей точки относительно центроида
                double[] reflectedPoint = new double[n];
                double alpha = 1.3;
                reflectedPoint[0] = centroid[0] + alpha * (centroid[0] - complex[worstIndex][0]);
                reflectedPoint[1] = centroid[1] + alpha * (centroid[1] - complex[worstIndex][1]);

                // Попытки корректировать отражённую точку при нарушении ограничений
                double beta = 0.5;
                int reflectionAdjustmentAttempts = 0;
                while (reflectionAdjustmentAttempts < 100)
                {
                    // Ограничиваем точку по границам
                    if (reflectedPoint[0] < t1Min) reflectedPoint[0] = t1Min + epsilon / 10;
                    if (reflectedPoint[0] > t1Max) reflectedPoint[0] = t1Max - epsilon / 10;
                    if (reflectedPoint[1] < t2Min) reflectedPoint[1] = t2Min + epsilon / 10;
                    if (reflectedPoint[1] > t2Max) reflectedPoint[1] = t2Max - epsilon / 10;

                    bool satisfiesImplicitConstraint = constraint(reflectedPoint, constraintValueForSum);

                    if (satisfiesImplicitConstraint)
                    {
                        if (objective(reflectedPoint) > values[worstIndex])
                        {
                            // Заменяем худшую точку на отражённую
                            complex[worstIndex] = reflectedPoint;
                            goto nextIteration;
                        }
                        else
                        {
                            // Сжатие отражённой точки к центроиду
                            reflectedPoint[0] = centroid[0] + beta * (reflectedPoint[0] - centroid[0]);
                            reflectedPoint[1] = centroid[1] + beta * (reflectedPoint[1] - centroid[1]);
                        }
                    }
                    else
                    {
                        // Сжатие при нарушении ограничений
                        reflectedPoint[0] = centroid[0] + beta * (reflectedPoint[0] - centroid[0]);
                        reflectedPoint[1] = centroid[1] + beta * (reflectedPoint[1] - centroid[1]);
                    }
                    reflectionAdjustmentAttempts++;
                }

                // Если не удалось откорректировать точку — генерируем случайную допустимую
                bool newPointGenerated = false;
                for (int attempt = 0; attempt < 100; attempt++)
                {
                    double[] newRandomPoint = new double[n];
                    newRandomPoint[0] = t1Min + rnd.NextDouble() * (t1Max - t1Min);
                    newRandomPoint[1] = t2Min + rnd.NextDouble() * (t2Max - t2Min);
                    if (newRandomPoint[0] >= t1Min && newRandomPoint[0] <= t1Max &&
                        newRandomPoint[1] >= t2Min && newRandomPoint[1] <= t2Max &&
                        constraint(newRandomPoint, constraintValueForSum))
                    {
                        complex[worstIndex] = newRandomPoint;
                        newPointGenerated = true;
                        break;
                    }
                }

                if (!newPointGenerated)
                {
                    // В крайнем случае — заменяем на центроид (не всегда корректно!)
                    complex[worstIndex] = centroid;
                }

nextIteration:;
            }

            // Если достигнут предел итераций — возвращаем лучший результат
            List<double> finalValues = complex.Select(p => objective(p)).ToList();
            int finalBestIndex = finalValues.IndexOf(finalValues.Max());
            OptimizationResultData resultAtMaxIter = new OptimizationResultData
            {
                OptimalT1 = complex[finalBestIndex][0],
                OptimalT2 = complex[finalBestIndex][1],
                OptimalValue = finalValues[finalBestIndex],
                IterationsCount = maxIterations,
                FinalPrecision = finalValues.Max() - finalValues.Min()
            };
            return (resultAtMaxIter, iterationSteps);
        }
    }
}
