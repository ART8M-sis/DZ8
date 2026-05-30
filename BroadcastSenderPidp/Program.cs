using System.Net;
using System.Net.Sockets;
using System.Text;

namespace BroadcastSenderPidp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int port = 9050;

            Console.WriteLine("BROADCAST SENDER");
            Console.WriteLine("Types: news, reminder, entertainment, emergency\n");

            using UdpClient sender = new UdpClient();
            IPEndPoint broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, port);

            while (true)
            {
                Console.Write("Type (news/reminder/entertainment/emergency): ");
                string type = Console.ReadLine()?.ToLower().Trim() ?? "";
                if (type == "exit") break;

                Console.Write("Message: ");
                string content = Console.ReadLine() ?? "";

                string message = $"[{type}]:{content}";
                byte[] data = Encoding.UTF8.GetBytes(message);
                sender.Send(data, broadcastEndPoint);

                Console.WriteLine($"Sent as {type.ToUpper()}\n");
            }
        }
    }
}