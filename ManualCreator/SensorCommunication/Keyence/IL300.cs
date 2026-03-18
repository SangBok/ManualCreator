using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Keyence
{
    public class IL300 : KeyenceDistanceSensorBase
    {
        private int _measurementMode;
        private int _samplingPeriod;
        private bool _isHighSpeedMode;

        public IL300(string portName) : base(portName, 115200) // IL-300은 더 높은 통신 속도 지원
        {
            _measurementMode = 0;
            _samplingPeriod = 5; // 기본값: 5ms (IL-100보다 빠름)
            _isHighSpeedMode = false;
        }

        public override async Task<double> ReadDistanceAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                // IL-300 프로토콜에 따른 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes("M\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                
                // 응답 파싱 (예: "OK 100.123")
                string[] parts = response.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && double.TryParse(parts[1], out double distance))
                {
                    return distance;
                }

                throw new Exception("Invalid response format");
            }
            catch (Exception ex)
            {
                _status.ErrorMessage = ex.Message;
                _status.IsError = true;
                throw;
            }
        }

        public override async Task SetMeasurementModeAsync(int mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            if (mode < 0 || mode > 2)
            {
                throw new ArgumentException("Measurement mode must be between 0 and 2");
            }

            try
            {
                // 측정 모드 설정 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes($"MODE {mode}\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set measurement mode");
                }

                _measurementMode = mode;
            }
            catch (Exception ex)
            {
                _status.ErrorMessage = ex.Message;
                _status.IsError = true;
                throw;
            }
        }

        public override async Task SetSamplingPeriodAsync(int period)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            if (period < 1 || period > 500)
            {
                throw new ArgumentException("Sampling period must be between 1 and 500 ms");
            }

            try
            {
                // 샘플링 주기 설정 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes($"PERIOD {period}\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set sampling period");
                }

                _samplingPeriod = period;
            }
            catch (Exception ex)
            {
                _status.ErrorMessage = ex.Message;
                _status.IsError = true;
                throw;
            }
        }

        public async Task SetHighSpeedModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                // 고속 모드 설정 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes($"HIGHSPEED {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set high speed mode");
                }

                _isHighSpeedMode = enable;
            }
            catch (Exception ex)
            {
                _status.ErrorMessage = ex.Message;
                _status.IsError = true;
                throw;
            }
        }
    }
} 