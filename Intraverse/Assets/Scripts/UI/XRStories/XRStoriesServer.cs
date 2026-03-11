using DigitalTwinMaker;
using System.Text;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace dtm.xrstories
{
    /// <summary>
    /// Manages an HTTP server to preview XRStories.
    /// </summary>
    public class XRStoriesServer
    {
        private HttpServer server;

        public static string root = "./StandardAssets/XRStoriesViewer";

        public XRStoriesServer()
        {

        }

        private void InitServer()
        {
            server = new HttpServer(3630)
            {
                RootPath = root
            };

            server.OnGet += OnGet;
        }

        /// <summary>
        /// Starts the server.
        /// </summary>
        public void Start()
        {
            InitServer();

            server.Start();
            if (server.IsListening)
            {
                Console.Log("XRStories web server running on <b>http://localhost:3630/</b>.", LOG_SEVERITY.Comment);
            }
        }

        /// <summary>
        /// Stops the server.
        /// </summary>
        public void Stop()
        {
            server?.Stop();
        }

        /// <summary>
        /// Handles GET requests.
        /// </summary>
        /// <param name="send"></param>
        /// <param name="e"></param>
        private void OnGet(object send, HttpRequestEventArgs e)
        {
            WebSocketSharp.Net.HttpListenerResponse res = e.Response;
            string url = e.Request.RawUrl;

            url = url.Replace("%20", " ");

            if (url == "/")
            {
                url += "index.html";
            }

            byte[] content = server.GetFile(url);

            if (content == null)
            {
                content = server.GetFile("/index.html");
            }

            if (url.EndsWith(".html"))
            {
                res.ContentType = "text/html";
                res.ContentEncoding = Encoding.UTF8;
            }
            else if (url.EndsWith(".js"))
            {
                res.ContentType = "application/javascript";
                res.ContentEncoding = Encoding.UTF8;
            }
            else if (url.EndsWith(".css"))
            {
                res.ContentType = "text/css";
                res.ContentEncoding = Encoding.UTF8;
            }
            else if (url.EndsWith("json"))
            {
                res.ContentType = "application/json";
                res.ContentEncoding = Encoding.UTF8;
            }
            else if (url.EndsWith(".csv"))
            {
                res.ContentType = "text/csv";
                res.ContentEncoding = Encoding.UTF8;
            }
            else if (url.EndsWith(".mp4"))
            {
                res.ContentType = "video/mp4";
            }
            else if (url.EndsWith(".mp4"))
            {
                res.ContentType = "video/mp4";
            }
            else if (url.EndsWith(".jpg"))
            {
                res.ContentType = "image/jpg";
                res.AddHeader("Accept-Ranges", "bytes");
                res.AddHeader("Cache-Control", "public, max-age=0");
            }
            else if (url.EndsWith(".jpeg"))
            {
                res.ContentType = "image/jpeg";
                res.AddHeader("Accept-Ranges", "bytes");
                res.AddHeader("Cache-Control", "public, max-age=0");
            }
            else if (url.EndsWith(".png"))
            {
                res.ContentType = "image/png";
                res.AddHeader("Accept-Ranges", "bytes");
                res.AddHeader("Cache-Control", "public, max-age=0");
            }



            res.WriteContent(content);
        }
    }
}

