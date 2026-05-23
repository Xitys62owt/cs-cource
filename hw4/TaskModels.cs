namespace TaskHub;

public enum TaskPriority
{
    Low = 1,
    Medium = 2,
    High = 3
}

public enum TaskState
{
    New = 1,
    InProgress = 2,
    Done = 3
}

public delegate bool TaskFilter(TaskItem task);

public delegate void OverdueTaskHandler(TaskItem task);

public sealed class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime Deadline { get; set; }
    public TaskState Status { get; set; } = TaskState.New;

    public bool IsOverdue => Deadline < DateTime.Now && Status != TaskState.Done;
}
