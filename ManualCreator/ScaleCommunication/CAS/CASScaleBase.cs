using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace ManualCreator.ScaleCommunication.CAS
{
    public abstract class CASScaleBase : IScale
    {
        protected SerialPort _serialPort;
        protected bool _isConnected;
        protected ScaleStatus _status;

        protected CASScaleBase(string portName, int baudRate = 9600)
        {
            _serialPort = new SerialPort
            {
                PortName = portName,
                BaudRate = baudRate,
                DataBits = 8,
                Parity = Parity.None,
                StopBits = StopBits.One
            };
            _status = new ScaleStatus();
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

        public abstract Task<decimal> ReadWeightAsync();

        public virtual async Task<ScaleStatus> GetStatusAsync()
        {
            _status.LastUpdateTime = DateTime.Now;
            return _status;
        }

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