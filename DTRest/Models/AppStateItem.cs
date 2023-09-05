using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DTRest.Models
{
    public class AppStateItem
    {
        public AppStateItem(SourceRequest[] _sources, DestinationRequest[] _destinations, ChannelState[] _channels, PresetRequest[] _encodingpresets)
        {
            Sources = _sources;
            Destinations = _destinations;
            Channels = _channels;
            EncodingPresets = _encodingpresets;
        }

        public AppStateItem() { }
        public SourceRequest[] Sources { get; set; }
        public DestinationRequest[] Destinations { get; set; }
        public ChannelState[] Channels { get; set; }
        public PresetRequest[] EncodingPresets { get; set; }
    }
}
