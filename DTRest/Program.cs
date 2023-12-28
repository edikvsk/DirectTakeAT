using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using DTRest.Models;
using MPLATFORMLib;




namespace DTRest
{

    class Program
    {
        internal static string url = "http://localhost:9531/api";
        //internal static string url = "http://localhost:5000/api";
        static HttpClient httpClient = new HttpClient();

        static async Task Main()
        {
            string stateContent;
            List<Device> audioDev = new List<Device>();
            List<Device> videoDev = new List<Device>();
            List<Source> sourcesList = new List<Source>();

            //httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer perm:edb98000-3f93-4a24-b983-1b84f530fea1");
            //httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer perm:4cee1ead-a3f0-4952-957c-4f5daa729bea"); // old token
            httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer perm:e1a4aa67-dc28-433a-ad0d-8faf01bb881a"); // new demostand auth token
            //httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer perm:411b1b7d-2971-42a9-9a0f-9a4503cbe6a9"); 
            RestApiMethods restApiMethods = new RestApiMethods(httpClient);

            ///////////////////////////////////////////////// Вызовы методов ////////////////////////////////////////////////////////////////
            await RestApiMethods.GetAppState();

            //stateContent = await RestApiMethods.AppState();
            //videoDev =
            //await RestApiMethods.GetVideoDevices();
            //await RestApiMethods.GetAudioDevices();
            //await RestApiMethods.CreateNewSource(Environment.source);
            //await RestApiMethods.CreateNDISource();
            //await RestApiMethods.GetSource();
            //sourcesList = await RestApiMethods.GetSources();
            //Thread.Sleep(3000);
            //await RestApiMethods.UpdateSource();
            //await RestApiMethods.RemoveSource();
            //await RestApiMethods.CreatePreset(Environment.mp4_h265_aac);
            //await RestApiMethods.UpdatePreset();
            //await RestApiMethods.GetPreset();
            //await RestApiMethods.GetPresets();
            //await RestApiMethods.GetEncodingContainers();
            //await RestApiMethods.GetVideoCodecs();
            //await RestApiMethods.GetAudioCodecs();
            //await RestApiMethods.GetTimecodes();
            //await RestApiMethods.DeletePreset();
            //await RestApiMethods.CreateDestination(Environment.destUdpHevcAac);
            //await RestApiMethods.CreateDestination(Environment.destination_mp4_h265_aac); 
            //await RestApiMethods.ClearAllEntities();
            //await RestApiMethods.UpdateDest();
            //await RestApiMethods.GetOneDest();
            //await RestApiMethods.GetAllDest();
            //await RestApiMethods.DeleteDest();
            //await RestApiMethods.GetAllChannels();
            //await RestApiMethods.SetSourceForChannel();
            //await RestApiMethods.SetSourceForChannel2();
            //await RestApiMethods.GetPreview();
            //await RestApiMethods.AddDestToChannel();
            //await RestApiMethods.AddDestToChannel2();
            //await RestApiMethods.DeleteDestinationFromChannel();
            //await RestApiMethods.StartRecord(1);
            //Thread.Sleep(5000);
            //await RestApiMethods.PauseRecord();
            //await RestApiMethods.StopRecord();
            //await RestApiMethods.EnableInSync();
            //await RestApiMethods.EnableInSync2();
            //await RestApiMethods.DisableInSync();
            //await RestApiMethods.RemoveSourceFromChannel();
            //await RestApiMethods.GetConversionSettings();
            //await RestApiMethods.SetConversionSettings();
            //await RestApiMethods.SyncRecStart();
            //Thread.Sleep(5000);
            //await RestApiMethods.SyncRecPause();
            //Thread.Sleep(3000);
            // await RestApiMethods.SyncRecStart();
            // Thread.Sleep(5000);
            //await RestApiMethods.SyncRecStop();
            //await RestApiMethods.GetSyncRecInfo();
            //await RestApiMethods.GetConversionConfig();
            //await RestApiMethods.ClearAllEntities();
            //await RestApiMethods.GetPreferences();
            //await RestApiMethods.UpdatePreferences();
            //await RestApiMethods.GetCurrentRecources();
            //await RestApiMethods.GetChannelStat();
            //await RestApiMethods.SetGridSize(1);
            //await RestApiMethods.GetScheduleInfo();
            //await RestApiMethods.SetScheduleParameters();
            //await RestApiMethods.SaveProject();
            //await RestApiMethods.StartProject();
            //await RestApiMethods.LoadProject();
            //Thread.Sleep(5000);
            //await RestApiMethods.GetMessageState();
            //Thread.Sleep(5000);
            //await RestApiMethods.TakeAction();
            //await RestApiMethods.ClearAllEntities();

        }
    }
}
