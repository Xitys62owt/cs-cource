using TaskHub;

try
{
    using var app = new TaskHubApplication();
    await app.RunAsync();
}
catch (Exception exception)
{
    ConsoleUi.WriteError($"Критическая ошибка: {exception.Message}");
}
