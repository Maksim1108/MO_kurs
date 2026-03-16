using System;
using System.Collections.Generic;
using System.Linq;

namespace MO_kurs
{
    public class SimplexIterationStep
    {
        public int IterationNumber { get; set; }
        public string Operation { get; set; }
        public List<double[]> SimplexVertices { get; set; }
        public List<double> FunctionValues { get; set; }
        public double[] Centroid { get; set; }
        public double ConvergenceMetric { get; set; }

        public SimplexIterationStep()
        {
            SimplexVertices = new List<double[]>();
            FunctionValues = new List<double>();
            Centroid = new double[0];
        }
    }
}