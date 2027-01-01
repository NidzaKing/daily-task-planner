using DailyTaskPlanner.Common.Enums;

namespace DailyTaskPlanner.Common;

public class ResultPackage<T>
{
    public ResultStatus Status { get; set; } = ResultStatus.OK;

    public string Message { get; set; } = string.Empty;

    public T? Data { get; set; }

    public ResultPackage() { }

    public ResultPackage(T data, ResultStatus status = ResultStatus.OK, string message = "")
    {
        Data = data;
        Status = status;
        Message = message;
    }

    public ResultPackage(ResultStatus status, string message)
    {
        Status = status;
        Message = message;
    }
}