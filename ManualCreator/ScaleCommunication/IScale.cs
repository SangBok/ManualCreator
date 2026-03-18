using System;
using System.Threading.Tasks;

namespace ManualCreator.ScaleCommunication
{
    public interface IScale
    {
        /// <summary>
        /// 전자 저울과 연결을 시도합니다.
        /// </summary>
        /// <returns>연결 성공 여부</returns>
        Task<bool> ConnectAsync();

        /// <summary>
        /// 전자 저울과의 연결을 해제합니다.
        /// </summary>
        Task DisconnectAsync();

        /// <summary>
        /// 현재 무게 값을 읽어옵니다.
        /// </summary>
        /// <returns>무게 값 (g)</returns>
        Task<decimal> ReadWeightAsync();

        /// <summary>
        /// 전자 저울의 상태를 확인합니다.
        /// </summary>
        /// <returns>상태 정보</returns>
        Task<ScaleStatus> GetStatusAsync();
    }

    public class ScaleStatus
    {
        public bool IsConnected { get; set; }
        public bool IsStable { get; set; }
        public string ErrorMessage { get; set; }
        public decimal LastWeight { get; set; }
        public DateTime LastUpdateTime { get; set; }
    }
} 