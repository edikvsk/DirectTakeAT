using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class ChannelRequest
    {
        public ChannelRequest(int _index, string _sourcename, List<string> _destinations, bool _isrecording,
            bool _issomethingwrong, bool _isrecordingpause, bool _isinsync, bool _isinsyncrec, bool _isaudiopreview,
            string _recordingduration, string _recordingfps, string _recordingbreaks, string _recordingdrops,
            string _recordingbuffered)
        {
            Index = _index;
            SourceName = _sourcename;
            Destinations = _destinations;
            IsRecording = _isrecording;
            IsSomethingWrong = _issomethingwrong;
            IsRecordingPause = _isrecordingpause;
            IsInSync = _isinsync;
            IsInSyncRec = _isinsyncrec;
            IsAudioPreview = _isaudiopreview;
            RecordingDuration = _recordingduration;
            RecordingFPS = _recordingfps;
            RecordingBreaks = _recordingbreaks;
            RecordingDrops = _recordingdrops;
            RecordingBuffered = _recordingbuffered;
        }

        public ChannelRequest() { }
        public int Index { get; set; }
        public string SourceName { get; set; }
        public List<string> Destinations = new List<string>();
        public bool IsRecording { get; set; }
        public bool IsSomethingWrong { get; set; }
        public bool IsRecordingPause { get; set; }
        public bool IsInSync { get; set; }
        public bool IsInSyncRec { get; set; }
        public bool IsAudioPreview { get; set; }
        public string RecordingDuration { get; set; }
        public string RecordingFPS { get; set; }
        public string RecordingBreaks { get; set; }
        public string RecordingDrops { get; set; }
        public string RecordingBuffered { get; set; }
    }
}