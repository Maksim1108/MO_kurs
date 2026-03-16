using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MO_kurs
{
    public class Variant
    {
        public int ID { get; set; }
        private string number = "";
        private string task = "";

        public string Number
        {
            get { return number; }
            set { number = value; }
        }
        public string Task
        {
            get { return task; }
            set { task = value; }
        }
        public Variant() { }
        public Variant(string number, string task)
        {
            this.number = number;
            this.task = task;
        }

    }
}
