using System.Text.Json;
using Newtonsoft.Json.Linq;

namespace DTDCTests
{
    public class DeviceConfig
    {
        public string Environment { get; set; } = "";
        public CommonPaths CommonPaths { get; set; } = new();
        public Dictionary<string, DeviceSettings> Environments { get; set; } = new();

        // Common paths
        public string FfmpegPath => CommonPaths.FfmpegPath;
        public string FfprobePath => CommonPaths.FfprobePath;
        public string VideoPath => CommonPaths.VideoPath;
        public string VideoPath2 => CommonPaths.VideoPath2;
        public string OutputFolder => CommonPaths.OutputFolder;
        public string DTProjectFile => CommonPaths.DTProjectFile;
        public string DCProjectFile => CommonPaths.DCProjectFile;
        public string NoSignalImagePath => CommonPaths.NoSignalImagePath;
        public string NDISourceName => CommonPaths.NDISourceName;
        public string AdditionalNDISourceName => CommonPaths.AdditionalNDISourceName;
        public string ProjectFolder => Path.GetDirectoryName(CommonPaths.DTProjectFile) ?? "";

        // Device settings
        public string SDI_IN => GetCurrentSettings().SDI_IN;
        public string SDI_OUT => GetCurrentSettings().SDI_OUT;
        public string WebcamSourceName => GetCurrentSettings().WebcamSourceName;
        public string MicrophoneSourceName => GetCurrentSettings().MicrophoneSourceName;

        private DeviceSettings GetCurrentSettings()
        {
            if (Environments.TryGetValue(Environment, out var settings))
            {
                return settings;
            }

            return Environments.GetValueOrDefault("DEFAULT") ?? new DeviceSettings();
        }

        private static DeviceConfig? _instance;

        public static DeviceConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    LoadConfig();
                }
                return _instance!;
            }
        }

        private static void LoadConfig()
        {
            
            string? configPath = System.Environment.GetEnvironmentVariable("DTDC_CONFIG_PATH");
            var configJson = string.IsNullOrWhiteSpace(configPath)
                ? Helpers.LoadConfigWithAutoEnvironment()
                : Helpers.LoadConfigWithAutoEnvironment(configPath);
            _instance = ParseConfigFromJson(configJson);
        }

        private static DeviceConfig ParseConfigFromJson(JObject configJson)
        {
            var deviceConfig = new DeviceConfig();
            
            // Парсим общие пути
            var commonPathsJson = configJson["DeviceSettings"]["CommonPaths"];
            if (commonPathsJson != null)
            {
                deviceConfig.CommonPaths = new CommonPaths
                {
                    FfmpegPath = commonPathsJson["FfmpegPath"]?.ToString() ?? "",
                    FfprobePath = commonPathsJson["FfprobePath"]?.ToString() ?? "",
                    VideoPath = commonPathsJson["VideoPath"]?.ToString() ?? "",
                    VideoPath2 = commonPathsJson["VideoPath2"]?.ToString() ?? "",
                    OutputFolder = commonPathsJson["OutputFolder"]?.ToString() ?? "",
                    DTProjectFile = commonPathsJson["DTProjectFile"]?.ToString() ?? "",
                    DCProjectFile = commonPathsJson["DCProjectFile"]?.ToString() ?? "",
                    NoSignalImagePath = commonPathsJson["NoSignalImagePath"]?.ToString() ?? "",
                    NDISourceName = commonPathsJson["NDISourceName"]?.ToString() ?? "",
                    AdditionalNDISourceName = commonPathsJson["AdditionalNDISourceName"]?.ToString() ?? ""
                };
            }

            
            deviceConfig.Environment = configJson["DeviceSettings"]["Environment"]?.ToString() ?? "DEFAULT";

            
            var environmentsJson = configJson["DeviceSettings"]["Environments"];
            if (environmentsJson != null)
            {
                foreach (JProperty env in environmentsJson)
                {
                    var envName = env.Name;
                    var envSettings = new DeviceSettings
                    {
                        SDI_IN = env.Value["SDI_IN"]?.ToString() ?? "",
                        SDI_OUT = env.Value["SDI_OUT"]?.ToString() ?? "",
                        WebcamSourceName = env.Value["WebcamSourceName"]?.ToString() ?? "",
                        MicrophoneSourceName = env.Value["MicrophoneSourceName"]?.ToString() ?? ""
                    };
                    deviceConfig.Environments[envName] = envSettings;
                }
            }

            return deviceConfig;
        }

    }

    public class CommonPaths
    {
        public string FfmpegPath { get; set; } = "";
        public string FfprobePath { get; set; } = "";
        public string VideoPath { get; set; } = "";
        public string VideoPath2 { get; set; } = "";
        public string OutputFolder { get; set; } = "";
        public string DTProjectFile { get; set; } = "";
        public string DCProjectFile { get; set; } = "";
        public string NoSignalImagePath { get; set; } = "";
        public string AdditionalNDISourceName { get; set; } = "";
        public string NDISourceName { get; set; } = "";
    }

    public class DeviceSettings
    {
        public string SDI_IN { get; set; } = "";
        public string SDI_OUT { get; set; } = "";
        public string WebcamSourceName { get; set; } = "";
        public string MicrophoneSourceName { get; set; } = "";
        public string NDISourceName { get; set; } = "";
        public string AdditionalNDISourceName { get; set; } = "";
    }

    public class ConfigWrapper
    {
        public DeviceConfig DeviceSettings { get; set; } = new();
    }
}
