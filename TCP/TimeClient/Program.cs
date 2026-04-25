using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TimeClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcpClient client = new TcpClient("127.0.0.1", 5001);
            NetworkStream stream = client.GetStream();

            Console.Write("What to request? (time/date): ");
            string request = Console.ReadLine();

            byte[] data = Encoding.UTF8.GetBytes(request);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);

            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine("Response from server: " + response);
            Console.ReadLine();
            stream.Close();
            client.Close();
        }
    }
}
