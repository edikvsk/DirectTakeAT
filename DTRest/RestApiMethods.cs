using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Diagnostics;

namespace DTRest
{
    public class RestApiMethods
    {
        static Environment Environment { get; set; }
        // объявляем свойство класса типа HttpClient
        static HttpClient HttpClient { get; set; }
        // создаем конструктор 
        public RestApiMethods(HttpClient _httpClient)
        {
            HttpClient = _httpClient;
        }
        public static async Task<string> AppState()
        {
            Console.WriteLine(DateTime.Now + "\tGet App State has invoked");
            // определяем данные запроса
            using HttpRequestMessage stateRequest = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/state");
            // получаем ответ
            using HttpResponseMessage stateResponse = await HttpClient.SendAsync(stateRequest);
            // просматриваем данные ответа
            string status = stateResponse.StatusCode.ToString();
            Console.WriteLine($"Status: {status}\n");
            string response = stateResponse.ToString();
            // содержимое ответа
            Console.WriteLine($"App State request response: {response}");
            //return response;
            return status;
        }

        ///////////////////// Conversion ////////////////////////
        public static async Task<string> GetConversionSettings()
        {
            Console.WriteLine(DateTime.Now + "\tGet Conversion Settings has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/conversion-lists");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            
            string content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Content: {content}");
            return content;
        }

        public static async Task<string> SetConversionSettings()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Set Conversion Settings has invoked\n");
            string strToSend = JsonSerializer.Serialize(Environment.conversionSettings);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url+"/app/conversion-config"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine($"\nSetting conversion settings request response: {response}");
            string status = response.StatusCode.ToString();
            return status;
        }

