using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Keyence.Profile
{
    public class LJX8000 : LJProfileSensorBase
    {
        private const int MAX_PROFILE_POINTS = 16000;
        private const double MIN_Z_RANGE = 0.01;
        private const double MAX_Z_RANGE = 400.0;
        private const double MIN_X_RANGE = 0.01;
        private const double MAX_X_RANGE = 300.0;
        private bool _isHighSpeedMode;
        private bool _isMultiPointMode;
        private bool _isHighPrecisionMode;

        public LJX8000(string portName) : base(portName, 115200)
        {
            // LJ-X8000 특화 설정
            _minZ = MIN_Z_RANGE;
            _maxZ = MAX_Z_RANGE;
            _minX = MIN_X_RANGE;
            _maxX = MAX_X_RANGE;
            _isHighSpeedMode = false;
            _isMultiPointMode = false;
            _isHighPrecisionMode = false;
        }

        public override async Task<ProfileData> GetProfileDataAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                // 프로파일 데이터 요청 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes("PROFILE\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                
                // 응답 파싱
                return ParseProfileResponse(response);
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        private ProfileData ParseProfileResponse(string response)
        {
            var profileData = new ProfileData
            {
                IsValid = false,
                PointCount = 0,
                XValues = new double[MAX_PROFILE_POINTS],
                ZValues = new double[MAX_PROFILE_POINTS],
                IntensityValues = new double[MAX_PROFILE_POINTS],
                SamplingPeriod = _samplingPeriod
            };

            try
            {
                // 응답 형식: "OK X1,Z1,I1 X2,Z2,I2 ..."
                string[] parts = response.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2 || !parts[0].StartsWith("OK"))
                {
                    throw new Exception("Invalid response format");
                }

                int pointCount = 0;
                for (int i = 1; i < parts.Length && pointCount < MAX_PROFILE_POINTS; i++)
                {
                    string[] values = parts[i].Split(',');
                    if (values.Length == 3 &&
                        double.TryParse(values[0], out double x) &&
                        double.TryParse(values[1], out double z) &&
                        double.TryParse(values[2], out double intensity))
                    {
                        profileData.XValues[pointCount] = x;
                        profileData.ZValues[pointCount] = z;
                        profileData.IntensityValues[pointCount] = intensity;
                        pointCount++;
                    }
                }

                profileData.PointCount = pointCount;
                profileData.IsValid = pointCount > 0;

                // 실제 데이터 크기에 맞게 배열 크기 조정
                if (pointCount < MAX_PROFILE_POINTS)
                {
                    Array.Resize(ref profileData.XValues, pointCount);
                    Array.Resize(ref profileData.ZValues, pointCount);
                    Array.Resize(ref profileData.IntensityValues, pointCount);
                }

                return profileData;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public override async Task SetZRangeAsync(double minZ, double maxZ)
        {
            if (minZ < MIN_Z_RANGE || maxZ > MAX_Z_RANGE)
            {
                throw new ArgumentException($"Z range must be between {MIN_Z_RANGE} and {MAX_Z_RANGE} mm");
            }
            await base.SetZRangeAsync(minZ, maxZ);
        }

        public override async Task SetXRangeAsync(double minX, double maxX)
        {
            if (minX < MIN_X_RANGE || maxX > MAX_X_RANGE)
            {
                throw new ArgumentException($"X range must be between {MIN_X_RANGE} and {MAX_X_RANGE} mm");
            }
            await base.SetXRangeAsync(minX, maxX);
        }

        public override async Task SetExposureTimeAsync(int exposureTime)
        {
            if (exposureTime < 20 || exposureTime > 20000)
            {
                throw new ArgumentException("Exposure time must be between 20 and 20000 μs for LJ-X8000");
            }
            await base.SetExposureTimeAsync(exposureTime);
        }

        public override async Task SetSamplingPeriodAsync(int period)
        {
            if (period < 1 || period > 2000)
            {
                throw new ArgumentException("Sampling period must be between 1 and 2000 ms for LJ-X8000");
            }
            await base.SetSamplingPeriodAsync(period);
        }

        public async Task SetHighSpeedModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"HIGHSPEED {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set high speed mode");
                }

                _isHighSpeedMode = enable;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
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
                byte[] command = Encoding.ASCII.GetBytes($"MULTI {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set multi-point mode");
                }

                _isMultiPointMode = enable;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task SetHighPrecisionModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"PRECISION {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set high precision mode");
                }

                _isHighPrecisionMode = enable;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task<double[]> GetMultiPointDistancesAsync()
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
                byte[] command = Encoding.ASCII.GetBytes("MULTI_DIST\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                string[] parts = response.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                
                if (parts.Length < 2 || !parts[0].StartsWith("OK"))
                {
                    throw new Exception("Invalid response format");
                }

                double[] distances = new double[parts.Length - 1];
                for (int i = 1; i < parts.Length; i++)
                {
                    if (!double.TryParse(parts[i], out distances[i - 1]))
                    {
                        throw new Exception("Invalid distance value in response");
                    }
                }

                return distances;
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