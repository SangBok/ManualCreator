using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Barcode
{
    public interface IBarcodeReader
    {
        bool IsConnected { get; }
        string PortName { get; }
        int BaudRate { get; }
        BarcodeType SupportedTypes { get; }

        Task ConnectAsync();
        Task DisconnectAsync();
        Task<BarcodeData> ReadBarcodeAsync();
        Task<ReaderStatus> GetStatusAsync();
        Task SetBarcodeTypeAsync(BarcodeType type);
        Task SetTriggerModeAsync(TriggerMode mode);
        Task SetReadTimeoutAsync(int milliseconds);
    }

    [Flags]
    public enum BarcodeType
    {
        None = 0,
        Code128 = 1 << 0,
        Code39 = 1 << 1,
        EAN13 = 1 << 2,
        EAN8 = 1 << 3,
        UPC_A = 1 << 4,
        UPC_E = 1 << 5,
        Interleaved2Of5 = 1 << 6,
        Codabar = 1 << 7,
        QRCode = 1 << 8,
        DataMatrix = 1 << 9,
        All = Code128 | Code39 | EAN13 | EAN8 | UPC_A | UPC_E | Interleaved2Of5 | Codabar
    }

    public enum TriggerMode
    {
        Manual,
        Continuous,
        Auto
    }

    public class BarcodeData
    {
        public bool IsValid { get; set; }
        public string Data { get; set; }
        public BarcodeType Type { get; set; }
        public string RawData { get; set; }
        public double Quality { get; set; }
    }

    public class ReaderStatus
    {
        public bool IsError { get; set; }
        public string ErrorMessage { get; set; }
        public BarcodeType CurrentType { get; set; }
        public TriggerMode CurrentTriggerMode { get; set; }
        public int ReadTimeout { get; set; }
        public bool IsTriggered { get; set; }
    }
} 