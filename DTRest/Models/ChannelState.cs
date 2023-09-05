using MPLATFORMLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class ChannelState
    {
        public ChannelState(bool _isrecording, bool _isrecordingpause, List<string> _destinations, bool _isinsync, bool _isinsyncrec,
            string _recordingduration, string _recordingfps, string _recordingbreaks, string _recordingdrops, string _recordingbuffered, string _timecode)
        {


            IsRecording = _isrecording;
            IsRecordingPause = _isrecordingpause;
            Destinations = _destinations;
            IsInSync = _isinsync;
            IsInSyncRec = _isinsyncrec;
            RecordingDuration = _recordingduration;
            RecordingFPS = _recordingfps;
            RecordingBreaks = _recordingbreaks;
            RecordingDrops = _recordingdrops;
            RecordingBuffered = _recordingbuffered;
            Timecode = _timecode;
        }

        public ChannelState() { }
        public bool IsRecording { get; set; }
        public bool IsRecordingPause { get; set; }
        public List<string> Destinations = new List<string>();
        public bool IsInSync { get; set; }
        public bool IsInSyncRec { get; set; }
        public string RecordingDuration { get; set; }
        public string RecordingFPS { get; set; }
        public string RecordingBreaks { get; set; }
        public string RecordingDrops { get; set; }
        public string RecordingBuffered { get; set; }
        public string Timecode { get; set; }
    }
}


