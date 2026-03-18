using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Barcode.Zebra
{
    public class DS2208 : BarcodeReaderBase
    {
        private const int DEFAULT_BAUD_RATE = 9600;
        private bool _isImageMode;
        private int _aimType;
        private int _aimDuration;

        public override BarcodeType SupportedTypes => BarcodeType.All;

        public DS2208(string portName) : base(portName, DEFAULT_BAUD_RATE)
        {
            _isImageMode = false;
            _aimType = 0; // 기본 AIM 타입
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

        public async Task SetAimTypeAsync(int type)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (type < 0 || type > 3)
            {
                throw new ArgumentException("AIM type must be between 0 and 3");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"AIMTYPE {type}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set AIM type");
                }

                _aimType = type;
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
                throw new ArgumentException("AIM duration must be between 0 and 1000 ms");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"AIMDUR {duration}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set AIM duration");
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

        public async Task SetBeamWidthAsync(int width)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (width < 1 || width > 10)
            {
                throw new ArgumentException("Beam width must be between 1 and 10");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"BEAM {width}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set beam width");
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