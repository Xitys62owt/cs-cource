using System.Text.Json;

namespace TaskHub;

public sealed class TaskHubApplication : IDisposable
{
    private readonly TaskManager _taskManager = new();
    private readonly IAsyncFileStorage<TaskItem> _storage = new JsonFileStorage<TaskItem>();
    private readonly DeadlineMonitor _deadlineMonitor;
    private readonly string _defaultStoragePath;
    private bool _disposed;

    public TaskHubApplication()
    {
        _defaultStoragePath = Path.Combine(AppContext.BaseDirectory, "tasks.json");
        _deadlineMonitor = new DeadlineMonitor(() => _taskManager.GetAllTasks(), TimeSpan.FromSeconds(5));
        _deadlineMonitor.TaskOverdue += HandleOverdueTask;
    }

    public async Task RunAsync()
    {
        var shouldExit = false;

        while (!shouldExit)
        {
            ShowMenu();
            var choice = ConsoleUi.PromptInt("Выберите пункт меню", 0, 8);
            ConsoleUi.WriteLine();

            switch (choice)
            {
                case 1:
                    CreateTask();
                    break;
                case 2:
                    ViewTasks();
                    break;
                case 3:
                    EditTask();
                    break;
                case 4:
                    DeleteTask();
                    break;
                case 5:
                    SearchTasks();
                    break;
                case 6:
                    ShowStatistics();
                    break;
                case 7:
                    await SaveTasksAsync();
                    break;
                case 8:
                    await LoadTasksAsync();
                    break;
                case 0:
                    shouldExit = true;
                    ConsoleUi.WriteLine("Завершение работы");
                    break;
            }

            if (!shouldExit)
            {
                ConsoleUi.Pause();
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _deadlineMonitor.TaskOverdue -= HandleOverdueTask;
        _deadlineMonitor.Dispose();
    }

    private static void ShowViewMenu()
    {
        ConsoleUi.WriteLine("1. Все задачи");
        ConsoleUi.WriteLine("2. Выполненные");
        ConsoleUi.WriteLine("3. Невыполненные");
        ConsoleUi.WriteLine("4. С высоким приоритетом");
    }

    private static void ShowSearchMenu()
    {
        ConsoleUi.WriteLine("1. По названию");
        ConsoleUi.WriteLine("2. По статусу");
        ConsoleUi.WriteLine("3. По приоритету");
    }

    private void ShowMenu()
    {
        ConsoleUi.WriteHeader("TaskHub");
        ConsoleUi.WriteLine($"Файл по умолчанию: {_defaultStoragePath}");
        ConsoleUi.WriteLine("1. Создать задачу");
        ConsoleUi.WriteLine("2. Просмотреть задачи");
        ConsoleUi.WriteLine("3. Редактировать задачу");
        ConsoleUi.WriteLine("4. Удалить задачу");
        ConsoleUi.WriteLine("5. Поиск задач");
        ConsoleUi.WriteLine("6. Статистика");
        ConsoleUi.WriteLine("7. Сохранить в файл");
        ConsoleUi.WriteLine("8. Загрузить из файла");
        ConsoleUi.WriteLine("0. Выход");
        ConsoleUi.WriteLine();
    }

    private void CreateTask()
    {
        try
        {
            var task = new TaskItem
            {
                Title = ConsoleUi.PromptNonEmpty("Название"),
                Description = ConsoleUi.PromptNonEmpty("Описание"),
                Priority = ConsoleUi.PromptEnum<TaskPriority>("Приоритет"),
                Deadline = ConsoleUi.PromptDateTime("Дедлайн (dd.MM.yyyy HH:mm)"),
                Status = ConsoleUi.PromptEnum<TaskState>("Статус")
            };

            _taskManager.AddTask(task);
            ConsoleUi.WriteSuccess($"Задача \"{task.Title}\" создана");
        }
        catch (Exception exception)
        {
            ConsoleUi.WriteError($"Не удалось создать задачу: {exception.Message}");
        }
    }

    private void ViewTasks()
    {
        ShowViewMenu();
        var choice = ConsoleUi.PromptInt("Выберите фильтр", 1, 4);

        var tasks = choice switch
        {
            1 => _taskManager.GetAllTasks(),
            2 => _taskManager.GetCompletedTasks(),
            3 => _taskManager.GetPendingTasks(),
            4 => _taskManager.GetHighPriorityTasks(),
            _ => Array.Empty<TaskItem>()
        };

        ConsoleUi.WriteTasks(tasks, "Список задач");
    }

    private void EditTask()
    {
        var task = SelectTask("Выберите задачу для редактирования");
        if (task is null)
        {
            return;
        }

        var newTitle = ConsoleUi.PromptOptional($"Новое название (Enter = {task.Title})");
        var newDescription = ConsoleUi.PromptOptional("Новое описание (Enter = оставить текущее)");
        var shouldUpdatePriority = ConsoleUi.AskYesNo($"Изменить приоритет? Сейчас: {task.Priority}");
        var shouldUpdateStatus = ConsoleUi.AskYesNo($"Изменить статус? Сейчас: {task.Status}");

        var newPriority = task.Priority;
        var newStatus = task.Status;

        if (shouldUpdatePriority)
        {
            newPriority = ConsoleUi.PromptEnum<TaskPriority>("Новый приоритет");
        }

        if (shouldUpdateStatus)
        {
            newStatus = ConsoleUi.PromptEnum<TaskState>("Новый статус");
        }

        var updated = _taskManager.UpdateTask(
            task.Id,
            item =>
            {
                if (!string.IsNullOrWhiteSpace(newTitle))
                {
                    item.Title = newTitle;
                }

                if (!string.IsNullOrWhiteSpace(newDescription))
                {
                    item.Description = newDescription;
                }

                item.Priority = newPriority;
                item.Status = newStatus;
            });

        if (updated)
        {
            ConsoleUi.WriteSuccess("Задача обновлена.");
            return;
        }

        ConsoleUi.WriteError("Задача не найдена.");
    }

    private void DeleteTask()
    {
        var task = SelectTask("Выберите задачу для удаления");
        if (task is null)
        {
            return;
        }

        if (!ConsoleUi.AskYesNo($"Удалить задачу \"{task.Title}\"?"))
        {
            ConsoleUi.WriteLine("Удаление отменено");
            return;
        }

        var removed = _taskManager.RemoveTask(task.Id);
        ConsoleUi.WriteLine(removed ? "Задача удалена" : "Задача не найдена");
    }

    private void SearchTasks()
    {
        ShowSearchMenu();
        var choice = ConsoleUi.PromptInt("Выберите тип поиска", 1, 3);

        IReadOnlyList<TaskItem> tasks = choice switch
        {
            1 => _taskManager.SearchByTitle(ConsoleUi.PromptNonEmpty("Введите часть названия")),
            2 => _taskManager.SearchByStatus(ConsoleUi.PromptEnum<TaskState>("Выберите статус")),
            3 => _taskManager.SearchByPriority(ConsoleUi.PromptEnum<TaskPriority>("Выберите приоритет")),
            _ => Array.Empty<TaskItem>()
        };

        ConsoleUi.WriteTasks(tasks, "Результаты поиска");
    }

    private void ShowStatistics()
    {
        var statistics = TaskStatisticsBuilder.Build(_taskManager.GetAllTasks());

        ConsoleUi.WriteLine("Статистика");
        ConsoleUi.WriteLine("----------");
        ConsoleUi.WriteLine($"Всего задач: {statistics.TotalCount}");
        ConsoleUi.WriteLine($"Выполнено: {statistics.CompletedCount}");
        ConsoleUi.WriteLine($"Просрочено: {statistics.OverdueCount}");
        ConsoleUi.WriteLine("По приоритетам:");

        foreach (var pair in statistics.PriorityStats.OrderBy(pair => pair.Key))
        {
            ConsoleUi.WriteLine($"- {pair.Key}: {pair.Value}");
        }
    }

    private async Task SaveTasksAsync()
    {
        var path = ConsoleUi.PromptPath("Путь для сохранения", _defaultStoragePath);

        try
        {
            await _storage.SaveAsync(path, _taskManager.GetAllTasks());
            ConsoleUi.WriteSuccess($"Задачи сохранены в {path}");
        }
        catch (UnauthorizedAccessException exception)
        {
            ConsoleUi.WriteError($"Нет доступа к файлу: {exception.Message}");
        }
        catch (IOException exception)
        {
            ConsoleUi.WriteError($"Ошибка ввода-вывода: {exception.Message}");
        }
    }

    private async Task LoadTasksAsync()
    {
        var path = ConsoleUi.PromptPath("Путь для загрузки", _defaultStoragePath);

        try
        {
            var tasks = await _storage.LoadAsync(path);
            _taskManager.ReplaceAll(tasks);
            ConsoleUi.WriteSuccess($"Загружено задач: {tasks.Count}");
        }
        catch (FileNotFoundException exception)
        {
            ConsoleUi.WriteError(exception.Message);
        }
        catch (JsonException exception)
        {
            ConsoleUi.WriteError($"Некорректный формат файла: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            ConsoleUi.WriteError($"Нет доступа к файлу: {exception.Message}");
        }
        catch (IOException exception)
        {
            ConsoleUi.WriteError($"Ошибка ввода-вывода: {exception.Message}");
        }
    }

    private void HandleOverdueTask(TaskItem task)
    {
        ConsoleUi.WriteNotification(
            $"[Уведомление] Задача \"{task.Title}\" просрочена. Дедлайн был {task.Deadline:dd.MM.yyyy HH:mm}");
    }

    private TaskItem? SelectTask(string prompt)
    {
        var tasks = _taskManager.GetAllTasks();
        if (tasks.Count == 0)
        {
            ConsoleUi.WriteLine("Список задач пуст");
            return null;
        }

        ConsoleUi.WriteTasks(tasks, "Доступные задачи");
        var selectedIndex = ConsoleUi.PromptInt($"{prompt} (номер)", 1, tasks.Count);
        return tasks[selectedIndex - 1];
    }
}
