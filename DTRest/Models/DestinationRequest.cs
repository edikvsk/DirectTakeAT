using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class DestinationRequest
    {
        public DestinationRequest(string _name, string? _location, string _type, string? _url, string? _streamkey, string? _namingtemplate, bool _overwriteexistingfiles,
            string? _splitintervalstring, string _presetname, string? _postcapturingaction, string? _postcapturingactiontarget)
        {
            Name = _name;
            Location = _location;
            Type = _type;
            URL = _url;
            StreamKey = _streamkey;
            NamingTemplate = _namingtemplate;
            OverwriteExistingFiles = _overwriteexistingfiles;
            SplitIntervalString = _splitintervalstring;
            PresetName = _presetname;
            PostCapturingAction = _postcapturingaction;
            PostCapturingActionTarget = _postcapturingactiontarget;
        }
        public DestinationRequest() { }
        public string Name { get; set; }
        public string? Location { get; set; }
        public string Type { get; set; }
        public string? URL { get; set; }
        public string? StreamKey { get; set; }
        public string? NamingTemplate { get; set; }
        public bool OverwriteExistingFiles { get; set; }
        public string? SplitIntervalString { get; set; }
        public string PresetName { get; set; }
        public string? PostCapturingAction { get; set; }
        public string? PostCapturingActionTarget { get; set; }
    }
}

