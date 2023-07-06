using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class Source
    {
        public Source(int index, string name, string device)
        {
            Index = index;
            Name = name;
            Device = device;
        }

        public Source() { }
        public int Index { get; set; }
        public string Name { get; set; }
        public string Device { get; set; }
    }
}
