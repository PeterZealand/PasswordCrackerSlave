using System;
using System.IO;
using System.Net.Sockets;
using System.Text;



 namespace PasswordCrackerSlave
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string serverIp = "127.0.0.1"; // Replace with actual server IP
            int port = 7; // Replace with actual server port
            string outputFile = "received.json";

            try
            {
                using TcpClient client = new TcpClient(serverIp, port);
                using NetworkStream stream = client.GetStream();

                StreamReader reader = new(NetworkStream);
                StreamWriter writer = new(NetworkStream);

                byte[] fileRecieved = reader.ReadLine();

                using MemoryStream ms = new MemoryStream();

                byte[] buffer = new byte[4096];
                int bytesRead;
                // Read until the server closes the connection
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, bytesRead);
                }

                // Save to file
                File.WriteAllBytes(outputFile, ms.ToArray());

                // Optionally, print the JSON content
                string jsonContent = Encoding.UTF8.GetString(ms.ToArray());
                Console.WriteLine("Received JSON:");
                Console.WriteLine(jsonContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}