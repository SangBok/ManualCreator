using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Keyence.Profile
{
    public abstract class LJProfileSensorBase : ILJProfileSensor
    {
        protected SerialPort _serialPort;
        protected bool _isConnected;
        protected ProfileStatus _status;
        protected TriggerMode _triggerMode;
        protected ProfileMode _profileMode;
        protected int _exposureTime;
        protected int _samplingPeriod;
        protected double _minZ;
        protected double _maxZ;
        protected double _minX;
        protected double _maxX;
        protected int _lightIntensity;
        protected FilterMode _filterMode;
        protected OutputMode _outputMode;

        protected LJProfileSensorBase(string portName, int baudRate)
        {
            _serialPort = new SerialPort(portName, baudRate)
            {
                DataBits = 8,
                Parity = Parity.None,
                StopBits = StopBits.One,
                ReadTimeout = 1000,
                WriteTimeout = 1000
            };

            _status = new ProfileStatus();
            _triggerMode = TriggerMode.Internal;
            _profileMode = ProfileMode.Standard;
            _exposureTime = 1000; // 기본값: 1ms
            _samplingPeriod = 10; // 기본값: 10ms
            _minZ = 0;
            _maxZ = 100;
            _minX = 0;
            _maxX = 100;
            _lightIntensity = 50; // 기본값: 50%
            _filterMode = FilterMode.None;
            _outputMode = OutputMode.Raw;
        }

        public virtual async Task<bool> ConnectAsync()
        {
            try
            {
                if (!_serialPort.IsOpen)
                {
                    _serialPort.Open();
                    _isConnected = true;
                    _status.IsError = false;
                    _status.ErrorMessage = string.Empty;
                }
                return true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return false;
            }
        }

        public virtual async Task DisconnectAsync()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _isConnected = false;
            }
        }

        public abstract Task<ProfileData> GetProfileDataAsync();

        public virtual async Task<ProfileStatus> GetStatusAsync()
        {
            if (!_isConnected)
            {
                _status.IsError = true;
                _status.ErrorMessage = "Sensor is not connected";
                return _status;
            }

            try
            {
                // 상태 정보 요청 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes("STATUS\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                
                // 응답 파싱 및 상태 업데이트
                ParseStatusResponse(response);
                
                return _status;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                return _status;
            }
        }

        protected virtual void ParseStatusResponse(string response)
        {
            // 기본 구현: 응답 형식에 따라 상태 정보 파싱
            string[] parts = response.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                _status.IsTriggerReady = parts[0] == "READY";
                _status.IsDataReady = parts[1] == "DATA";
            }
        }

        public virtual async Task SetTriggerModeAsync(TriggerMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"TRIGGER {(int)mode}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set trigger mode");
                }

                _triggerMode = mode;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetProfileModeAsync(ProfileMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"MODE {(int)mode}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set profile mode");
                }

                _profileMode = mode;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetExposureTimeAsync(int exposureTime)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            if (exposureTime < 100 || exposureTime > 10000)
            {
                throw new ArgumentException("Exposure time must be between 100 and 10000 μs");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"EXPOSURE {exposureTime}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set exposure time");
                }

                _exposureTime = exposureTime;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetSamplingPeriodAsync(int period)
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
                byte[] command = Encoding.ASCII.GetBytes($"PERIOD {period}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set sampling period");
                }

                _samplingPeriod = period;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetZRangeAsync(double minZ, double maxZ)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            if (minZ >= maxZ)
            {
                throw new ArgumentException("minZ must be less than maxZ");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"ZRANGE {minZ:F3} {maxZ:F3}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set Z range");
                }

                _minZ = minZ;
                _maxZ = maxZ;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetXRangeAsync(double minX, double maxX)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            if (minX >= maxX)
            {
                throw new ArgumentException("minX must be less than maxX");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"XRANGE {minX:F3} {maxX:F3}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set X range");
                }

                _minX = minX;
                _maxX = maxX;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetLightIntensityAsync(int intensity)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            if (intensity < 0 || intensity > 100)
            {
                throw new ArgumentException("Light intensity must be between 0 and 100");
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

        public virtual async Task SetFilterModeAsync(FilterMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"FILTER {(int)mode}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set filter mode");
                }

                _filterMode = mode;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetOutputModeAsync(OutputMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"OUTPUT {(int)mode}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set output mode");
                }

                _outputMode = mode;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public Task<bool> IsConnected => Task.FromResult(_isConnected);
    }
} 