using ReactiveUI;
using ReactiveUI.Builder;
using Splat;
using System.Reflection;
using System.Windows;

namespace Tests.Rui.WpfUi;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var executingAssembly = Assembly.GetExecutingAssembly();
        var ruiApp = RxAppBuilder.CreateReactiveUIBuilder()
            .WithWpf()
            .RegisterViewModel<MainWindowViewModel>()
            .RegisterView<MainWindow, MainWindowViewModel>()
            .WithViewsFromAssembly(executingAssembly)
            .WithRegistration(locator =>
            {
                locator.RegisterViewsForViewModels(executingAssembly);
                locator.RegisterLazySingleton(() => new MainWindowViewModel());
                locator.Register(() => new MainWindowViewModel());
                locator.Register(() => new MainWindow());
                locator.Register<IViewFor<MainWindowViewModel>>(() => new MainWindow());
                locator.Register<IViewFor<MainWindowViewModel>, MainWindow>();
                locator.RegisterViewForViewModel<MainWindow, MainWindowViewModel>();
            })
            .BuildApp();

        var resolver = ruiApp.Current;
        if (resolver is null)
            return;

        var viewModel = resolver.GetService<MainWindowViewModel>();
        if (viewModel is null)
        {
            this.Shutdown();
            return;
        }

        if (resolver.GetService<IViewFor<MainWindowViewModel>>()!.ViewModel is null &&
            resolver.GetService<IViewLocator>()!.ResolveView(viewModel as object)!.ViewModel is null &&
            Locator.Current.GetService<IViewFor<MainWindowViewModel>>()!.ViewModel is null &&
            Locator.Current.GetService<IViewLocator>()!.ResolveView(viewModel as object)!.ViewModel is null &&
            ViewLocator.Current.ResolveView(viewModel as object)!.ViewModel is null)
        {
            MessageBox.Show("ViewModel never attached.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            this.Shutdown();
            return;
        }

        MessageBox.Show("ViewModel attached.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        this.Shutdown();
    }
}