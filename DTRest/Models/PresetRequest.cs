using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class PresetRequest
    {
        public PresetRequest(string _name, string _type, string _format, string? _videocodec, string? _audiocodec,
            string? _videobitrate, string? _keyframeinterval, object? _starttimecode, string? _manualtimecode, string? _config)
        {
            Name = _name;
            Type = _type;
            Format = _format;
            VideoCodec = _videocodec;
            AudioCodec = _audiocodec;
            VideoBitrate = _videobitrate;
            KeyFrameInterval = _keyframeinterval;
            StartTimecode = _starttimecode;
            ManualTimecode = _manualtimecode;
            Config = _config;
        }

        public PresetRequest() { } 
        public string Name { get; set; }
        public string Type { get; set; }
        public string Format { get; set; }
        public string? VideoCodec { get; set; }
        public string? AudioCodec { get; set; }
        public string? VideoBitrate { get; set; }
        public string? KeyFrameInterval { get; set; }
        public object? StartTimecode { get; set; }
        public string? ManualTimecode { get; set; }
        public string? Config { get; set; }
    }
}
