using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class Preferences
    {
        public Preferences(bool _openasync, bool _startatstarup, bool _alwaysshowaudiometers, bool _alwaysshowstatistics, bool _previewstretch,
            bool _loadlastsession, int _previewrefresh, string _logfolder, bool _isadjustpreview, bool _isNotificationAdmin)
        {
            OpenAsync = _openasync;
            StartArStartup = _startatstarup;
            AlwaysShowAudioMeters = _alwaysshowaudiometers;
            AlwaysShowStatistics = _alwaysshowstatistics;
            PreviewStretch = _previewstretch;
            LoadLastSession = _loadlastsession;
            PreviewRefresh = _previewrefresh;
            LogFolder = _logfolder;
            IsAdjustPreview = _isadjustpreview;
            IsNotificationAdmin = _isNotificationAdmin;
        }
        public Preferences() { }
        public bool OpenAsync { get; set; }
        public bool StartArStartup { get; set; }
        public bool AlwaysShowAudioMeters { get; set; }
        public bool AlwaysShowStatistics { get; set; }
        public bool PreviewStretch { get; set; }
        public bool LoadLastSession { get; set; }
        public int PreviewRefresh { get; set; }
        public string LogFolder { get; set; }
        public bool IsAdjustPreview { get; set; }
        public bool IsNotificationAdmin { get; set; }

    }
}
