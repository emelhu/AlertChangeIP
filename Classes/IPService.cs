using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

using Windows.Networking;

namespace AlertChangeIP.Classes
{
    public static class IPService
    {
        /// <summary>
        /// Gets the public IP address of the machine by making a request to an external service. Exception if not successful.
        /// </summary>       
        /// <returns>The public IP address as a string.</returns>
        public static string GetPublicIP()
        {
            throw new NotImplementedException("GetPublicIP() without parameters is not implemented. Use GetPublicIP(WebUrlStruct webURLStruct) instead.");

            AppParams appParams = AppParams.Instance;

            return Helper.GetPublicIP(appParams.WebURL);
        }

        /// <summary>
        /// Gets the public IP address of the machine by making a request to an external service. Exception if not successful.
        /// </summary>
        /// <param name="webURL">The structured URL & usage info of the external service to query for the public IP address.</param>
        /// <returns>The public IP address as a string.</returns>
        public static string GetPublicIP(WebUrlStruct webURLStruct)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    switch (webURLStruct.Type)
                    {
                        case "T":                                                                                                       // Text response expected
                            return client.GetStringAsync(webURLStruct.Url).Result; 
          
                        case "J":                                                                                                       // JSON response expected
                            string json = client.GetStringAsync(webURLStruct.Url).Result;

                            JsonDocument doc = JsonDocument.Parse(json);

                            string? ipStr = doc.RootElement.GetProperty(webURLStruct.JsonVariable).GetString();

                            if (ipStr is null)
                            {
                                throw new InvalidOperationException($"JSON property '{webURLStruct.JsonVariable}' not found in response from {webURLStruct.Url}");
                            }

                            return ipStr;

                        case "P":                                                                                                       // PING response expected
                            var ping = new Ping();
                            PingReply reply = ping.Send(webURLStruct.Url);

                            if (reply.Status == IPStatus.Success)
                            {
                                return reply.Address.ToString();
                            }

                            throw new NotImplementedException($"Not implemented WebURL format (PING): {webURLStruct.Url}");

                        case "H":                                                                                                       // Hostname response expected
                            IPAddress? ipv4 = Dns.GetHostEntry(webURLStruct.Url).AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);

                            if (ipv4 is not null)
                            {
                                return ipv4.ToString();
                            }
                            throw new NotImplementedException($"Not implemented WebURL format (HOSTNAME): {webURLStruct.Url}");

                        default:
                            throw new InvalidOperationException($"Invalid WebURL format: {webURLStruct.Type}");
                    }                    
                }
                catch (Exception ex)
                {
                    LoggingService.WriteLog($"Error fetching public IP: {ex.Message}", LoggingService.LogLevel.Error);

                    throw;
                }
            }
        }
    }
}
