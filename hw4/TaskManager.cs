namespace TaskHub;

public sealed class TaskManager
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _syncRoot = new();

    public void AddTask(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);

        lock (_syncRoot)
        {
            if (task.Id == Guid.Empty)
            {
                task.Id = Guid.NewGuid();
            }

            _tasks.Add(task);
        }
    }

    public IReadOnlyList<TaskItem> GetAllTasks() => FindTasks(_ => true);

    public IReadOnlyList<TaskItem> GetCompletedTasks() => FindTasks(task => task.Status == TaskState.Done);

    public IReadOnlyList<TaskItem> GetPendingTasks() => FindTasks(task => task.Status != TaskState.Done);

    public IReadOnlyList<TaskItem> GetHighPriorityTasks() => FindTasks(task => task.Priority == TaskPriority.High);

    public IReadOnlyList<TaskItem> SearchByTitle(string titlePart) =>
        FindTasks(task => task.Title.Contains(titlePart, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<TaskItem> SearchByStatus(TaskState status) =>
        FindTasks(task => task.Status == status);

    public IReadOnlyList<TaskItem> SearchByPriority(TaskPriority priority) =>
        FindTasks(task => task.Priority == priority);

    public IReadOnlyList<TaskItem> FindTasks(TaskFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        lock (_syncRoot)
        {
            return _tasks
                .Where(task => filter(task))
                .OrderBy(task => task.Deadline)
                .ThenByDescending(task => task.Priority)
                .Select(Clone)
                .ToList();
        }
    }

    public bool UpdateTask(Guid taskId, Action<TaskItem> updateAction)
    {
        ArgumentNullException.ThrowIfNull(updateAction);

        lock (_syncRoot)
        {
            var task = _tasks.FirstOrDefault(item => item.Id == taskId);
            if (task is null)
            {
                return false;
            }

            updateAction(task);
            return true;
        }
    }

    public bool RemoveTask(Guid taskId)
    {
        lock (_syncRoot)
        {
            var task = _tasks.FirstOrDefault(item => item.Id == taskId);
            if (task is null)
            {
                return false;
            }

            _tasks.Remove(task);
            return true;
        }
    }

    public void ReplaceAll(IEnumerable<TaskItem> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);

        lock (_syncRoot)
        {
            _tasks.Clear();
            _tasks.AddRange(tasks.Select(Clone));
        }
    }

    private static TaskItem Clone(TaskItem task)
    {
        return new TaskItem
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Deadline = task.Deadline,
            Status = task.Status
        };
    }
}
