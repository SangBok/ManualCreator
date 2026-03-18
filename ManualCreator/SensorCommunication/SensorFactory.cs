using System;

namespace ManualCreator.SensorCommunication
{
    public enum SensorModel
    {
        KeyenceIL100,
        KeyenceIL300,
        KeyenceIL1000
    }

    public static class SensorFactory
    {
        public static IKeyenceSensor CreateSensor(SensorModel model, string portName)
        {
            return model switch
            {
                SensorModel.KeyenceIL100 => new Keyence.IL100(portName),
                SensorModel.KeyenceIL300 => new Keyence.IL300(portName),
                SensorModel.KeyenceIL1000 => new Keyence.IL1000(portName),
                _ => throw new ArgumentException($"Unsupported sensor model: {model}")
            };
        }
    }
} 
 