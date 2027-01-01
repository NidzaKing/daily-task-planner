namespace DailyTaskPlanner.Common.DTOs;

public class ShareTasksDto
{
    public int FriendId { get; set; }
    public required List<int> TaskIds { get; set; }
}