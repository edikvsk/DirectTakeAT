using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class TimecodesRequest
    {
        public TimecodesRequest(object _timecode)
        {
            Timecode = _timecode;
        }

        public TimecodesRequest() { }
        public object Timecode { get; set; }

    }
}

