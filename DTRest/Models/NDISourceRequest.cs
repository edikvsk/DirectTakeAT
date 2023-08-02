using MPLATFORMLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DTRest.Models
{
    public class NDISourceRequest
    {
        public NDISourceRequest(object _viddev, string _name, string _format, double[] _audiometers, string _streamurl,
            int _streambuf, string _vidline, string[] _vidformats, string _vidformat, object _ltctc, object _auddev, double _audg,
          double _audshift, string[] _vidlines) 
        {
            VideoDevice = _viddev;
            Name = _name;
            Format = _format;
            AudioMeters = _audiometers;
            StreamURL = _streamurl;
            StreamBuffer = _streambuf;
            VideoLine = _vidline;
            VideoFormats = _vidformats;
            VideoFormat = _vidformat;
            LTCTimecode = _ltctc;
            AudioDevice = _auddev;
            AudioGain = _audg;
            AudioShift = _audshift;
            VideoLines = _vidlines;
        }
        public object VideoDevice { get; set; }
        public string Name { get; set; }
        public string Format { get; set; }
        public double[] AudioMeters { get; set; }
        public string StreamURL { get; set; }
        public int StreamBuffer { get; set; }
        public string VideoLine { get; set; }
        public string[] VideoFormats { get; set; }
        public string VideoFormat { get; set; }
        public object LTCTimecode { get; set; }
        public object AudioDevice { get; set; }
        public double AudioGain { get; set; }
        public double AudioShift { get; set; }
        public string[] VideoLines { get; set; }
    }
}
