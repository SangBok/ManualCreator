using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.IO;

namespace ManualCreator
{
    [Serializable]
    [XmlRoot("ErrorDefinitions")]
    public class ErrorDefinition
    {
        public ErrorDefinition()
        {

        }

        public int ErrorCode { get; set; }
        public string EnumName { get; set; }
        [Serializable]
        public class LocalizedMessages
        {
            public string en { get; set; }
            public string ko { get; set; }
            public string vn { get; set; }
            public string es { get; set; }
            public string zh { get; set; }
            public string pl { get; set; }
        }
        [Serializable]
        public class LocalizedRecoveryInfos
        {
            public string en { get; set; }
            public string ko { get; set; }
            public string vn { get; set; }
            public string es { get; set; }
            public string zh { get; set; }
            public string pl { get; set; }
        }
        public LocalizedMessages Messages { get; set; } = new LocalizedMessages();
        public LocalizedRecoveryInfos MessagesInfo { get; set; } = new LocalizedRecoveryInfos();
        public ErrorDefinition(int errorCode, string enumName)
        {
            ErrorCode = errorCode;
            EnumName = enumName;
        }

        public static void SaveToXml(List<ErrorDefinition> errorDefinitions, string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<ErrorDefinition>));
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, errorDefinitions);
            }
        }

        public static List<ErrorDefinition> LoadFromXml(string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<ErrorDefinition>));
            using (var reader = new StreamReader(filePath))
            {
                return (List<ErrorDefinition>)serializer.Deserialize(reader);
            }
        }
    }
}
