using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MO_kurs
{
    internal class resul
    {
        private double X, T1, T2;
        public double Coordinate
        {
            get
            {
                return X;
            }
            set
            {
                X = value;
            }
        }
        public double Temperature1
        {
            get
            {
                return T1;
            }
            set
            {
                T1 = value;
            }
        }
        public double Temperature2
        {
            get
            {
                return T2;
            }
            set
            {
                T2 = value;
            }
        }

        public static int countCulc = 0;
        public resul() { }

        public resul(double T1, double T2, double X)
        {
            this.X = X;
            this.T1 = T1;
            this.T2 = T2;
        }
    }
}
