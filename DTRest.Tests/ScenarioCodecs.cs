using DTRest.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;
using XUnit.Project.Attributes;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    public class ScenarioCodecs
    {
        private readonly ITestOutputHelper output;

        public ScenarioCodecs(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(000)]
        public async void GetLocalEncodingContainers()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string result = await RestApiMethods.GetEncodingContainers(0);
            bool isEqual = false;
            try
            {
                string[] encodingContainers = JsonSerializer.Deserialize<string[]>(result);
                isEqual = Enumerable.SequenceEqual(Environment.localContainers, encodingContainers);
                output.WriteLine($"Required containers:\n{string.Join(",\n", Environment.localContainers)}");
                output.WriteLine($"\nResponse:\n{string.Join(",\n", result)}");
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            // Assert
            Assert.True(isEqual);
            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(000)]
        public async void GetNetworkEncodingContainers()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.udpHevcAac);
            string result = await RestApiMethods.GetEncodingContainers(0);
            bool isEqual = false;
            try
            {
                string[] encodingContainers = JsonSerializer.Deserialize<string[]>(result);
                isEqual = Enumerable.SequenceEqual(Environment.networkContainers, encodingContainers);
                output.WriteLine($"Required containers:\n{string.Join(",\n", Environment.networkContainers)}");
                output.WriteLine($"\nResponse:\n{string.Join(",\n", result)}");
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            // Assert
            Assert.True(isEqual);
            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(000)]
        public async void GetVideoCodecs()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Act
            List<PresetRequest> presetsList = new List<PresetRequest>
            {
                Environment.mpegtsMpeg2Mp2, //MPEG Transport Stream
                Environment.udpHevcAac, //UDP Streaming
                Environment.my_preset, //ASF (Advanced / Active Streaming Format)
                Environment.rtmpH264Mp3, //RTMP Streaming
                Environment.hlsHevcAtsc, //Apple HTTP Live Streaming
                Environment.rtpMp4Mp2, //RTP
                Environment.movNvidiaH264TimecodeManual, //MOV (QuickTime File Format)
                Environment.mp4H265TimecodeDisable, //MP4 (MPEG-4 Part 14)
                Environment.mxfmpeg2UseEmbeddedTimecode, //MXF (Material eXchange Format)
                Environment.aviWmvMp2, //AVI (Audio Video Interleaved)
                Environment.mkvCiscoh264Pcms32, //MKV (Matroska)
                Environment.srtMp2, //SRT - Secure Reliable Transport
                Environment.rtpProMpegMp2, //RTP (Pro-MPEG)
                Environment.rtspMp2Aac, //RTSP Streaming (beta)
                Environment.movHd1080Aac, //MOV DNxHD
                Environment.xdcamMp2Pcm, //XDCAM - MPEG IMX (MPEG-4 container)
                Environment.mxfMp2Pcm, //MXF D-10 (Material eXchange Format D-10 Mapping)
                Environment.mpegtsMp1Mp2 //MPEG Program Stream
            };

            try
            {
                foreach (var preset in presetsList)
                {
                    string resultAddingPreset = await RestApiMethods.CreatePreset(preset);
                    string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
                    string resultGettingCodecsResponce = await RestApiMethods.GetVideoCodecsResponce(0);

                    output.WriteLine($"\nVideo Codecs for {preset.Format}:\n{string.Join(",\n", resultGettingCodecs)}");

                    // Assert
                    Assert.Equal("OK", resultGettingCodecsResponce);

                    output.WriteLine("Result: " + resultGettingCodecsResponce);
                    await Utils.ClearAllEntities();
                }
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);

            }

            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(000)]
        public async void GetAudioCodecs()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Act
            List<PresetRequest> presetsList = new List<PresetRequest>
            {
                Environment.mpegtsMpeg2Mp2, //MPEG Transport Stream
                Environment.udpHevcAac, //UDP Streaming
                Environment.my_preset, //ASF (Advanced / Active Streaming Format)
                Environment.rtmpH264Mp3, //RTMP Streaming
                Environment.hlsHevcAtsc, //Apple HTTP Live Streaming
                Environment.rtpMp4Mp2, //RTP
                Environment.movNvidiaH264TimecodeManual, //MOV (QuickTime File Format)
                Environment.mp4H265TimecodeDisable, //MP4 (MPEG-4 Part 14)
                Environment.mxfmpeg2UseEmbeddedTimecode, //MXF (Material eXchange Format)
                Environment.aviWmvMp2, //AVI (Audio Video Interleaved)
                Environment.mkvCiscoh264Pcms32, //MKV (Matroska)
                Environment.srtMp2, //SRT - Secure Reliable Transport
                Environment.rtpProMpegMp2, //RTP (Pro-MPEG)
                Environment.rtspMp2Aac, //RTSP Streaming (beta)
                Environment.movHd1080Aac, //MOV DNxHD
                Environment.xdcamMp2Pcm, //XDCAM - MPEG IMX (MPEG-4 container)
                Environment.mxfMp2Pcm, //MXF D-10 (Material eXchange Format D-10 Mapping)
                Environment.mpegtsMp1Mp2 //MPEG Program Stream
            };

            try
            {
                foreach (var preset in presetsList)
                {
                    string resultAddingPreset = await RestApiMethods.CreatePreset(preset);
                    string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
                    string resultGettingCodecsResponce = await RestApiMethods.GetAudioCodecsResponce(0);

                    output.WriteLine($"\nAudio Codecs for {preset.Format}:\n{string.Join(",\n", resultGettingCodecs)}");

                    // Assert
                    Assert.Equal("OK", resultGettingCodecsResponce);

                    output.WriteLine("Result: " + resultGettingCodecsResponce);
                    await Utils.ClearAllEntities();
                }
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);

            }

            await Utils.ClearAllEntities();
        }
    }
}

