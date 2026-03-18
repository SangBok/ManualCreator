using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Keyence
{
    public class IL1000 : KeyenceDistanceSensorBase
    {
        private int _measurementMode;
        private int _samplingPeriod;
        private bool _isHighSpeedMode;
        private bool _isMultiPointMode;

        public IL1000(string portName) : base(portName, 115200)
        {
            _measurementMode = 0;
            _samplingPeriod = 1; // 기본값: 1ms (가장 빠른 샘플링)
            _isHighSpeedMode = false;
            _isMultiPointMode = false;
        }

        public override async Task<double> ReadDistanceAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                // IL-1000 프로토콜에 따른 명령어 전송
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

            if (mode < 0 || mode > 3)
            {
                throw new ArgumentException("Measurement mode must be between 0 and 3");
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

            if (period < 1 || period > 1000)
            {
                throw new ArgumentException("Sampling period must be between 1 and 1000 ms");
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

        public async Task SetMultiPointModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                // 멀티포인트 모드 설정 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes($"MULTI {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set multi-point mode");
                }

                _isMultiPointMode = enable;
            }
            catch (Exception ex)
            {
                _status.ErrorMessage = ex.Message;
                _status.IsError = true;
                throw;
            }
        }

        public async Task<double[]> ReadMultiPointDistancesAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            if (!_isMultiPointMode)
            {
                throw new InvalidOperationException("Multi-point mode is not enabled");
            }

            try
            {
                // 멀티포인트 측정 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes("MM\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                
                // 응답 파싱 (예: "OK 100.123,200.456,300.789")
                string[] parts = response.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    string[] distances = parts[1].Split(',');
                    double[] result = new double[distances.Length];
                    
                    for (int i = 0; i < distances.Length; i++)
                    {
                        if (!double.TryParse(distances[i], out result[i]))
                        {
                            throw new Exception("Invalid distance value in response");
                        }
                    }

                    return result;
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
    }
} 