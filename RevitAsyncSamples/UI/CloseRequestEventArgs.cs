namespace RevitAsyncSamples.UI;

/// <summary>
/// Аргументы запроса на закрытие окна.
/// Позволяют ViewModel контролировать процесс закрытия.
/// </summary>
public class CloseRequestEventArgs : EventArgs
{
    /// <summary>Отменить закрытие окна.</summary>
    public bool Cancel { get; set; }
    
    /// <summary>Установить DialogResult для диалоговых окон.</summary>
    public bool? DialogResult { get; set; }
    
    /// <summary>
    /// Для асинхронных сценариев (подтверждение, сохранение).
    /// Если задано — сервис отложит закрытие до завершения задачи.
    /// </summary>
    public TaskCompletionSource<bool>? CompletionSource { get; set; }
}