using System.Diagnostics;
using System.Windows.Threading;

namespace RevitAsyncSamples.UI;

public static class StaThreadHelper
{
    /// <summary>
    /// Создаёт STA-поток с базовой конфигурацией для WPF
    /// </summary>
    public static Thread CreateStaThread(
        Action action, 
        string name = "WPF UI Thread", 
        bool isBackground = true,
        ThreadPriority priority = ThreadPriority.Normal)
    {
        var thread = new Thread(() =>
        {
            // 1. Устанавливаем SynchronizationContext для корректной работы async/await в WPF
            var dispatcher = Dispatcher.CurrentDispatcher;
            SynchronizationContext.SetSynchronizationContext(
                new DispatcherSynchronizationContext(dispatcher));

            try
            {
                action();
            }
            catch (Exception ex)
            {
                // 2. Логирование — иначе исключения в потоке "исчезнут"
                Trace.WriteLine(
                    $"[StaThread '{name}'] Unhandled exception: {ex}");
                
                // 3. Опционально: проброс в глобальный обработчик
                // Application.Current?.Dispatcher.InvokeAsync(() => 
                //     MessageBox.Show($"UI Error: {ex.Message}"));
            }
            finally
            {
                // 4. Гарантированный выход из диспетчера
                if (dispatcher is { HasShutdownStarted: false, HasShutdownFinished: false })
                {
                    dispatcher.InvokeShutdown();
                }
            }
        })
        {
            Name = name,
            IsBackground = isBackground, // false = приложение не закроется, пока жив поток
            Priority = priority,
            // 5. Culture — важно, если в потоке будут форматирование дат/чисел
            CurrentCulture = System.Globalization.CultureInfo.CurrentCulture,
            CurrentUICulture = System.Globalization.CultureInfo.CurrentUICulture,
        };

        thread.SetApartmentState(ApartmentState.STA);
        return thread;
    }

    /// <summary>
    /// Асинхронная версия ожидания завершения потока (не блокирует вызывающий поток)
    /// </summary>
    public static async Task WaitForExitAsync(Thread thread, TimeSpan? timeout = null)
    {
        if (!thread.IsAlive) return;

        var delay = timeout ?? TimeSpan.FromSeconds(5);
        var start = DateTime.UtcNow;

        while (thread.IsAlive)
        {
            if (DateTime.UtcNow - start > delay)
            {
                Trace.WriteLine($"[StaThread] Timeout waiting for '{thread.Name}'");
                break;
            }
            await Task.Delay(50); // Не блокируем поток
        }
    }
}