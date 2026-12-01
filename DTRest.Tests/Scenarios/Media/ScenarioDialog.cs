using System.Text.Json;
using DTRest.Models;

namespace DTRest.Tests;

[Collection(DirectTakeCollection.Name)]
public sealed class ScenarioDialog(ITestOutputHelper output, DirectTakeStand stand) : RestTestBase(stand, output)
{
    [DirectTakeFact(Media = true)]
    public async Task CanAcknowledgeTheDialogWhenRemovingAPresetInUse()
    {
        var preset = Data.mp4H265Aac;
        await Api.CreatePresetAsync(preset);
        await Api.CreateDestinationAsync(Data.destinationMp4H265Aac);
        var entries = await Client.GetAsync<Preset[]>("presets", TestContext.Current.CancellationToken);
        var created = Assert.Single(entries, item => item.Name == preset.Name);

        var deletion = Api.RemovePresetAsync(created.Index);
        try
        {
            await Eventually.UntilAsync(async cancellationToken =>
            {
                var response = await Client.GetTextAsync("app/dialog", cancellationToken);
                if (!response.TrimStart().StartsWith('{'))
                    return false;
                using var dialog = JsonDocument.Parse(response);
                return dialog.RootElement.TryGetProperty("IsDialog", out var open) && open.ValueKind == JsonValueKind.True;
            }, "Removing a preset used by a destination did not open a dialog.");

            await Api.TakeActionAsync();
            await deletion;
            var remaining = await Client.GetAsync<Preset[]>("presets", TestContext.Current.CancellationToken);
            Assert.DoesNotContain(remaining, item => item.Name == preset.Name);
        }
        finally
        {
            if (!deletion.IsCompleted)
            {
                await Api.TakeActionAsync();
                await deletion;
            }
        }
    }
}
