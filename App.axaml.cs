using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.Views;
using System.Linq;




namespace AvaloniaApplication1;

public partial class App : Application
{
    public override void Initialize()
    {
        //AvaloniaXamlLoader.Load(this);
    }




    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is
            IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Create one Cosmos DB client
            var cosmos = new CosmosDbClient();

            // Inject it into the ViewModel
            //desktop.MainWindow = new MainWindow();


            var window = new MainWindow();

            // Find a monitor that isn't the primary monitor
            var secondScreen = window.Screens.All
                .FirstOrDefault(screen => !screen.IsPrimary);

            if (secondScreen != null)
            {
                window.WindowStartupLocation = WindowStartupLocation.Manual;

                window.Position = new PixelPoint(
                    secondScreen.WorkingArea.X + 50,
                    secondScreen.WorkingArea.Y + 50
                );
            }

            desktop.MainWindow = window;
            // Dispose when the application exits
            desktop.Exit += (_, _) => cosmos.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}