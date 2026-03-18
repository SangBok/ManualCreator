using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Keyence
{
    public abstract class KeyenceDistanceSensorBase : IDistanceSensor
    {
        protected SerialPort _serialPort;
        protected bool _isConnected;
        protected SensorStatus _status;

        protected KeyenceDistanceSensorBase(string portName, int baudRate = 9600)
        {
            _serialPort = new SerialPort
            {
                PortName = portName,
                BaudRate = baudRate,
                DataBits = 8,
                Parity = Parity.None,
                StopBits = StopBits.One
            };
            _status = new SensorStatus();
        }

        public virtual async Task<bool> ConnectAsync()
        {
            try
            {
                if (!_serialPort.IsOpen)
                {
                    _serialPort.Open();
                    _isConnected = true;
                    _status.IsConnected = true;
                    return true;
                }
                return true;
            }
            catch (Exception ex)
            {
                _status.ErrorMessage = ex.Message;
                _status.IsError = true;
                _isConnected = false;
                _status.IsConnected = false;
                return false;
            }
        }

        public virtual async Task DisconnectAsync()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _isConnected = false;
                _status.IsConnected = false;
            }
        }

        public abstract Task<double> ReadDistanceAsync();

        public virtual async Task<SensorStatus> GetStatusAsync()
        {
            _status.LastUpdateTime = DateTime.Now;
            return _status;
        }

        public abstract Task SetMeasurementModeAsync(int mode);

        public abstract Task SetSamplingPeriodAsync(int period);

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _serialPort?.Dispose();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
} 