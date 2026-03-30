using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;

namespace RevitAsyncSamples.UI;

public class ModelessUiHost : IModelessUiHost
{
    private static readonly Lazy<Application> ApplicationLazy = new(() =>
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        return app;
    }, LazyThreadSafetyMode.ExecutionAndPublication);

    private static Application Application => ApplicationLazy.Value;
    
    private Thread? _uiThread;
    private Window? _mainWindow;
    private IRequestClosable? _viewModel;

    public void StartUiThread<TViewModel>(IServiceProvider serviceProvider) 
        where TViewModel : class, IRequestClosable
    {
        if (_uiThread != null)
            throw new InvalidOperationException("UI thread already started.");
        _uiThread = StaThreadHelper.CreateStaThread(() =>
            {
                _ = Application;
                var navigationService = serviceProvider.GetService<IWindowNavigationService>();
                _viewModel = navigationService?.ShowWindow<TViewModel>();
                _mainWindow = navigationService?.GetWindow<TViewModel>();
                _mainWindow!.Closed += OnMainWindowClosed;
                _viewModel?.RequestClose += OnViewModelRequestClose;
                Dispatcher.Run();
            }, 
            name: $"UI: {typeof(TViewModel).Name}", 
            isBackground: true);

        _uiThread.Start();
    }

    private static void OnViewModelRequestClose(object sender, CloseRequestEventArgs e)
    {
        if (sender is IRequestClosable vm)
            vm.RequestClose -= OnViewModelRequestClose;
        Dispatcher.CurrentDispatcher.InvokeShutdown();
    }
    
    private void OnMainWindowClosed(object? sender, EventArgs e)
    {
        if (_mainWindow != null)
            _mainWindow.Closed -= OnMainWindowClosed;
            
        if (_viewModel != null)
        {
            _viewModel.RequestClose -= OnViewModelRequestClose;
            _viewModel = null;
        }
        Dispatcher.CurrentDispatcher.InvokeShutdown();
    }
}