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
        ////////// QAServer /////////
        /*
        internal static string url = @"C:\Users\qaServer\Videos\DirectTake\RecordedFiles";
        internal static string urlSaveProject = @"C:\Users\qaServer\Desktop\DirectTake\Projects\dtproject.dtproj";
        internal static string urlSaveFile = @"C:\Users\qaServer\Videos\DirectTake\RecordedFiles";
        internal static string urlSaveImage = @"C:\Users\qaServer\Videos\DirectTake\SavedPictures\image.png";
        internal static string urlCopyFileTo = @"C:\Users\qaServer\Videos\DirectTake\Copy";
        internal static string dirLogs = @"C:\Users\qaServer\Desktop\DirectTake\Logs";
        */
        ////////// ROG STRIX /////////
        /*
        internal static string url = @"C:\Users\makho\Videos\DirectTake";
        internal static string urlSaveProject = @"C:\Users\makho\Desktop\Direct Take\Projects\dtproject.dtproj";
        internal static string urlSaveFile = @"C:\Users\makho\Videos\DirectTake";
        internal static string urlSaveImage = @"C:\Users\makho\Videos\DirectTake\SavedPictures\image.png";
        internal static string urlCopyFileTo = @"C:\Users\makho\Videos\DirectTake_copy_folder";
        internal static string dirLogs = @"C:\Users\\makho\AppData\Roaming\DT_logs";
        
        internal static NDISourceRequest ndi_source2 { get; set; } = new(
            new Device(0, 1, "NDI Receiver"),
            "ndi_source2",
            "1080i29 • ",
            audioMeters,
            null,
            5,
            "DESKTOP-31I5KD5 (My_NDI_Stream)",
            autoVideoFormats,
            null,
            null,
            null,
            0.0,
            0.0,
            ndiVideoLines);

        internal static string[] ndiVideoLines = new string[] {
        "DESKTOP-31I5KD5 (My Connection)",
        "DESKTOP-31I5KD5 (Remote Connection)",
        "DESKTOP-31I5KD5 (My_NDI_Stream)",
        "MACBOOK-PRO-VIKTORIA.LOCAL (NDI Virtual Input)" };
         
         */
        //for edik machine
        //internal static string urlSaveImage = "D:\\DirectTake\\SavedPictures\\image.png";
        //internal static string urlSaveFile = "D:\\DirectTake\\RecordedFiles";
        //internal static string urlCopyFileTo = "D:\\DirectTake\\Copy";
        //internal static string url = "D:\\DirectTake";
        //internal static string urlSaveProject = "D:\\DirectTake\\Projects\\dtproject.dtproj";
        //internal static string dirLogs = "D:\\DirectTake\\DT_logs";


        ////////// DEMOSTAND /////////

        internal static string url = @"C:\Users\Demo\Desktop\DT\RecordedFiles";
        internal static string urlSaveProject = @"C:\Users\Demo\Desktop\DT\Projects\dtproject.dtproj";
        internal static string urlSaveFile = @"C:\Users\makho\Videos\DirectTake";
        internal static string urlSaveImage = @"C:\Users\Demo\Desktop\DT\SavedPictures\image.png";
        internal static string urlCopyFileTo = @"C:\Users\Demo\Desktop\DT\RecordedFiles\Copy";
        internal static string dirLogs = @"C:\Users\Demo\Desktop\DT\applogs";

        internal static NDISourceRequest ndiSource2 { get; set; } = new(
            new Device(0, 1, "NDI Receiver"),
            "ndi_source2",
            "",
            audioMeters,
            null,
            5,
            "DEMOSTAND (My_NDI_Stream)",
            autoVideoFormats,
            null,
            null,
            null,
            0.0,
            0.0,
            ndiVideoLines);

        internal static string[] ndiVideoLines = new string[] {
            "DEMOSTAND (Remote Connection 1)",
            "HUDDLECAMHD (EPTZ, 192.168.10.120)",
            "HUDDLECAMHD (Ref, 192.168.10.120)",
            "PTZCAMERA (Camera, 192.168.10.102)" };

        /////////////////////////////////// Conversion///////////////////////////////////

        internal static ConversionSettings conversionSettings { get; set; } = new(
                true,
                "HD720",
                "Progressive",
                "25",
                "48000",
                "4",
                "16"
            );

        internal static ConversionSettings defaultConversionConfig { get; set; } = new(
                false,
                "Original",
                "Default",
                "Original",
                "Original",
                "Original",
                "Original"
            );

        internal static ConversionSettings conversionField1First { get; set; } = new(
                true,
                "FullHD",
                "Field1First",
                "50",
                "Original",
                "Original",
                "Original"
            );

        internal static ConversionSettings conversionDefault { get; set; } = new(
                true,
                "FullHD",
                "Default",
                "60",
                "48000",
                "4",
                "32"
            );

        /// /////////////////////////////////////////////////////////////////////////

        internal static Preferences updPref { get; set; } = new(
                true,
                false,
                true,
                true,
                false,
                false,
                15,
                dirLogs,
                true,
                true
                );

        internal static Preferences updatedPreferences { get; set; } = new(
                true,
                false,
                true,
                true,
                false,
                false,
                10,
                url,
                true,
                true
                );

        internal static ProjectRequest project { get; set; } = new(
                urlSaveProject
                );

        internal static ScheduleRequest scheduleAllChannels { get; set; } = new(
                true,
                DateTime.Now.AddMinutes(5).ToString("HH:mm"),
                DateTime.Now.AddMinutes(10).ToString("HH:mm"),
                "All channels"
                );

        internal static ScheduleRequest scheduleInSyncOnly { get; set; } = new(
                true,
                DateTime.Now.AddMinutes(5).ToString("HH:mm"),
                DateTime.Now.AddMinutes(10).ToString("HH:mm"),
                "In Sync only"
                );

        internal static ScheduleRequest scheduleDefault { get; set; } = new(
                false,
                null,
                null,
                "In Sync only"
                );
   
        /// ////////////////////////////////////// Sources /////////////////////////////////////////////////////
   
        internal static SourceRequest bmd8kProSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmd8kProSource",
                new Device(0, 2, "DeckLink 8K Pro (3)"));

        internal static SourceRequest upd_bmd8kProSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "upd_bmd8kProSource",
                new Device(0, 2, "DeckLink 8K Pro (3)"));

        internal static SourceRequest source { get; set; } = new(
                0.0,
                new Device(2, 3, "Микрофон(2 - HD Pro Webcam C920)"),
                null,
                "HD1080-30p MJPG 1920x1080@30.00p 16:9",
                null,
                0,
                null,
                "webcam_source",
                new Device(0, 4, "HD Pro Webcam C920"));


        internal static SourceRequest logitech_brio_source { get; set; } = new(
                0.0,
                new Device(2, 1, "PC Sounds (Loopback)"),
                null,
                "HD1080-30p MJPG 1920x1080@30.00p 16:9",
                null,
                0,
                null,
                "webcam_source",
                new Device(0, 4, "Logitech BRIO"));

        internal static double[] audioMeters = { 0.0, 0.0 };
        internal static string[] autoVideoFormats = new string[] { "<Auto/Not Specified>", "<None>" };

        //предусловие: завещать в playlist sample на ndi 

        internal static SourceRequest ndi_source { get; set; } = new(
                0.0,
                null,
                null,
                null,
                "DESKTOP - 31I5KD5(MFormats NDI)",
                0,
                null,
                "ndi_source",
                new Device(0, 1, "NDI Receiver"));

        internal static SourceRequest youtubeSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                5,
                "https://www.youtube.com/watch?v=Uv5uS92DUHQ",
                "youtubeSource",
                new Device(18, 0, "Network Stream"));
        
        internal static SourceRequest udpSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                5,
                "udp://239.1.2.3:12345",
                "udpSource",
                new Device(18, 0, "Network Stream"));
        

        internal static SourceRequest upd_ndi_source { get; set; } = new(
                0.0,
                null,
                null,
                null,
                "DESKTOP - 31I5KD5(MFormats NDI)",
                0,
                null,
                "ndi_source",
                new Device(0, 1, "NDI Receiver"));
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////       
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

        internal static PresetRequest aviMpeg1Atsc52a { get; set; } = new(
           "aviMpeg1Atsc52a",
           "Local File Recording",
           "AVI (Audio Video Interleaved)",
           "MPEG-1 Video",
           "ATSC A/52A (AC-3",
           "5M",
           null,
           timecode,
           "00:00:00:00",
           "format='avi' start_timecode='auto' video::codec='mpeg1video' video::b='5M' audio::codec='ac3'"
           );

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

        internal static PresetRequest mkvMpeg4Aac { get; set; } = new(
           "mkvMpeg4Aac",
           "Local File Recording",
           "MKV (Matroska)",
           "MPEG-4 part 2 Video",
           "AAC (Advanced Audio Coding)",
           "5M",
           null,
           timecode,
           "00:00:00:00",
           "format='matroska' start_timecode='auto' video::codec='mpeg4' video::b='5M' audio::codec='aac'"
           );

        //preset для сценария TestRecordingOneSource (webcam + mp4_h265_aac preset)
        internal static PresetRequest mp4_h265_aac { get; set; } = new(
                "mp4_h265_aac",
                "Local File Recording",
                "MP(MPEG-4 Part 14)",
                "AMD AMF H.265 (HEVC) Encoder",
                "AAC (Advanced Audio Coding)",
                "10M",
                null,
                timecode,
                "00:00:00:00",
                "format='mp4' start_timecode='auto' video::codec='hevc_amf' video::b='10M' audio::codec='aac' audio::profile='aac_main'"
                );
      
        /// ///////////////////////////////////////// Destinations ///////////////////////////////////////////////////////////////////
 
        internal static DestinationRequest destination { get; set; } = new(
                "my_destination",
                urlSaveFile,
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
                urlSaveFile,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4_h265_aac",
                "Do nothing",
                null);

        internal static DestinationRequest destAviMpeg1Atsc52a { get; set; } = new(
                 "destAviMpeg1Atsc52",
                 "C:\\Users\\qaServer\\Videos\\DirectTake\\RecordedFiles",
                 "Local File Recording",
                 null,
                 null,
                 "{source_name}-{format}",
                 false,
                 "00:00:00",
                 "aviMpeg1Atsc52a",
                 "Do nothing",
                 null);

        internal static DestinationRequest destMkvMpeg4Aac { get; set; } = new(
                "destMkvMpeg4Aac",
                "C:\\Users\\qaServer\\Videos\\DirectTake\\RecordedFiles",
                "Local File Recording",
                null,
                null,
                "{source_name}-{format}",
                false,
                "00:00:00",
                "mkvMpeg4Aac",
                "Do nothing",
                null);

        internal static DestinationRequest updatedDest { get; set; } = new(
                "my_updated_destination",
                urlSaveFile,
                "Local File Recording",
                null,
                null,
                "{source_name}_{destination_name}",
                false,
                "00:00:00",
                "my_updated_preset",
                "Copy after recording to",
                urlCopyFileTo);
    }
}
