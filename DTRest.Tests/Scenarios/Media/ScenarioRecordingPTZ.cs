using DTRest.Models;
using MediaInfoLib;

namespace DTRest.Tests;

[Collection(DirectTakeCollection.Name)]
public sealed class ScenarioRecordingPTZ(ITestOutputHelper output, DirectTakeStand stand) : RestTestBase(stand, output)
{
    [DirectTakeFact(new[] { "PTZ_SOURCE" }, Media = true)]
    public async Task RecordsPtzSourceToAnMpeg4File()
    {
        const int channelIndex = 0;
        var source = Data.ndiSourcePTZ;
        var destination = Data.destinationMp4H265Aac;
        Assert.NotNull(destination.Location);
        var recordingPath = Path.Combine(destination.Location, $"{source.Name}-{destination.Name}.mp4");

        await Api.CreateNDISourceAsync(source);
        await Api.CreatePresetAsync(Data.mp4H265Aac);
        await Api.CreateDestinationAsync(destination);
        await Api.SetSourceForChannelAsync(channelIndex, source.Name);
        await Api.SetDestToChannelAsync(channelIndex, destination.Name);

        await Api.StartRecordAsync(channelIndex);
        await Eventually.UntilAsync(async cancellationToken => (await ReadChannelAsync(cancellationToken)).IsRecording,
            "The REST channel did not start recording.");
        await Task.Delay(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken);
        await Api.StopRecordAsync(channelIndex);
        await Eventually.UntilAsync(async cancellationToken => !(await ReadChannelAsync(cancellationToken)).IsRecording &&
            new FileInfo(recordingPath) is { Exists: true, Length: > 0 },
            $"Recording did not complete with a non-empty artifact: {recordingPath}");

        var media = new MediaInfo();
        try
        {
            media.Open(recordingPath);
            Assert.Equal("MPEG-4", media.Get(StreamKind.General, 0, "Format"));
        }
        finally
        {
            media.Close();
        }

        Task<ChannelRequest> ReadChannelAsync(CancellationToken cancellationToken) =>
            Client.GetAsync<ChannelRequest>($"channels/{channelIndex}", cancellationToken);
    }
}
