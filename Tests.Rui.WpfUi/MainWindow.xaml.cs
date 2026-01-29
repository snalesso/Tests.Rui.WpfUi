using ReactiveUI;
using System.Reactive.Disposables.Fluent;

namespace Tests.Rui.WpfUi;

public partial class MainWindow
{
    public MainWindow()
    {
        this.InitializeComponent();

        this.WhenActivated(d =>
        {
            this.Bind(this.ViewModel, vm => vm.Text, v => v.txbText.Text)
                .DisposeWith(d);
        });
    }
}