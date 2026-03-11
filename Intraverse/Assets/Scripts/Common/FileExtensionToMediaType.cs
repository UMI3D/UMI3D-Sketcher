using System;
using System.Collections.Generic;

namespace Intraverse.Common
{
    public static class FileExtensionToMediaType
    {
        private static readonly Dictionary<string, string> extensionToMediaType = new(StringComparer.OrdinalIgnoreCase)
                {
                    { ".txt", "text/plain" },
                    { ".json", "application/json" },
                    { ".xml", "application/xml" },
                    { ".csv", "text/csv" },
                    { ".jpg", "image/jpeg" },
                    { ".jpeg", "image/jpeg" },
                    { ".png", "image/png" },
                    { ".gif", "image/gif" },
                    { ".bmp", "image/bmp" },
                    { ".pdf", "application/pdf" },
                    { ".zip", "application/zip" },
                    { ".tar", "application/x-tar" },
                    { ".gz", "application/gzip" },
                    { ".mp3", "audio/mpeg" },
                    { ".mp4", "video/mp4" },
                    { ".avi", "video/x-msvideo" },
                    { ".html", "text/html" },
                    { ".htm", "text/html" },
                    { ".js", "application/javascript" },
                    { ".css", "text/css" }
                    // Add more as needed
                };

        public static string GetMediaType(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
                return "application/octet-stream";

            if (!extension.StartsWith("."))
                extension = "." + extension;

            if (extensionToMediaType.TryGetValue(extension, out string mediaType))
                return mediaType;

            return "application/octet-stream";
        }
    }
}