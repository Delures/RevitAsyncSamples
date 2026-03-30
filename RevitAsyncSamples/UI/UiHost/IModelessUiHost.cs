namespace RevitAsyncSamples.UI;

public interface IModelessUiHost
{
    /// <summary>
    /// Запускает UI-поток с указанным ViewModel как главным окном.
    /// </summary>
    void StartUiThread<TViewModel>(IServiceProvider serviceProvider) where TViewModel : class, IRequestClosable;
}