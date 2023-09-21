using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTRest.Models;

namespace DTRest.Tests
{
    internal class Environment
    {
        internal static HttpClient httpClient;

        /////////////////////////////////////////////////// Demostand ///////////////////////////////////////////////////

        internal static string token = "Bearer perm:e1a4aa67-dc28-433a-ad0d-8faf01bb881a";
        internal static string url = @"C:\Users\Demo\Desktop\DT\RecordedFiles";
        internal static string dirFileToPlay = @"C:\Users\Demo\Desktop\DT\TestVideo\PXL.mp4";
        internal static string dirInterlacedFileToPlay = @"C:\Users\Demo\Desktop\DT\TestVideo\MJPEG_Interlace_59.94.avi";
        internal static string urlCopyFileTo = @"C:\Users\Demo\Desktop\DT\RecordedFiles\Copy";
        internal static string urlSaveImage = @"C:\Users\Demo\Desktop\DT\SavedPictures\image.png";
        internal static string urlSaveProject = @"C:\Users\Demo\Desktop\DT\Projects\dtproject.dtproj";
        internal static string urlUDP = "udp://239.1.2.3:12345";
        internal static string urlRTP = "rtp://239.0.0.1:5004";
        internal static string urlHlsYoutube = "https://a.upload.youtube.com/http_upload_hls?cid=4t2j-jg85-t2cx-8ymt-5933&copy=0&file=";
        internal static string streamKeyHlsYoutube = "4t2j-jg85-t2cx-8ymt-5933";
        internal static string urlRtmpYoutube = "rtmp://a.rtmp.youtube.com/live2";
        internal static string streamKeyRtmpYoutube = "1pch-tk45-eavu-z42k-e1f5";
        internal static string dirLogs = @"C:\Users\Demo\Desktop\DT\applogs";
        internal static string ComputerName = "DEMOSTAND";
        internal static string bmd_renderer = "DeckLink 8K Pro";
        internal static string NDIName = "My_NDI_Stream";

        internal static SourceRequest webcamSource { get; set; } = new(
                0.0,
                new Device(2, 1, "PC Sounds (Loopback)"),
                null,
                "HD720-60p MJPG 1280x720@60.00p 16:9",
                null,
                0,
                null,
               "webcamSource",
                new Device(0, 12, "A4 TECH HD PC Camera"));

        internal static NDISourceRequest ndiSource2 { get; set; } = new(
            new Device(0, 5, "NDI Receiver"),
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
            "DEMOSTAND (My_NDI_Stream)",
            "DEMOSTAND (Remote Connection 1)",
            "HUDDLECAMHD (EPTZ, 192.168.10.120)",
            "HUDDLECAMHD (Ref, 192.168.10.120)",
            "NIK (MFormats NDI)",
            "PTZCAMERA (Camera, 192.168.10.102)" };

        internal static SourceRequest bmdSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdSource",
                new Device(0, 2, "DeckLink 8K Pro (3)"));

        ////////////////////////////////////////////////////// Codecs ///////////////////////////////////////////////////////

        internal static string[] localContainers = {
                "MPEG Program Stream",
                "MPEG Transport Stream",
                "MP4 (MPEG-4 Part 14)",
                "MOV (QuickTime File Format)",
                "MOV DNxHD",
                "XDCAM - MPEG IMX (MPEG-4 container)",
                "MXF (Material eXchange Format)",
                "MXF D-10 (Material eXchange Format D-10 Mapping)",
                "ASF (Advanced / Active Streaming Format)",
                "AVI (Audio Video Interleaved)",
                "MKV (Matroska)",
                "RTMP Streaming" };

        internal static string[] networkContainers = {
                "RTMP Streaming",
                "UDP Streaming",
                "SRT - Secure Reliable Transport",
                "RTP",
                "RIST Streaming",
                "RTP (Pro-MPEG)",
                "RTSP Streaming (beta)",
                "IIS Live Smooth Streaming",
                "Apple HTTP Live Streaming",
                "MPEG-DASH Streaming" };

