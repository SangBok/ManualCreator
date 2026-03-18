using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Keyence.Profile
{
    public interface ILJProfileSensor
    {
        Task<bool> ConnectAsync();
        Task DisconnectAsync();
        Task<ProfileData> GetProfileDataAsync();
        Task<ProfileStatus> GetStatusAsync();
        Task SetTriggerModeAsync(TriggerMode mode);
        Task SetProfileModeAsync(ProfileMode mode);
        Task SetExposureTimeAsync(int exposureTime);
        Task SetSamplingPeriodAsync(int period);
        Task SetZRangeAsync(double minZ, double maxZ);
        Task SetXRangeAsync(double minX, double maxX);
        Task SetLightIntensityAsync(int intensity);
        Task SetFilterModeAsync(FilterMode mode);
        Task SetOutputModeAsync(OutputMode mode);
        Task<bool> IsConnected { get; }
    }

    public enum TriggerMode
    {
        Internal,
        External,
        Software
    }

    public enum ProfileMode
    {
        Standard,
        HighSpeed,
        HighPrecision
    }

    public enum FilterMode
    {
        None,
        MovingAverage,
        Median,
        Gaussian
    }

    public enum OutputMode
    {
        Raw,
        Filtered,
        Both
    }

    public class ProfileData
    {
        public double[] XValues { get; set; }
        public double[] ZValues { get; set; }
        public double[] IntensityValues { get; set; }
        public int PointCount { get; set; }
        public double SamplingPeriod { get; set; }
        public bool IsValid { get; set; }
    }

    public class ProfileStatus
    {
        public bool IsError { get; set; }
        public string ErrorMessage { get; set; }
        public bool IsTriggerReady { get; set; }
        public bool IsDataReady { get; set; }
        public double CurrentExposureTime { get; set; }
        public int CurrentLightIntensity { get; set; }
        public TriggerMode CurrentTriggerMode { get; set; }
        public ProfileMode CurrentProfileMode { get; set; }
    }
} 