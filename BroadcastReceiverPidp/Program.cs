using System.Net;
using System.Net.Sockets;
using System.Text;

namespace BroadcastReceiverPidp
{
    internal class Program
    {
        private static readonly string[] MessageTypes = { "news", "reminder", "entertainment" };
        private static HashSet<string> _subscriptions = new HashSet<string>();

        static void Main(string[] args)
        {
            int port = 9050;

            Console.WriteLine("=== BROADCAST RECEIVER ===");
            Console.WriteLine("Available message types: news, reminder, entertainment");
            Console.WriteLine("Enter types to subscribe (comma-separated):");

            string input = Console.ReadLine()?.ToLower() ?? "";
            var selectedTypes = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(t => t.Trim())
                                     .Where(t => MessageTypes.Contains(t));

            foreach (var type in selectedTypes)
                _subscriptions.Add(type);

            if (_subscriptions.Count == 0)
                Console.WriteLine("No subscriptions. Only EMERGENCY messages will be received.");

            Console.WriteLine("\nListening for broadcast messages...\n");

            using UdpClient receiver = new UdpClient();
            receiver.Client.Bind(new IPEndPoint(IPAddress.Any, port));
            IPEndPoint remoteEp = new IPEndPoint(IPAddress.Any, 0);

            while (true)
            {
                byte[] buffer = receiver.Receive(ref remoteEp);
                string rawMessage = Encoding.UTF8.GetString(buffer);
                ProcessMessage(rawMessage);
            }
        }

        static void ProcessMessage(string rawMessage)
        {
            if (rawMessage.StartsWith("[") && rawMessage.Contains("]:"))
            {
                int endOfType = rawMessage.IndexOf("]:");
                string type = rawMessage.Substring(1, endOfType - 1).ToLower();
                string content = rawMessage.Substring(endOfType + 2);

                if (type == "emergency")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"EMERGENCY: {content}");
                    Console.ResetColor();
                    return;
                }

                if (_subscriptions.Contains(type))
                    Console.WriteLine($"[{type.ToUpper()}] {content}");
                else
                    Console.WriteLine($"[IGNORED] {type}: {content}");
            }
            else if (_subscriptions.Contains("news"))
            {
                Console.WriteLine($"[DEFAULT] {rawMessage}");
            }
        }
    }
}