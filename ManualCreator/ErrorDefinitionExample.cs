using System;
using System.Collections.Generic;
using static ManualCreator.ErrorCodeDefine;

namespace ManualCreator
{
    public class ErrorDefinitionExample
    {
        public static void CreateAndSaveExample()
        {
            // Create example error definitions
            var errorDefinitions = new List<ErrorDefinition>
            {
                new ErrorDefinition((int)ErrorCode.NotDefinedError, Enum.GetName(typeof(ErrorCode), ErrorCode.NotDefinedError))
                {
                    Messages = new ErrorDefinition.LocalizedMessages
                    {
                        en = "Invalid input provided",
                        ko = "잘못된 입력이 제공되었습니다",
                        vn = "Đầu vào không hợp lệ",
                        es = "Entrada inválida proporcionada",
                        zh = "提供的输入无效",
                        pl = "Podano nieprawidłowe dane wejściowe"
                    },
                    MessagesInfo = new ErrorDefinition.LocalizedRecoveryInfos
                    {
                        en = "Please check your input and try again",
                        ko = "입력을 확인하고 다시 시도하세요",
                        vn = "Vui lòng kiểm tra đầu vào và thử lại",
                        es = "Por favor, verifique su entrada e inténtelo de nuevo",
                        zh = "请检查您的输入并重试",
                        pl = "Sprawdź swoje dane wejściowe i spróbuj ponownie"
                    }
                },

                new ErrorDefinition((int)ErrorCode.NotDefinedWarning, Enum.GetName(typeof(ErrorCode), ErrorCode.NotDefinedWarning))
                {
                    Messages = new ErrorDefinition.LocalizedMessages
                    {
                        en = "Invalid input provided",
                        ko = "잘못된 입력이 제공되었습니다",
                        vn = "Đầu vào không hợp lệ",
                        es = "Entrada inválida proporcionada",
                        zh = "提供的输入无效",
                        pl = "Podano nieprawidłowe dane wejściowe"
                    },
                    MessagesInfo = new ErrorDefinition.LocalizedRecoveryInfos
                    {
                        en = "Please check your input and try again",
                        ko = "입력을 확인하고 다시 시도하세요",
                        vn = "Vui lòng kiểm tra đầu vào và thử lại",
                        es = "Por favor, verifique su entrada e inténtelo de nuevo",
                        zh = "请检查您的输入并重试",
                        pl = "Sprawdź swoje dane wejściowe i spróbuj ponownie"
                    }
                },

                new ErrorDefinition((int)ErrorCode.InterlockNotDefined, Enum.GetName(typeof(ErrorCode), ErrorCode.InterlockNotDefined))
                {
                    Messages = new ErrorDefinition.LocalizedMessages
                    {
                        en = "Invalid input provided",
                        ko = "잘못된 입력이 제공되었습니다",
                        vn = "Đầu vào không hợp lệ",
                        es = "Entrada inválida proporcionada",
                        zh = "提供的输入无效",
                        pl = "Podano nieprawidłowe dane wejściowe"
                    },
                    MessagesInfo = new ErrorDefinition.LocalizedRecoveryInfos
                    {
                        en = "Please check your input and try again",
                        ko = "입력을 확인하고 다시 시도하세요",
                        vn = "Vui lòng kiểm tra đầu vào và thử lại",
                        es = "Por favor, verifique su entrada e inténtelo de nuevo",
                        zh = "请检查您的输入并重试",
                        pl = "Sprawdź swoje dane wejściowe i spróbuj ponownie"
                    }
                },

                new ErrorDefinition((int)ErrorCode.InterlockAxisMoveFail, Enum.GetName(typeof(ErrorCode), ErrorCode.InterlockAxisMoveFail))
                {
                    Messages = new ErrorDefinition.LocalizedMessages
                    {
                        en = "Invalid input provided",
                        ko = "잘못된 입력이 제공되었습니다",
                        vn = "Đầu vào không hợp lệ",
                        es = "Entrada inválida proporcionada",
                        zh = "提供的输入无效",
                        pl = "Podano nieprawidłowe dane wejściowe"
                    },
                    MessagesInfo = new ErrorDefinition.LocalizedRecoveryInfos
                    {
                        en = "Please check your input and try again",
                        ko = "입력을 확인하고 다시 시도하세요",
                        vn = "Vui lòng kiểm tra đầu vào và thử lại",
                        es = "Por favor, verifique su entrada e inténtelo de nuevo",
                        zh = "请检查您的输入并重试",
                        pl = "Sprawdź swoje dane wejściowe i spróbuj ponownie"
                    }
                },

                new ErrorDefinition((int)ErrorCode.IOBoardInitializeFail, Enum.GetName(typeof(ErrorCode), ErrorCode.IOBoardInitializeFail))
                {
                    Messages = new ErrorDefinition.LocalizedMessages
                    {
                        en = "Invalid input provided",
                        ko = "잘못된 입력이 제공되었습니다",
                        vn = "Đầu vào không hợp lệ",
                        es = "Entrada inválida proporcionada",
                        zh = "提供的输入无效",
                        pl = "Podano nieprawidłowe dane wejściowe"
                    },
                    MessagesInfo = new ErrorDefinition.LocalizedRecoveryInfos
                    {
                        en = "Please check your input and try again",
                        ko = "입력을 확인하고 다시 시도하세요",
                        vn = "Vui lòng kiểm tra đầu vào và thử lại",
                        es = "Por favor, verifique su entrada e inténtelo de nuevo",
                        zh = "请检查您的输入并重试",
                        pl = "Sprawdź swoje dane wejściowe i spróbuj ponownie"
                    }
                },

                new ErrorDefinition((int)ErrorCode.IOReadInputFail, Enum.GetName(typeof(ErrorCode), ErrorCode.IOReadInputFail))
                {
                    Messages = new ErrorDefinition.LocalizedMessages
                    {
                        en = "Invalid input provided",
                        ko = "잘못된 입력이 제공되었습니다",
                        vn = "Đầu vào không hợp lệ",
                        es = "Entrada inválida proporcionada",
                        zh = "提供的输入无效",
                        pl = "Podano nieprawidłowe dane wejściowe"
                    },
                    MessagesInfo = new ErrorDefinition.LocalizedRecoveryInfos
                    {
                        en = "Please check your input and try again",
                        ko = "입력을 확인하고 다시 시도하세요",
                        vn = "Vui lòng kiểm tra đầu vào và thử lại",
                        es = "Por favor, verifique su entrada e inténtelo de nuevo",
                        zh = "请检查您的输入并重试",
                        pl = "Sprawdź swoje dane wejściowe i spróbuj ponownie"
                    }
                },

                new ErrorDefinition((int)ErrorCode.IOReadOutputFail, Enum.GetName(typeof(ErrorCode), ErrorCode.IOReadOutputFail))
                {
                    Messages = new ErrorDefinition.LocalizedMessages
                    {
                        en = "Invalid input provided",
                        ko = "잘못된 입력이 제공되었습니다",
                        vn = "Đầu vào không hợp lệ",
                        es = "Entrada inválida proporcionada",
                        zh = "提供的输入无效",
                        pl = "Podano nieprawidłowe dane wejściowe"
                    },
                    MessagesInfo = new ErrorDefinition.LocalizedRecoveryInfos
                    {
                        en = "Please check your input and try again",
                        ko = "입력을 확인하고 다시 시도하세요",
                        vn = "Vui lòng kiểm tra đầu vào và thử lại",
                        es = "Por favor, verifique su entrada e inténtelo de nuevo",
                        zh = "请检查您的输入并重试",
                        pl = "Sprawdź swoje dane wejściowe i spróbuj ponownie"
                    }
                },

                new ErrorDefinition((int)ErrorCode.IOWriteOutputFail, Enum.GetName(typeof(ErrorCode), ErrorCode.IOWriteOutputFail))
                {
                    Messages = new ErrorDefinition.LocalizedMessages
                    {
                        en = "Invalid input provided",
                        ko = "잘못된 입력이 제공되었습니다",
                        vn = "Đầu vào không hợp lệ",
                        es = "Entrada inválida proporcionada",
                        zh = "提供的输入无效",
                        pl = "Podano nieprawidłowe dane wejściowe"
                    },
                    MessagesInfo = new ErrorDefinition.LocalizedRecoveryInfos
                    {
                        en = "Please check your input and try again",
                        ko = "입력을 확인하고 다시 시도하세요",
                        vn = "Vui lòng kiểm tra đầu vào và thử lại",
                        es = "Por favor, verifique su entrada e inténtelo de nuevo",
                        zh = "请检查您的输入并重试",
                        pl = "Sprawdź swoje dane wejściowe i spróbuj ponownie"
                    }
                },
            };

            // Save to XML file
            string filePath = "ErrorDefinitions.xml";
            ErrorDefinition.SaveToXml(errorDefinitions, filePath);
            Console.WriteLine($"Error definitions saved to {filePath}");
        }

        public static void LoadAndDisplayExample()
        {
            string filePath = "ErrorDefinitions.xml";
            var loadedDefinitions = ErrorDefinition.LoadFromXml(filePath);

            Console.WriteLine("Loaded Error Definitions:");
            foreach (var error in loadedDefinitions)
            {
                Console.WriteLine($"\nError Code: {error.ErrorCode}");
                Console.WriteLine($"Enum Name: {error.EnumName}");
                Console.WriteLine("Messages:");
                Console.WriteLine($"  English: {error.Messages.en}");
                Console.WriteLine($"  Korean: {error.Messages.ko}");
                Console.WriteLine("Recovery Info:");
                Console.WriteLine($"  English: {error.MessagesInfo.en}");
                Console.WriteLine($"  Korean: {error.MessagesInfo.ko}");
            }
        }
    }
} 