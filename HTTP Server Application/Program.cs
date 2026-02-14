using System;
using System.Text;
using System.Net;
using System.IO;

namespace HTTP_Server_Application
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Simple HTTP Server";

            HttpListener server = new HttpListener();
            server.Prefixes.Add("http://localhost:2707/");
            server.Prefixes.Add("http://127.0.0.1:2707/");
            server.Prefixes.Add("http://192.168.1.7:2707/");
            server.Start();
            Console.WriteLine("Server started on: http://192.168.1.7:2707/");

            while (true)
            {
                HttpListenerContext context = server.GetContext();
                HttpListenerResponse response = context.Response;
              
                string localPath = context.Request.Url.LocalPath.TrimStart('/');
                if (string.IsNullOrEmpty(localPath)) localPath = "index.html"; 

                string filePath = Path.Combine(Directory.GetCurrentDirectory(), localPath);

                try
                {
                    if (File.Exists(filePath))
                    {                       
                        byte[] buffer = File.ReadAllBytes(filePath);

                        response.ContentLength64 = buffer.Length;
                        response.ContentType = "text/html; charset=utf-8"; 

                        using (Stream output = response.OutputStream)
                        {
                            output.Write(buffer, 0, buffer.Length);
                        }
                    }
                    else
                    {
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        Console.WriteLine($"File not found: {filePath}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                }
                finally
                {
                    response.Close();
                }
            }
        }
    }
}
