using System;

namespace ManualCreator.ScaleCommunication
{
    public enum ScaleModel
    {
        CASSW1,
        CASSW2,
        CASSW3,
        CASSW4
    }

    public static class ScaleFactory
    {
        public static IScale CreateScale(ScaleModel model, string portName)
        {
            return model switch
            {
                ScaleModel.CASSW1 => new CAS.CASSW1(portName),
                ScaleModel.CASSW2 => new CAS.CASSW2(portName),
                ScaleModel.CASSW3 => new CAS.CASSW3(portName),
                ScaleModel.CASSW4 => new CAS.CASSW4(portName),
                _ => throw new ArgumentException($"Unsupported scale model: {model}")
            };
        }
    }
} 