using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    internal class ScheduleRequest
    {
        public ScheduleRequest(bool _isenabled, string _starttime, string _stoptime, string _scheduletype)
        {
            IsEnabled = _isenabled;
            StartTime = _starttime;
            StopTime = _stoptime;
            ScheduleType = _scheduletype;
        }
        public bool IsEnabled { get; set; }
        public string StartTime { get; set; }
        public string StopTime { get; set; }
        public string ScheduleType { get; set; }
    }
}