        internal static string[] videoCodecsMpegts = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "No Video" };

        internal static string[] videoCodecsUdp = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "MJPEG (Motion JPEG)",
                "No Video" };

        internal static string[] videoCodecsAsf = {
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "Windows Media Video 8",
                "MPEG-2 Video",
                "MJPEG (Motion JPEG)",
                "DV Video / DVCPRO-HD",
                "MPEG-1 Video",
                "No Video" };

        internal static string[] videoCodecsRtmp = {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "No Video" };

        internal static string[] videoCodecsHls = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "No Video" };

        internal static string[] videoCodecsRtp = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "No Video" };

        internal static string[] videoCodecsMov = {
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "MPEG-2 Video",
                "DV Video / DVCPRO-HD",
                "MJPEG (Motion JPEG)",
                "GoPro CineForm HD",
                "Vidvox Hap",
                "MPEG-1 Video",
                "Windows Media Video 8",
                "Apple ProRes proxy",
                "Apple ProRes 422 (LT)",
                "Apple ProRes 422",
                "Apple ProRes 422 (HQ)",
                "Apple ProRes (iCodec Pro)",
                "QuickTime Animation (RLE) video",
                "DPX (Digital Picture Exchange) image",
                "PNG (Portable Network Graphics) image",
                "Uncompressed 4:2:2 8bit",
                "Uncompressed 4:2:2 10bit",
                "No Video" };

        internal static string[] videoCodecsMp4 = {
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "MPEG-2 Video",
                "MJPEG (Motion JPEG)",
                "MPEG-1 Video",
                "No Video" };

        internal static string[] videoCodecsMxf = {
                "MPEG-2 Video",
                "DV Video / DVCPRO-HD",
                "VC3/DNxHD 1080",
                "VC3/DNxHD 720",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "No Video" };

        internal static string[] videoCodecsAvi = {
                "MPEG-4 part 2 Video",
                "MPEG-2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "Windows Media Video 8",
                "MJPEG (Motion JPEG)",
                "DV Video / DVCPRO-HD",
                "GoPro CineForm HD",
                "Vidvox Hap",
                "MPEG-1 Video",
                "DPX (Digital Picture Exchange) image",
                "PNG (Portable Network Graphics) image",
                "Uncompressed 4:2:2 8bit",
                "Uncompressed 4:2:2 10bit",
                "No Video" };

        internal static string[] videoCodecsMkv = {
                "MPEG-4 part 2 Video",
                "DV Video / DVCPRO-HD",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "Apple ProRes",
                "MJPEG (Motion JPEG)",
                "MPEG-1 Video",
                "MPEG-2 Video",
                "Windows Media Video 8",
                "No Video" };

        internal static string[] videoCodecsSrt = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "No Video" };

        internal static string[] videoCodecsRtpPro = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };

        internal static string[] videoCodecsRtsp = {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "No Video" };

        internal static string[] videoCodecsMovDn = {
                "DNxHD 1080 60p",
                "DNxHD 1080 59p",
                "DNxHD 1080 50p",
                "DNxHD 1080 59i",
                "DNxHD 1080 25p",
                "DNxHD 1080 24p",
                "DNxHD 1080 23p",
                "DNxHD 1080 29p",
                "DNxHD 720 59p",
                "DNxHD 720 50p",
                "DNxHR LB 4K_DCI 60p",
                "DNxHR LB 4K_DCI 59p",
                "DNxHR LB 4K_DCI 50p",
                "DNxHR LB 4K_DCI 30p",
                "DNxHR LB 4K_DCI 29p",
                "DNxHR LB 4K_DCI 25p",
                "DNxHR LB 4K_DCI 24p",
                "DNxHR LB 4K_DCI 23p",
                "DNxHR LB 4K_UHD 60p",
                "DNxHR LB 4K_UHD 59p",
                "DNxHR LB 4K_UHD 50p",
                "DNxHR LB 4K_UHD 30p",
                "DNxHR LB 4K_UHD 29p",
                "DNxHR LB 4K_UHD 25p",
                "DNxHR LB 4K_UHD 24p",
                "DNxHR LB 4K_UHD 23p",
                "DNxHR LB 2K_DCI 60p",
                "DNxHR LB 2K_DCI 59p",
                "DNxHR LB 2K_DCI 50p",
                "DNxHR LB 2K_DCI 30p",
                "DNxHR LB 2K_DCI 29p",
                "DNxHR LB 2K_DCI 25p",
                "DNxHR LB 2K_DCI 24p",
                "DNxHR LB 2K_DCI 23p",
                "DNxHR SQ 4K_DCI 60p",
                "DNxHR SQ 4K_DCI 59p",
                "DNxHR SQ 4K_DCI 50p",
                "DNxHR SQ 4K_DCI 30p",
                "DNxHR SQ 4K_DCI 29p",
                "DNxHR SQ 4K_DCI 25p",
                "DNxHR SQ 4K_DCI 24p",
                "DNxHR SQ 4K_DCI 23p",
                "DNxHR SQ 4K_UHD 60p",
                "DNxHR SQ 4K_UHD 59p",
                "DNxHR SQ 4K_UHD 50p",
                "DNxHR SQ 4K_UHD 30p",
                "DNxHR SQ 4K_UHD 29p",
                "DNxHR SQ 4K_UHD 25p",
                "DNxHR SQ 4K_UHD 24p",
                "DNxHR SQ 4K_UHD 23p",
                "DNxHR SQ 2K_DCI 60p",
                "DNxHR SQ 2K_DCI 59p",
                "DNxHR SQ 2K_DCI 50p",
                "DNxHR SQ 2K_DCI 30p",
                "DNxHR SQ 2K_DCI 29p",
                "DNxHR SQ 2K_DCI 25p",
                "DNxHR SQ 2K_DCI 24p",
                "DNxHR SQ 2K_DCI 23p",
                "DNxHR HQ 4K_DCI 60p",
                "DNxHR HQ 4K_DCI 59p",
                "DNxHR HQ 4K_DCI 50p",
                "DNxHR HQ 4K_DCI 30p",
                "DNxHR HQ 4K_DCI 29p",
                "DNxHR HQ 4K_DCI 25p",
                "DNxHR HQ 4K_DCI 24p",
                "DNxHR HQ 4K_DCI 23p",
                "DNxHR HQ 4K_UHD 60p",
                "DNxHR HQ 4K_UHD 59p",
                "DNxHR HQ 4K_UHD 50p",
                "DNxHR HQ 4K_UHD 30p",
                "DNxHR HQ 4K_UHD 29p",
                "DNxHR HQ 4K_UHD 25p",
                "DNxHR HQ 4K_UHD 24p",
                "DNxHR HQ 4K_UHD 23p",
                "DNxHR HQ 2K_DCI 60p",
                "DNxHR HQ 2K_DCI 59p",
                "DNxHR HQ 2K_DCI 50p",
                "DNxHR HQ 2K_DCI 30p",
                "DNxHR HQ 2K_DCI 29p",
                "DNxHR HQ 2K_DCI 25p",
                "DNxHR HQ 2K_DCI 24p",
                "DNxHR HQ 2K_DCI 23p",
                "No Video" };

        internal static string[] videoCodecsXdcam = {
                "MPEG-2 Video 30Mbps",
                "MPEG-2 Video 40Mbps",
                "MPEG-2 Video 50Mbps",
                "No Video" };

        internal static string[] videoCodecsMxfD10 = {
                "MPEG-2 Video 30Mbps",
                "MPEG-2 Video 40Mbps",
                "MPEG-2 Video 50Mbps" };

        internal static string[] videoCodecsMpegps = {
                "MPEG-1 Video",
                "MPEG-2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "MPEG-4 part 2 Video",
                "No Video" };

        internal static string[] videoCodecsLiveSmooth = {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };

        internal static string[] videoCodecsMpegDash = {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder" };

        internal static string[] audioCodecsMpegts = {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsUdp = {
                "MP3 Lame (MPEG audio layer 3)",
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsAsf = {
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "AAC (Advanced Audio Coding)",
                "ATSC A/52A (AC-3)",
                "(Uncompressed) PCM 32-bit floating point little-endian",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "ADPCM Microsoft",
                "Ogg Vorbis",
                "No Audio" };

        internal static string[] audioCodecsRtmp = {
                "MP3 Lame (MPEG audio layer 3)",
                "PCM signed 16-bit little-endian",
                "AAC (Advanced Audio Coding)",
                "No Audio" };

        internal static string[] audioCodecsHls = {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsRtp = {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsMov = {
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52 E-AC-3",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "(Uncompressed) PCM 32-bit floating point little-endian",
                "ALAC (Apple Lossless Audio Codec)",
                "ADPCM IMA QuickTime",
                "ATSC A/52A (AC-3) Fixed",
                "Ogg Vorbis",
                "ADPCM Microsoft",
                "No Audio" };

        internal static string[] audioCodecsMp4 = {
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "Ogg Vorbis",
                "No Audio" };

        internal static string[] audioCodecsMxf = {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };

        internal static string[] audioCodecsAvi = {
                "AAC (Advanced Audio Coding)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "MP2 (MPEG audio layer 2)",
                "(Uncompressed) PCM 32-bit floating point little-endian",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "ADPCM Microsoft",
                "MP3 Lame (MPEG audio layer 3)",
                "Ogg Vorbis",
                "No Audio" };

        internal static string[] audioCodecsMkv = {
                "AAC (Advanced Audio Coding)",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "ALAC (Apple Lossless Audio Codec)",
                "No Audio" };

        internal static string[] audioCodecsSrt = {
                "MP3 Lame (MPEG audio layer 3)",
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsRtpPro = {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsRtsp = {
                "AAC (Advanced Audio Coding)",
                "No Audio" };

        internal static string[] audioCodecsMovDn = {
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52 E-AC-3",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "(Uncompressed) PCM 32-bit floating point little-endian",
                "ALAC (Apple Lossless Audio Codec)",
                "ADPCM IMA QuickTime",
                "ATSC A/52A (AC-3) Fixed",
                "Ogg Vorbis",
                "ADPCM Microsoft",
                "No Audio" };

        internal static string[] audioCodecsXdcam = {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };

        internal static string[] audioCodecsMxfD10 = {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };

        internal static string[] audioCodecsMpegps = {
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsLiveSmooth = {
                "AAC (Advanced Audio Coding)" };

        internal static string[] audioCodecsMpegDash = {
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)" };

        //////////////////////////////////////////          QAServer      /////////////////////////////////////
        /*
        internal static string token = "Bearer perm:411b1b7d-2971-42a9-9a0f-9a4503cbe6a9";
        internal static string url = @"D:\DT\RecordedFiles";
        internal static string dirFileToPlay = @"C:\Users\qaServer\Videos\Captures\PXL.mp4";
        internal static string dirInterlacedFileToPlay = @"C:\Users\qaServer\Videos\Captures\MJPEG_Interlace_59.94.avi";
        internal static string urlCopyFileTo = @"C:\Users\qaServer\Videos\DirectTake\Copy";
        internal static string urlSaveImage = @"C:\Users\qaServer\Videos\DirectTake\SavedPictures\image.png";
        internal static string urlSaveProject = @"C:\Users\qaServer\Desktop\DirectTake\Projects\dtproject.dtproj";
        internal static string urlUDP = "udp://239.1.2.3:12345";
        internal static string urlRTP = "rtp://239.0.0.1:5004";
        internal static string urlHlsYoutube = "https://a.upload.youtube.com/http_upload_hls?cid=4t2j-jg85-t2cx-8ymt-5933&copy=0&file=";
        internal static string streamKeyHlsYoutube = "4t2j-jg85-t2cx-8ymt-5933";
        internal static string urlRtmpYoutube = "rtmp://a.rtmp.youtube.com/live2"; 
        internal static string streamKeyRtmpYoutube = "1pch-tk45-eavu-z42k-e1f5"; 
        internal static string dirLogs = @"C:\Users\qaServer\Desktop\DirectTake\Logs";
        internal static string ComputerName = "MAHOVIK";
        internal static string bmd_renderer = "DeckLink 8K Pro";
        internal static string NDIName = "My_NDI_Stream";

        internal static SourceRequest webcamSource { get; set; } = new(
                0.0,
                new Device(2, 1, "PC Sounds (Loopback)"),
                null,
                "HD720-60p MJPG 1280x720@60.00p 16:9",
                null,
                0,
                null,
                "webcamSource",
                new Device(0, 8, "Logitech BRIO"));

        internal static SourceRequest bmdSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdSource",
                new Device(0, 2, "DeckLink 8K Pro (3)"));

        internal static NDISourceRequest ndiSource2 { get; set; } = new(
            new Device(0, 5, "NDI Receiver"),
            "ndi_source2",
            "",
            audioMeters,
            null,
            5,
            "MAHOVIK (My_NDI_Stream)",
            autoVideoFormats,
            null,
            null,
            null,
            0.0,
            0.0,
            ndiVideoLines);

        internal static string[] ndiVideoLines = new string[]
        {
            "DEMOSTAND (MFormats NDI)",
            "HUDDLECAMHD (EPTZ, 192.168.10.120)",
            "HUDDLECAMHD (Ref, 192.168.10.120)",
            "MAHOVIK (My_NDI_Stream)",
            "NIK (MFormats NDI)",
            "PTZCAMERA (Camera, 192.168.10.102)"
        };
        */
        //////////////////////////////////////////          ROG STRIX      /////////////////////////////////////
        /*
        internal static string token = "Bearer perm:edb98000-3f93-4a24-b983-1b84f530fea1";
        internal static string url = @"C:\Users\makho\Videos\DirectTake";
        internal static string dirFileToPlay = @"C:\Users\makho\Videos\DirectTake\TestVideos\PXL.mp4";
        internal static string dirInterlacedFileToPlay = @"C:\Users\makho\Videos\DirectTake\TestVideos\MJPEG_Interlace_59.94.avi";
        internal static string urlCopyFileTo = @"C:\Users\makho\Videos\DirectTake_copy_folder";
        internal static string urlSaveImage = @"C:\Users\makho\Videos\DirectTake\SavedPictures\image.png";
        internal static string urlSaveProject = @"C:\Users\makho\Desktop\Direct Take\Projects\dtproject.dtproj";
        internal static string dirLogs = @"C:\Users\makho\AppData\Roaming\DT_logs";
        internal static string ComputerName = "DESKTOP-31I5KD5";
        internal static string urlUDP = "udp://239.1.2.3:12345";
        internal static string urlRTP = "rtp://239.0.0.1:5004";
        internal static string urlHlsYoutube = "https://a.upload.youtube.com/http_upload_hls?cid=4t2j-jg85-t2cx-8ymt-5933&copy=0&file=";
        internal static string streamKeyHlsYoutube = "4t2j-jg85-t2cx-8ymt-5933";
        internal static string urlRtmpYoutube = "rtmp://a.rtmp.youtube.com/live2";
        internal static string streamKeyRtmpYoutube = "1pch-tk45-eavu-z42k-e1f5";
        internal static string NDIName = "My_NDI_Stream";
        internal static string bmd_renderer = "DeckLink 8K Pro";

        internal static SourceRequest webcamSource { get; set; } = new(
                0.0,
                new Device(2, 4, "Микрофон(2 - HD Pro Webcam C920)"),
                null,
                "HD1080-30p MJPG 1920x1080@30.00p 16:9",
                null,
                0,
                null,
               "webcamSource",
                new Device(0, 4, "HD Pro Webcam C920"));

        internal static NDISourceRequest ndiSource2 { get; set; } = new(
            new Device(0, 1, "NDI Receiver"),
            "ndi_source2",
            "",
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

        internal static SourceRequest bmdSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdSource",
                new Device(0, 2, "DeckLink 8K Pro (3)"));
        */


        //////////////////////////////////////////          URLS and directories for Edik Machine      /////////////////////////////////////
        /*
        internal static string token = "Bearer perm:4cee1ead-a3f0-4952-957c-4f5daa729bea";
        internal static string urlSaveImage = "D:\\DirectTake\\SavedPictures\\image.png";
        internal static string urlCopyFileTo = "D:\\DirectTake\\Copy";
        internal static string url = "D:\\DirectTake";
        internal static string urlSaveProject = "D:\\DirectTake\\Projects\\dtproject.dtproj";
        internal static string urlUDP = "udp://192.168.10.107:5000";
        internal static string urlRTP = "rtp://239.0.0.1:5004";
        internal static string urlHlsYoutube = "https://a.upload.youtube.com/http_upload_hls?cid=x4d1-pfr3-bvx2-pfx2-42wm&copy=0&file=";
        internal static string streamKeyHlsYoutube = "x4d1-pfr3-bvx2-pfx2-42wm";
        internal static string urlRtmpYoutube = "rtmp://a.rtmp.youtube.com/live2";
        internal static string streamKeyRtmpYoutube = "6cac-8trg-4qfh-0g9r-0mmc";
        internal static string dirLogs = "D:\\DirectTake\\DT_logs";
        internal static string ComputerName = "NIK";
        internal static string dirFileToPlay = @"D:\Test_video\!LG Jazz 1080-30p.mp4";
        internal static string dirInterlacedFileToPlay = @"D:\Test_video\LGjazz_interlaced.mp4";
        internal static string bmd_renderer = "DeckLink Quad 2";
        internal static string NDIName = "My_NDI_Stream";

        internal static SourceRequest webcamSource { get; set; } = new(
                0.0,
                new Device(2, 2, "Микрофон (Logi C270 HD WebCam)"),
                null,
                "HD1080-30p MJPG 1920x1080@30.00p 16:9",
                null,
                0,
                null,
                "webcam_source_1",
                new Device(0, 8, "Logi C270 HD WebCam"));
        
        internal static SourceRequest bmdSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdSource",
                new Device(0, 2, "DeckLink Quad 2 (3)"));

        internal static NDISourceRequest ndiSource2 { get; set; } = new(
           new Device(0, 5, "NDI Receiver"),
           "ndi_source2",
           "1080i29 • ",
           audioMeters,
           null,
           5,
           "NIK (MFormats NDI)",
           autoVideoFormats,
           null,
           null,
           null,
           0.0,
           0.0,
           ndiVideoLines);

        ////////////////////////////////////////////////////// Codecs ///////////////////////////////////////////////////////

        internal static string[] localContainers = {
                "MPEG Program Stream",
                "MPEG Transport Stream",
                "MP4 (MPEG-4 Part 14)",
                "MOV (QuickTime File Format)",
                "MOV DNxHD",
                "XDCAM - MPEG IMX (MPEG-4 container)",
                "MXF (Material eXchange Format)",
                "MXF D-10 (Material eXchange Format D-10 Mapping)",
                "ASF (Advanced / Active Streaming Format)",
                "AVI (Audio Video Interleaved)",
                "MKV (Matroska)" };

        internal static string[] networkContainers = {
                "RTMP Streaming",
                "UDP Streaming",
                "SRT - Secure Reliable Transport",
                "RTP",
                "RTP (Pro-MPEG)",
                "RTSP Streaming (beta)",
                "IIS Live Smooth Streaming",
                "Apple HTTP Live Streaming",
                "MPEG-DASH Streaming" };

        internal static string[] videoCodecsMpegts = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };

        internal static string[] videoCodecsUdp = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "MJPEG (Motion JPEG)",
                "No Video" };

        internal static string[] videoCodecsAsf = {
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "Windows Media Video 8",
                "MPEG-2 Video",
                "MJPEG (Motion JPEG)",
                "DV Video / DVCPRO-HD",
                "MPEG-1 Video",
                "No Video" };

        internal static string[] videoCodecsRtmp = {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "No Video" };

        internal static string[] videoCodecsHls = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };

        internal static string[] videoCodecsRtp = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };

        internal static string[] videoCodecsMov = {
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "MPEG-2 Video",
                "DV Video / DVCPRO-HD",
                "MJPEG (Motion JPEG)",
                "GoPro CineForm HD",
                "Vidvox Hap",
                "MPEG-1 Video",
                "Windows Media Video 8",
                "Apple ProRes proxy",
                "Apple ProRes 422 (LT)",
                "Apple ProRes 422",
                "Apple ProRes 422 (HQ)",
                "Apple ProRes (iCodec Pro)",
                "QuickTime Animation (RLE) video",
                "DPX (Digital Picture Exchange) image",
                "PNG (Portable Network Graphics) image",
                "Uncompressed 4:2:2 8bit",
                "Uncompressed 4:2:2 10bit",
                "No Video" };

        internal static string[] videoCodecsMp4 = {
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "MPEG-2 Video",
                "MJPEG (Motion JPEG)",
                "MPEG-1 Video",
                "No Video" };

        internal static string[] videoCodecsMxf = {
                "MPEG-2 Video",
                "DV Video / DVCPRO-HD",
                "VC3/DNxHD 1080",
                "VC3/DNxHD 720",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "No Video" };

        internal static string[] videoCodecsAvi = {
                "MPEG-4 part 2 Video",
                "MPEG-2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "Windows Media Video 8",
                "MJPEG (Motion JPEG)",
                "DV Video / DVCPRO-HD",
                "GoPro CineForm HD",
                "Vidvox Hap",
                "MPEG-1 Video",
                "DPX (Digital Picture Exchange) image",
                "PNG (Portable Network Graphics) image",
                "Uncompressed 4:2:2 8bit",
                "Uncompressed 4:2:2 10bit",
                "No Video" };

        internal static string[] videoCodecsMkv = {
                "MPEG-4 part 2 Video",
                "DV Video / DVCPRO-HD",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "Apple ProRes",
                "MJPEG (Motion JPEG)",
                "MPEG-1 Video",
                "MPEG-2 Video",
                "Windows Media Video 8",
                "No Video" };

        internal static string[] videoCodecsSrt = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };

        internal static string[] videoCodecsRtpPro = {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };

        internal static string[] videoCodecsRtsp = {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "No Video" };

        internal static string[] videoCodecsMovDn = {
                "DNxHD 1080 60p",
                "DNxHD 1080 59p",
                "DNxHD 1080 50p",
                "DNxHD 1080 59i",
                "DNxHD 1080 25p",
                "DNxHD 1080 24p",
                "DNxHD 1080 23p",
                "DNxHD 1080 29p",
                "DNxHD 720 59p",
                "DNxHD 720 50p",
                "DNxHR LB 4K_DCI 60p",
                "DNxHR LB 4K_DCI 59p",
                "DNxHR LB 4K_DCI 50p",
                "DNxHR LB 4K_DCI 30p",
                "DNxHR LB 4K_DCI 29p",
                "DNxHR LB 4K_DCI 25p",
                "DNxHR LB 4K_DCI 24p",
                "DNxHR LB 4K_DCI 23p",
                "DNxHR LB 4K_UHD 60p",
                "DNxHR LB 4K_UHD 59p",
                "DNxHR LB 4K_UHD 50p",
                "DNxHR LB 4K_UHD 30p",
                "DNxHR LB 4K_UHD 29p",
                "DNxHR LB 4K_UHD 25p",
                "DNxHR LB 4K_UHD 24p",
                "DNxHR LB 4K_UHD 23p",
                "DNxHR LB 2K_DCI 60p",
                "DNxHR LB 2K_DCI 59p",
                "DNxHR LB 2K_DCI 50p",
                "DNxHR LB 2K_DCI 30p",
                "DNxHR LB 2K_DCI 29p",
                "DNxHR LB 2K_DCI 25p",
                "DNxHR LB 2K_DCI 24p",
                "DNxHR LB 2K_DCI 23p",
                "DNxHR SQ 4K_DCI 60p",
                "DNxHR SQ 4K_DCI 59p",
                "DNxHR SQ 4K_DCI 50p",
                "DNxHR SQ 4K_DCI 30p",
                "DNxHR SQ 4K_DCI 29p",
                "DNxHR SQ 4K_DCI 25p",
                "DNxHR SQ 4K_DCI 24p",
                "DNxHR SQ 4K_DCI 23p",
                "DNxHR SQ 4K_UHD 60p",
                "DNxHR SQ 4K_UHD 59p",
                "DNxHR SQ 4K_UHD 50p",
                "DNxHR SQ 4K_UHD 30p",
                "DNxHR SQ 4K_UHD 29p",
                "DNxHR SQ 4K_UHD 25p",
                "DNxHR SQ 4K_UHD 24p",
                "DNxHR SQ 4K_UHD 23p",
                "DNxHR SQ 2K_DCI 60p",
                "DNxHR SQ 2K_DCI 59p",
                "DNxHR SQ 2K_DCI 50p",
                "DNxHR SQ 2K_DCI 30p",
                "DNxHR SQ 2K_DCI 29p",
                "DNxHR SQ 2K_DCI 25p",
                "DNxHR SQ 2K_DCI 24p",
                "DNxHR SQ 2K_DCI 23p",
                "DNxHR HQ 4K_DCI 60p",
                "DNxHR HQ 4K_DCI 59p",
                "DNxHR HQ 4K_DCI 50p",
                "DNxHR HQ 4K_DCI 30p",
                "DNxHR HQ 4K_DCI 29p",
                "DNxHR HQ 4K_DCI 25p",
                "DNxHR HQ 4K_DCI 24p",
                "DNxHR HQ 4K_DCI 23p",
                "DNxHR HQ 4K_UHD 60p",
                "DNxHR HQ 4K_UHD 59p",
                "DNxHR HQ 4K_UHD 50p",
                "DNxHR HQ 4K_UHD 30p",
                "DNxHR HQ 4K_UHD 29p",
                "DNxHR HQ 4K_UHD 25p",
                "DNxHR HQ 4K_UHD 24p",
                "DNxHR HQ 4K_UHD 23p",
                "DNxHR HQ 2K_DCI 60p",
                "DNxHR HQ 2K_DCI 59p",
                "DNxHR HQ 2K_DCI 50p",
                "DNxHR HQ 2K_DCI 30p",
                "DNxHR HQ 2K_DCI 29p",
                "DNxHR HQ 2K_DCI 25p",
                "DNxHR HQ 2K_DCI 24p",
                "DNxHR HQ 2K_DCI 23p",
                "No Video" };

        internal static string[] videoCodecsXdcam = {
                "MPEG-2 Video 30Mbps",
                "MPEG-2 Video 40Mbps",
                "MPEG-2 Video 50Mbps",
                "No Video" };

        internal static string[] videoCodecsMxfD10 = {
                "MPEG-2 Video 30Mbps",
                "MPEG-2 Video 40Mbps",
                "MPEG-2 Video 50Mbps" };

        internal static string[] videoCodecsMpegps = {
                "MPEG-1 Video",
                "MPEG-2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "MPEG-4 part 2 Video",
                "No Video" };

        internal static string[] videoCodecsLiveSmooth = {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };

        internal static string[] videoCodecsMpegDash = {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "Intel QuickSync HW H.264 Encoder",
                "Intel QuickSync HEVC Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder" };

        internal static string[] audioCodecsMpegts = {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsUdp = {
                "MP3 Lame (MPEG audio layer 3)",
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsAsf = {
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "AAC (Advanced Audio Coding)",
                "ATSC A/52A (AC-3)",
                "(Uncompressed) PCM 32-bit floating point little-endian",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "ADPCM Microsoft",
                "Ogg Vorbis",
                "No Audio" };

        internal static string[] audioCodecsRtmp = {
                "MP3 Lame (MPEG audio layer 3)",
                "PCM signed 16-bit little-endian",
                "AAC (Advanced Audio Coding)",
                "No Audio" };

        internal static string[] audioCodecsHls = {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsRtp = {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsMov = {
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52 E-AC-3",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "(Uncompressed) PCM 32-bit floating point little-endian",
                "ALAC (Apple Lossless Audio Codec)",
                "ADPCM IMA QuickTime",
                "ATSC A/52A (AC-3) Fixed",
                "Ogg Vorbis",
                "ADPCM Microsoft",
                "No Audio" };

        internal static string[] audioCodecsMp4 = {
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "Ogg Vorbis",
                "No Audio" };

        internal static string[] audioCodecsMxf = {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };

        internal static string[] audioCodecsAvi = {
                "AAC (Advanced Audio Coding)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "MP2 (MPEG audio layer 2)",
                "(Uncompressed) PCM 32-bit floating point little-endian",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "ADPCM Microsoft",
                "MP3 Lame (MPEG audio layer 3)",
                "Ogg Vorbis",
                "No Audio" };

        internal static string[] audioCodecsMkv = {
                "AAC (Advanced Audio Coding)",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "ALAC (Apple Lossless Audio Codec)",
                "No Audio" };

        internal static string[] audioCodecsSrt = {
                "MP3 Lame (MPEG audio layer 3)",
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsRtpPro = {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsRtsp = {
                "AAC (Advanced Audio Coding)",
                "No Audio" };

        internal static string[] audioCodecsMovDn = {
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52 E-AC-3",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "(Uncompressed) PCM 32-bit floating point little-endian",
                "ALAC (Apple Lossless Audio Codec)",
                "ADPCM IMA QuickTime",
                "ATSC A/52A (AC-3) Fixed",
                "Ogg Vorbis",
                "ADPCM Microsoft",
                "No Audio" };

        internal static string[] audioCodecsXdcam = {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };

        internal static string[] audioCodecsMxfD10 = {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };

        internal static string[] audioCodecsMpegps = {
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };

        internal static string[] audioCodecsLiveSmooth = {
                "AAC (Advanced Audio Coding)" };

        internal static string[] audioCodecsMpegDash = {
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)" };

        */
        /////////////////////////////////////////////////// Sources ////////////////////////////////////////////////////////////////

        internal static SourceRequest mplink_source { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "mplink_source",
                new Device(18, 0, "mp://mplaylist"));

        internal static SourceRequest appstate { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "appstate",
                new Device(18, 0, "mp://appstate"));

        internal static SourceRequest startnewproject { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "startnewproject",
                new Device(18, 0, "mp://startnewproject"));

        internal static SourceRequest saveproject { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "saveproject",
                new Device(18, 0, "mp://saveproject"));

        internal static SourceRequest loadproject { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "loadproject",
                new Device(18, 0, "mp://loadproject"));

        internal static SourceRequest getpreview { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "getpreview",
                new Device(18, 0, "mp://getpreview"));

        internal static SourceRequest setgridsizeonecell { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "setgridsizeonecell",
                new Device(18, 0, "mp://setgridsizeonecell"));

        internal static SourceRequest setgridsizeninecells { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "setgridsizeninecells",
                new Device(18, 0, "mp://setgridsizeninecells"));

        internal static SourceRequest setgridsizesixteencells { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "setgridsizesixteencells",
                new Device(18, 0, "mp://setgridsizesixteencells"));

        internal static SourceRequest setsourceforchannel { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "setsourceforchannel",
                new Device(18, 0, "mp://setsourceforchannel"));

        internal static SourceRequest removesourcefromchannel { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "removesourcefromchannel",
                new Device(18, 0, "mp://removesourcefromchannel"));

        internal static SourceRequest enableinsyncforchannel { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "enableinsyncforchannel",
                new Device(18, 0, "mp://enableinsyncforchannel"));

        internal static SourceRequest disableinsyncforchannel { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "disableinsyncforchannel",
                new Device(18, 0, "mp://disableinsyncforchannel"));

        internal static SourceRequest startrecordingforchannel { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "startrecordingforchannel",
                new Device(18, 0, "mp://startrecordingforchannel"));

        internal static SourceRequest pauserecordingforchannel { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "pauserecordingforchannel",
                new Device(18, 0, "mp://pauserecordingforchannel"));

        internal static SourceRequest stoprecordingforchannel { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "stoprecordingforchannel",
                new Device(18, 0, "mp://stoprecordingforchannel"));

        internal static SourceRequest startsynchronousrecording { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "startsynchronousrecording",
                new Device(18, 0, "mp://startsynchronousrecording"));

        internal static SourceRequest pausesynchronousrecording { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "pausesynchronousrecording",
                new Device(18, 0, "mp://pausesynchronousrecording"));

        internal static SourceRequest stopsynchronousrecording { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "stopsynchronousrecording",
                new Device(18, 0, "mp://stopsynchronousrecording"));

        internal static SourceRequest getchannels { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "getchannels",
                new Device(18, 0, "mp://getchannels"));

        internal static SourceRequest getchannel { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "getchannel",
                new Device(18, 0, "mp://getchannel"));

        internal static SourceRequest mpsourcerecording { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "mpsourcerecording",
                new Device(18, 0, "mp://mpsourcerecording"));

        internal static SourceRequest scheduleinsynconlyrecording { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "scheduleinsynconlyrecording",
                new Device(18, 0, "mp://scheduleinsynconlyrecording"));

        internal static SourceRequest bmdrecconvfield1first { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvfield1first",
                new Device(18, 0, "mp://bmdrecconvfield1first"));

        internal static SourceRequest bmdrecconvfield2first { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvfield2first",
                new Device(18, 0, "mp://bmdrecconvfield2first"));

        internal static SourceRequest bmdrecconvprogressive { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvprogressive",
                new Device(18, 0, "mp://bmdrecconvprogressive"));

        internal static SourceRequest bmdrecconvinverse { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvinverse",
                new Device(18, 0, "mp://bmdrecconvinverse"));

        internal static SourceRequest bmdrecconvonefield { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvonefield",
                new Device(18, 0, "mp://bmdrecconvonefield"));

        internal static SourceRequest bmdrecconvdeinterlacef1 { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvdeinterlacef1",
                new Device(18, 0, "mp://bmdrecconvdeinterlacef1"));

        internal static SourceRequest bmdrecconvdeinterlacef2 { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvdeinterlacef2",
                new Device(18, 0, "mp://bmdrecconvdeinterlacef2"));

        internal static SourceRequest rtpstreaming { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "rtpstreaming",
                new Device(18, 0, "mp://rtpstreaming"));

        internal static SourceRequest recmanualtimecode { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "recmanualtimecode",
                new Device(18, 0, "mp://recmanualtimecode"));

        internal static SourceRequest recdisabletimecode { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "recdisabletimecode",
                new Device(18, 0, "mp://recdisabletimecode"));

        internal static SourceRequest rectimecodeusesystemtime { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "rectimecodeusesystemtime",
                new Device(18, 0, "mp://rectimecodeusesystemtime"));

        internal static SourceRequest udpstreaming { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "udpstreaming",
                new Device(18, 0, "mp://udpstreaming"));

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


        /////////////////////////////////////////////////// Presets ////////////////////////////////////////////////////////////////

        // mp4_h265_aac для машины с AMD
        /*internal static PresetRequest mp4H265Aac { get; set; } = new(
                "mp4H265Aac",
                "Local File Recording",
                "MP4 (MPEG-4 Part 14)",
                "AMD AMF H.265 (HEVC) Encoder",
                "AAC (Advanced Audio Coding)",
                "10M",
                null,
                timecode,
                "00:00:00:00",
                "format='mp4' start_timecode='auto' video::codec='hevc_amf' video::b='10M' audio::codec='aac' audio::profile='aac_main'"
                ); */

        // mp4_h265_aac для машины с nvidia
        internal static PresetRequest mp4H265Aac { get; set; } = new(
                "mp4H265Aac",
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

        internal static PresetRequest mp4MjpegMp3lame { get; set; } = new(
                "mp4MjpegMp3lame",
                "Local File Recording",
                "MP4 (MPEG-4 Part 14)",
                "MJPEG (Motion JPEG",
                "MP3 Lame (MPEG audio layer 3)",
                "10M",
                null,
                timecode,
                "00:00:00:00",
                "format='mp4' start_timecode='auto' video::codec='mjpeg' video::b='10M' audio::codec='libmp3lame'"
            );

        internal static PresetRequest mp4mpeg2mp2 { get; set; } = new(
                "mp4mpeg2mp2",
                "Local File Recording",
                "MP4 (MPEG-4 Part 14)",
                "MPEG-2 Video",
                "MP2 (MPEG audio layer 2)",
                "5M",
                null,
                timecode,
                "00:00:00:00",
                "format='mp4' start_timecode='auto' video::codec='mpeg2video' video::b='5M' audio::codec='mp2'"
            );

        internal static PresetRequest mxfMpeg2PCM16 { get; set; } = new(
                "mxfMpeg2PCM16",
                "Local File Recording",
                "MXF (Material eXchange Format)",
                "MPEG-2 Video",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "15M",
                "30",
                timecode,
                "00:00:00:00",
                "format='mxf' start_timecode='auto' video::codec='mpeg2video' video::b='15M' video::threads='4' video::g='30' audio::codec='pcm_s16le' audio::ar='48000'"
                );

        internal static PresetRequest mpegtsMpeg2Mp2 { get; set; } = new(
                "mpegtsMpeg2Mp2",
                "Local File Recording",
                "MPEG Transport Stream",
                "MPEG-2 Video",
                "MP2 (MPEG audio layer 2)",
                "10M",
                null,
                timecode,
                "00:00:00:00",
                "format='mpegts' start_timecode='auto' video::codec='mpeg2video' video::b='10M' audio::codec='mp2'"
                );

        internal static PresetRequest mpegpsMpeg2Ac3fixed { get; set; } = new(
                "mpegpsMpeg2Ac3fixed",
                "Local File Recording",
                "MPEG Program Stream",
                "MPEG-2 Video",
                "ATSC A/52A (AC-3) Fixed",
                "10M",
                null,
                timecode,
                "00:00:00:00",
                "format='mpeg' start_timecode='auto' video::codec='mpeg2video' video::b='10M' audio::codec='ac3_fixed' audio::profile='dts'"
                );

        internal static PresetRequest movRawvideoPcm32 { get; set; } = new(
                "my_preset",
                "Local File Recording",
                "MOV (QuickTime File Format)",
                "Uncompressed 4:2:2 8bit",
                "(Uncompressed) PCM signed 32-bit little-endian",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format = 'mov' start_timecode = 'auto' video::codec = 'rawvideo' video::tag = '2yuv' audio::codec = 'pcm_s32le'"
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


        internal static PresetRequest aviMpeg1Atsc52a { get; set; } = new(
           "aviMpeg1Atsc52a",
           "Local File Recording",
           "AVI (Audio Video Interleaved)",
           "MPEG-1 Video",
           "ATSC A/52A (AC-3)",
           "5M",
           null,
           timecode,
           "00:00:00:00",
           "format='avi' start_timecode='auto' video::codec='mpeg1video' video::b='5M' audio::codec='ac3'"
           );

        internal static PresetRequest aviNvidiaHevcAac { get; set; } = new(
           "aviNvidiaHevcAac",
           "Local File Recording",
           "AVI (Audio Video Interleaved)",
           "NVIDIA NVEnc H.265 (HEVC) Encoder",
           "AAC (Advanced Audio Coding)",
           "10M",
           null,
           timecode,
           "00:00:00:00",
           "format='avi' start_timecode='auto' video::codec='n265' video::b='10M' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest aviMjpegOggVorbis { get; set; } = new(
           "aviMjpegOggVorbis",
           "Local File Recording",
           "AVI (Audio Video Interleaved)",
           "MJPEG (Motion JPEG)",
           "Ogg Vorbis",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='avi' start_timecode='auto' video::codec='mjpeg' audio::codec='libvorbis'"
           );

        internal static PresetRequest mp4Mpeg4Aac { get; set; } = new(
            "mp4Mpeg4Aac",
            "Local File Recording",
            "MP4 (MPEG-4 Part 14)",
            "MPEG-4 part 2 Video",
            "AAC (Advanced Audio Coding)",
            "5M",
            null,
            timecode,
           "00:00:00:00",
           "format='mp4' start_timecode='auto' video::codec='mpeg4' video::b='5M' audio::codec='aac' audio::profile='aac_main'"
            );

        internal static PresetRequest mp4Mpeg4mp2 { get; set; } = new(
            "mp4Mpeg4mp2",
            "Local File Recording",
            "MP4 (MPEG-4 Part 14)",
            "MPEG-4 part 2 Video",
            "MP2 (MPEG audio layer 2)",
            "10M",
            null,
            timecode,
           "00:00:00:00",
           "format='mp4' start_timecode='auto' video::codec='mpeg4' video::b='10M' audio::codec='mp2'"
            );

        internal static PresetRequest mkvDvcproAac { get; set; } = new(
           "mkvDvcproAac",
           "Local File Recording",
           "MKV (Matroska)",
           "DV Video / DVCPRO-H",
           "MP2 (MPEG audio layer 2)",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='matroska' start_timecode='auto' video::codec='dvvideo' video::dv_format='dvsd' audio::codec='mp2'"
           );

        internal static PresetRequest mkvQ264swAtsc { get; set; } = new(
           "mkvQ264swAtsc",
           "Local File Recording",
           "MKV (Matroska)",
           "Intel QuickSync SW H.264 Encoder",
           "ATSC A/52A (AC-3) Fixed",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='matroska' start_timecode='auto' video::codec='q264sw' video::qs_impl='MFX_IMPL_SOFTWARE' video::qs_version=' 0.    0' audio::codec='ac3_fixed' audio::profile='dts'"
           );

        internal static PresetRequest mkvQ265hwAac { get; set; } = new(
           "mkvQ265hwAac",
           "Local File Recording",
           "MKV (Matroska)",
           "Intel QuickSync HEVC Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='matroska' start_timecode='auto' video::codec='q265hw' video::qs_impl='MFX_IMPL_HARDWARE(0302)' video::qs_version=' 1.   35' audio::codec='aac'"
           );


        internal static PresetRequest mkvH265Aac { get; set; } = new(
           "mkvH265Aac",
           "Local File Recording",
           "MKV (Matroska)",
           "NVIDIA NVEnc H.265 (HEVC) Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='matroska' start_timecode='auto' video::codec='n265' audio::codec='aac'"
           );

        internal static PresetRequest mkvNvencH264Aac { get; set; } = new(
           "mkvNvencH264Aac",
           "Local File Recording",
           "MKV (Matroska)",
           "NVIDIA NVEnc H.264 Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='matroska' start_timecode='auto' video::codec='n264' audio::codec='aac'"
           );

        internal static PresetRequest mkvCiscoh264Pcms32 { get; set; } = new(
           "mkvCiscoh264Pcms32",
           "Local File Recording",
           "MKV (Matroska)",
           "Cisco OpenH264 Encoder",
           "(Uncompressed) PCM signed 32-bit little-endian",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='matroska' start_timecode='auto' video::codec='libopenh264' audio::codec='pcm_s32le'"
           );

        internal static PresetRequest aviWmvMp2 { get; set; } = new(
           "aviWmvMp2",
           "Local File Recording",
           "AVI (Audio Video Interleaved)",
           "Windows Media Video 8",
           "MP2 (MPEG audio layer 2)",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='avi' start_timecode='auto' video::codec='wmv2' audio::codec='mp2'"
           );

        internal static PresetRequest mxfmpeg2UseEmbeddedTimecode { get; set; } = new(
           "mxfmpeg2UseEmbeddedTimecode",
           "Local File Recording",
           "MXF (Material eXchange Format)",
           "MPEG-2 Video",
           "(Uncompressed) PCM signed 16-bit little-endian",
           "5M",
           null,
           timecode,
           "00:00:00:00",
           "format='mxf' start_timecode='auto' video::codec='mpeg2video' video::b='5M' video::threads='4' audio::codec='pcm_s16le' audio::ar='48000'"
           );

        internal static PresetRequest mp4HevcTimecodeSystemTime { get; set; } = new(
           "mp4HevcTimecodeSystemTime",
           "Local File Recording",
           "MP4 (MPEG-4 Part 14",
           "AMD AMF H.265 (HEVC) Encoder",
           "AAC (Advanced Audio Coding)",
           "15M",
           null,
           timecodeLocalTime,
           "00:00:00:00",
           "format='mp4' start_timecode='local_time' video::codec='hevc_amf' video::b='15M' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest mp4NvidiaHevcTimecodeSystemTime { get; set; } = new(
           "mp4NvidiaHevcTimecodeSystemTime",
           "Local File Recording",
           "MP4 (MPEG-4 Part 14",
           "NVIDIA NVEnc H.265 (HEVC) Encoder",
           "AAC (Advanced Audio Coding)",
           "15M",
           null,
           timecodeLocalTime,
           "00:00:00:00",
           "format='mp4' start_timecode='local_time' video::codec='n265' video::b='15M' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest movMpeg4TimecodeSystemTime { get; set; } = new(
           "movMpeg4TimecodeSystemTime",
           "Local File Recording",
           "MOV (QuickTime File Format)",
           "MPEG-4 part 2 Video",
           "AAC (Advanced Audio Coding)",
           "10M",
           null,
           timecodeLocalTime,
           "00:00:00:00",
           "format='mov' start_timecode='local_time' video::codec='mpeg4' video::b='10M' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest movH264TimecodeManual { get; set; } = new(
           "movH264TimecodeManual",
           "Local File Recording",
           "MOV (QuickTime File Format)",
           "AMD AMF H.264 Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecodeManual,
           "00:00:00:00",
           "format='mov' start_timecode='00:00:00:00' video::codec='h264_amf' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest movMpeg4TimecodeManual { get; set; } = new(
           "movMpeg4TimecodeManual",
           "Local File Recording",
           "MOV (QuickTime File Format)",
           "Cisco OpenH264 Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecodeManual,
           "00:00:00:00",
           "format='mov' start_timecode='auto' video::codec='libopenh264' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest movCiscoTimecodeManual { get; set; } = new(
           "movCiscoTimecodeManual",
           "Local File Recording",
           "MOV (QuickTime File Format)",
           "Cisco OpenH264 Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecodeManual,
           "00:00:00:00",
           "format='mov' start_timecode='00:00:00:00' video::codec='libopenh264' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest mp4AmdH265TimecodeDisable { get; set; } = new(
           "mp4H265TimecodeDisable",
           "Local File Recording",
           "MP4 (MPEG-4 Part 14)",
           "AMD AMF H.265 (HEVC) Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecodeDisabled,
           "00:00:00:00",
           "format='mp4' start_timecode='disabled' video::codec='hevc_amf' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest mp4CiscoTimecodeDisable { get; set; } = new(
           "mp4CiscoTimecodeDisable",
           "Local File Recording",
           "MP4 (MPEG-4 Part 14)",
           "Cisco OpenH264 Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecodeDisabled,
           "00:00:00:00",
           "format='mp4' start_timecode='disabled' video::codec='libopenh264' audio::codec='aac' audio::profile='aac_main'"
           );


        internal static PresetRequest udpHevcAac { get; set; } = new(
                "udpHevcAac",
                "Network Streaming",
                "UDP Streaming",
                "AMD AMF H.265 (HEVC) Encoder",
                "AAC (Advanced Audio Coding)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='mpegts' protocol='udp://' start_timecode='auto' video::codec='hevc_amf' audio::codec='aac' audio::profile='aac_main'"
                );

        internal static PresetRequest udpIntelQuickSyncHevcAac { get; set; } = new(
                "udpIntelQuickSyncHevcAac",
                "Network Streaming",
                "UDP Streaming",
                "Intel QuickSync HEVC Encoder",
                "AAC (Advanced Audio Coding)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='mpegts' protocol='udp://' start_timecode='auto' video::codec='q265hw' video::qs_impl='MFX_IMPL_HARDWARE(0302)' video::qs_version=' 1.   35' audio::codec='aac' audio::profile='aac_main'"
                );

        internal static PresetRequest udpSwh264Aac { get; set; } = new(
                "udpSwh264Aac",
                "Network Streaming",
                "UDP Streaming",
                "Intel QuickSync SW H.264 Encoder",
                "AAC (Advanced Audio Coding)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='mpegts' protocol='udp://' start_timecode='auto' video::codec='q264sw' video::qs_impl='MFX_IMPL_SOFTWARE' video::qs_version=' 0.    0' audio::codec='aac' audio::profile='aac_main'"
                );

        internal static PresetRequest hlsHevcAtsc { get; set; } = new(
                "hlsHevcAtsc",
                "Network Streaming",
                "Apple HTTP Live Streaming",
                "AMD AMF H.265 (HEVC) Encoder",
                "ATSC A/52A (AC-3)",
                "15M",
                null,
                timecode,
                "00:00:00:00",
                "format='hls' start_timecode='auto' video::codec='hevc_amf' video::b='15M' audio::codec='ac3'"
                );

        internal static PresetRequest rtmpH264Mp3 { get; set; } = new(
                "rtmpH264Mp3",
                "Network Streaming",
                "RTMP Streaming",
                "AMD AMF H.264 Encoder",
                "MP3 Lame (MPEG audio layer 3)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='flv' protocol='rtmp://' merge_tracks='true' start_timecode='auto' video::codec='h264_amf' audio::codec='libmp3lame' audio::ar='44100'"
                );

        internal static PresetRequest rtpMp4Mp2 { get; set; } = new(
                "rtpMp4Mp2",
                "Network Streaming",
                "RTP (Pro-MPEG)",
                "MPEG-4 part 2 Video",
                "MP2 (MPEG audio layer 2)",
                "5M",
                null,
                timecode,
                "00:00:00:00",
                "format='rtp_mpegts' start_timecode='auto' video::codec='mpeg4' video::b='5M' audio::codec='mp2'"
                );

        internal static PresetRequest movNvidiaH264TimecodeManual { get; set; } = new(
           "movNvidiaH264TimecodeManual",
           "Local File Recording",
           "MOV (QuickTime File Format)",
           "NVIDIA NVEnc H.264 Encoder",
           "MP3 Lame (MPEG audio layer 3)",
           null,
           null,
           timecodeManual,
           "00:00:00:00",
           "format='mov' start_timecode='00:00:00:00' video::codec='n264' audio::codec='libmp3lame'"
           );

        internal static PresetRequest mp4H265TimecodeDisable { get; set; } = new(
           "mp4H265TimecodeDisable",
           "Local File Recording",
           "MP4 (MPEG-4 Part 14)",
           "AMD AMF H.265 (HEVC) Encoder",
           "AAC (Advanced Audio Coding)",
           null,
           null,
           timecodeDisabled,
           "00:00:00:00",
           "format='mp4' start_timecode='disabled' video::codec='hevc_amf' audio::codec='aac' audio::profile='aac_main'"
           );

        internal static PresetRequest srtMp2 { get; set; } = new(
                "srtMp2",
                "Network Streaming",
                "SRT - Secure Reliable Transport",
                "MPEG-2 Video",
                null,
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='mpegts' protocol='srt://' start_timecode='auto' video::codec='mpeg2video' video::b='5M'"
                );

        internal static PresetRequest rtpProMpegMp2 { get; set; } = new(
                "rtpProMpegMp2",
                "Network Streaming",
                "RTP (Pro-MPEG)",
                "MPEG-2 Video",
                "MP2(MPEG audio layer 2)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='rtp_mpegts' start_timecode='auto' video::codec='mpeg2video' video::b='5M' audio::codec='mp2'"
                );

        internal static PresetRequest rtspMp2Aac { get; set; } = new(
                "rtspMp2Aac",
                "Network Streaming",
                "RTSP Streaming (beta)",
                "MPEG-2 Video",
                "AAC (Advanced Audio Coding)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='rtsp' protocol='rtsp://' start_timecode='auto' video::codec='mpeg2video' video::b='5M' audio::codec='aac' audio::profile='aac_main'"
                );

        internal static PresetRequest movHd1080Aac { get; set; } = new(
                "movHd1080Aac",
                "Local File Recording",
                "MOV DNxHD",
                "DNxHD 1080 60p",
                "AAC (Advanced Audio Coding)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='mov_dnxhd' start_timecode='auto' video::codec='dnxhd' video::size='1920x1080' video::b='440M' video::video_format='HD1080-60p'" +
                " audio::codec='aac' audio::profile='aac_main'"
                );

        internal static PresetRequest xdcamMp2Pcm { get; set; } = new(
                "xdcamMp2Pcm",
                "Local File Recording",
                "XDCAM - MPEG IMX (MPEG-4 container)",
                "MPEG-2 Video 30Mbps",
                "(Uncompressed) PCM signed 16-bit little-endian",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='mov' start_timecode='auto' video::codec='mpeg2video' video::size='720x576' video::r='25' video::pix_fmt='yuv422p'" +
                " video::minrate='30M' video::maxrate='30M' video::b='30M' video::g='1' video::flags='+ildct+low_delay' video::dc='10'" +
                " video::top='1' video::qmin='1' video::qmax='8' video::bufsize='1200000' video::rc_init_occupancy='1200000' video::rc_buf_aggressivity='0.25' audio::codec='pcm_s16le'"
                );

        internal static PresetRequest mxfMp2Pcm { get; set; } = new(
                "mxfMp2Pcm",
                "Local File Recording",
                "MXF D-10 (Material eXchange Format D-10 Mapping)",
                "MPEG-2 Video 30Mbps",
                "(Uncompressed) PCM signed 16-bit little-endian",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='mxf_d10' start_timecode='auto' video::codec='mpeg2video' video::size='720x576' video::r='25' video::pix_fmt='yuv422p' " +
                "video::minrate='30M' video::maxrate='30M' video::b='30M' video::g='1' video::flags='+ildct+low_delay' video::dc='10' video::top='1'" +
                " video::qmin='1' video::qmax='8' video::bufsize='1200000' video::rc_init_occupancy='1200000' video::rc_buf_aggressivity='0.25'" +
                " video::threads='4' audio::codec='pcm_s16le' audio::ar='48000'"
                );

        internal static PresetRequest mpegtsMp1Mp2 { get; set; } = new(
                "mpegtsMp1Mp2",
                "Local File Recording",
                "MPEG Program Stream",
                "MPEG-1 Video",
                "MP2 (MPEG audio layer 2)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='mpeg' start_timecode='auto' video::codec='mpeg1video' video::b='5M' audio::codec='mp2'"
                );

        internal static PresetRequest liveSmoothIisH264Aac { get; set; } = new(
                "liveSmoothIisH264Aac",
                "Network Streaming",
                "IIS Live Smooth Streaming",
                "NVIDIA NVEnc H.264 Encoder",
                "AAC (Advanced Audio Coding)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='ismv' protocol='http://' movflags='isml+frag_keyframe' start_timecode='auto' video::codec='n264' audio::codec='aac'"
                );

        internal static PresetRequest mpegDashH264Aac { get; set; } = new(
                "mpegDashH264Aac",
                "Network Streaming",
                "MPEG-DASH Streaming",
                "NVIDIA NVEnc H.264 Encoder",
                "AAC (Advanced Audio Coding)",
                null,
                null,
                timecode,
                "00:00:00:00",
                "format='dash' start_timecode='auto' video::codec='n264' audio::codec='aac' audio::profile='aac_main'"
                );

        ////////////////////////////////////////////////////// Destinations ///////////////////////////////////////////////////////

        internal static DestinationRequest destinationMp4H265Aac { get; set; } = new(
                "destinationMp4H265Aac",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4H265Aac",
                "Do nothing",
                null);

        internal static DestinationRequest destinationMp4Mpeg4mp2 { get; set; } = new(
                "destinationMp4Mpeg4mp2",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4Mpeg4mp2",
                "Do nothing",
                null);

        internal static DestinationRequest destinationMp4MjpegMp3lame { get; set; } = new(
                "destinationMp4MjpegMp3lame",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4MjpegMp3lame",
                "Do nothing",
                null);

        internal static DestinationRequest destMp4mpeg2mp2 { get; set; } = new(
               "destMp4mpeg2mp2",
               url,
               "Local File Recording",
               null,
               null,
               "{source_name}-{destination_name}",
               false,
               "00:00:00",
               "mp4mpeg2mp2",
               "Do nothing",
                null);

        internal static DestinationRequest destinationMxfMpeg2PCM16 { get; set; } = new(
                "destinationMxfMpeg2PCM16",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mxfMpeg2PCM16",
                "Copy after recording to",
                urlCopyFileTo);

        internal static DestinationRequest destMpegtsMpeg2Mp2 { get; set; } = new(
                "destMpegtsMpeg2Mp2",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mpegtsMpeg2Mp2",
                "Do nothing",
                null);

        internal static DestinationRequest destMpegpsMpeg2Ac3fixed { get; set; } = new(
                "destMpegpsMpeg2Ac3fixed",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mpegpsMpeg2Ac3fixed",
                "Do nothing",
                null);

        internal static DestinationRequest destMovRawvideoPcm32 { get; set; } = new(
                "destMovRawvideoPcm32",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "movRawvideoPcm32",
                "Do nothing",
                null);

        internal static DestinationRequest destUdpHevcAac { get; set; } = new(
                "destUdpHevcAac",
                null,
                "Network Streaming",
                urlUDP,
                null,
                "{source_name}_{hour}-{minute}-{second}",
                false,
                "00:00:00",
                "udpHevcAac",
                null,
                null);

        internal static DestinationRequest destUdpIntelQuickSyncHevcAac { get; set; } = new(
                "destUdpIntelQuickSyncHevcAac",
                null,
                "Network Streaming",
                urlUDP,
                null,
                "{source_name}_{hour}-{minute}-{second}",
                false,
                "00:00:00",
                "udpIntelQuickSyncHevcAac",
                null,
                null);

        internal static DestinationRequest destUdpSwh264Aac { get; set; } = new(
                "destUdpSwh264Aac",
                null,
                "Network Streaming",
                urlUDP,
                null,
                "{source_name}_{hour}-{minute}-{second}",
                false,
                "00:00:00",
                "udpSwh264Aac",
                null,
                null);

        internal static DestinationRequest destMkvMpeg4Aac { get; set; } = new(
                "destMkvMpeg4Aac",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvMpeg4Aac",
                "Do nothing",
                null);

        internal static DestinationRequest destMxfmpeg2UseEmbeddedTimecode { get; set; } = new(
               "destMxfmpeg2UseEmbeddedTimecode",
               url,
               "Local File Recording",
               null,
               null,
               "{source_name}-{destination_name}",
               false,
               "00:00:00",
               "mxfmpeg2UseEmbeddedTimecode",
               "Do nothing",
               null);

        internal static DestinationRequest destMp4HevcTimecodeSystemTime { get; set; } = new(
                "destMp4HevcTimecodeSystemTime",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4HevcTimecodeSystemTime",
                "Do nothing",
                null);

        internal static DestinationRequest destMovMpeg4TimecodeSystemTime { get; set; } = new(
                "destMovMpeg4TimecodeSystemTime",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "movMpeg4TimecodeSystemTime",
                "Do nothing",
                null);

        internal static DestinationRequest destMovH264TimecodeManual { get; set; } = new(
                "destMovH264TimecodeManual",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "movH264TimecodeManual",
                "Do nothing",
                null);

        internal static DestinationRequest destMovCiscoTimecodeManual { get; set; } = new(
                "destMovCiscoTimecodeManual",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "movCiscoTimecodeManual",
                "Do nothing",
                null);

        internal static DestinationRequest destMp4H265TimecodeDisable { get; set; } = new(
                "destMp4H265TimecodeDisable",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4H265TimecodeDisable",
                "Do nothing",
                null);

        internal static DestinationRequest destMp4CiscoTimecodeDisable { get; set; } = new(
                "destMp4CiscoTimecodeDisable",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4CiscoTimecodeDisable",
                "Do nothing",
                null);

        internal static DestinationRequest destAviMpeg1Atsc52a { get; set; } = new(
                "destAviMpeg1Atsc52a",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "aviMpeg1Atsc52a",
                "Do nothing",
                null);

        internal static DestinationRequest destAviNvidiaHevcAac { get; set; } = new(
                "destAviNvidiaHevcAac",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "aviNvidiaHevcAac",
                "Do nothing",
                null);

        internal static DestinationRequest destMp4Mpeg4Aac { get; set; } = new(
                "destMp4Mpeg4Aac",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4Mpeg4Aac",
                "Do nothing",
                null);
        internal static DestinationRequest destAviMjpegOggVorbis { get; set; } = new(
                "destAviMjpegOggVorbis",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "aviMjpegOggVorbis",
                "Do nothing",
                null);

        internal static DestinationRequest destMkvDvcproAac { get; set; } = new(
                "destMkvDvcproAac",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvDvcproAac",
                "Do nothing",
                null);

        internal static DestinationRequest destMkvQ264swAtsc { get; set; } = new(
                "destMkvQ264swAtsc",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvQ264swAtsc",
                "Do nothing",
                null);

        internal static DestinationRequest destMkvH265Aac { get; set; } = new(
                "destMkvH265Aac",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvH265Aac",
                "Do nothing",
                null);

        internal static DestinationRequest destMkvQ265hwAac { get; set; } = new(
                "destMkvQ265hwAac",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvQ265hwAac",
                "Do nothing",
                null);

        internal static DestinationRequest destMkvNvencH264Aac { get; set; } = new(
                "destMkvNvencH264Aac",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvNvencH264Aac",
                "Do nothing",
                null);

        internal static DestinationRequest destMkvCiscoh264Pcms32 { get; set; } = new(
                "destMkvCiscoh264Pcms32",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvCiscoh264Pcms32",
                "Do nothing",
                null);

        internal static DestinationRequest destAviWmvMp2 { get; set; } = new(
                "destAviWmvMp2",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "aviWmvMp2",
                "Do nothing",
                null);

        internal static DestinationRequest destHlsHevcAtsc { get; set; } = new(
                "destHlsHevcAtsc",
                null,
                "Network Streaming",
                urlHlsYoutube,
                streamKeyHlsYoutube,
                "{source_name}_{hour}-{minute}-{second}",
                false,
                "00:00:00",
                "hlsHevcAtsc",
                null,
                null);

        internal static DestinationRequest destRtmpH264Mp3 { get; set; } = new(
                "destRtmpH264Mp3",
                null,
                "Network Streaming",
                urlRtmpYoutube,
                streamKeyRtmpYoutube,
                "{source_name}_{hour}-{minute}-{second}",
                false,
                "00:00:00",
                "rtmpH264Mp3",
                null,
                null);




        internal static ConversionSettings conversionProgressive { get; set; } = new(
                true,
                "HD720",
                "Progressive",
                "25",
                "48000",
                "4",
                "16"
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

        internal static ConversionSettings conversionField1First { get; set; } = new(
                true,
                "FullHD",
                "Field1First",
                "50",
                "Original",
                "Original",
                "Original"
            );

        internal static ConversionSettings conversionField2First { get; set; } = new(
                true,
                "FullHD",
                "Field2First",
                "50",
                "Original",
                "Original",
                "Original"
            );

        internal static ConversionSettings conversionDeinterlaceF1 { get; set; } = new(
                true,
                "HD720",
                "DeinterlaceF1",
                "50",
                "48000",
                "8",
                "32"
            );

        internal static ConversionSettings conversionDeinterlaceF2 { get; set; } = new(
                true,
                "HD720",
                "DeinterlaceF2",
                "50",
                "44100",
                "2",
                "32"
            );

        internal static ConversionSettings conversionOneField { get; set; } = new(
                true,
                "NTSC",
                "OneField",
                "30",
                "44100",
                "4",
                "16"
            );

        internal static ConversionSettings conversionInverse { get; set; } = new(
                true,
                "FullHD",
                "Inverse",
                "Original",
                "48000",
                "4",
                "32"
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
                "C:\\Users\\makho\\Desktop\\Direct Take\\Projects\\dtproject.dtproj"
                );

        internal static ScheduleRequest scheduleAllChannels { get; set; } = new(
                true,
                DateTime.Now.AddMinutes(2).ToString("HH:mm") + ":00",
                DateTime.Now.AddMinutes(3).ToString("HH:mm") + ":00",
                "All channels"
                );

        internal static ScheduleRequest scheduleInSyncOnly { get; set; } = new(
                true,
                DateTime.Now.AddMinutes(1).ToString("HH:mm") + ":00",
                DateTime.Now.AddMinutes(2).ToString("HH:mm") + ":00",
                "In Sync only"
                );


        internal static ScheduleRequest scheduleDefault { get; set; } = new(
                false,
                null,
                null,
                "In Sync only"
                );

        //предусловие: завещать в playlist sample на ndi 

        internal static SourceRequest ndi_source { get; set; } = new(
                0.0,
                null,
                null,
                null,
                "MAHOVIK (MFormats NDI)",
                0,
                null,
                "ndi_source",
                new Device(0, 5, "NDI Receiver"));

        internal static double[] audioMeters = { 0.0, 0.0 };
        internal static string[] autoVideoFormats = new string[] { "<Auto/Not Specified>", "<None>" };

        internal static NDISourceRequest ndiSourcePTZ { get; set; } = new(
            new Device(0, 5, "NDI Receiver"),
            "ndiSourcePTZ",
            "720p30 • ",
            audioMeters,
            null,
            5,
            "HUDDLECAMHD (EPTZ, 192.168.10.120)",
            autoVideoFormats,
            null,
            null,
            null,
            0.0,
            0.0,
            ndiVideoLines);

        // Decklink 

        internal static SourceRequest updBmdSource { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "updBmdSource",
                new Device(0, 2, "DeckLink 8K Pro (3)"));

        internal static SourceRequest bmdSource2 { get; set; } = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdSource2",
                new Device(0, 3, "DeckLink 8K Pro (4)"));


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

        internal static KeyValuePair<string, string> timecode = new KeyValuePair<string, string>("auto", "Use embedded timecode");
        internal static KeyValuePair<string, string> timecodeLocalTime = new KeyValuePair<string, string>("local_time", "Use the system time");
        internal static KeyValuePair<string, string> timecodeManual = new KeyValuePair<string, string>("00:00:00:00", "Manual timecode");
        internal static KeyValuePair<string, string> timecodeDisabled = new KeyValuePair<string, string>("disabled", "Disable timecode");

        internal static PresetRequest my_preset { get; set; } = new(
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

        internal static PresetRequest asfWmv2Atsc { get; set; } = new(
           "asfWmv2Atsc",
           "Local File Recording",
           "ASF (Advanced / Active Streaming Format)",
           "Windows Media Video 8",
           "ATSC A/52A (AC-3)",
           null,
           null,
           timecode,
           "00:00:00:00",
           "format='asf' start_timecode='auto' video::codec='wmv2' audio::codec='ac3'"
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


        internal static PresetRequest my_updated_preset { get; set; } = new(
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

        internal static DestinationRequest destination { get; set; } = new(
                "my_destination",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "my_preset",
                "Do nothing",
                null);

        internal static DestinationRequest destination2 { get; set; } = new(
                "my_destination2",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{hour}-{minute}",
                false,
                "00:00:00",
                "my_preset",
                "Do nothing",
                null);

        internal static DestinationRequest destinationAsfWmv2Atsc { get; set; } = new(
                "destinationAsfWmv2Atsc",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "asfWmv2Atsc",
                "Do nothing",
                null);

        internal static DestinationRequest updatedDest { get; set; } = new(
                "my_updated_destination",
                url,
                "Local File Recording",
                null,
                null,
                "{source_name}_{destination_name}",
                false,
                "00:00:00",
                "my_updated_preset",
                "Copy after recording to",
                "C:\\Users\\qaServer\\Videos\\DirectTake\\Copy");

        internal static DestinationRequest destRtpMp4Mp2 { get; set; } = new(
                "destRtpMp4Mp2",
                null,
                "Network Streaming",
                urlRTP,
                null,
                "{source_name}_{hour}-{minute}-{second}",
                false,
                "00:00:00",
                "rtpMp4Mp2",
                null,
                null);

    }
}
