using DTRest.Models;

namespace DTRest.Tests;

internal sealed class ScenarioData
{
    public string dirFileToPlay { get; }
    public string dirInterlacedFileToPlay { get; }
    public string urlCopyFileTo { get; }
    public string urlSaveImage { get; }
    public string urlSaveProject { get; }
    public string urlUDP { get; }
    public string urlRTP { get; }
    public string urlHlsYoutube { get; }
    public string streamKeyHlsYoutube { get; }
    public string urlRtmpYoutube { get; }
    public string streamKeyRtmpYoutube { get; }
    public string bmd_renderer { get; }
    public string NDIName { get; }
    public SourceRequest webcamSource { get; }
    public NDISourceRequest ndiSource2 { get; }
    public string[] ndiVideoLines { get; }
    public SourceRequest bmdSource { get; }
    public string[] localContainers { get; }
    public string[] networkContainers { get; }
    public string[] videoCodecsMpegts { get; }
    public string[] videoCodecsUdp { get; }
    public string[] videoCodecsAsf { get; }
    public string[] videoCodecsRtmp { get; }
    public string[] videoCodecsHls { get; }
    public string[] videoCodecsRtp { get; }
    public string[] videoCodecsMov { get; }
    public string[] videoCodecsMp4 { get; }
    public string[] videoCodecsMxf { get; }
    public string[] videoCodecsAvi { get; }
    public string[] videoCodecsMkv { get; }
    public string[] videoCodecsSrt { get; }
    public string[] videoCodecsRtsp { get; }
    public string[] videoCodecsMovDn { get; }
    public string[] videoCodecsXdcam { get; }
    public string[] videoCodecsMxfD10 { get; }
    public string[] videoCodecsMpegps { get; }
    public string[] videoCodecsLiveSmooth { get; }
    public string[] videoCodecsMpegDash { get; }
    public string[] audioCodecsMpegts { get; }
    public string[] audioCodecsUdp { get; }
    public string[] audioCodecsAsf { get; }
    public string[] audioCodecsRtmp { get; }
    public string[] audioCodecsHls { get; }
    public string[] audioCodecsRtp { get; }
    public string[] audioCodecsMov { get; }
    public string[] audioCodecsMp4 { get; }
    public string[] audioCodecsMxf { get; }
    public string[] audioCodecsAvi { get; }
    public string[] audioCodecsMkv { get; }
    public string[] audioCodecsSrt { get; }
    public string[] audioCodecsRtsp { get; }
    public string[] audioCodecsMovDn { get; }
    public string[] audioCodecsXdcam { get; }
    public string[] audioCodecsMxfD10 { get; }
    public string[] audioCodecsMpegps { get; }
    public string[] audioCodecsLiveSmooth { get; }
    public string[] audioCodecsMpegDash { get; }
    public SourceRequest appstate { get; }
    public SourceRequest startnewproject { get; }
    public SourceRequest saveproject { get; }
    public SourceRequest loadproject { get; }
    public SourceRequest getpreview { get; }
    public SourceRequest setgridsizeonecell { get; }
    public SourceRequest setgridsizeninecells { get; }
    public SourceRequest setgridsizesixteencells { get; }
    public SourceRequest setsourceforchannel { get; }
    public SourceRequest removesourcefromchannel { get; }
    public SourceRequest enableinsyncforchannel { get; }
    public SourceRequest disableinsyncforchannel { get; }
    public SourceRequest startrecordingforchannel { get; }
    public SourceRequest pauserecordingforchannel { get; }
    public SourceRequest stoprecordingforchannel { get; }
    public SourceRequest startsynchronousrecording { get; }
    public SourceRequest pausesynchronousrecording { get; }
    public SourceRequest stopsynchronousrecording { get; }
    public SourceRequest getchannels { get; }
    public SourceRequest getchannel { get; }
    public SourceRequest mpsourcerecording { get; }
    public SourceRequest scheduleinsynconlyrecording { get; }
    public SourceRequest bmdrecconvfield1first { get; }
    public SourceRequest bmdrecconvfield2first { get; }
    public SourceRequest bmdrecconvprogressive { get; }
    public SourceRequest bmdrecconvinverse { get; }
    public SourceRequest bmdrecconvonefield { get; }
    public SourceRequest bmdrecconvdeinterlacef1 { get; }
    public SourceRequest bmdrecconvdeinterlacef2 { get; }
    public SourceRequest rtpstreaming { get; }
    public SourceRequest recmanualtimecode { get; }
    public SourceRequest recdisabletimecode { get; }
    public SourceRequest rectimecodeusesystemtime { get; }
    public SourceRequest udpstreaming { get; }
    public PresetRequest mp4H265Aac { get; }
    public PresetRequest mp4MjpegMp3lame { get; }
    public PresetRequest mxfMpeg2PCM16 { get; }
    public PresetRequest mpegtsMpeg2Mp2 { get; }
    public PresetRequest mpegpsMpeg2Ac3fixed { get; }
    public PresetRequest mkvMpeg4Aac { get; }
    public PresetRequest aviMpeg1Atsc52a { get; }
    public PresetRequest aviMjpegOggVorbis { get; }
    public PresetRequest mp4Mpeg4Aac { get; }
    public PresetRequest mp4Mpeg4mp2 { get; }
    public PresetRequest mkvQ264swAtsc { get; }
    public PresetRequest mkvNvencH264Aac { get; }
    public PresetRequest mkvCiscoh264Pcms32 { get; }
    public PresetRequest aviWmvMp2 { get; }
    public PresetRequest mxfmpeg2UseEmbeddedTimecode { get; }
    public PresetRequest mp4NvidiaHevcTimecodeSystemTime { get; }
    public PresetRequest movMpeg4TimecodeSystemTime { get; }
    public PresetRequest movCiscoTimecodeManual { get; }
    public PresetRequest mp4CiscoTimecodeDisable { get; }
    public PresetRequest udpHevcAac { get; }
    public PresetRequest udpSwh264Aac { get; }
    public PresetRequest hlsHevcAtsc { get; }
    public PresetRequest rtmpH264Mp3 { get; }
    public PresetRequest rtpMp4Mp2 { get; }
    public PresetRequest movNvidiaH264TimecodeManual { get; }
    public PresetRequest mp4H265TimecodeDisable { get; }
    public PresetRequest srtMp2 { get; }
    public PresetRequest rtpProMpegMp2 { get; }
    public PresetRequest rtspMp2Aac { get; }
    public PresetRequest movHd1080Aac { get; }
    public PresetRequest xdcamMp2Pcm { get; }
    public PresetRequest mxfMp2Pcm { get; }
    public PresetRequest mpegtsMp1Mp2 { get; }
    public PresetRequest liveSmoothIisH264Aac { get; }
    public PresetRequest mpegDashH264Aac { get; }
    public DestinationRequest destinationMp4H265Aac { get; }
    public DestinationRequest destinationMp4Mpeg4mp2 { get; }
    public DestinationRequest destinationMp4MjpegMp3lame { get; }
    public DestinationRequest destinationMxfMpeg2PCM16 { get; }
    public DestinationRequest destMpegtsMpeg2Mp2 { get; }
    public DestinationRequest destMpegpsMpeg2Ac3fixed { get; }
    public DestinationRequest destUdpSwh264Aac { get; }
    public DestinationRequest destMkvMpeg4Aac { get; }
    public DestinationRequest destMxfmpeg2UseEmbeddedTimecode { get; }
    public DestinationRequest destMovMpeg4TimecodeSystemTime { get; }
    public DestinationRequest destMovCiscoTimecodeManual { get; }
    public DestinationRequest destMp4CiscoTimecodeDisable { get; }
    public DestinationRequest destMp4Mpeg4Aac { get; }
    public DestinationRequest destMkvQ264swAtsc { get; }
    public DestinationRequest destMkvNvencH264Aac { get; }
    public DestinationRequest destAviWmvMp2 { get; }
    public DestinationRequest destHlsHevcAtsc { get; }
    public DestinationRequest destRtmpH264Mp3 { get; }
    public ConversionSettings conversionProgressive { get; }
    public ConversionSettings conversionDefault { get; }
    public ConversionSettings conversionField1First { get; }
    public ConversionSettings conversionField2First { get; }
    public ConversionSettings conversionDeinterlaceF1 { get; }
    public ConversionSettings conversionDeinterlaceF2 { get; }
    public ConversionSettings conversionOneField { get; }
    public ConversionSettings conversionInverse { get; }
    public Preferences updatedPreferences { get; }
    public ProjectRequest project { get; }
    public ScheduleRequest scheduleAllChannels { get; }
    public ScheduleRequest scheduleInSyncOnly { get; }
    public double[] audioMeters { get; }
    public string[] autoVideoFormats { get; }
    public NDISourceRequest ndiSourcePTZ { get; }
    public SourceRequest updBmdSource { get; }
    public KeyValuePair<string, string> timecode { get; }
    public KeyValuePair<string, string> timecodeLocalTime { get; }
    public KeyValuePair<string, string> timecodeManual { get; }
    public KeyValuePair<string, string> timecodeDisabled { get; }
    public PresetRequest my_preset { get; }
    public PresetRequest asfWmv2Atsc { get; }
    public PresetRequest second_preset { get; }
    public PresetRequest my_updated_preset { get; }
    public DestinationRequest destination { get; }
    public DestinationRequest destination2 { get; }
    public DestinationRequest destinationAsfWmv2Atsc { get; }
    public DestinationRequest updatedDest { get; }
    public DestinationRequest destRtpMp4Mp2 { get; }

