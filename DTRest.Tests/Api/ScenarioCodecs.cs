using DTRest.Models;

namespace DTRest.Tests;

[Collection(DirectTakeCollection.Name)]
public sealed class ScenarioCodecs(ITestOutputHelper output, DirectTakeStand stand) : RestTestBase(stand, output)
{
    private sealed record CodecCase(string Name, string Endpoint, Func<ScenarioData, PresetRequest> Preset,
        Func<ScenarioData, string[]> Expected);

    private static readonly CodecCase[] Catalog =
    [
        new("GetLocalEncodingContainers", "formats", data => data.my_preset, data => data.localContainers),
        new("GetNetworkEncodingContainers", "formats", data => data.udpHevcAac, data => data.networkContainers),
        new("GetVideoCodecsMpegts", "videoCodecs", data => data.mpegtsMpeg2Mp2, data => data.videoCodecsMpegts),
        new("GetVideoCodecsUdp", "videoCodecs", data => data.udpHevcAac, data => data.videoCodecsUdp),
        new("GetVideoCodecsAsf", "videoCodecs", data => data.my_preset, data => data.videoCodecsAsf),
        new("GetVideoCodecsRtmp", "videoCodecs", data => data.rtmpH264Mp3, data => data.videoCodecsRtmp),
        new("GetVideoCodecsHls", "videoCodecs", data => data.hlsHevcAtsc, data => data.videoCodecsHls),
        new("GetVideoCodecsRtp", "videoCodecs", data => data.rtpMp4Mp2, data => data.videoCodecsRtp),
        new("GetVideoCodecsMov", "videoCodecs", data => data.movNvidiaH264TimecodeManual, data => data.videoCodecsMov),
        new("GetVideoCodecsMp4", "videoCodecs", data => data.mp4H265TimecodeDisable, data => data.videoCodecsMp4),
        new("GetVideoCodecsMxf", "videoCodecs", data => data.mxfmpeg2UseEmbeddedTimecode, data => data.videoCodecsMxf),
        new("GetVideoCodecsAvi", "videoCodecs", data => data.aviWmvMp2, data => data.videoCodecsAvi),
        new("GetVideoCodecsMkv", "videoCodecs", data => data.mkvCiscoh264Pcms32, data => data.videoCodecsMkv),
        new("GetVideoCodecsSrt", "videoCodecs", data => data.srtMp2, data => data.videoCodecsSrt),
        new("GetVideoCodecsRtpPro", "videoCodecs", data => data.rtpProMpegMp2, data => data.videoCodecsRtp),
        new("GetVideoCodecsRtsp", "videoCodecs", data => data.rtspMp2Aac, data => data.videoCodecsRtsp),
        new("GetVideoCodecsMovDn", "videoCodecs", data => data.movHd1080Aac, data => data.videoCodecsMovDn),
        new("GetVideoCodecsXdCam", "videoCodecs", data => data.xdcamMp2Pcm, data => data.videoCodecsXdcam),
        new("GetVideoCodecsMxfD10", "videoCodecs", data => data.mxfMp2Pcm, data => data.videoCodecsMxfD10),
        new("GetVideoCodecsMpegPs", "videoCodecs", data => data.mpegtsMp1Mp2, data => data.videoCodecsMpegps),
        new("GetVideoCodecsLiveSmooth", "videoCodecs", data => data.liveSmoothIisH264Aac, data => data.videoCodecsLiveSmooth),
        new("GetVideoCodecsMpegDash", "videoCodecs", data => data.mpegDashH264Aac, data => data.videoCodecsMpegDash),
        new("GetAudioCodecsMpegDash", "audioCodecs", data => data.mpegDashH264Aac, data => data.audioCodecsMpegDash),
        new("GetAudioCodecsMpegts", "audioCodecs", data => data.mpegtsMpeg2Mp2, data => data.audioCodecsMpegts),
        new("GetAudioCodecsUdp", "audioCodecs", data => data.udpHevcAac, data => data.audioCodecsUdp),
        new("GetAudioCodecsAsf", "audioCodecs", data => data.my_preset, data => data.audioCodecsAsf),
        new("GetAudioCodecsRtmp", "audioCodecs", data => data.rtmpH264Mp3, data => data.audioCodecsRtmp),
        new("GetAudioCodecsHls", "audioCodecs", data => data.hlsHevcAtsc, data => data.audioCodecsHls),
        new("GetAudioCodecsRtp", "audioCodecs", data => data.rtpMp4Mp2, data => data.audioCodecsRtp),
        new("GetAudioCodecsMov", "audioCodecs", data => data.movNvidiaH264TimecodeManual, data => data.audioCodecsMov),
        new("GetAudioCodecsMp4", "audioCodecs", data => data.mp4H265TimecodeDisable, data => data.audioCodecsMp4),
        new("GetAudioCodecsMxf", "audioCodecs", data => data.mxfmpeg2UseEmbeddedTimecode, data => data.audioCodecsMxf),
        new("GetAudioCodecsAvi", "audioCodecs", data => data.aviWmvMp2, data => data.audioCodecsAvi),
        new("GetAudioCodecsMkv", "audioCodecs", data => data.mkvCiscoh264Pcms32, data => data.audioCodecsMkv),
        new("GetAudioCodecsSrt", "audioCodecs", data => data.srtMp2, data => data.audioCodecsSrt),
        new("GetAudioCodecsRtpPro", "audioCodecs", data => data.rtpProMpegMp2, data => data.audioCodecsRtp),
        new("GetAudioCodecsRtsp", "audioCodecs", data => data.rtspMp2Aac, data => data.audioCodecsRtsp),
        new("GetAudioCodecsMovDn", "audioCodecs", data => data.movHd1080Aac, data => data.audioCodecsMovDn),
        new("GetAudioCodecsXdCam", "audioCodecs", data => data.xdcamMp2Pcm, data => data.audioCodecsXdcam),
        new("GetAudioCodecsMxfD10", "audioCodecs", data => data.mxfMp2Pcm, data => data.audioCodecsMxfD10),
        new("GetAudioCodecsMpegPs", "audioCodecs", data => data.mpegtsMp1Mp2, data => data.audioCodecsMpegps),
        new("GetAudioCodecsLiveSmooth", "audioCodecs", data => data.liveSmoothIisH264Aac, data => data.audioCodecsLiveSmooth),
    ];

    public static IEnumerable<TheoryDataRow<string>> CodecLists =>
        Catalog.Select(item => new TheoryDataRow<string>(item.Name));

    [DirectTakeTheory]
    [MemberData(nameof(CodecLists))]
    public async Task ListsExpectedEncodingOptions(string name)
    {
        var testCase = Catalog.Single(item => item.Name == name);
        var preset = testCase.Preset(Data);
        await Api.CreatePresetAsync(preset);
        var presets = await Client.GetAsync<Preset[]>("presets");
        var created = Assert.Single(presets, item => item.Name == preset.Name);

        var options = await Client.GetAsync<string[]>($"presets/{created.Index}/{testCase.Endpoint}");

        Assert.Equal(testCase.Expected(Data), options);
    }
}
