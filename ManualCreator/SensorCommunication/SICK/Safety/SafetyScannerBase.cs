using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.SICK.Safety
{
    public abstract class SafetyScannerBase : ISafetyScanner
    {
        protected SerialPort _serialPort;
        protected bool _isConnected;
        protected OperatingMode _operatingMode;
        protected int _scanFrequency;
        protected int _fieldSetNumber;
        protected int _monitoringCase;
        protected FieldConfiguration _fieldConfig;
        protected OutputConfiguration _outputConfig;
        protected ScannerStatus _status;

        public bool IsConnected => _isConnected;
        public string PortName { get; }
        public int BaudRate { get; }

        protected SafetyScannerBase(string portName, int baudRate)
        {
            PortName = portName;
            BaudRate = baudRate;
            _isConnected = false;
            _operatingMode = OperatingMode.Standard;
            _scanFrequency = 25; // 기본 스캔 주파수 (Hz)
            _fieldSetNumber = 1;
            _monitoringCase = 1;
            _fieldConfig = FieldConfiguration.Standard;
            _outputConfig = OutputConfiguration.Standard;
            _status = new ScannerStatus();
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

        public abstract Task<ScanData> GetScanDataAsync();

        public virtual async Task<ScannerStatus> GetStatusAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            _status.CurrentMode = _operatingMode;
            _status.ScanFrequency = _scanFrequency;
            _status.FieldSetNumber = _fieldSetNumber;
            _status.MonitoringCase = _monitoringCase;
            _status.CurrentFieldConfig = _fieldConfig;
            _status.CurrentOutputConfig = _outputConfig;

            return _status;
        }

        public virtual async Task SetScanFrequencyAsync(int frequency)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                string command = $"FREQ {frequency}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set scan frequency");
                }

                _scanFrequency = frequency;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetFieldSetAsync(int fieldSetNumber)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                string command = $"FIELDSET {fieldSetNumber}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set field set");
                }

                _fieldSetNumber = fieldSetNumber;
                _status.IsFieldSetValid = true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetOperatingModeAsync(OperatingMode mode)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                string command = $"MODE {(int)mode}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set operating mode");
                }

                _operatingMode = mode;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetMonitoringCaseAsync(int caseNumber)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                string command = $"CASE {caseNumber}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set monitoring case");
                }

                _monitoringCase = caseNumber;
                _status.IsMonitoringCaseValid = true;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetFieldConfigurationAsync(FieldConfiguration config)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                string command = $"FIELDCONFIG {(int)config}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set field configuration");
                }

                _fieldConfig = config;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public virtual async Task SetOutputConfigurationAsync(OutputConfiguration config)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                string command = $"OUTPUTCONFIG {(int)config}\r\n";
                _serialPort.Write(command);
                string response = _serialPort.ReadLine();

                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set output configuration");
                }

                _outputConfig = config;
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