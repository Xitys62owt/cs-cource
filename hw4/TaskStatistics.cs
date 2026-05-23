namespace TaskHub;

public sealed class TaskStatistics
{
    public int TotalCount { get; init; }
    public int CompletedCount { get; init; }
    public int OverdueCount { get; init; }
    public Dictionary<TaskPriority, int> PriorityStats { get; init; } = new();
}

public static class TaskStatisticsBuilder
{
    public static TaskStatistics Build(IEnumerable<TaskItem> tasks)
    {
        var taskList = tasks.ToList();
        var priorityStats = Enum
            .GetValues<TaskPriority>()
            .ToDictionary(priority => priority, priority => taskList.Count(task => task.Priority == priority));

        return new TaskStatistics
        {
            TotalCount = taskList.Count,
            CompletedCount = taskList.Count(task => task.Status == TaskState.Done),
            OverdueCount = taskList.Count(task => task.IsOverdue),
            PriorityStats = priorityStats
        };
    }
}
