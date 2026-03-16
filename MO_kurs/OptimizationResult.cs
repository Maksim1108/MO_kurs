using System;
using System.Collections.Generic;

namespace MO_kurs
{
    public class OptimizationResultData
    {
        public double OptimalT1 { get; set; }
        public double OptimalT2 { get; set; }
        public double OptimalValue { get; set; }
        public int IterationsCount { get; set; }
        public double FinalPrecision { get; set; } // Разброс функции на последней итерации

        public OptimizationResultData() { }
    }
}