using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class ConversionSettings
    {
        public ConversionSettings(bool _isenabled, string? _videoformat, string? _interlace, string? _framerate, string? _audiosamplerate, string? _audiochannel, string? _audiobit)
        {
            IsEnabled = _isenabled;
            VideoFormat = _videoformat;
            Interlace = _interlace;
            FrameRate = _framerate;
            AudioSampleRate = _audiosamplerate;
            AudioChannel = _audiochannel;
            AudioBit = _audiobit;
        }
        public ConversionSettings() { }
        public string? AudioBit { get; set; }
        public string? AudioChannel { get; set; }
        public string? AudioSampleRate { get; set; }
        public string? Interlace { get; set; }
        public string? FrameRate { get; set; }
        public string? VideoFormat { get; set; }
        public bool IsEnabled { get; set; }
    }
}
