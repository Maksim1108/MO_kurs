using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MO_kurs
{
    public class Method
    {
        public int ID { get; set; }
        private string name = "";

        public string Name 
        { 
            get { return name; } 
            set { name = value; }
        }
        public Method() { }
        public Method( string name) 
        {
            this.name = name;
        }
    }
}
