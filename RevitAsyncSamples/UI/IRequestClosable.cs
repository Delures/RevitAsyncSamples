namespace RevitAsyncSamples.UI;

public interface IRequestClosable
{
    /// <summary>
    /// Вызывается сервисом при попытке закрыть окно.
    /// Возвращает аргументы с решением: отмена, DialogResult или асинхронная задача.
    /// </summary>
    CloseRequestEventArgs OnCloseRequested();
    
    /// <summary>
    /// Событие для внутренней подписки внутри ViewModel (опционально).
    /// </summary>
    event EventHandler<CloseRequestEventArgs> RequestClose;
}