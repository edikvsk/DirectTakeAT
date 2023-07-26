using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTRest.Models;
using System.Text.Json;

namespace DTRest.Tests
{
    public class Utils
    {

        public static async Task ClearAllEntities()
        {

            bool result = false;

            try
            {
                string sources = await RestApiMethods.GetSources();
                List<Source>? sourcesList = JsonSerializer.Deserialize<List<Source>>(sources);
                for (int i = 0; i < sourcesList.Count; i++)
                {
                    await RestApiMethods.RemoveSource(0);
                }


                string dests = await RestApiMethods.GetDestinations();
                List<Destination> destList = JsonSerializer.Deserialize<List<Destination>>(dests);
                for (int i = 0; i < destList.Count; i++)
                {
                    await RestApiMethods.RemoveDest(0);
                }

                string presets = await RestApiMethods.GetPresets();
                List<Preset>? presetsList = JsonSerializer.Deserialize<List<Preset>>(presets);
                for (int i = 0; i < presetsList.Count; i++)
                {
                    await RestApiMethods.RemovePreset(0);
                }

                string conversionConfig = await RestApiMethods.GetConversionConfig();
                try
                {
                    ConversionSettings? convConfig = JsonSerializer.Deserialize<ConversionSettings>(conversionConfig);
                    if (convConfig.IsEnabled = true)
                    {
                        await RestApiMethods.SetConversionSettings(Environment.defaultConversionConfig);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong:" + ex.Message);
                }

                string s = await RestApiMethods.GetScheduleInfo();
                try
                {
                    ScheduleRequest? schedule = JsonSerializer.Deserialize<ScheduleRequest>(s);
                    if (schedule.IsEnabled = true)
                    {
                        await RestApiMethods.SetScheduleParameters(Environment.scheduleDefault);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Something went wrong:" + e.Message);
                }
                result = true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Something went wrong:" + e.Message);
            }


        }
    }

}
