namespace RevitAsyncSamples.RevitAsync;

public interface IRevitAsyncService
{
    Task<T> RunAsync<T>(Func<T> func, CancellationToken ct = default);
    Task RunAsync(Action action, CancellationToken ct = default);
}