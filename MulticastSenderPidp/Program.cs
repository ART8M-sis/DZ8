using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MulticastSenderPidp
{
    internal class Program
    {
        private static readonly string[] MessageTypes = { "news", "reminder", "entertainment", "emergency" };
        private static readonly int[] Ports = { 9050, 9051, 9052 }; 

        static void Main(string[] args)
        {
            string multicastIpStr = "229.0.0.222";
            IPAddress multicastIp = IPAddress.Parse(multicastIpStr);

            Console.WriteLine("MULTICAST SENDER");
            Console.WriteLine($"Sending to ports: {string.Join(", ", Ports)}");
            Console.WriteLine("Message types:");
            Console.WriteLine("  news          - regular news");
            Console.WriteLine("  reminder      - reminders");
            Console.WriteLine("  entertainment - fun messages");
            Console.WriteLine("  emergency     - URGENT (all clients receive)");
            Console.WriteLine("Type 'exit' to quit.\n");

            using UdpClient sender = new UdpClient();
            sender.JoinMulticastGroup(multicastIp);

            while (true)
            {
                Console.Write("Enter message type (news/reminder/entertainment/emergency): ");
                string type = Console.ReadLine()?.ToLower().Trim() ?? "";

                if (type == "exit") break;

                if (!MessageTypes.Contains(type))
                {
                    Console.WriteLine($"Invalid type. Available: {string.Join(", ", MessageTypes)}");
                    continue;
                }

                Console.Write("Enter message content: ");
                string content = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(content))
                {
                    Console.WriteLine("Message cannot be empty.");
                    continue;
                }

                string formattedMessage = $"[{type}]:{content}";
                byte[] data = Encoding.UTF8.GetBytes(formattedMessage);

                foreach (int port in Ports)
                {
                    IPEndPoint groupEp = new IPEndPoint(multicastIp, port);
                    sender.Send(data, groupEp);
                }

                string typeDisplay = type == "emergency" ? "EMERGENCY (to ALL)" : type;
                Console.WriteLine($"Sent as [{typeDisplay}]: {content}\n");
            }
        }
    }
}