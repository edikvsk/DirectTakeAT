using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class Preset
    {
        public Preset(int index, string name, string config)
        {
            Index = index;
            Name = name;
            Config = config;
        }

        public Preset() { }
        public int Index { get; set; }
        public string Name { get; set; }
        public string Config { get; set; }
    }
}
