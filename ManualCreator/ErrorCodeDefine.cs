using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManualCreator
{
    public static class ErrorCodeDefine
    {
        public const int Success = 0;

        public enum ErrorCode
        {
            Success = ErrorCodeDefine.Success,

            NotDefinedError = 1001,
            NotDefinedWarning = 1002,

            InterlockNotDefined = 2001,
            InterlockAxisMoveFail = 2002,
            
            IOBoardInitializeFail = 3001,
            IOReadInputFail = 3002,
            IOReadOutputFail = 3003,
            IOWriteOutputFail = 3004,

        }
    }
}
