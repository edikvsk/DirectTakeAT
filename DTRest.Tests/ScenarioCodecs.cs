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
                output.WriteLine($"Local Encoding Containers:\n" + result);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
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
                output.WriteLine($"Network Encoding Containers:\n" + result);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMpegts()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mpegtsMpeg2Mp2);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMpegts, videoCodecs);
                output.WriteLine($"Video codecs for Mpeg TS:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsUdp()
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
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsUdp, videoCodecs);
                output.WriteLine($"Video codecs for UDP:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsAsf()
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
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsAsf, videoCodecs);
                output.WriteLine($"Video codecs for ASF:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsRtmp()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.rtmpH264Mp3);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsRtmp, videoCodecs);
                output.WriteLine($"Video codecs for RTMP:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsHls()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.hlsHevcAtsc);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsHls, videoCodecs);
                output.WriteLine($"Video codecs for HLS:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsRtp()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.rtpMp4Mp2);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsRtp, videoCodecs);
                output.WriteLine($"Video codecs for RTP:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMov()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.movNvidiaH264TimecodeManual);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMov, videoCodecs);
                output.WriteLine($"Video codecs for MOV:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMp4()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mp4H265TimecodeDisable);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMp4, videoCodecs);
                output.WriteLine($"Video codecs for MP4:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMxf()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mxfmpeg2UseEmbeddedTimecode);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMxf, videoCodecs);
                output.WriteLine($"Video codecs for MXF:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsAvi()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.aviWmvMp2);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsAvi, videoCodecs);
                output.WriteLine($"Video codecs for AVI:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMkv()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mkvCiscoh264Pcms32);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMkv, videoCodecs);
                output.WriteLine($"Video codecs for MKV:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsSrt()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.srtMp2);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsSrt, videoCodecs);
                output.WriteLine($"Video codecs for SRT:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsRtpPro()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.rtpProMpegMp2);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsRtp, videoCodecs);
                output.WriteLine($"Video codecs for RTP Pro Mpeg:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsRtsp()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.rtspMp2Aac);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsRtsp, videoCodecs);
                output.WriteLine($"Video codecs for RTSP:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMovDn()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.movHd1080Aac);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMovDn, videoCodecs);
                output.WriteLine($"Video codecs for Mov DNxHD:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsXdCam()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.xdcamMp2Pcm);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsXdcam, videoCodecs);
                output.WriteLine($"Video codecs for XDCAM:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMxfD10()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mxfMp2Pcm);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMxfD10, videoCodecs);
                output.WriteLine($"Video codecs for MXF D10:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMpegPs()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mpegtsMp1Mp2);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMpegps, videoCodecs);
                output.WriteLine($"Video codecs for Mpeg PS:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsLiveSmooth()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.liveSmoothIisH264Aac);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsLiveSmooth, videoCodecs);
                output.WriteLine($"Video codecs for IIS Live Smooth:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetVideoCodecsMpegDash()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mpegDashH264Aac);
            string resultGettingCodecs = await RestApiMethods.GetVideoCodecs(0);
            bool isEqual = false;
            try
            {
                string[] videoCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.videoCodecsMpegDash, videoCodecs);
                output.WriteLine($"Video codecs for Mpeg Dash:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMpegDash()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mpegDashH264Aac);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMpegDash, audioCodecs);
                output.WriteLine($"Audio codecs for Mpeg Dash:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMpegts()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mpegtsMpeg2Mp2);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMpegts, audioCodecs);
                output.WriteLine($"Audio codecs for Mpeg TS:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsUdp()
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
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsUdp, audioCodecs);
                output.WriteLine($"Audio codecs for UDP:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsAsf()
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
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsAsf, audioCodecs);
                output.WriteLine($"Audio codecs for ASF:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsRtmp()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.rtmpH264Mp3);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsRtmp, audioCodecs);
                output.WriteLine($"Audio codecs for RTMP:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsHls()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.hlsHevcAtsc);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsHls, audioCodecs);
                output.WriteLine($"Audio codecs for HLS:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsRtp()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.rtpMp4Mp2);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsRtp, audioCodecs);
                output.WriteLine($"Audio codecs for RTP:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMov()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.movNvidiaH264TimecodeManual);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMov, audioCodecs);
                output.WriteLine($"Audio codecs for MOV:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMp4()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mp4H265TimecodeDisable);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMp4, audioCodecs);
                output.WriteLine($"Audio codecs for MP4:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMxf()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mxfmpeg2UseEmbeddedTimecode);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMxf, audioCodecs);
                output.WriteLine($"Audio codecs for MXF:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsAvi()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.aviWmvMp2);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsAvi, audioCodecs);
                output.WriteLine($"Audio codecs for AVI:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMkv()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mkvCiscoh264Pcms32);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMkv, audioCodecs);
                output.WriteLine($"Audio codecs for MKV:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsSrt()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.srtMp2);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsSrt, audioCodecs);
                output.WriteLine($"Audio codecs for SRT:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsRtpPro()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.rtpProMpegMp2);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsRtp, audioCodecs);
                output.WriteLine($"Audio codecs for RTP Pro Mpeg:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsRtsp()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.rtspMp2Aac);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsRtsp, audioCodecs);
                output.WriteLine($"Audio codecs for RTSP:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMovDn()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.movHd1080Aac);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMovDn, audioCodecs);
                output.WriteLine($"Audio codecs for Mov DNxHD:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsXdCam()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.xdcamMp2Pcm);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsXdcam, audioCodecs);
                output.WriteLine($"Audio codecs for XDCAM:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMxfD10()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mxfMp2Pcm);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMxfD10, audioCodecs);
                output.WriteLine($"Audio codecs for MXF D10:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsMpegPs()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.mpegtsMp1Mp2);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsMpegps, audioCodecs);
                output.WriteLine($"Audio codecs for Mpeg PS:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetAudioCodecsLiveSmooth()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.liveSmoothIisH264Aac);
            string resultGettingCodecs = await RestApiMethods.GetAudioCodecs(0);
            bool isEqual = false;
            try
            {
                string[] audioCodecs = JsonSerializer.Deserialize<string[]>(resultGettingCodecs);
                isEqual = Enumerable.SequenceEqual(Environment.audioCodecsLiveSmooth, audioCodecs);
                output.WriteLine($"Audio codecs for IIS Live Smooth:\n" + resultGettingCodecs);
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }
            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

    }
}

