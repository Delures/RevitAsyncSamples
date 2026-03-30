namespace RevitAsyncSamples.RevitAsync;

public class RevitAsyncService : IRevitAsyncService
{
    public RevitAsyncService()
    {
        RevitTask.Init();
    }

    public Task<T> RunAsync<T>(Func<T> func, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return RevitTask.RunAsync(func, ct);
    }

    public Task RunAsync(Action action, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return RevitTask.RunAsync(action, ct);
    }
}