        public static async Task<string> GetConversionConfig()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Conversion Config has invoked\n");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/conversion-config");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Conversion Config request response:" + content);
            return content;
        }

        ///////////////////// Preferences /////////////////////////////
  
        public static async Task GetPreferences()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Preferences Config has invoked\n");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/settings");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Preferences request content:" + content);
            Console.WriteLine($"Getting Preferences request response: {response}");
        }

        public static async Task UpdatePreferences()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Updating Preferences Config has invoked\n");
            string strToSend = JsonSerializer.Serialize(Environment.updPref);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url+"/app/settings"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            // содержимое ответа
            string responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Updating preferences response: {responseContent}. Status Code: {response.StatusCode}");
            Console.WriteLine($"Response: {response}");
        }

        ////// Project //////

        public static async Task StartProject()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStarting Project has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+"/app/new");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nStarting project response:" + content);
            Console.WriteLine($"Response: {response}");
        }

        public static async Task SaveProject()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Saving Project has invoked\n");
            string strToSend = JsonSerializer.Serialize(Environment.project);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url+"/app/save"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            string saveProjContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Saving project response: {saveProjContent}. Status Code: {response.StatusCode}");
            Console.WriteLine($"Response: {response}");
        }

        public static async Task LoadProject()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Loading Project has invoked\n");
            string strToSend = JsonSerializer.Serialize(Environment.project);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url+"/app/load"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            string saveProjContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Saving project response: {saveProjContent}. Status Code: {response.StatusCode}");
            Console.WriteLine($"Response: {response}");
        }

        //////////////// Recources ///////////////

        public static async Task GetCurrentRecources()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Current Resources has invoked\n");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/resources");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            var resources = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Resources request content:" + resources);
            Console.WriteLine($"Response: {response}");
        }

        public static async Task GetSyncRecInfo()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Synchronous Recording Info has invoked\n");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/sync");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Synchronous Recording Info response:" + content);
            Console.WriteLine($"Response: {response}");
        }

        ////// Schedule /////

        public static async Task GetScheduleInfo()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Schedule Info has invoked\n");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/schedule");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            var scheduleInfoContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Schedule Info response:" + scheduleInfoContent);
            Console.WriteLine($"Response: {response}");
        }

        public static async Task SetScheduleParameters()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Setting Schedule Parameters has invoked\n");
            string strToSend = JsonSerializer.Serialize(Environment.set_schedule);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url+"/app/schedule"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            string setScheduleContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Setting schedule parameters response: {setScheduleContent}. Status Code: {response.StatusCode}");
        }

        public static async Task GetMessageState()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Message State has invoked\n");
            using HttpRequestMessage getMessageStateRequest = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/dialog");
            using HttpResponseMessage getMessageStateResponse = await HttpClient.SendAsync(getMessageStateRequest);
            Console.WriteLine($"\nStatus: {getMessageStateResponse.StatusCode}\n");
            var messageStateContent = await getMessageStateResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Message State response:" + messageStateContent);
        }

        public static async Task TakeAction()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Taking Action For The Message has invoked\n");
            using HttpRequestMessage takeActionRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/app/dialog/ok");
            using HttpResponseMessage takeActionResponse = await HttpClient.SendAsync(takeActionRequest);
            Console.WriteLine($"\nStatus: {takeActionResponse.StatusCode}\n");
            var actionContent = await takeActionResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nTaking Action For The Message response:" + actionContent);
        }

        ///////////////////////////////////////////////// Devices ////////////////////////////////////////////////////////////////

        public static async Task<string> GetAudioDevices()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Get Audio Device has invoked\n");
            //запрос на получение аудиодевайсов
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/devices/audio");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string audioDevices = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            Console.WriteLine($"\nGet Audio devices request response: {response}");
            Console.WriteLine("Audio Devices: " + audioDevices);
            return audioDevices;
        }

        public static async Task<string> GetVideoDevices()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet Video Device has invoked");
            //запрос на получение видеодевайсов
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/devices/video");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string videoDevices = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine("\nGet Video Devices request response:" + videoDevices);
            return videoDevices;
        }

        ///////////////////////////////////////////////// Sources ////////////////////////////////////////////////////////////////

        public static async Task<string> CreateNewSource()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreate New Source has invoked");
            string strToSend = JsonSerializer.Serialize(Environment.source);
            // отправляем запрос
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Program.url+"/sources"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine($"Create new source response: {response}. Status Code: {response.StatusCode}");
            string status = response.StatusCode.ToString();
            return status;
        }

        public static async Task<string> CreateNDISource()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreate NDI Source has invoked");
            string strToSend = JsonSerializer.Serialize(Environment.ndi_source);
            // отправляем запрос
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Program.url + "/sources"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine($"Create new source response: {response}. Status Code: {response.StatusCode}");
            string status = response.StatusCode.ToString();
            return status;
        }

        public static async Task<string> GetSource()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet Source has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/sources/1");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {status}\n");
            // содержимое ответа
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Response: {response}");
            Console.WriteLine($"\nGet Source request content: {content}");
            return content;
        }

        public static async Task<List<Source>> GetSources()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet All Sources has invoked");
            using HttpRequestMessage sourcesRequest = new HttpRequestMessage(HttpMethod.Get, Program.url+"/sources");

            using HttpResponseMessage sourcesResponse = await HttpClient.SendAsync(sourcesRequest);
            Console.WriteLine($"Status: {sourcesResponse.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine("\nGet All Sources request response:");
            List<Source> sourcesList = new List<Source>();
            try
            {
                sourcesList = await sourcesResponse.Content.ReadFromJsonAsync<List<Source>>();
                foreach (Source s in sourcesList)
                {
                    Console.WriteLine($"Name: {s.Name}. Index: {s.Index}. Device: {s.Device}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return sourcesList;
        }

        //public static async Task<string> UpdateSource(List<Source> sources)
        public static async Task<string> UpdateSource()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tSource Changing has invoked");
            string strToSend = JsonSerializer.Serialize(Environment.upd_ndi_source);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                //RequestUri = new Uri(Program.url + $"/sources/{sources[1].Index}"),
                RequestUri = new Uri(Program.url + $"/sources/1"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine("\n NDI Source Editing request response:");
            string editSourceContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"\nContent: {editSourceContent}");
            var source = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Edit source response: {response}");
            string resp = response.StatusCode.ToString();
            return resp;
        }

        public static async Task<string> RemoveSource()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tRemove source");
            using HttpRequestMessage deleteRequest = new HttpRequestMessage(HttpMethod.Delete, Program.url+"/sources/0");
            using HttpResponseMessage deleteResponse = await HttpClient.SendAsync(deleteRequest);
            Console.WriteLine($"Status: {deleteResponse.StatusCode}\n");
            var contentResponse = await deleteResponse.Content.ReadAsStringAsync();
            string resp = deleteResponse.StatusCode.ToString();
            // содержимое ответа
            Console.WriteLine("\nRemove request response: " + deleteResponse);
            return resp;
        }


        ///////////////////////////////////////////////// Presets ////////////////////////////////////////////////////////////////

        public static async Task<string> CreatePreset()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreate New Preset has invoked");
            // отправляемый объект
            string strToSend = JsonSerializer.Serialize(Environment.preset);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Program.url+"/presets"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine($"\nAdd New Preset request response: {response}");
            return status;
        }

        public static async Task CreatePreset2()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreate Second Preset has invoked");

            // отправляемый объект 
           

            string strToSend = JsonSerializer.Serialize(Environment.second_preset);
            // отправляем запрос
            //using var response = await HttpClient.PostAsync(Program.url+"/sources", content);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Program.url+"/presets"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine($"\nAdd Second Preset request response: {response}");
        }

        //запрос для создания preset-а для сценария TestRecordingOneSource 
        public static async Task<string> CreatePreset3()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreate New Preset has invoked");
            // отправляемый объект
            string strToSend = JsonSerializer.Serialize(Environment.mp4_h265_aac);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Program.url + "/presets"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine($"\nAdd New Preset request response: {response}");
            return status;
        }

        public static async Task<string> UpdatePreset()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tUpdating Preset has invoked");
            string strToSend = JsonSerializer.Serialize(Environment.updatedPreset);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url+"/presets/0"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string contentResponse = response.Content.ToString();
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine($"\nUpdate Preset request response: {response}");
            return status;
        }

        public static async Task<string> GetPreset()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Preset with current index has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/presets/0");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            string preset = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"\nGetting Specific Preset request content: {preset} ");
            Console.WriteLine($"Response: {response}");
            return preset;
        }

        /*public static async Task<string> GetSource()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet Source has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + "/sources/0");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {status}\n");
            // содержимое ответа
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Response: {response}");
            Console.WriteLine($"\nGet Source request content: {content}");
            return content;
        } */

        public static async Task<string> GetPresets()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet All Presets has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/presets");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            string presetsList = await response.Content.ReadAsStringAsync(); ;
            /*try
            {
                presetsList = await response.Content.ReadAsStringAsync();
                foreach (Preset p in presetsList)
                {
                    Console.WriteLine($"Index: {p.Index}. Name: {p.Name}. Config: {p.Config}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }*/
            Console.WriteLine("\nGetting presets response:" + presetsList);
            return presetsList;
            
        }

        public static async Task<string> GetEncodingContainers() 
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Encoding Containers has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/presets/0/formats");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            string encodingContainers = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Encoding Containers response:" + encodingContainers);
            return encodingContainers;
        }

        public static async Task GetVideoCodecs()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Video Codecs has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/presets/0/videoCodecs");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var videoCodecs = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Video Codecs response:" + videoCodecs);
            Console.WriteLine($"Response: {response}");
        }

        public static async Task GetAudioCodecs()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Audio Codecs has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/presets/0/audioCodecs");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var videoCodecs = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Audio Codecs response:" + videoCodecs);
            Console.WriteLine($"Response: {response}");
        }

        public static async Task GetTimecodes()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Timecodes has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/presets/0/timecodes");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Timecodes response:" + content);
            Console.WriteLine($"Response: {response}");
        }

        public static async Task<string> RemovePreset()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tDeleting Preset has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, Program.url+"/presets/0");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            // содержимое ответа
            Console.WriteLine("\nRemove preset response: " + content);
            return status;
        }

        ///////////////////////////////////////////////// Destinations ////////////////////////////////////////////////////////////////

        public static async Task<string> CreateDestination()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreating New Destination  has invoked");
            // отправляемый объект 
            string strToSend = JsonSerializer.Serialize(Environment.destination);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Program.url+"/destinations"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status code: {statusCode}\n");
            Console.WriteLine($"Create new destination response: {response}");
            return statusCode; 
        }

        public static async Task CreateDestination2()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreating Second Destination  has invoked");

            // отправляемый объект 
            DestinationRequest my_destination = new(
                "my_second_destination",
                "C:\\Users\\makho\\Videos\\DirectTake",
                "Local File Recording",
                null,
                null,
                "{source_name}-{hour}-{minute}-",
                false,
                "00:00:00",
                "my_second_preset",
                "Do nothing",
                null);

            string strToSend = JsonSerializer.Serialize(my_destination);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Program.url+"/destinations"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine("\nAdd Second Destination request response:");
            Console.WriteLine("\nContent");
            string createDestContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine(createDestContent);
            var preset = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Create second destination response: {response}. Status Code: {response.StatusCode}");
        }

        public static async Task<string> CreateDestination3()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreating New Destination  has invoked");
            // отправляемый объект 
            string strToSend = JsonSerializer.Serialize(Environment.destination_mp4_h265_aac);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Program.url + "/destinations"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status code: {statusCode}\n");
            Console.WriteLine($"Create new destination response: {response}");
            return statusCode;
        }

        public static async Task UpdateDest()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tEditing New Destination  has invoked");
            string strToSend = JsonSerializer.Serialize(Environment.updatedDest);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url+"/destinations/0"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Update destination response: {response}");
        }

        public static async Task GetOneDest()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Destination has invoked");
            using HttpRequestMessage destRequest = new HttpRequestMessage(HttpMethod.Get, Program.url+"/destinations/0/");
            using HttpResponseMessage destResponse = await HttpClient.SendAsync(destRequest);
            Console.WriteLine($"Status: {destResponse.StatusCode}\n");
            var dest = await destResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Destination response:" + dest);
        }

        public static async Task GetAllDest()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting All Destinations has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/destinations/");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            Console.WriteLine($"\nGetting All Destinations response: {response}");
        }

        public static async Task DeleteDest()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tDeleting Destination has invoked");
            using HttpRequestMessage deleteDestRequest = new HttpRequestMessage(HttpMethod.Delete, Program.url+"/destinations/0");
            using HttpResponseMessage deleteDestResponse = await HttpClient.SendAsync(deleteDestRequest);
            Console.WriteLine($"Status: {deleteDestResponse.StatusCode}\n");
            var contentResponse = await deleteDestResponse.Content.ReadAsStringAsync();
            // содержимое ответа
            Console.WriteLine("\nRemove preset response: " + contentResponse);
        }


        ///////////////////////////////////////////////// Channels ////////////////////////////////////////////////////////////////


        public static async Task GetAllChannels()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting All Channels has invoked");
            using HttpRequestMessage allChannelsRequest = new HttpRequestMessage(HttpMethod.Get, Program.url+"/channels/");
            using HttpResponseMessage allChannelsResponse = await HttpClient.SendAsync(allChannelsRequest);
            Console.WriteLine($"Status: {allChannelsResponse.StatusCode}\n");
            var allChannelsContent = await allChannelsResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nAll Channels request response: " + allChannelsContent);
        }

        public static async Task<string> SetSourceForChannel()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tSetting Source for Channel has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/0/set-source/webcam_source");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            var contentResponse = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nSet source request response: " + contentResponse);
            return statusCode;
        }

        public static async Task SetSourceForChannel2()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tSetting VT Source for Channel has invoked");
            using HttpRequestMessage setSourceForChannelRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/1/set-source/VT_source");
            using HttpResponseMessage setSourceForChannelResponse = await HttpClient.SendAsync(setSourceForChannelRequest);
            Console.WriteLine($"Status: {setSourceForChannelResponse.StatusCode}\n");
            var contentResponse = await setSourceForChannelResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nSet VT source request response: " + contentResponse);
        }

        public static async Task RemoveSourceFromChannel()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tRemoving VT Source from Channel has invoked");
            using HttpRequestMessage removeSourceForChannelRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/1/unset-source/");
            using HttpResponseMessage removeSourceForChannelResponse = await HttpClient.SendAsync(removeSourceForChannelRequest);
            Console.WriteLine($"Status: {removeSourceForChannelResponse.StatusCode}\n");
            var contentResponse = await removeSourceForChannelResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nRemove source request response: " + contentResponse);
        }

        public static async Task GetChannelStat()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Channel Stat has invoked");
            using HttpRequestMessage getChannelStatRequest = new HttpRequestMessage(HttpMethod.Get, Program.url+"/channels/0");
            using HttpResponseMessage getChannelStatResponse = await HttpClient.SendAsync(getChannelStatRequest);
            Console.WriteLine($"Status: {getChannelStatResponse.StatusCode}\\n");
            var contentResponse = await getChannelStatResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting channel stat request response: " + contentResponse);

        }

        public static async Task SetGridSize()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Grid Size has invoked");
            using HttpRequestMessage setGridSizeRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/count/9");
            using HttpResponseMessage setGridSizeResponse = await HttpClient.SendAsync(setGridSizeRequest);
            var contentResponse = await setGridSizeResponse.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {setGridSizeResponse.StatusCode}\n. Set grid size request response" + contentResponse);
        }

        public static async Task GetPreview()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Channel Preview has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/channels/0/preview");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var previewContent = await response.Content.ReadAsStringAsync();
            var bytes = Convert.FromBase64String(previewContent);
            using (var imageFile = new FileStream(Environment.urlSaveImage, FileMode.Create))
            {
                imageFile.Write(bytes, 0, bytes.Length);
                imageFile.Flush();
            }
            Console.WriteLine($"\nGet preview source request response: {response}");
        }

        public static async Task<string> AddDestToChannel()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tAdding Destination to Channel has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+ "/channels/0/add-dest/destination_mp4_h265_aac");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            var responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nAdding channel destination request response: " + responseContent);
            return statusCode;
        }

        public static async Task AddDestToChannel2()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tAdding Destination to VT Channel has invoked");
            using HttpRequestMessage addDestToChRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/1/add-dest/my_second_destination");
            using HttpResponseMessage addDestToChResponse = await HttpClient.SendAsync(addDestToChRequest);
            Console.WriteLine($"Status: {addDestToChResponse.StatusCode}\n");
            var responseContent = await addDestToChResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nAdding channel destination request response: " + responseContent);
        }

        public static async Task DeleteDestinationFromChannel()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tDeleting Destination from channel has invoked");
            using HttpRequestMessage delChDestRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/1/delete-dest/my_second_destination");
            using HttpResponseMessage delChDestResponse = await HttpClient.SendAsync(delChDestRequest);
            Console.WriteLine($"Status: {delChDestResponse.StatusCode}\n");
            var responseContent = await delChDestResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nDeleting channel destination request response: " + responseContent);
        }

        public static async Task<string> StartRecord()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStarting Recording has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/0/rec-start");
            HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nStarting Recording request response: " + content);
            return statusCode;
        }

        public static async Task PauseRecord()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tPausing Record has invoked");
            using HttpRequestMessage pauseRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/0/rec-pause");
            using HttpResponseMessage pauseResponse = await HttpClient.SendAsync(pauseRequest);
            Console.WriteLine($"Status: {pauseResponse.StatusCode}\n");
            var pauseResponseContent = await pauseResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nPausing record response: " + pauseResponseContent);
        }

        public static async Task<string> StopRecord()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStoping Recording has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/0/rec-stop");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nStarting Recording request response: " + content);
            return statusCode;
        }

        public static async Task EnableInSync()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tEnabling in Sync first source has invoked");
            using HttpRequestMessage enableInSyncRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/0/sync-on");
            using HttpResponseMessage enableInSyncResponse = await HttpClient.SendAsync(enableInSyncRequest);
            Console.WriteLine($"Status: {enableInSyncResponse.StatusCode}\n");
            var enableInSyncResponseContent = await enableInSyncResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nEnabling in sync first channel response: " + enableInSyncResponseContent);
        }

        public static async Task EnableInSync2()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tEnabling in Sync second source has invoked");
            using HttpRequestMessage enableInSyncRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/1/sync-on");
            using HttpResponseMessage enableInSyncResponse = await HttpClient.SendAsync(enableInSyncRequest);
            Console.WriteLine($"Status: {enableInSyncResponse.StatusCode}\n");
            var enableInSyncResponseContent = await enableInSyncResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nEnabling in sync second channel response: " + enableInSyncResponseContent);
        }

        public static async Task DisableInSync()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tDisabling in Sync source has invoked");
            using HttpRequestMessage disableInSyncRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/1/sync-off");
            using HttpResponseMessage disableInSyncResponse = await HttpClient.SendAsync(disableInSyncRequest);
            Console.WriteLine($"Status: {disableInSyncResponse.StatusCode}\n");
            var disableInSyncResponseContent = await disableInSyncResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nDisabling in sync second channel response: " + disableInSyncResponseContent);
        }

        public static async Task SyncRecStart()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStarting Sync Record has invoked");
            using HttpRequestMessage syncRecStartRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/sync-rec-start");
            using HttpResponseMessage syncRecStartResponse = await HttpClient.SendAsync(syncRecStartRequest);
            Console.WriteLine($"Status: {syncRecStartResponse.StatusCode}\n");
            var syncRecStartResponseContent = await syncRecStartResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nStarting sync record response: " + syncRecStartResponseContent);
        }

        public static async Task SyncRecPause()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tPausing Sync Record has invoked");
            using HttpRequestMessage syncRecPauseRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/sync-rec-pause");
            using HttpResponseMessage syncRecPauseResponse = await HttpClient.SendAsync(syncRecPauseRequest);
            Console.WriteLine($"Status: {syncRecPauseResponse.StatusCode}\n");
            var syncRecPauseResponseContent = await syncRecPauseResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nPausing sync record response: " + syncRecPauseResponseContent);
        }

        public static async Task SyncRecStop()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStoping Sync Record has invoked");
            using HttpRequestMessage syncRecStopRequest = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/sync-rec-stop");
            using HttpResponseMessage syncRecStopResponse = await HttpClient.SendAsync(syncRecStopRequest);
            Console.WriteLine($"Status: {syncRecStopResponse.StatusCode}\n");
            var syncRecStopResponseContent = await syncRecStopResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nStoping sync record response: " + syncRecStopResponseContent);
        }
    }
}
