using System;
using System.IO;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Text;



 namespace PasswordCrackerSlave
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string serverIp = "127.0.0.1"; // Replace with actual server IP
            int port = 7; // Replace with actual server port
            try
            {
                TcpClient client = new TcpClient(serverIp, port);
                NetworkStream stream = client.GetStream();

                StreamReader reader = new StreamReader(stream);
                StreamWriter writer = new StreamWriter(stream);

                string fileRecieved = reader.ReadLine();
                List<string> chunkContent = new List<string>();
                chunkContent.Add(fileRecieved);

                foreach (string s in chunkContent)
                {
                    Console.WriteLine(s);
                }
                
                if (!Directory.Exists("./Chunk"))
                {
                    Directory.CreateDirectory("./Chunks");
                }
                

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error:  {ex.Message}");
            }
        }
    }
}