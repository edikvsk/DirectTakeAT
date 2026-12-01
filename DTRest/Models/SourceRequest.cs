using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class SourceRequest
    {
        public SourceRequest() { }
        public SourceRequest(double _audg, object? _auddev, object? _ltctc, string? _vidformat, string? _vidline,
            int _streambuf, string? _streamurl, string _name, object? _viddev)
        {
            AudioGain = _audg;
            AudioDevice = _auddev;
            LTCTimecode = _ltctc;
            VideoFormat = _vidformat;
            VideoLine = _vidline;
            StreamBuffer = _streambuf;
            StreamURL = _streamurl;
            Name = _name;
            VideoDevice = _viddev;
        }
        public double AudioGain { get; set; }
        public object? AudioDevice { get; set; }
        public object? LTCTimecode { get; set; }
        public string? VideoFormat { get; set; }
        public string? VideoLine { get; set; }
        public int StreamBuffer { get; set; }
        public string? StreamURL { get; set; }
        public string Name { get; set; }
        public object? VideoDevice { get; set; }
    }

}
