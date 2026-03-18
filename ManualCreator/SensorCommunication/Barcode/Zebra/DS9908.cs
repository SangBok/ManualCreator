using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Barcode.Zebra
{
    public class DS9908 : TwoDimensionalReaderBase
    {
        private const int DEFAULT_BAUD_RATE = 115200;
        private bool _isHighPerformanceMode;
        private bool _isMultiCodeMode;
        private int _scanSpeed;
        private int _lightIntensity;
        private bool _isAutoFocus;
        private bool _isImageMode;
        private int _aimDuration;

        public override BarcodeType SupportedTypes => BarcodeType.All;

        public DS9908(string portName) : base(portName, DEFAULT_BAUD_RATE)
        {
            _isHighPerformanceMode = false;
            _isMultiCodeMode = false;
            _scanSpeed = 5; // 기본 스캔 속도 (1-10)
            _lightIntensity = 3; // 기본 조명 강도 (1-5)
            _isAutoFocus = true;
            _isImageMode = false;
            _aimDuration = 100; // 기본 AIM 지속 시간 (ms)
        }

        public override async Task<BarcodeData> ReadBarcodeAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes("READ\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Invalid response from reader");
                }

                string barcodeData = _serialPort.ReadLine();
                string typeInfo = _serialPort.ReadLine();
                string qualityInfo = _serialPort.ReadLine();

                var data = new BarcodeData
                {
                    IsValid = true,
                    Data = barcodeData,
                    RawData = barcodeData
                };

                // 바코드 타입 파싱
                if (int.TryParse(typeInfo, out int typeValue))
                {
                    data.Type = (BarcodeType)typeValue;
                }
                else
                {
                    data.Type = BarcodeType.None;
                }

                // 품질 정보 파싱
                if (double.TryParse(qualityInfo, out double quality))
                {
                    data.Quality = quality;
                }
                else
                {
                    data.Quality = 1.0;
                }

                return data;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetHighPerformanceModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"HIGHPERF {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set high performance mode");
                }

                _isHighPerformanceMode = enable;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetMultiCodeModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"MULTICODE {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set multi-code mode");
                }

                _isMultiCodeMode = enable;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetScanSpeedAsync(int speed)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (speed < 1 || speed > 10)
            {
                throw new ArgumentException("Scan speed must be between 1 and 10");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"SPEED {speed}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set scan speed");
                }

                _scanSpeed = speed;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetLightIntensityAsync(int intensity)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (intensity < 1 || intensity > 5)
            {
                throw new ArgumentException("Light intensity must be between 1 and 5");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"LIGHT {intensity}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set light intensity");
                }

                _lightIntensity = intensity;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetAutoFocusAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"AUTOFOCUS {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set auto focus");
                }

                _isAutoFocus = enable;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetFocusDistanceAsync(int distance)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (distance < 50 || distance > 500)
            {
                throw new ArgumentException("Focus distance must be between 50 and 500 mm");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"FOCUS {distance}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set focus distance");
                }
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetScanPatternAsync(string pattern)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (string.IsNullOrEmpty(pattern))
            {
                throw new ArgumentException("Scan pattern cannot be empty");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"PATTERN {pattern}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set scan pattern");
                }
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetImageModeAsync(bool enable)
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
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetAimDurationAsync(int duration)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (duration < 0 || duration > 1000)
            {
                throw new ArgumentException("Aim duration must be between 0 and 1000 ms");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"AIMDURATION {duration}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set aim duration");
                }

                _aimDuration = duration;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }
    }
} 