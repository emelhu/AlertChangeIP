using System;
using System.Collections.Generic;
using System.Text;

namespace AlertChangeIP.Classes
{
    public struct WebUrlStruct
    {
        public string   Url             { get; init; }
        public string   Type            { get; init; }
        public string   JsonVariable    { get; set; }

        public WebUrlTypeEnum TypeEnum =>  ParseFromInitial(Type[0]);       
        public override string ToString() => $"{Url}|{Type}{(TypeEnum == WebUrlTypeEnum.Json ? $"|{JsonVariable}" : "")}";

        public WebUrlStruct(string url, string type, string jsonVariable = "")
        {
            Url             = url;
            Type            = type.ToUpperInvariant();
            JsonVariable    = jsonVariable.Trim();

            if (string.IsNullOrWhiteSpace(url))
            {
                throw new ArgumentException("WebUrlStruct: URL cannot be null or whitespace.", nameof(url));
            }

            if (type == "J" && string.IsNullOrWhiteSpace(jsonVariable))
            {
                throw new ArgumentException("WebUrlStruct: JSON variable cannot be null or whitespace when type is JSON.", nameof(jsonVariable));
            }

            if (type != "J" && !string.IsNullOrWhiteSpace(jsonVariable))
            {
                throw new ArgumentException("WebUrlStruct: JSON variable must be whitespace when type is not JSON.", nameof(jsonVariable));
            }
        }
        public WebUrlStruct(string serialized) : this(ParseSerialized(serialized))
        {
        }

        private WebUrlStruct((string Url, string Type, string JsonVariable) parts) : this(parts.Url, parts.Type, parts.JsonVariable)
        {
        }

        private static (string Url, string Type, string JsonVariable) ParseSerialized(string serialized)
        {
            if (string.IsNullOrWhiteSpace(serialized))
            {
                throw new ArgumentException("WebUrlStruct: serialized value cannot be null or whitespace.", nameof(serialized));
            }

            string[] parts = serialized.Split('|', StringSplitOptions.TrimEntries);

            if (parts.Length is < 2 or > 3)
            {
                throw new FormatException("WebUrlStruct: expected format 'url|T' or 'url|P' or 'url|H' or 'url|J|jsonVariable'.");
            }

            string url          = parts[0];
            string type         = parts[1].ToUpperInvariant();
            string jsonVariable = parts.Length == 3 ? parts[2] : string.Empty;

            return (url, type, jsonVariable);
        }

        public static WebUrlTypeEnum ParseFromInitial(char typeChar)
        {
            return char.ToUpperInvariant(typeChar) switch
            {
                'T' => WebUrlTypeEnum.Text,
                'J' => WebUrlTypeEnum.Json,
                'P' => WebUrlTypeEnum.Ping,
                'H' => WebUrlTypeEnum.Hostname,
                _   => throw new ArgumentException("WebUrlStruct.ParseFromInitial: TYPE variable cannot be null or whitespace when type is JSON.", nameof(typeChar))
            };
        }
    }


    public enum WebUrlTypeEnum
    {
        Text = 0,
        Json,
        Ping,
        Hostname
    }
}

/* Text representation example:
"<hostname>|T",                                                                                                     // Get TEXT response from the URL, e.g., "
"<hostname>|J|ip",                                                                                                  // Get JSON response from the URL, e.g., {"ip":", ....}
"<hostname>|P",                                                                                                     // Get PING response from the URL, e.g.,
"<hostname>|H",                                                                                                     // Get HOSTNAME response from the URL, e.g.,
 */
