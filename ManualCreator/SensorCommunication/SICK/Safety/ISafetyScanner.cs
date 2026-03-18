using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.SICK.Safety
{
    public interface ISafetyScanner
    {
        bool IsConnected { get; }
        string PortName { get; }
        int BaudRate { get; }

        Task ConnectAsync();
        Task DisconnectAsync();
        Task<ScanData> GetScanDataAsync();
        Task<ScannerStatus> GetStatusAsync();
        Task SetScanFrequencyAsync(int frequency);
        Task SetFieldSetAsync(int fieldSetNumber);
        Task SetOperatingModeAsync(OperatingMode mode);
        Task SetMonitoringCaseAsync(int caseNumber);
        Task SetFieldConfigurationAsync(FieldConfiguration config);
        Task SetOutputConfigurationAsync(OutputConfiguration config);
    }

    public enum OperatingMode
    {
        Standard,
        Extended,
        HighPerformance
    }

    public enum FieldConfiguration
    {
        Standard,
        Custom,
        Advanced
    }

    public enum OutputConfiguration
    {
        Standard,
        Extended,
        Custom
    }

    public class ScanData
    {
        public bool IsValid { get; set; }
        public double[] Distances { get; set; }
        public double[] Intensities { get; set; }
        public int ScanFrequency { get; set; }
        public int FieldSetNumber { get; set; }
        public OperatingMode CurrentMode { get; set; }
        public int MonitoringCase { get; set; }
    }

    public class ScannerStatus
    {
        public bool IsError { get; set; }
        public string ErrorMessage { get; set; }
        public OperatingMode CurrentMode { get; set; }
        public int ScanFrequency { get; set; }
        public int FieldSetNumber { get; set; }
        public int MonitoringCase { get; set; }
        public FieldConfiguration CurrentFieldConfig { get; set; }
        public OutputConfiguration CurrentOutputConfig { get; set; }
        public bool IsFieldSetValid { get; set; }
        public bool IsMonitoringCaseValid { get; set; }
    }
} 