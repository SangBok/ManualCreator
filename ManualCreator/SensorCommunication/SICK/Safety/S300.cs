using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.SICK.Safety
{
    public class S300 : SafetyScannerBase
    {
        private const int MIN_SCAN_FREQUENCY = 15;  // 15Hz
        private const int MAX_SCAN_FREQUENCY = 30;  // 30Hz
        private const int MAX_FIELD_SETS = 8;
        private const int MAX_MONITORING_CASES = 8;
        private const int SCAN_POINTS = 275;  // 스캔 포인트 수
        private bool _isHighPerformanceMode;

        public S300(string portName) : base(portName, 115200)
        {
            _isHighPerformanceMode = false;
        }

        public override async Task<ScanData> GetScanDataAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes("SCAN\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Invalid response from scanner");
                }

                var scanData = new ScanData
                {
                    IsValid = true,
                    Distances = new double[SCAN_POINTS],
                    Intensities = new double[SCAN_POINTS],
                    ScanFrequency = _scanFrequency,
                    FieldSetNumber = _fieldSetNumber,
                    CurrentMode = _operatingMode,
                    MonitoringCase = _monitoringCase
                };

                // 스캔 데이터 파싱
                string[] parts = response.Split(' ');
                if (parts.Length < SCAN_POINTS * 2 + 1)
                {
                    throw new Exception("Invalid scan data format");
                }

                for (int i = 0; i < SCAN_POINTS; i++)
                {
                    if (!double.TryParse(parts[i * 2 + 1], out scanData.Distances[i]) ||
                        !double.TryParse(parts[i * 2 + 2], out scanData.Intensities[i]))
                    {
                        throw new Exception("Failed to parse scan data");
                    }
                }

                return scanData;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public override async Task SetScanFrequencyAsync(int frequency)
        {
            if (frequency < MIN_SCAN_FREQUENCY || frequency > MAX_SCAN_FREQUENCY)
            {
                throw new ArgumentException($"Scan frequency must be between {MIN_SCAN_FREQUENCY} and {MAX_SCAN_FREQUENCY} Hz");
            }
            await base.SetScanFrequencyAsync(frequency);
        }

        public override async Task SetFieldSetAsync(int fieldSetNumber)
        {
            if (fieldSetNumber < 1 || fieldSetNumber > MAX_FIELD_SETS)
            {
                throw new ArgumentException($"Field set number must be between 1 and {MAX_FIELD_SETS}");
            }
            await base.SetFieldSetAsync(fieldSetNumber);
        }

        public override async Task SetMonitoringCaseAsync(int caseNumber)
        {
            if (caseNumber < 1 || caseNumber > MAX_MONITORING_CASES)
            {
                throw new ArgumentException($"Monitoring case number must be between 1 and {MAX_MONITORING_CASES}");
            }
            await base.SetMonitoringCaseAsync(caseNumber);
        }

        public override async Task SetOperatingModeAsync(OperatingMode mode)
        {
            if (mode == OperatingMode.HighPerformance)
            {
                await SetHighPerformanceModeAsync(true);
            }
            else
            {
                await SetHighPerformanceModeAsync(false);
            }
            await base.SetOperatingModeAsync(mode);
        }

        public async Task SetHighPerformanceModeAsync(bool enable)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"HIGHPERF {(enable ? "1" : "0")}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Failed to set high performance mode");
                }

                _isHighPerformanceMode = enable;
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task<bool> IsFieldSetValidAsync(int fieldSetNumber)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"CHECK_FIELDSET {fieldSetNumber}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                return response.StartsWith("OK");
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task<bool> IsMonitoringCaseValidAsync(int caseNumber)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"CHECK_CASE {caseNumber}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                return response.StartsWith("OK");
            }
            catch (Exception ex)
            {
                _status.IsError = true;
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }

        public async Task<double[]> GetFieldSetDistancesAsync(int fieldSetNumber)
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scanner is not connected");
            }

            try
            {
                byte[] command = Encoding.ASCII.GetBytes($"FIELDSET_DIST {fieldSetNumber}\r\n");
                _serialPort.Write(command, 0, command.Length);

                string response = _serialPort.ReadLine();
                if (!response.StartsWith("OK"))
                {
                    throw new Exception("Invalid response from scanner");
                }

                string[] parts = response.Split(' ');
                double[] distances = new double[parts.Length - 1];

                for (int i = 1; i < parts.Length; i++)
                {
                    if (!double.TryParse(parts[i], out distances[i - 1]))
                    {
                        throw new Exception("Failed to parse distance value");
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