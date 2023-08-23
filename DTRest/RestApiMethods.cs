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

        public static async Task<string> GetAppState()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet App State has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + "/app/state");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string states = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine("\nGet Video Devices request response:" + states);
            return states;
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

        public static async Task<string> SetConversionSettings(ConversionSettings? convSettings)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Set Conversion Settings has invoked\n");
            string strToSend = JsonSerializer.Serialize(convSettings?? Environment.conversionSettings);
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

        public static async Task<string> GetPreferences()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Preferences Config has invoked\n");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + "/app/settings");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Preferences request content:" + content);
            Console.WriteLine($"Getting Preferences request response: {response}");
            return content;
        }

        public static async Task<string> UpdatePreferences(Preferences? preferences)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tUpdating Preset has invoked");
            string strToSend = JsonSerializer.Serialize(preferences ?? Environment.updatedPreferences);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url + "/app/settings"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string contentResponse = response.Content.ToString();
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            Console.WriteLine($"\nUpdate Preferences request response: {response}");
            return status;
        }

        ////// Project //////

        public static async Task<string> StartProject()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStarting Project has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+"/app/new");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString(); 
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nStarting project response:" + content);
            Console.WriteLine($"\nResponse: {response}");
            Console.WriteLine($"\nStatus: {statusCode}\n");
            return statusCode;
        }

        public static async Task<string> SaveProject()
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
            string statusCode = response.StatusCode.ToString();
            string saveProjContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Saving project response: {saveProjContent}. Status Code: {statusCode}");
            Console.WriteLine($"Response: {response}");
            return statusCode;
        }

        public static async Task<string> LoadProject()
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
            string statusCode = response.StatusCode.ToString();
            string saveProjContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {statusCode}\n");
            Console.WriteLine($"Saving project response: {saveProjContent}");
            Console.WriteLine($"Response: {response}");
            return statusCode;
        }

        //////////////// Recources ///////////////

        public static async Task<string> GetCurrentRecources()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Current Resources has invoked\n");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + "/app/resources");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            var resources = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Resources request content:" + resources);
            Console.WriteLine($"Response: {response}");
            return resources;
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

        public static async Task<string> GetScheduleInfo()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Schedule Info has invoked\n");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/app/schedule");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"\nStatus: {response.StatusCode}\n");
            string content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Schedule Info response:" + content);
            return content;
        }

        public static async Task<string> SetScheduleParameters(ScheduleRequest? schedule)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Setting Schedule Parameters has invoked\n");
            string strToSend = JsonSerializer.Serialize(schedule?? Environment.scheduleAllChannels);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url+"/app/schedule"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            string respContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Setting schedule parameters response: {respContent}. Status Code: {statusCode}");
            return statusCode;
        }

        public static async Task<string> GetMessageState()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\t Getting Message State has invoked\n");
            using HttpRequestMessage getMessageStateRequest = new HttpRequestMessage(HttpMethod.Get, Program.url + "/app/dialog");
            using HttpResponseMessage getMessageStateResponse = await HttpClient.SendAsync(getMessageStateRequest);
            Console.WriteLine($"\nStatus: {getMessageStateResponse.StatusCode}\n");
            var messageStateContent = await getMessageStateResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Message State response:" + messageStateContent);
            return messageStateContent;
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

        public static async Task<string> CreateNewSource(SourceRequest? sourceRequest)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreate New Source has invoked");
            string strToSend = JsonSerializer.Serialize(sourceRequest?? Environment.source);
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

        public static async Task<string> CreateNDISource(NDISourceRequest? ndiSourceRequest)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreate New Source has invoked");
            string strToSend = JsonSerializer.Serialize(ndiSourceRequest ?? Environment.ndi_source2);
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

        public static async Task<string> GetSource(int sourceIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet Source has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+ $"/sources/{sourceIndex}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {status}\n");
            // содержимое ответа
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Response: {response}");
            Console.WriteLine($"\nGet Source request content: {content}");
            return content;
        }

        public static async Task<string> GetSources()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet All Sources has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/sources");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            string sourcesList = await response.Content.ReadAsStringAsync(); 
            Console.WriteLine("\nGet All Sources request response:" + sourcesList);
            return sourcesList;
        }

        //public static async Task<string> UpdateSource(List<Source> sources)
        public static async Task<string> UpdateSource(int sourceIndex, SourceRequest? sourceRequest)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tSource Changing has invoked");
            string strToSend = JsonSerializer.Serialize(sourceRequest ?? Environment.source);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url + $"/sources/{sourceIndex}"),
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

        public static async Task<string> RemoveSource(int sourceIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tRemove source");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, Program.url + $"/sources/{sourceIndex}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            // содержимое ответа
            Console.WriteLine("\nRemove request status: " + statusCode, response.StatusCode);
            Console.WriteLine("\nRemove request response: " + response);
            return statusCode;
        }


        ///////////////////////////////////////////////// Presets ////////////////////////////////////////////////////////////////

        public static async Task<string> CreatePreset(PresetRequest? presetRequest)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreate New Preset has invoked");
            // отправляемый объект
            string strToSend = JsonSerializer.Serialize(presetRequest?? Environment.preset);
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

        public static async Task<string> UpdatePreset(int presetIndex, PresetRequest? presetRequest)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tUpdating Preset has invoked");
            string strToSend = JsonSerializer.Serialize(presetRequest?? Environment.updatedPreset);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url + $"/presets/{presetIndex}"),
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

        public static async Task<string> GetPreset(int presetIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Preset with current index has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/presets/{presetIndex}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            string preset = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"\nGetting Specific Preset request content: {preset} ");
            Console.WriteLine($"Response: {response}");
            return preset;
        }

        public static async Task<string> GetPresets()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGet All Presets has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/presets");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            // содержимое ответа
            string presetsList = await response.Content.ReadAsStringAsync(); 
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

        public static async Task<string> GetEncodingContainers(int presetIndex) 
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Encoding Containers has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/presets/{presetIndex}/formats");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            string encodingContainers = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Encoding Containers response:" + encodingContainers);
            return encodingContainers;
        }

        public static async Task<string> GetVideoCodecs(int presetIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Video Codecs has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/presets/{presetIndex}/videoCodecs");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var videoCodecs = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Video Codecs response:" + videoCodecs);
            Console.WriteLine($"Response: {response}");
            return videoCodecs;
        }

        public static async Task<string> GetVideoCodecsResponce(int presetIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Video Codecs has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/presets/{presetIndex}/videoCodecs");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {status}\n");
            var videoCodecs = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Video Codecs response:" + videoCodecs);
            Console.WriteLine($"Response: {response}");
            return status;
        }

        public static async Task<string> GetAudioCodecs(int presetIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Audio Codecs has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/presets/{presetIndex}/audioCodecs");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var audioCodecs = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Audio Codecs response:" + audioCodecs);
            Console.WriteLine($"Response: {response}");
            return audioCodecs;
        }

        public static async Task<string> GetAudioCodecsResponce(int presetIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Audio Codecs has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/presets/{presetIndex}/audioCodecs");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {status}\n");
            var audioCodecs = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Audio Codecs response:" + audioCodecs);
            Console.WriteLine($"Response: {response}");
            return status;
        }

        public static async Task<string> GetTimecodes(int presetIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Timecodes has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/presets/{presetIndex}/timecodes");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Timecodes response:" + content);
            Console.WriteLine($"Response: {response}");
            return content;
        }

        public static async Task<string> RemovePreset(int presetIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tDeleting Preset has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, Program.url + $"/presets/{presetIndex}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {status}\n");
            var content = await response.Content.ReadAsStringAsync();
            // содержимое ответа
            Console.WriteLine("\nRemove preset response: " + content);
            return status;
        }

        ///////////////////////////////////////////////// Destinations ////////////////////////////////////////////////////////////////

        public static async Task<string> CreateDestination(DestinationRequest? destinationRequest)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tCreating New Destination  has invoked");
            // отправляемый объект 
            string strToSend = JsonSerializer.Serialize(destinationRequest?? Environment.destination);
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


        public static async Task<string> UpdateDest(int destIndex, DestinationRequest? destinationRequest)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tEditing New Destination  has invoked");
            string strToSend = JsonSerializer.Serialize(destinationRequest?? Environment.updatedDest);
            var content = new System.Net.Http.StringContent(strToSend, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(Program.url + $"/destinations/{destIndex}"),
                Content = content
            };
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Update destination response: {response}");
            string statusCode = response.StatusCode.ToString();
            return statusCode;
        }

        public static async Task<string> GetDestination(int destIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Destination has invoked");
            using HttpRequestMessage destRequest = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/destinations/{destIndex}");
            using HttpResponseMessage destResponse = await HttpClient.SendAsync(destRequest);
            Console.WriteLine($"Status: {destResponse.StatusCode}\n");
            var dest = await destResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting Destination response:" + dest);
            return dest;
        }
        
        public static async Task<string> GetDestinations()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting All Destinations has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url+"/destinations/");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            Console.WriteLine($"Status: {response.StatusCode}\n");
            Console.WriteLine($"\nGetting All Destinations response: {response}");
            string destList = await response.Content.ReadAsStringAsync();
            return destList;
        }

        public static async Task<string> RemoveDest(int destIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tDeleting Destination has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, Program.url + $"/destinations/{destIndex}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status:" + statusCode);
            Console.WriteLine("\nRemove preset response: " + content);
            return statusCode;
        }


        ///////////////////////////////////////////////// Channels ////////////////////////////////////////////////////////////////


        public static async Task<string> GetAllChannels()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting All Channels has invoked");
            using HttpRequestMessage allChannelsRequest = new HttpRequestMessage(HttpMethod.Get, Program.url + "/channels/");
            using HttpResponseMessage allChannelsResponse = await HttpClient.SendAsync(allChannelsRequest);
            Console.WriteLine($"Status: {allChannelsResponse.StatusCode}\n");
            var allChannelsContent = await allChannelsResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nAll Channels request response: " + allChannelsContent);
            return allChannelsContent;
        }

        public static async Task<string> SetSourceForChannel(int channelIndex, string sourceName)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tSetting Source for Channel has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+$"/channels/{channelIndex}/set-source/{sourceName}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            Console.WriteLine("\nSet source request response: " + content);
            return statusCode;
        }

        public static async Task<string> RemoveSourceFromChannel(int channelIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tRemoving VT Source from Channel has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/{channelIndex}/unset-source/");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            Console.WriteLine("\nRemove source request response: " + content);
            return statusCode;
        }

        public static async Task<string> GetChannelStat(int channelIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Channel Stat has invoked");
            using HttpRequestMessage getChannelStatRequest = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/channels/{channelIndex}");
            using HttpResponseMessage getChannelStatResponse = await HttpClient.SendAsync(getChannelStatRequest);
            string statusCode = getChannelStatResponse.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\\n");
            var contentResponse = await getChannelStatResponse.Content.ReadAsStringAsync();
            Console.WriteLine("\nGetting channel stat request response: " + contentResponse);
            return contentResponse;
        }


        public static async Task<string> SetGridSize(int index)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Grid Size has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/count/{index}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            string status = response.StatusCode.ToString();
            Console.WriteLine($"Status: {response.StatusCode}\n. Set grid size request response" + content);
            return status;
        }

        public static async Task<string> GetPreview(int index)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tGetting Channel Preview has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Program.url + $"/channels/{index}/preview");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            var previewContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}\n");
            Console.WriteLine($"\nGet preview source request response: {response}");
            return previewContent;
        }

        public static async Task<string> SetDestToChannel(int channelIndex, string destName)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tAdding Destination to Channel has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/{channelIndex}/add-dest/{destName}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            var responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nAdding channel destination request response: " + responseContent);
            return statusCode;
        }

        public static async Task<string> DeleteDestinationFromChannel(int channelIndex, string destName)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tDeleting Destination from channel has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/{channelIndex}/delete-dest/{destName}");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {statusCode}\n");
            Console.WriteLine("\nDeleting channel destination request response: " + content);
            return statusCode;
        }

        public static async Task<string> StartRecord(int sourceIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStarting Recording has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/{sourceIndex}/rec-start");
            HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nStarting Recording request response: " + content);
            return statusCode;
        }

        public static async Task<string> PauseRecord(int channelIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tPausing Record has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/{channelIndex}/rec-pause");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {statusCode}\n");
            Console.WriteLine("\nPausing record response: " + content);
            return statusCode;
        }

        public static async Task<string> StopRecord(int sourceIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStoping Recording has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/{sourceIndex}/rec-stop");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            Console.WriteLine($"Status: {statusCode}\n");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nStarting Recording request response: " + content);
            return statusCode;
        }

        public static async Task<string> EnableInSync(int channel_index)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tEnabling in Sync first source has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/{channel_index}/sync-on");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nEnabling channel in sync status: " + statusCode);
            Console.WriteLine("\nEnabling channel in sync response: " + content);
            return statusCode;
        }

        public static async Task<string> DisableInSync(int channelIndex)
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tDisabling in Sync source has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url + $"/channels/{channelIndex}/sync-off");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {statusCode}\n");
            Console.WriteLine("\nDisabling in sync second channel response: " + content);
            return statusCode;
        }

        public static async Task<string> SyncRecStart()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStarting Sync Record has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/sync-rec-start");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nStarting sync record status: " + statusCode);
            Console.WriteLine("\nStarting sync record response: " + content);
            return statusCode;
        }

        public static async Task<string> SyncRecPause()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tPausing Sync Record has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/sync-rec-pause");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nPausing sync record status: " + statusCode);
            Console.WriteLine("\nPausing sync record response: " + content);
            return statusCode;
        }

        public static async Task<string> SyncRecStop()
        {
            Console.WriteLine("\n\n" + DateTime.Now + "\tStoping Sync Record has invoked");
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, Program.url+"/channels/sync-rec-stop");
            using HttpResponseMessage response = await HttpClient.SendAsync(request);
            string statusCode = response.StatusCode.ToString();
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\nStoping sync record status: " + statusCode);
            Console.WriteLine("\nStoping sync record response: " + content);
            return statusCode;
        }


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
                List<Destination>? destList = JsonSerializer.Deserialize<List<Destination>>(dests);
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
                    ScheduleRequest schedule = JsonSerializer.Deserialize<ScheduleRequest>(s);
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
