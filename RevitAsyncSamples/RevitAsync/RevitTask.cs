using System.Collections.Concurrent;
using Autodesk.Revit.UI;

namespace RevitAsyncSamples.RevitAsync;

public static class RevitTask
{
    private static readonly ConcurrentQueue<Action> Queue = new();
    private static ExternalEvent? _externalEvent;
    private static bool _isInitialized;

    public static void Init()
    {
        if (_isInitialized) return;

        var handler = new RevitEventHandler();
        _externalEvent = ExternalEvent.Create(handler);
        _isInitialized = true;
    }

    public static Task<T> RunAsync<T>(Func<T> func, CancellationToken ct = default)
    {
        var tcs = new TaskCompletionSource<T>();
        Queue.Enqueue(() =>
        {
            if (ct.IsCancellationRequested)
            {
                tcs.TrySetCanceled(ct);
                return;
            }
            try
            {
                var result = func();
                tcs.TrySetResult(result);
            }
            catch (Exception ex)
            {
                tcs.TrySetException(ex);
            }
        });

        _externalEvent?.Raise();
        
        return tcs.Task;
    }
    
    public static Task RunAsync(Action action, CancellationToken ct = default)
    {
        var tcs = new TaskCompletionSource<object?>();
        
        Queue.Enqueue(() =>
        {
            if (ct.IsCancellationRequested)
            {
                tcs.TrySetCanceled(ct);
                return;
            }
            try
            {
                action();
                tcs.TrySetResult(null);
            }
            catch (Exception ex)
            {
                tcs.TrySetException(ex);
            }
        });

        _externalEvent?.Raise();
        return tcs.Task;
    }

    private class RevitEventHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            while (Queue.TryDequeue(out var action)) 
                action.Invoke();
        }

        public string GetName() => "RevitTask Async Engine";
    }
}