    public ScenarioData(StandSettings settings, string artifactDirectory)
    {
        dirFileToPlay = settings.Optional("MEDIA_FILE");
        dirInterlacedFileToPlay = settings.Optional("INTERLACED_FILE");
        urlCopyFileTo = artifactDirectory;
        urlSaveImage = Path.Combine(artifactDirectory, "preview.jpg");
        urlSaveProject = Path.Combine(artifactDirectory, "test.dtproj");
        urlUDP = settings.Optional("UDP_URL");
        urlRTP = settings.Optional("RTP_URL");
        urlHlsYoutube = settings.Optional("HLS_URL");
        streamKeyHlsYoutube = settings.Optional("HLS_STREAM_KEY");
        urlRtmpYoutube = settings.Optional("RTMP_URL");
        streamKeyRtmpYoutube = settings.Optional("RTMP_STREAM_KEY");
        bmd_renderer = settings.Optional("BMD_RENDERER");
        NDIName = settings.Optional("NDI_NAME");
        webcamSource = new(
                0.0,
                new Device(2, 1, "PC Sounds (Loopback)"),
                null,
                "HD720-60p MJPG 1280x720@60.00p 16:9",
                null,
                0,
                null,
               "webcamSource",
                new Device(0, 12, "A4 TECH HD PC Camera"));
        ndiVideoLines = new string[] {
            "DEMOSTAND (My_NDI_Stream)",
            "DEMOSTAND (Remote Connection 1)",
            "HUDDLECAMHD (EPTZ, 192.168.10.120)",
            "HUDDLECAMHD (Ref, 192.168.10.120)",
            "NIK (MFormats NDI)",
            "PTZCAMERA (Camera, 192.168.10.102)" };
        bmdSource = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdSource",
                new Device(0, 2, "DeckLink 8K Pro (3)"));
        localContainers = new[] {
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
        networkContainers = new[] {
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
        videoCodecsMpegts = new[] {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "No Video" };
        videoCodecsUdp = new[] {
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
        videoCodecsAsf = new[] {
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
        videoCodecsRtmp = new[] {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "No Video" };
        videoCodecsHls = new[] {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "No Video" };
        videoCodecsRtp = new[] {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "No Video" };
        videoCodecsMov = new[] {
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
        videoCodecsMp4 = new[] {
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
        videoCodecsMxf = new[] {
                "MPEG-2 Video",
                "DV Video / DVCPRO-HD",
                "VC3/DNxHD 1080",
                "VC3/DNxHD 720",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "No Video" };
        videoCodecsAvi = new[] {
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
        videoCodecsMkv = new[] {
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
        videoCodecsSrt = new[] {
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder",
                "No Video" };
        videoCodecsRtsp = new[] {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "MPEG-2 Video",
                "MPEG-4 part 2 Video",
                "No Video" };
        videoCodecsMovDn = new[] {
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
        videoCodecsXdcam = new[] {
                "MPEG-2 Video 30Mbps",
                "MPEG-2 Video 40Mbps",
                "MPEG-2 Video 50Mbps",
                "No Video" };
        videoCodecsMxfD10 = new[] {
                "MPEG-2 Video 30Mbps",
                "MPEG-2 Video 40Mbps",
                "MPEG-2 Video 50Mbps" };
        videoCodecsMpegps = new[] {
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
        videoCodecsLiveSmooth = new[] {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.265 (HEVC) Encoder",
                "No Video" };
        videoCodecsMpegDash = new[] {
                "Cisco OpenH264 Encoder",
                "Intel QuickSync SW H.264 Encoder",
                "NVIDIA NVEnc H.264 Encoder",
                "NVIDIA NVEnc H.264 Lossless Encoder" };
        audioCodecsMpegts = new[] {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };
        audioCodecsUdp = new[] {
                "MP3 Lame (MPEG audio layer 3)",
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };
        audioCodecsAsf = new[] {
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
        audioCodecsRtmp = new[] {
                "MP3 Lame (MPEG audio layer 3)",
                "PCM signed 16-bit little-endian",
                "AAC (Advanced Audio Coding)",
                "No Audio" };
        audioCodecsHls = new[] {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };
        audioCodecsRtp = new[] {
                "MP2 (MPEG audio layer 2)",
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };
        audioCodecsMov = new[] {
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
        audioCodecsMp4 = new[] {
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "Ogg Vorbis",
                "No Audio" };
        audioCodecsMxf = new[] {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };
        audioCodecsAvi = new[] {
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
        audioCodecsMkv = new[] {
                "AAC (Advanced Audio Coding)",
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "(Uncompressed) PCM signed 32-bit little-endian",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "ALAC (Apple Lossless Audio Codec)",
                "No Audio" };
        audioCodecsSrt = new[] {
                "MP3 Lame (MPEG audio layer 3)",
                "AAC (Advanced Audio Coding)",
                "MP2 (MPEG audio layer 2)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };
        audioCodecsRtsp = new[] {
                "AAC (Advanced Audio Coding)",
                "No Audio" };
        audioCodecsMovDn = new[] {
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
        audioCodecsXdcam = new[] {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };
        audioCodecsMxfD10 = new[] {
                "(Uncompressed) PCM signed 16-bit little-endian",
                "(Uncompressed) PCM signed 24-bit little-endian",
                "No Audio" };
        audioCodecsMpegps = new[] {
                "MP2 (MPEG audio layer 2)",
                "MP3 Lame (MPEG audio layer 3)",
                "ATSC A/52A (AC-3)",
                "ATSC A/52A (AC-3) Fixed",
                "No Audio" };
        audioCodecsLiveSmooth = new[] {
                "AAC (Advanced Audio Coding)" };
        audioCodecsMpegDash = new[] {
                "AAC (Advanced Audio Coding)",
                "MP3 Lame (MPEG audio layer 3)" };
        appstate = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "appstate",
                new Device(18, 0, "mp://appstate"));
        startnewproject = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "startnewproject",
                new Device(18, 0, "mp://startnewproject"));
        saveproject = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "saveproject",
                new Device(18, 0, "mp://saveproject"));
        loadproject = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "loadproject",
                new Device(18, 0, "mp://loadproject"));
        getpreview = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "getpreview",
                new Device(18, 0, "mp://getpreview"));
        setgridsizeonecell = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "setgridsizeonecell",
                new Device(18, 0, "mp://setgridsizeonecell"));
        setgridsizeninecells = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "setgridsizeninecells",
                new Device(18, 0, "mp://setgridsizeninecells"));
        setgridsizesixteencells = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "setgridsizesixteencells",
                new Device(18, 0, "mp://setgridsizesixteencells"));
        setsourceforchannel = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "setsourceforchannel",
                new Device(18, 0, "mp://setsourceforchannel"));
        removesourcefromchannel = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "removesourcefromchannel",
                new Device(18, 0, "mp://removesourcefromchannel"));
        enableinsyncforchannel = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "enableinsyncforchannel",
                new Device(18, 0, "mp://enableinsyncforchannel"));
        disableinsyncforchannel = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "disableinsyncforchannel",
                new Device(18, 0, "mp://disableinsyncforchannel"));
        startrecordingforchannel = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "startrecordingforchannel",
                new Device(18, 0, "mp://startrecordingforchannel"));
        pauserecordingforchannel = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "pauserecordingforchannel",
                new Device(18, 0, "mp://pauserecordingforchannel"));
        stoprecordingforchannel = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "stoprecordingforchannel",
                new Device(18, 0, "mp://stoprecordingforchannel"));
        startsynchronousrecording = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "startsynchronousrecording",
                new Device(18, 0, "mp://startsynchronousrecording"));
        pausesynchronousrecording = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "pausesynchronousrecording",
                new Device(18, 0, "mp://pausesynchronousrecording"));
        stopsynchronousrecording = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "stopsynchronousrecording",
                new Device(18, 0, "mp://stopsynchronousrecording"));
        getchannels = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "getchannels",
                new Device(18, 0, "mp://getchannels"));
        getchannel = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "getchannel",
                new Device(18, 0, "mp://getchannel"));
        mpsourcerecording = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "mpsourcerecording",
                new Device(18, 0, "mp://mpsourcerecording"));
        scheduleinsynconlyrecording = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "scheduleinsynconlyrecording",
                new Device(18, 0, "mp://scheduleinsynconlyrecording"));
        bmdrecconvfield1first = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvfield1first",
                new Device(18, 0, "mp://bmdrecconvfield1first"));
        bmdrecconvfield2first = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvfield2first",
                new Device(18, 0, "mp://bmdrecconvfield2first"));
        bmdrecconvprogressive = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvprogressive",
                new Device(18, 0, "mp://bmdrecconvprogressive"));
        bmdrecconvinverse = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvinverse",
                new Device(18, 0, "mp://bmdrecconvinverse"));
        bmdrecconvonefield = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvonefield",
                new Device(18, 0, "mp://bmdrecconvonefield"));
        bmdrecconvdeinterlacef1 = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvdeinterlacef1",
                new Device(18, 0, "mp://bmdrecconvdeinterlacef1"));
        bmdrecconvdeinterlacef2 = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "bmdrecconvdeinterlacef2",
                new Device(18, 0, "mp://bmdrecconvdeinterlacef2"));
        rtpstreaming = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "rtpstreaming",
                new Device(18, 0, "mp://rtpstreaming"));
        recmanualtimecode = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "recmanualtimecode",
                new Device(18, 0, "mp://recmanualtimecode"));
        recdisabletimecode = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "recdisabletimecode",
                new Device(18, 0, "mp://recdisabletimecode"));
        rectimecodeusesystemtime = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "rectimecodeusesystemtime",
                new Device(18, 0, "mp://rectimecodeusesystemtime"));
        udpstreaming = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "udpstreaming",
                new Device(18, 0, "mp://udpstreaming"));
        destinationMp4H265Aac = new(
                "destinationMp4H265Aac",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4H265Aac",
                "Do nothing",
                null);
        destinationMp4Mpeg4mp2 = new(
                "destinationMp4Mpeg4mp2",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4Mpeg4mp2",
                "Do nothing",
                null);
        destinationMp4MjpegMp3lame = new(
                "destinationMp4MjpegMp3lame",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4MjpegMp3lame",
                "Do nothing",
                null);
        destinationMxfMpeg2PCM16 = new(
                "destinationMxfMpeg2PCM16",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mxfMpeg2PCM16",
                "Copy after recording to",
                urlCopyFileTo);
        destMpegtsMpeg2Mp2 = new(
                "destMpegtsMpeg2Mp2",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mpegtsMpeg2Mp2",
                "Do nothing",
                null);
        destMpegpsMpeg2Ac3fixed = new(
                "destMpegpsMpeg2Ac3fixed",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mpegpsMpeg2Ac3fixed",
                "Do nothing",
                null);
        destUdpSwh264Aac = new(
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
        destMkvMpeg4Aac = new(
                "destMkvMpeg4Aac",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvMpeg4Aac",
                "Do nothing",
                null);
        destMxfmpeg2UseEmbeddedTimecode = new(
               "destMxfmpeg2UseEmbeddedTimecode",
               artifactDirectory,
               "Local File Recording",
               null,
               null,
               "{source_name}-{destination_name}",
               false,
               "00:00:00",
               "mxfmpeg2UseEmbeddedTimecode",
               "Do nothing",
               null);
        destMovMpeg4TimecodeSystemTime = new(
                "destMovMpeg4TimecodeSystemTime",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "movMpeg4TimecodeSystemTime",
                "Do nothing",
                null);
        destMovCiscoTimecodeManual = new(
                "destMovCiscoTimecodeManual",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "movCiscoTimecodeManual",
                "Do nothing",
                null);
        destMp4CiscoTimecodeDisable = new(
                "destMp4CiscoTimecodeDisable",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4CiscoTimecodeDisable",
                "Do nothing",
                null);
        destMp4Mpeg4Aac = new(
                "destMp4Mpeg4Aac",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mp4Mpeg4Aac",
                "Do nothing",
                null);
        destMkvQ264swAtsc = new(
                "destMkvQ264swAtsc",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvQ264swAtsc",
                "Do nothing",
                null);
        destMkvNvencH264Aac = new(
                "destMkvNvencH264Aac",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "mkvNvencH264Aac",
                "Do nothing",
                null);
        destAviWmvMp2 = new(
                "destAviWmvMp2",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "aviWmvMp2",
                "Do nothing",
                null);
        destHlsHevcAtsc = new(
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
        destRtmpH264Mp3 = new(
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
        conversionProgressive = new(
                true,
                "HD720",
                "Progressive",
                "25",
                "48000",
                "4",
                "16"
            );
        conversionDefault = new(
                true,
                "FullHD",
                "Default",
                "60",
                "48000",
                "4",
                "32"
            );
        conversionField1First = new(
                true,
                "FullHD",
                "Field1First",
                "50",
                "Original",
                "Original",
                "Original"
            );
        conversionField2First = new(
                true,
                "FullHD",
                "Field2First",
                "50",
                "Original",
                "Original",
                "Original"
            );
        conversionDeinterlaceF1 = new(
                true,
                "HD720",
                "DeinterlaceF1",
                "50",
                "48000",
                "8",
                "32"
            );
        conversionDeinterlaceF2 = new(
                true,
                "HD720",
                "DeinterlaceF2",
                "50",
                "44100",
                "2",
                "32"
            );
        conversionOneField = new(
                true,
                "NTSC",
                "OneField",
                "30",
                "44100",
                "4",
                "16"
            );
        conversionInverse = new(
                true,
                "FullHD",
                "Inverse",
                "Original",
                "48000",
                "4",
                "32"
            );
        updatedPreferences = new(
                true,
                false,
                true,
                true,
                false,
                false,
                10,
                artifactDirectory,
                true,
                true
                );
        project = new(
                urlSaveProject
                );
        scheduleAllChannels = new(
                true,
                DateTime.Now.AddMinutes(2).ToString("HH:mm") + ":00",
                DateTime.Now.AddMinutes(3).ToString("HH:mm") + ":00",
                "All channels"
                );
        scheduleInSyncOnly = new(
                true,
                DateTime.Now.AddMinutes(1).ToString("HH:mm") + ":00",
                DateTime.Now.AddMinutes(2).ToString("HH:mm") + ":00",
                "In Sync only"
                );
        audioMeters = new[] { 0.0, 0.0 };
        autoVideoFormats = new string[] { "<Auto/Not Specified>", "<None>" };
        ndiSourcePTZ = new(
            new Device(0, 5, "NDI Receiver"),
            "ndiSourcePTZ",
            "720p30 • ",
            audioMeters,
            null,
            5,
            settings.Optional("PTZ_SOURCE"),
            autoVideoFormats,
            null,
            null,
            null,
            0.0,
            0.0,
            ndiVideoLines);
        updBmdSource = new(
                0.0,
                null,
                null,
                null,
                null,
                0,
                null,
                "updBmdSource",
                new Device(0, 2, "DeckLink 8K Pro (3)"));
        timecode = new KeyValuePair<string, string>("auto", "Use embedded timecode");
        timecodeLocalTime = new KeyValuePair<string, string>("local_time", "Use the system time");
        timecodeManual = new KeyValuePair<string, string>("00:00:00:00", "Manual timecode");
        timecodeDisabled = new KeyValuePair<string, string>("disabled", "Disable timecode");
        my_preset = new(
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
        asfWmv2Atsc = new(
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
        second_preset = new(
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
        my_updated_preset = new(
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
        destination = new(
                "my_destination",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "my_preset",
                "Do nothing",
                null);
        destination2 = new(
                "my_destination2",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{hour}-{minute}",
                false,
                "00:00:00",
                "my_preset",
                "Do nothing",
                null);
        destinationAsfWmv2Atsc = new(
                "destinationAsfWmv2Atsc",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}-{destination_name}",
                false,
                "00:00:00",
                "asfWmv2Atsc",
                "Do nothing",
                null);
        updatedDest = new(
                "my_updated_destination",
                artifactDirectory,
                "Local File Recording",
                null,
                null,
                "{source_name}_{destination_name}",
                false,
                "00:00:00",
                "my_updated_preset",
                "Copy after recording to",
                artifactDirectory);
        destRtpMp4Mp2 = new(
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
        ndiSource2 = new(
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
        mp4H265Aac = new(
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
        mp4MjpegMp3lame = new(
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
        mxfMpeg2PCM16 = new(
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
        mpegtsMpeg2Mp2 = new(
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
        mpegpsMpeg2Ac3fixed = new(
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
        mkvMpeg4Aac = new(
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
        aviMpeg1Atsc52a = new(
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
        aviMjpegOggVorbis = new(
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
        mp4Mpeg4Aac = new(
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
        mp4Mpeg4mp2 = new(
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
        mkvQ264swAtsc = new(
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
        mkvNvencH264Aac = new(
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
        mkvCiscoh264Pcms32 = new(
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
        aviWmvMp2 = new(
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
        mxfmpeg2UseEmbeddedTimecode = new(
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
        mp4NvidiaHevcTimecodeSystemTime = new(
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
        movMpeg4TimecodeSystemTime = new(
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
        movCiscoTimecodeManual = new(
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
        mp4CiscoTimecodeDisable = new(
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
        udpHevcAac = new(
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
        udpSwh264Aac = new(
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
        hlsHevcAtsc = new(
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
        rtmpH264Mp3 = new(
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
        rtpMp4Mp2 = new(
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
        movNvidiaH264TimecodeManual = new(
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
        mp4H265TimecodeDisable = new(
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
        srtMp2 = new(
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
        rtpProMpegMp2 = new(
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
        rtspMp2Aac = new(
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
        movHd1080Aac = new(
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
        xdcamMp2Pcm = new(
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
        mxfMp2Pcm = new(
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
        mpegtsMp1Mp2 = new(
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
        liveSmoothIisH264Aac = new(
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
        mpegDashH264Aac = new(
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
    }
}
