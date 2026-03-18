using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace ManualCreator
{
    [Serializable]
    [XmlRoot("TroubleshootingManual")]
    public class DefError
    {
        public DefError()
        {
            Steps = new List<TroubleshootingStep>();
            Images = new List<ManualImage>();
        }

        public int ErrorCode { get; set; }
        public string ErrorName { get; set; }
        public string Description { get; set; }
        public List<TroubleshootingStep> Steps { get; set; }
        public string Prevention { get; set; }
        public string RelatedErrors { get; set; }
        public List<ManualImage> Images { get; set; }

        [Serializable]
        public class TroubleshootingStep
        {
            public int StepNumber { get; set; }
            public string Action { get; set; }
            public string ExpectedResult { get; set; }
            public string Notes { get; set; }
            public List<ManualImage> StepImages { get; set; } = new List<ManualImage>();
        }

        [Serializable]
        public class ManualImage
        {
            public string FilePath { get; set; }
            public string Caption { get; set; }
            public string AltText { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
        }

        public static void SaveToXml(List<DefError> errors, string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<DefError>));
            using (var writer = new System.IO.StreamWriter(filePath))
            {
                serializer.Serialize(writer, errors);
            }
        }

        public static List<DefError> LoadFromXml(string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<DefError>));
            using (var reader = new System.IO.StreamReader(filePath))
            {
                return (List<DefError>)serializer.Deserialize(reader);
            }
        }
    }
}
