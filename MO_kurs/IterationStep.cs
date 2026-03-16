using System;
using System.Collections.Generic;

namespace MO_kurs
{
    public class IterationStep
    {
        public int IterationNumber { get; set; }
        public double T1_Best { get; set; }
        public double T2_Best { get; set; }
        public double Value_Best { get; set; }
        public double T1_Worst { get; set; }
        public double T2_Worst { get; set; }
        public double Value_Worst { get; set; }
        public double T1_Centroid { get; set; }
        public double T2_Centroid { get; set; }
        // Можно добавить координаты новой точки, если нужно для полной трассировки
        // public double T1_New { get; set; }
        // public double T2_New { get; set; }
        public double FunctionSpread { get; set; }

        public IterationStep() { }
    }
}