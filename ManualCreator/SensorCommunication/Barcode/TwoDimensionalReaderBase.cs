using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Barcode
{
    public abstract class TwoDimensionalReaderBase : BarcodeReaderBase, ITwoDimensionalReader
    {
        protected bool _isImageMode;
        protected int _imageWidth;
        protected int _imageHeight;
        protected ImageFormat _imageFormat;
        protected int _imageQuality;
        protected bool _isImageCompression;
        protected TriggerMode _imageTriggerMode;
        protected int _imageExposureTime;
        protected int _imageGain;
        protected int _imageThreshold;
        protected int _imageX;
        protected int _imageY;
        protected int _imageRegionWidth;
        protected int _imageRegionHeight;
        protected int _imageRotation;
        protected bool _isImageMirrorHorizontal;
        protected bool _isImageMirrorVertical;
        protected ImageFilter _imageFilter;
        protected DecodeMode _decodeMode;
        protected int _decodeTimeout;
        protected int _decodeRetry;
        protected int _decodeQuality;
        protected int _decodeX;
        protected int _decodeY;
        protected int _decodeRegionWidth;
        protected int _decodeRegionHeight;
        protected int _decodeRotation;
        protected bool _isDecodeMirrorHorizontal;
        protected bool _isDecodeMirrorVertical;
        protected ImageFilter _decodeFilter;

        protected TwoDimensionalReaderBase(string portName, int baudRate) : base(portName, baudRate)
        {
            _isImageMode = false;
            _imageWidth = 640;
            _imageHeight = 480;
            _imageFormat = ImageFormat.JPEG;
            _imageQuality = 80;
            _isImageCompression = true;
            _imageTriggerMode = TriggerMode.Software;
            _imageExposureTime = 100;
            _imageGain = 1;
            _imageThreshold = 128;
            _imageX = 0;
            _imageY = 0;
            _imageRegionWidth = 640;
            _imageRegionHeight = 480;
            _imageRotation = 0;
            _isImageMirrorHorizontal = false;
            _isImageMirrorVertical = false;
            _imageFilter = ImageFilter.None;
            _decodeMode = DecodeMode.Auto;
            _decodeTimeout = 1000;
            _decodeRetry = 3;
            _decodeQuality = 80;
            _decodeX = 0;
            _decodeY = 0;
            _decodeRegionWidth = 640;
            _decodeRegionHeight = 480;
            _decodeRotation = 0;
            _isDecodeMirrorHorizontal = false;
            _isDecodeMirrorVertical = false;
            _decodeFilter = ImageFilter.None;
        }

        public virtual async Task<bool> SetImageModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEMODE {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image mode");
                }

                _isImageMode = enable;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageResolutionAsync(int width, int height)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (width < 1 || height < 1)
            {
                throw new ArgumentException("Width and height must be greater than 0");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGERES {width} {height}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image resolution");
                }

                _imageWidth = width;
                _imageHeight = height;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageFormatAsync(ImageFormat format)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEFORMAT {format}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image format");
                }

                _imageFormat = format;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageQualityAsync(int quality)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (quality < 1 || quality > 100)
            {
                throw new ArgumentException("Quality must be between 1 and 100");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEQUALITY {quality}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image quality");
                }

                _imageQuality = quality;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageCompressionAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGECOMPRESS {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image compression");
                }

                _isImageCompression = enable;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageTriggerModeAsync(TriggerMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGETRIGGER {mode}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image trigger mode");
                }

                _imageTriggerMode = mode;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageExposureTimeAsync(int exposureTime)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (exposureTime < 1 || exposureTime > 1000)
            {
                throw new ArgumentException("Exposure time must be between 1 and 1000 ms");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEEXPOSURE {exposureTime}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image exposure time");
                }

                _imageExposureTime = exposureTime;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageGainAsync(int gain)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (gain < 1 || gain > 10)
            {
                throw new ArgumentException("Gain must be between 1 and 10");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEGAIN {gain}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image gain");
                }

                _imageGain = gain;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageThresholdAsync(int threshold)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (threshold < 0 || threshold > 255)
            {
                throw new ArgumentException("Threshold must be between 0 and 255");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGETHRESHOLD {threshold}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image threshold");
                }

                _imageThreshold = threshold;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageRegionAsync(int x, int y, int width, int height)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (x < 0 || y < 0 || width < 1 || height < 1)
            {
                throw new ArgumentException("Invalid region parameters");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEREGION {x} {y} {width} {height}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image region");
                }

                _imageX = x;
                _imageY = y;
                _imageRegionWidth = width;
                _imageRegionHeight = height;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageRotationAsync(int angle)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (angle < 0 || angle > 360)
            {
                throw new ArgumentException("Angle must be between 0 and 360 degrees");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEROTATION {angle}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image rotation");
                }

                _imageRotation = angle;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageMirrorAsync(bool horizontal, bool vertical)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEMIRROR {(horizontal ? "1" : "0")} {(vertical ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image mirror");
                }

                _isImageMirrorHorizontal = horizontal;
                _isImageMirrorVertical = vertical;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageFilterAsync(ImageFilter filter)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"IMAGEFILTER {filter}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set image filter");
                }

                _imageFilter = filter;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageDecodeModeAsync(DecodeMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"DECODEMODE {mode}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set decode mode");
                }

                _decodeMode = mode;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageDecodeTimeoutAsync(int timeout)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (timeout < 1 || timeout > 10000)
            {
                throw new ArgumentException("Timeout must be between 1 and 10000 ms");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"DECODETIMEOUT {timeout}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set decode timeout");
                }

                _decodeTimeout = timeout;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageDecodeRetryAsync(int retry)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (retry < 0 || retry > 10)
            {
                throw new ArgumentException("Retry count must be between 0 and 10");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"DECODERETRY {retry}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set decode retry");
                }

                _decodeRetry = retry;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageDecodeQualityAsync(int quality)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (quality < 1 || quality > 100)
            {
                throw new ArgumentException("Quality must be between 1 and 100");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"DECODEQUALITY {quality}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set decode quality");
                }

                _decodeQuality = quality;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageDecodeRegionAsync(int x, int y, int width, int height)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (x < 0 || y < 0 || width < 1 || height < 1)
            {
                throw new ArgumentException("Invalid region parameters");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"DECODEREGION {x} {y} {width} {height}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set decode region");
                }

                _decodeX = x;
                _decodeY = y;
                _decodeRegionWidth = width;
                _decodeRegionHeight = height;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageDecodeRotationAsync(int angle)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (angle < 0 || angle > 360)
            {
                throw new ArgumentException("Angle must be between 0 and 360 degrees");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"DECODEROTATION {angle}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set decode rotation");
                }

                _decodeRotation = angle;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageDecodeMirrorAsync(bool horizontal, bool vertical)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"DECODEMIRROR {(horizontal ? "1" : "0")} {(vertical ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set decode mirror");
                }

                _isDecodeMirrorHorizontal = horizontal;
                _isDecodeMirrorVertical = vertical;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task<bool> SetImageDecodeFilterAsync(ImageFilter filter)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"DECODEFILTER {filter}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set decode filter");
                }

                _decodeFilter = filter;
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }
    }
} 