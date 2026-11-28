using Microsoft.UI.Xaml;
using Microsoft.WindowsAppSDK.Runtime.Packages;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace AlertChangeIP.Classes
{
    public class AppParams  
    {
        private static readonly Lazy<AppParams> _instance = new Lazy<AppParams>(() => new AppParams());

        public static AppParams Instance => _instance.Value;

        private AppParams()
        {   
            Load();  
        }

        // { get; set; } to JasonSerializer
        private         AppModeEnum    _appMode = AppModeDefault;
        public          AppModeEnum     AppMode { get { return _appMode; } set { _appMode = value; handleWindowClose = (value == AppModeEnum.Loop); } }                                                
        public static   AppModeEnum     AppModeDefault  = AppModeEnum.Ask;

        public const    string          DefaultWebURL = "https://api.ipify.org|T";
        public          string          WebURL { get; set; } = DefaultWebURL;                                                   // { get; set; } to JasonSerializer

        public bool     handleWindowClose       = true;                                                                         // Not saved, set by AppMode property & MainWindow UI, used in MainWindow.Closed() to determine Tray icon behavior 
        public bool     isBackgroundTaskRunning = false;

        public enum AppModeEnum
        {
            Ask = 0,
            Loop,
            Once
        }

        public static readonly List<string> WebURLList = new()
        {
            "https://api.ipify.org|T",                                                                                          // Get TEXT response from the URL, e.g., "
            "https://api.ipify.org?format=json|J|ip",                                                                           // Get JSON response from the URL, e.g., {"ip":", ....}
            "<hostname>|P",                                                                                                     // Get PING response from the URL, e.g.,
            "<hostname>|H",                                                                                                     // Get HOSTNAME response from the URL, e.g.,
            "https://checkip.amazonaws.com|T",
            "https://ifconfig.me/ip|T",
            "https://ifconfig.me/all.json|J|ip_addr",
            "https://icanhazip.com|T",
            "https://ipecho.net/plain|T",
            "https://4.ident.me|T",
            "https://myexternalip.com/raw|T",
            "https://wtfismyip.com/text|T",
            "https://ipinfo.io/ip|T"
        };    
        
        private void Load()
        {
            AppParamsDTO? temp = AppParamsStorage.LoadFromJson();
            temp?.ApplyTo(this);                                                                                        // Apply the loaded values to the singleton instance           
        }

        public void Save()
        {
            AppParamsStorage.SaveToJson(AppParamsDTO.From(this));
        }
    }

    public class AppParamsDTO                                                                                               // Data Transfer Object for AppParams because AppParams is a singleton and cannot be instantiated directly for serialization/deserialization
    {
        public AppParams.AppModeEnum AppMode { get; set; } = AppParams.AppModeDefault;
        public string                WebURL  { get; set; } = AppParams.DefaultWebURL;

        //

        public static AppParamsDTO From(AppParams src)
        {
            AppParamsDTO ret = new();

            ret.AppMode = src.AppMode;
            ret.WebURL  = src.WebURL;

            return ret;
        }

        public void ApplyTo(AppParams target)
        {
            target.AppMode = this.AppMode;
            target.WebURL  = this.WebURL;
        }
    }
}