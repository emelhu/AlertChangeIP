using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AlertChangeIP.Classes
{
    public static class Helper
    {
        public static int IpToInt(string ip)
        {
            byte[] bytes = IPAddress.Parse(ip).GetAddressBytes();
            Array.Reverse(bytes); // hálózati -> host sorrend
            return BitConverter.ToInt32(bytes, 0);
        }

        public static string IntToIp(int ipInt)
        {
            byte[] bytes = BitConverter.GetBytes(ipInt);
            Array.Reverse(bytes); // host -> hálózati sorrend
            return new IPAddress(bytes).ToString();
        }

        /// <summary>
        /// Min-Max barrier 
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="value">Value for check</param>
        /// <param name="min">Minimal value</param>
        /// <param name="max">Maximal value</param>
        /// <returns></returns>
        public static T Clamp<T>(T value, T min, T max) where T : IComparable<T>                                                
        {
            if (value.CompareTo(min) < 0) return min;
            if (value.CompareTo(max) > 0) return max;
            return value;
        }

        public static string GetPublicIP(string webAddress)
        {
            using var client = new HttpClient();
            string ip = client.GetStringAsync(webAddress).GetAwaiter().GetResult(); 
            return ip.Trim();
        }

        public static async Task<string> GetPublicIPAsync(string webAddress)
        {
            using var client = new HttpClient();
            string ip = await client.GetStringAsync(webAddress);
            return ip.Trim();
        }

        public static async Task<bool> ShowDialog_YesNo_Async(FrameworkElement frameworkElement, string message, string title = "Warning!", string primaryText = "Yes", string closeText = "No")      // frameworkElement -> ((FrameworkElement)window.Content).XamlRoot
        {   
            ContentDialog dialog = new()
            {
                Title               = title,
                Content             = message,
                PrimaryButtonText   = primaryText,
                CloseButtonText     = closeText,
                XamlRoot            = frameworkElement.XamlRoot                                                         // XamlRoot                                                                                                                                  
            };

            var answer = await dialog.ShowAsync();

            return (answer == ContentDialogResult.Primary);
        }

        public static async Task<bool> ShowDialog_Message_Async(FrameworkElement frameworkElement, string message, string title = "Warning!", string closeText = "OK")      // frameworkElement -> ((FrameworkElement)window.Content).XamlRoot
        {
            ContentDialog dialog = new()
            {
                Title               = title,
                Content             = message,
                PrimaryButtonText   = null,
                CloseButtonText     = closeText,
                XamlRoot            = frameworkElement.XamlRoot
            };

            var answer = await dialog.ShowAsync();

            return (answer == ContentDialogResult.Primary);
        }

        public static async Task<bool> ShowDialog_Message_Async(string message, string title = "Warning!", string closeText = "OK")      // frameworkElement -> ((FrameworkElement)window.Content).XamlRoot
        {
            var app = (App)Application.Current;
            var win = app?.mainWindowInstance;

            if (win == null)
            {
                throw new InvalidOperationException("ShowDialog_Message_Async: Main window instance is not available.");
            }

            XamlRoot root = ((FrameworkElement)win.Content).XamlRoot;

            ContentDialog dialog = new()
            {
                Title               = title,
                Content             = message,
                PrimaryButtonText   = null,
                CloseButtonText     = closeText,
                XamlRoot            = root
            };

            var answer = await dialog.ShowAsync();

            return (answer == ContentDialogResult.Primary);
        }

        public static async Task<bool?> ShowDialog_YesNoCancel_Async(FrameworkElement frameworkElement, string message, string title = "Warning!", string primaryText = "Yes", string secondaryText = "No", string closeText = "Cancel")      // frameworkElement -> ((FrameworkElement)window.Content).XamlRoot
        {
            ContentDialog dialog = new()
            {
                Title               = title,
                Content             = message,
                PrimaryButtonText   = primaryText,
                SecondaryButtonText = secondaryText,
                CloseButtonText     = closeText,
                XamlRoot            = frameworkElement.XamlRoot
            };

            var answer = await dialog.ShowAsync();

            return (answer == ContentDialogResult.Primary) ? true : ((answer == ContentDialogResult.Secondary) ? false : (bool?)null);
        }
    }
}
