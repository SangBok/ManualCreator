using System;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Barcode
{
    public interface ITwoDimensionalReader : IBarcodeReader
    {
        Task<bool> SetImageModeAsync(bool enable);
        Task<bool> SetImageResolutionAsync(int width, int height);
        Task<bool> SetImageFormatAsync(ImageFormat format);
        Task<bool> SetImageQualityAsync(int quality);
        Task<bool> SetImageCompressionAsync(bool enable);
        Task<bool> SetImageTriggerModeAsync(TriggerMode mode);
        Task<bool> SetImageExposureTimeAsync(int exposureTime);
        Task<bool> SetImageGainAsync(int gain);
        Task<bool> SetImageThresholdAsync(int threshold);
        Task<bool> SetImageRegionAsync(int x, int y, int width, int height);
        Task<bool> SetImageRotationAsync(int angle);
        Task<bool> SetImageMirrorAsync(bool horizontal, bool vertical);
        Task<bool> SetImageFilterAsync(ImageFilter filter);
        Task<bool> SetImageDecodeModeAsync(DecodeMode mode);
        Task<bool> SetImageDecodeTimeoutAsync(int timeout);
        Task<bool> SetImageDecodeRetryAsync(int retry);
        Task<bool> SetImageDecodeQualityAsync(int quality);
        Task<bool> SetImageDecodeRegionAsync(int x, int y, int width, int height);
        Task<bool> SetImageDecodeRotationAsync(int angle);
        Task<bool> SetImageDecodeMirrorAsync(bool horizontal, bool vertical);
        Task<bool> SetImageDecodeFilterAsync(ImageFilter filter);
    }

    public enum ImageFormat
    {
        JPEG,
        PNG,
        BMP,
        TIFF
    }

    public enum ImageFilter
    {
        None,
        Grayscale,
        Binary,
        Edge,
        Smooth,
        Sharpen
    }

    public enum DecodeMode
    {
        Auto,
        QR,
        DataMatrix,
        PDF417,
        Aztec,
        MaxiCode,
        MicroQR,
        MicroPDF417,
        Composite
    }
} 