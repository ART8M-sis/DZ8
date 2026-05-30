using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MulticastReceiverPidp
{
    internal class Program
    {
        private static readonly string[] MessageTypes = { "news", "reminder", "entertainment" };
        private static HashSet<string> _subscriptions = new HashSet<string>();

        static void Main(string[] args)
        {
            string multicastIpStr = "229.0.0.222";
            IPAddress multicastIp = IPAddress.Parse(multicastIpStr);
            int port = 9050;

            if (args.Length > 0 && int.TryParse(args[0], out int customPort))
            {
                port = customPort;
                Console.WriteLine($"Using custom port: {port}");
            }

            Console.WriteLine("MULTICAST RECEIVER");
            Console.WriteLine($"Listening on port: {port}");
            Console.WriteLine("Available message types: news, reminder, entertainment");
            Console.WriteLine("Enter types to subscribe (comma-separated, e.g.: news,reminder)");
            Console.Write("Your choice: ");

            string input = Console.ReadLine()?.ToLower() ?? "";
            var selectedTypes = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(t => t.Trim())
                                     .Where(t => MessageTypes.Contains(t));

            foreach (var type in selectedTypes)
            {
                _subscriptions.Add(type);
                Console.WriteLine($"Subscribed to: {type}");
            }

            if (_subscriptions.Count == 0)
            {
                Console.WriteLine("No valid subscriptions. Will receive only EMERGENCY messages.");
            }

            Console.WriteLine("\nStarting receiver... Press Ctrl+C to exit.\n");

            using UdpClient receiver = new UdpClient();
            receiver.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            receiver.Client.Bind(new IPEndPoint(IPAddress.Any, port));
            receiver.JoinMulticastGroup(multicastIp);

            IPEndPoint remoteEp = new IPEndPoint(IPAddress.Any, 0);

            while (true)
            {
                try
                {
                    byte[] buffer = receiver.Receive(ref remoteEp);
                    string rawMessage = Encoding.UTF8.GetString(buffer);
                    ProcessMessage(rawMessage);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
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
                    Console.WriteLine($"EMERGENCY MESSAGE: {content}");
                    return;
                }

                if (_subscriptions.Contains(type))
                {
                    Console.WriteLine($"[{type.ToUpper()}] {content}");
                }
                else
                {
                }
            }
            else if (_subscriptions.Contains("news"))
            {
                Console.WriteLine($"[DEFAULT] {rawMessage}");
            }
        }
    }
}