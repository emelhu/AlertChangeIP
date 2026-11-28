using AlertChangeIP.Classes;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.WindowsAppSDK.Runtime.Packages;


//using H.NotifyIcon;                                                                                                         // NuGet package: Install-Package H.NotifyIcon.WinUI

using System.Diagnostics;

using Windows.System;

using WinRT.AlertChangeIPVtableClasses;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AlertChangeIP
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        public MainWindow? mainWindowInstance { get; private set; }

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain(). 
        /// </summary>
        public App()
        {
            Console.WriteLine("before App.InitializeComponent");                                    // CSPROJ: <OutputType>Exe</OutputType>   	  <!-- 'WinExe' is required for WinUI 3 Desktop apps | 'Exe' for debug on console writes -->
            InitializeComponent();
            Console.WriteLine("after App.InitializeComponent");

            // Environment.SetEnvironmentVariable("MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY", AppContext.BaseDirectory);             // by eMeL 261118  --- PublishSingleFile requires MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY to be set before program entry         
            // nem az App konstruktorába kell, mert az már túl késő. Egy warning szerint a változót program belépési pont előtt kell beállítani, tehát a Main legelején. Tedd egy saját Program.cs-be.
            // És add hozzá a projekthez, hogy ne a generált Main fusson: <DefineConstants>$(DefineConstants);DISABLE_XAML_GENERATED_MAIN</DefineConstants>
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            Console.WriteLine("start App.OnLaunched");
            try
            { 
                string[] parameters = Environment.GetCommandLineArgs();

                AppParams.AppModeEnum appMode = AppParams.AppModeEnum.Ask;                                                                                  // Alapértelmezett érték

                if (parameters.Length >= 2)                                                                                                         // Első elem mindig az exe neve → a tényleges paraméter a [1]-ben van
                {
                    string param1 = parameters[1].ToUpperInvariant();

                    if (Enum.TryParse(param1, ignoreCase: true, out appMode))
                    {
                        LoggingService.WriteLog($"Parsed AppModeEnum parameter value: {appMode}");                                                                              
                    }
                    else
                    {
                        LoggingService.WriteLog($"Invalid AppModeEnum paramerter value: {param1}", LoggingService.LogLevel.Error);
                    }
                }

                AppParams.AppModeDefault = appMode;

                if (parameters.Length < 1)                                                                                                          // Elvileg ilyen nem lehetséges, de ha mégis, akkor logoljuk az esetet
                {
                    LoggingService.WriteLog("Command line arguments should contain at least the executable name.", LoggingService.LogLevel.Error);
                }
                else
                { 
                    LoggingService.WriteLog($"{parameters[0]} started with AppModeEnum value: {appMode}");
                }
                //

                mainWindowInstance = new MainWindow();

                mainWindowInstance.Activate();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in OnLaunched: {ex.Message}");
                Console.WriteLine($"Exception trace: {ex.StackTrace}");

                LoggingService.WriteLog($"Exception in OnLaunched: {ex.Message}", LoggingService.LogLevel.Error);
                LoggingService.WriteLog($"Exception trace: {ex.StackTrace}", LoggingService.LogLevel.Error);
                throw;
            }
        }
    }
}
