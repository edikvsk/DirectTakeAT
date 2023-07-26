using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class Destination
    {
        public Destination(int index, string name, string type)
        {
            Index = index;
            Name = name;
            Type = type;
        }

        public Destination() { }
        public int Index { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }

    }
    
}
