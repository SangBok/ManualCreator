using System;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator.ScaleCommunication.CAS
{
    public class CASSW1 : CASScaleBase
    {
        public CASSW1(string portName) : base(portName)
        {
        }

        public override async Task<decimal> ReadWeightAsync()
        {
            if (!_isConnected)
            {
                throw new InvalidOperationException("Scale is not connected");
            }

            try
            {
                // CAS SW-1 프로토콜에 따른 명령어 전송
                byte[] command = Encoding.ASCII.GetBytes("W\r\n");
                _serialPort.Write(command, 0, command.Length);

                // 응답 대기
                string response = _serialPort.ReadLine();
                
                // 응답 파싱 (예: "S S 0.000 kg")
                string[] parts = response.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 4 && decimal.TryParse(parts[2], out decimal weight))
                {
                    _status.LastWeight = weight;
                    _status.IsStable = parts[0] == "S";
                    return weight;
                }

                throw new Exception("Invalid response format");
            }
            catch (Exception ex)
            {
                _status.ErrorMessage = ex.Message;
                throw;
            }
        }
    }
} 