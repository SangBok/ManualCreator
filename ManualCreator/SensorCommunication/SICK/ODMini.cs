using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.SICK
{
    public class ODMini : SickDistanceSensorBase
    {
        private const double MIN_DISTANCE = 0.02;  // 20mm
        private const double MAX_DISTANCE = 0.3;   // 300mm
        private const int MIN_SAMPLING_PERIOD = 20;  // 20ms
        private const int MAX_SAMPLING_PERIOD = 2000; // 2000ms
        private bool _isHighSpeedMode;

        public ODMini(string portName) : base(portName, 9600)
        {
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
                throw new ArgumentException("OD Mini does not support High Precision mode");
            }

            if (mode == MeasurementMode.HighSpeed)
            {
                await SetHighSpeedModeAsync(true);
            }
            else
            {
                await SetHighSpeedModeAsync(false);
            }
            await base.SetMeasurementModeAsync(mode);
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