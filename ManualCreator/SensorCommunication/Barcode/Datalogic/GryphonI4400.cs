using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Barcode.Datalogic
{
    public class GryphonI4400 : BarcodeReaderBase
    {
        private const int DEFAULT_BAUD_RATE = 115200;
        private bool _isHighPerformanceMode;

        public override BarcodeType SupportedTypes => BarcodeType.All;

        public GryphonI4400(string portName) : base(portName, DEFAULT_BAUD_RATE)
        {
            _isHighPerformanceMode = false;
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

                var data = new BarcodeData
                {
                    IsValid = true,
                    Data = barcodeData,
                    RawData = barcodeData,
                    Quality = 1.0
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

        public async Task SetScanAngleAsync(int angle)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (angle < 0 || angle > 360)
            {
                throw new ArgumentException("Scan angle must be between 0 and 360 degrees");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"ANGLE {angle}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set scan angle");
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