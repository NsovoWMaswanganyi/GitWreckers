using System;

namespace MarineCore.Models
{
    /// <summary>
    /// Result object returned by ServiceController methods.
    ///
    /// Code conventions:
    ///   1   = Success
    ///   0   = Prerequisite failure (validation blocked the operation)
    ///   2   = Success with a special meaning (e.g. "status updated, no invoice generated")
    ///   3   = Success with a special meaning (e.g. "collected, existing invoice kept")
    ///   -1  = Generic failure
    ///   -2  = Exception (see Error property)
    ///   -11 = Transaction rolled back (see Error property)
    ///
    /// IsSuccess is true for any positive Code. To test for a specific
    /// success sub-type, compare Code directly (e.g. result.Code == 3).
    /// </summary>
    public class OperationResult
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public Exception Error { get; set; }

        public bool IsSuccess => Code > 0;
        public bool IsFailure => !IsSuccess;

        public static OperationResult Success(string message = "")
        {
            return new OperationResult
            {
                Code = 1,
                Message = message ?? ""
            };
        }

        public static OperationResult SuccessWithCode(int code, string message = "")
        {
            if (code <= 0)
            {
                throw new ArgumentException(
                    "SuccessWithCode requires a positive code.", nameof(code));
            }

            return new OperationResult
            {
                Code = code,
                Message = message ?? ""
            };
        }

        public static OperationResult PrerequisiteFailed(string message)
        {
            return new OperationResult
            {
                Code = 0,
                Message = message ?? ""
            };
        }

        public static OperationResult Failed(string message, Exception error = null)
        {
            return new OperationResult
            {
                Code = -1,
                Message = message ?? "",
                Error = error
            };
        }

        public static OperationResult ExceptionResult(
            int code,
            string message,
            Exception error)
        {
            return new OperationResult
            {
                Code = code,
                Message = message ?? "",
                Error = error
            };
        }
    }
}