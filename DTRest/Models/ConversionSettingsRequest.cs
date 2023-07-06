using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    public class ConversionSettingsRequest
    {
        public ConversionSettingsRequest(List<string> frameRates, List<string> interlaces, List<string> audioSampleRates, List<string> audioChannels)
        {
            FrameRates = frameRates;
            Interlaces = interlaces;
            AudioSampleRates = audioSampleRates;
            AudioChannels = audioChannels;
        }

        public ConversionSettingsRequest() { }

        public List<string> VideoFormats = new List<string>();
        public List<string> FrameRates = new List<string>();
        public List<string> Interlaces = new List<string>();
        public List<string> AudioSampleRates = new List<string>();
        public List<string> AudioChannels = new List<string>();
        public List<string> AudioBits = new List<string>();
    }
}
