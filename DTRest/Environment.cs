using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest
{
    public class Environment
    {
        internal static string urlSaveImage = "C:\\Users\\makho\\Videos\\DirectTake\\SavedPictures\\image.png";
        internal static ConversionSettings conversionSettings { get; set; } = new(
                true,
                "HD720",
                "Progressive",
                "25",
                "48000",
                "4",
                "16"
            );

        internal static Preferences updPref { get; set; } = new(
                true,
                false,
                true,
                true,
                false,
                false,
                15,
                "C:\\Users\\makho\\AppData\\Roaming\\DT_logs"
                );

        internal static ProjectRequest project { get; set; } = new(
                "C:\\Users\\makho\\Desktop\\Direct Take\\Projects\\dtproject.dtproj"
                );

        internal static ScheduleRequest set_schedule { get; set; } = new(
                true,
                "17:20",
                "17:22",
                "In Sync only"
                );

        internal static SourceRequest source { get; set; } = new(
                "0",
                new Device(2, 3, "Микрофон(2 - HD Pro Webcam C920)"),
                null,
                "HD1080-30p MJPG 1920x1080@30.00p 16:9",
                null,
                0,
                null,
                "webcam_source",
                new Device(0, 4, "HD Pro Webcam C920"));

        //предусловие: завещать в playlist sample на ndi 
        
        internal static SourceRequest ndi_source { get; set; } = new(
                "0",
                null,
                null,
                null,
                "DESKTOP - 31I5KD5(MFormats NDI)",
                0,
                null,
                "ndi_source",
                new Device(0, 1, "NDI Receiver"));

        internal static SourceRequest upd_ndi_source { get; set; } = new(
                "0",
                null,
                null,
                null,
                "DESKTOP - 31I5KD5(MFormats NDI)",
                0,
                null,
                "ndi_source",
                new Device(0, 1, "NDI Receiver"));
        internal static KeyValuePair<string, string> timecode = new KeyValuePair<string, string>("auto", "Use embedded timecode");

        internal static PresetRequest preset { get; set; } = new(
           "my_preset",
           "Local File Recording",
           "ASF (Advanced / Active Streaming Format)",
           "Cisco OpenH264 Encoder",
           "MP2 (MPEG audio layer 2)",
           "5M",
           "30",
           timecode,
           "00:00:00:00",
           "format='asf' start_timecode='auto' video::codec='libopenh264' video::b='5M' video::g='30' audio::codec='mp2'"
           );
        internal static PresetRequest second_preset = new(
                "my_second_preset",
                "Local File Recording",
                "mpeg",
                "mpeg1video",
                "ac3",
                "15M",
                "30",
                timecode,
                "00:00:00:00",
                "format='mpeg' start_timecode='auto' video::codec='mpeg1video'" +
                " video::b='15M' video::g='30' audio::codec='ac3'"
                );
        /* internal static PresetRequest preset { get; set; } = new(
            "my_preset",
            "Local File Recording",
            "mov",
            "mpeg2video",
            "aac",
            "5M",
            "30",
            timecode,
            "00:00:00:00",
            "format='mov' start_timecode='auto' video::codec='mpeg2video'" +
            " video::b='5M' video::g='30' audio::codec='aac' audio::profile='aac_main'"
            ); */

        internal static PresetRequest updatedPreset { get; set; } = new(
                "my_updated_preset",
                "Local File Recording",
                "mpegts",
                "n265",
                "aac",
                "20M",
                "30",
                timecode,
                "00:00:00:00",
                "format='mpegts' start_timecode='auto' video::codec='n265'" +
                " video::b='20M' video::g='30' audio::codec='aac' audio::profile='aac_main'"
                );

        //preset для сценария TestRecordingOneSource (webcam + mp4_h265_aac preset)
        internal static PresetRequest mp4_h265_aac { get; set; } = new(
                "mp4_h265_aac",
                "Local File Recording",
                "MP4 (MPEG-4 Part 14)",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "AAC (Advanced Audio Coding)",
                "10M",
                null,
                timecode,
                "00:00:00:00",
                "format='mp4' start_timecode='auto' video::codec='n265' video::b='10M' audio::codec='aac' audio::profile='aac_main'"
                );

        internal static DestinationRequest destination { get; set; } = new(
                "my_destination",
                "C:\\Users\\makho\\Videos\\DirectTake",
                "Local File Recording",
                null,
                null,
                "{source_name}-{hour}-{minute}",
                false,
                "00:00:00",
                "my_preset",
                "Do nothing",
                null);

        //destination для сценария TestRecordingOneSource (webcam + mp4_h265_aac preset)
        internal static DestinationRequest destination_mp4_h265_aac { get; set; } = new(
                "destination_mp4_h265_aac",
                "C:\\Users\\makho\\Videos\\DirectTake",
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4_h265_aac",
                "Do nothing",
                null);
        

        internal static DestinationRequest updatedDest { get; set; } = new(
                "my_updated_destination",
                "C:\\Users\\makho\\Videos\\DirectTake",
                "Local File Recording",
                null,
                null,
                "{source_name}_{destination_name}",
                false,
                "00:00:00",
                "my_updated_preset",
                "Copy after recording to",
                "C:\\Users\\makho\\Videos\\DirectTake_copy_folder");
    }
}
