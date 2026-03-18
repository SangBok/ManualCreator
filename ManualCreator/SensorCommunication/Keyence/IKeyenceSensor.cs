using System;
using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Keyence
{
    public interface IKeyenceSensor
    {
        /// <summary>
        /// 센서와 연결을 시도합니다.
        /// </summary>
        /// <returns>연결 성공 여부</returns>
        Task<bool> ConnectAsync();

        /// <summary>
        /// 센서와의 연결을 해제합니다.
        /// </summary>
        Task DisconnectAsync();

        /// <summary>
        /// 센서의 상태를 확인합니다.
        /// </summary>
        /// <returns>상태 정보</returns>
        Task<SensorStatus> GetStatusAsync();
    }

    public class SensorStatus
    {
        public bool IsConnected { get; set; }
        public bool IsError { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime LastUpdateTime { get; set; }
    }
} 