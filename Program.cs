using System;
using System.Threading;

using Microsoft.UI.Dispatching;

namespace AlertChangeIP
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Environment.SetEnvironmentVariable("MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY", AppContext.BaseDirectory);

            WinRT.ComWrappersSupport.InitializeComWrappers();

            Microsoft.UI.Xaml.Application.Start(initParams =>
            {
                SynchronizationContext.SetSynchronizationContext(
                    new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));

                _ = new App();
            });
        }
    }
}