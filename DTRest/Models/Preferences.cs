using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    internal class Preferences
    {
        public Preferences(bool _openasync, bool _startatstarup, bool _alwaysshowaudiometers, bool _alwaysshowstatistics, bool _previewstretch,
            bool _loadlastsession, int _previewrefresh, string _logfolder)
        {
            OpenAsync = _openasync;
            StartArStartup = _startatstarup;
            AlwaysShowAudioMeters = _alwaysshowaudiometers;
            AlwaysShowStatistics = _alwaysshowstatistics;
            PreviewStretch = _previewstretch;
            LoadLastSession = _loadlastsession;
            PreviewRefresh = _previewrefresh;
            LogFolder = _logfolder;
        }
        public bool OpenAsync { get; set; }
        public bool StartArStartup { get; set; }
        public bool AlwaysShowAudioMeters { get; set; }
        public bool AlwaysShowStatistics { get; set; }
        public bool PreviewStretch { get; set; }
        public bool LoadLastSession { get; set; }
        public int PreviewRefresh { get; set; }
        public string LogFolder { get; set; }
    }
}
