using System.Threading.Tasks;

namespace ManualCreator.SensorCommunication.Keyence
{
    public interface IDistanceSensor : IKeyenceSensor
    {
        /// <summary>
        /// 현재 거리 값을 읽어옵니다.
        /// </summary>
        /// <returns>거리 값 (mm)</returns>
        Task<double> ReadDistanceAsync();

        /// <summary>
        /// 측정 모드를 설정합니다.
        /// </summary>
        /// <param name="mode">측정 모드 (0: 표준, 1: 고속, 2: 고정밀)</param>
        Task SetMeasurementModeAsync(int mode);

        /// <summary>
        /// 샘플링 주기를 설정합니다.
        /// </summary>
        /// <param name="period">샘플링 주기 (ms)</param>
        Task SetSamplingPeriodAsync(int period);
    }
} 