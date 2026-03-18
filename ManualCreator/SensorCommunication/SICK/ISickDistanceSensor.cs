using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.SICK
{
    public interface ISickDistanceSensor
    {
        bool IsConnected { get; }
        string PortName { get; }
        int BaudRate { get; }

        Task ConnectAsync();
        Task DisconnectAsync();
        Task<double> ReadDistanceAsync();
        Task<SensorStatus> GetStatusAsync();
        Task SetMeasurementModeAsync(MeasurementMode mode);
        Task SetSamplingPeriodAsync(int period);
        Task SetFilterModeAsync(FilterMode mode);
        Task SetOutputModeAsync(OutputMode mode);
    }

    public enum MeasurementMode
    {
        Standard,
        HighSpeed,
        HighPrecision
    }

    public enum FilterMode
    {
        None,
        MovingAverage,
        Median
    }

    public enum OutputMode
    {
        Distance,
        Analog,
        Both
    }

    public class SensorStatus
    {
        public bool IsError { get; set; }
        public string ErrorMessage { get; set; }
        public MeasurementMode CurrentMode { get; set; }
        public int SamplingPeriod { get; set; }
        public FilterMode CurrentFilter { get; set; }
        public OutputMode CurrentOutput { get; set; }
    }
} 