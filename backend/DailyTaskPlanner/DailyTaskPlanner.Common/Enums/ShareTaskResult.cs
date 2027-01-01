namespace DailyTaskPlanner.Common.Enums;

public enum ShareTaskResult
{
    UserNotFound,
    FriendNotFound,
    TaskNotFound,
    AlreadyShared,
    CannotShareWithSelf,
    Success,
    Error,
    DatabaseError
}