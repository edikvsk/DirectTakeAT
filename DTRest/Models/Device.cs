using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class Device
    {
        /* [JsonConstructor] */
        public Device(int type, int index, string name)
        {
            Type = type;
            Index = index;
            Name = name;
        }

        public Device() { }
        public int Type { get; set; }
        public int Index { get; set; }
        public string Name { get; set; }
    }
}
