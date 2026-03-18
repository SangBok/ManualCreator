using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.SICK
{
    public class OD5000 : SickDistanceSensorBase
    {
        private const double MIN_DISTANCE = 0.2;   // 200mm
        private const double MAX_DISTANCE = 5.0;   // 5000mm
        private const int MIN_SAMPLING_PERIOD = 1;   // 1ms
        private const int MAX_SAMPLING_PERIOD = 200; // 200ms
        private bool _isHighPrecisionMode;
        private bool _isMultiPointMode;

        public OD5000(string portName) : base(portName, 115200)
        {
            _isHighPrecisionMode = false;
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
                byte[] command = Encoding.ASCII.GetBytes("DIST\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Invalid response from sensor");
                }

                string[] parts = response.Split(' ');
                if (parts.Length < 2 || !double.TryParse(parts[1], out double distance))
                {
                    throw new Exception("Failed to parse distance value");
                }

                if (distance < MIN_DISTANCE || distance > MAX_DISTANCE)
                {
                    throw new Exception("Distance value out of range");
                }

                return distance;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public override async Task SetSamplingPeriodAsync(int period)
        {
            if (period < MIN_SAMPLING_PERIOD || period > MAX_SAMPLING_PERIOD)
            {
                throw new ArgumentException($"Sampling period must be between {MIN_SAMPLING_PERIOD} and {MAX_SAMPLING_PERIOD} ms");
            }
            await base.SetSamplingPeriodAsync(period);
        }

        public override async Task SetMeasurementModeAsync(MeasurementMode mode)
        {
            if (mode == MeasurementMode.HighPrecision)
            {
                await SetHighPrecisionModeAsync(true);
            }
            else
            {
                await SetHighPrecisionModeAsync(false);
            }
            await base.SetMeasurementModeAsync(mode);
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
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Invalid response from sensor");
                }

                string[] parts = response.Split(' ');
                double[] distances = new double[parts.Length - 1];

                for (int i = 1; i < parts.Length; i++)
                {
                    if (!double.TryParse(parts[i], out distances[i - 1]))
                    {
                        throw new Exception("Failed to parse distance value");
                    }

                    if (distances[i - 1] < MIN_DISTANCE || distances[i - 1] > MAX_DISTANCE)
                    {
                        throw new Exception("Distance value out of range");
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

        public async Task<double> GetAnalogOutputAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes("ANALOG\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Invalid response from sensor");
                }

                string[] parts = response.Split(' ');
                if (parts.Length < 2 || !double.TryParse(parts[1], out double value))
                {
                    throw new Exception("Failed to parse analog value");
                }

                return value;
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