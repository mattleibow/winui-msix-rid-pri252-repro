using Microsoft.UI.Xaml;

namespace App;

public partial class App : Application
{
    public App() => InitializeComponent();

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var window = new Window { Title = "WinUIRidPublishPri", Content = new WinUILibrary.HelloControl() };
        window.Activate();
    }
}
