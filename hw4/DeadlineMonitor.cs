namespace TaskHub;

public sealed class DeadlineMonitor : IDisposable
{
    private readonly Func<IReadOnlyList<TaskItem>> _taskSource;
    private readonly HashSet<Guid> _notifiedTaskIds = new();
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private readonly Task _monitoringTask;
    private readonly TimeSpan _interval;
    private bool _disposed;

    public DeadlineMonitor(Func<IReadOnlyList<TaskItem>> taskSource, TimeSpan interval)
    {
        _taskSource = taskSource ?? throw new ArgumentNullException(nameof(taskSource));
        _interval = interval;
        _monitoringTask = Task.Run(() => MonitorAsync(_cancellationTokenSource.Token));
    }

    public event OverdueTaskHandler? TaskOverdue;

    private async Task MonitorAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(_interval);

        try
        {
            while (await timer.WaitForNextTickAsync(cancellationToken))
            {
                foreach (var task in _taskSource())
                {
                    if (task.IsOverdue)
                    {
                        if (_notifiedTaskIds.Add(task.Id))
                        {
                            TaskOverdue?.Invoke(task);
                        }
                    }
                    else
                    {
                        _notifiedTaskIds.Remove(task.Id);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _cancellationTokenSource.Cancel();

        try
        {
            _monitoringTask.GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            _cancellationTokenSource.Dispose();
        }
    }
}
