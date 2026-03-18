using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.SICK
{
    public abstract class SickDistanceSensorBase : ISickDistanceSensor
    {
        protected SerialPort _serialPort;
        protected bool _isConnected;
        protected MeasurementMode _measurementMode;
        protected int _samplingPeriod;
        protected FilterMode _filterMode;
        protected OutputMode _outputMode;
        protected SensorStatus _status;

        public bool IsConnected => _isConnected;
        public string PortName { get; }
        public int BaudRate { get; }

        protected SickDistanceSensorBase(string portName, int baudRate)
        {
            PortName = portName;
            BaudRate = baudRate;
            _isConnected = false;
            _measurementMode = MeasurementMode.Standard;
            _samplingPeriod = 100;
            _filterMode = FilterMode.None;
            _outputMode = OutputMode.Distance;
            _status = new SensorStatus();
        }

        public virtual async Task ConnectAsync()
        {
            if (_isConnected)
            {
                return;
            }

            try
            {
                _serialPort = new SerialPort(PortName, BaudRate)
                {
                    DataBits = 8,
                    Parity = Parity.None,
                    StopBits = StopBits.One,
                    ReadTimeout = 1000,
                    WriteTimeout = 1000
                };

                _serialPort.Open();
                _isConnected = true;
                _status.IsError = false;
                _status.ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task DisconnectAsync()
        {
            if (!_isConnected)
            {
                return;
            }

            try
            {
                _serialPort.Close();
                _serialPort.Dispose();
                _isConnected = false;
                _status.IsError = false;
                _status.ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public abstract Task<double> ReadDistanceAsync();

        public virtual async Task<SensorStatus> GetStatusAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            _status.CurrentMode = _measurementMode;
            _status.SamplingPeriod = _samplingPeriod;
            _status.CurrentFilter = _filterMode;
            _status.CurrentOutput = _outputMode;

            return _status;
        }

        public virtual async Task SetMeasurementModeAsync(MeasurementMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                string command = $"MODE {(int)mode}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set measurement mode");
                }

                _measurementMode = mode;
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

            try
            {
                string command = $"PERIOD {period}\r\n";
                _serialPort.Write(command);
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

        public virtual async Task SetFilterModeAsync(FilterMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Sensor is not connected");
            }

            try
            {
                string command = $"FILTER {(int)mode}\r\n";
                _serialPort.Write(command);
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
                string command = $"OUTPUT {(int)mode}\r\n";
                _serialPort.Write(command);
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
    }
} 