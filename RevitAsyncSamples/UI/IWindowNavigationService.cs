using System.Windows;

namespace RevitAsyncSamples.UI;

/// <summary>
///     Интерфейс службы навигации между окнами приложения WPF.
///     <br />
///     Предоставляет механизм для регистрации, открытия и закрытия окон с поддержкой Dependency Injection.
/// </summary>
/// <remarks>
///     <para>
///         Служба реализует паттерн MVVM (Model-View-ViewModel) для разделения логики и интерфейса.
///         Основные возможности:
///         <br />- Регистрация соответствий между ViewModel и Window
///         <br />- Открытие окон в модальном и немодальном режимах
///         <br />- Автоматическое создание ViewModel через DI-контейнер
///         <br />- Поддержка передачи параметров между окнами
///         <br />- Управление жизненным циклом окон и ViewModel
///     </para>
///     <para>
///         Служба автоматически назначает владельца для открываемых окон, что обеспечивает:
///         <br />- Корректное поведение окон (CenterOwner)
///         <br />- Блокировку родительских окон при модальных диалогах
///         <br />- Поддержку иерархии окон
///     </para>
/// </remarks>
public interface IWindowNavigationService
{
    /// <summary>
    ///     Регистрирует соответствие между типом ViewModel и типом Window.
    /// </summary>
    /// <typeparam name="TViewModel">
    ///     Тип ViewModel (класс, представляющий логику окна).
    ///     Должен быть зарегистрирован в DI-контейнере.
    /// </typeparam>
    /// <typeparam name="TWindow">
    ///     Тип Window (класс, представляющий окно WPF).
    ///     Должен наследоваться от <see cref="Window" />.
    /// </typeparam>
    /// <remarks>
    ///     <para>
    ///         Регистрация должна выполняться при инициализации приложения перед использованием окна.
    ///     </para>
    ///     <para>
    ///         Каждый тип ViewModel может быть связан только с одним типом Window.
    ///         Повторная регистрация для одного типа ViewModel будет проигнорирована.
    ///     </para>
    /// </remarks>
    void RegisterWindow<TViewModel, TWindow>() where TViewModel : class where TWindow : Window;

    /// <summary>
    ///     Открывает немодальное окно для указанного типа ViewModel.
    /// </summary>
    /// <typeparam name="TViewModel">Тип ViewModel для открываемого окна.</typeparam>
    /// <param name="parameter">
    ///     Необязательный параметр для передачи в ViewModel.
    ///     Если ViewModel реализует <see cref="IParameterReceiver" />, параметр будет передан через метод <see cref="IParameterReceiver.ReceiveParameter" />.
    /// </param>
    /// <param name="owner">Вызывающее окно</param>
    /// <param name="vm">ViewModel текущего окна</param>
    /// <param name="blockOwner">Нужно ли заблокировать вызывающее окно, пока текущее окно открыто</param>
    /// <remarks>
    ///     <para>
    ///         Метод создает и отображает окно, связанное с указанным типом ViewModel.
    ///         Окно открывается в немодальном режиме, что позволяет пользователю взаимодействовать с другими окнами приложения.
    ///     </para>
    ///     <para>
    ///         Новое окно автоматически получает владельца (Owner) - текущее активное окно или главное окно приложения.
    ///     </para>
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    ///     Возникает в следующих случаях:
    ///     <br />- Для указанного типа ViewModel не зарегистрирован тип Window
    ///     <br />- ViewModel не зарегистрирована в DI-контейнере
    ///     <br />- Не удалось создать экземпляр Window
    /// </exception>
    TViewModel ShowWindow<TViewModel>(object? parameter = null, object? owner = null) where TViewModel : class;
    
    bool HideWindow<TViewModel>() where TViewModel : class;

    bool UnhideWindow<TViewModel>() where TViewModel : class;
    Window? GetWindow<TViewModel>() where TViewModel : class;
}