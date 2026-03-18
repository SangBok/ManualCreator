using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Barcode.Honeywell
{
    public class Voyager1200 : BarcodeReaderBase
    {
        private const int DEFAULT_BAUD_RATE = 9600;
        private bool _isMultiLineMode;
        private int _scanSpeed;

        public override BarcodeType SupportedTypes => BarcodeType.All;

        public Voyager1200(string portName) : base(portName, DEFAULT_BAUD_RATE)
        {
            _isMultiLineMode = false;
            _scanSpeed = 5; // 기본 스캔 속도 (1-10)
        }

        public override async Task<BarcodeData> ReadBarcodeAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes("SCAN\r\n");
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

        public async Task SetMultiLineModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"MULTILINE {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set multi-line mode");
                }

                _isMultiLineMode = enable;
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

        public async Task SetBeamIntensityAsync(int intensity)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (intensity < 1 || intensity > 5)
            {
                throw new ArgumentException("Beam intensity must be between 1 and 5");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"INTENSITY {intensity}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set beam intensity");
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
    }
} 