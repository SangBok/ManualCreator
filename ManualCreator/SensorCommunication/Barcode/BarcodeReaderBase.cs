using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Barcode
{
    public abstract class BarcodeReaderBase : IBarcodeReader
    {
        protected SerialPort _serialPort;
        protected bool _isConnected;
        protected BarcodeType _currentType;
        protected TriggerMode _triggerMode;
        protected int _readTimeout;
        protected ReaderStatus _status;

        public bool IsConnected => _isConnected;
        public string PortName { get; }
        public int BaudRate { get; }
        public abstract BarcodeType SupportedTypes { get; }

        protected BarcodeReaderBase(string portName, int baudRate)
        {
            PortName = portName;
            BaudRate = baudRate;
            _isConnected = false;
            _currentType = BarcodeType.All;
            _triggerMode = TriggerMode.Manual;
            _readTimeout = 1000;
            _status = new ReaderStatus();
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
                    ReadTimeout = _readTimeout,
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

        public abstract Task<BarcodeData> ReadBarcodeAsync();

        public virtual async Task<ReaderStatus> GetStatusAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            _status.CurrentType = _currentType;
            _status.CurrentTriggerMode = _triggerMode;
            _status.ReadTimeout = _readTimeout;

            return _status;
        }

        public virtual async Task SetBarcodeTypeAsync(BarcodeType type)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if ((type & SupportedTypes) != type)
            {
                throw new ArgumentException("Unsupported barcode type");
            }

            try
            {
                string command = $"TYPE {(int)type}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set barcode type");
                }

                _currentType = type;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetTriggerModeAsync(TriggerMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            try
            {
                string command = $"TRIGGER {(int)mode}\r\n";
                _serialPort.Write(command);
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

        public virtual async Task SetReadTimeoutAsync(int milliseconds)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Reader is not connected");
            }

            if (milliseconds < 0)
            {
                throw new ArgumentException("Timeout must be non-negative");
            }

            try
            {
                string command = $"TIMEOUT {milliseconds}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set read timeout");
                }

                _readTimeout = milliseconds;
                _serialPort.ReadTimeout = milliseconds;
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