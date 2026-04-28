using System.Net.Sockets;
using System.Net;
using System.Text;

namespace ConsoleApp38
{
    public class Server
    {
        static List<string> messages = new List<string>();

        static async Task HandleClient(TcpClient client)
        {
            var stream = client.GetStream();
            var reader = new StreamReader(stream, Encoding.UTF8);
            var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            string username = await reader.ReadLineAsync();

            string joinMsg = $"[SERVER]: {username} приєднався до чату";
            messages.Add(joinMsg);
            Console.WriteLine(joinMsg);

            try
            {
                while (true)
                {
                    string msg = await reader.ReadLineAsync();
                    if (msg == null) break;

                    if (msg == "/refresh")
                    {
                        foreach (var m in messages)
                        {
                            await writer.WriteLineAsync(m);
                        }
                        continue;
                    }

                    string fullMsg = $"[{username}]: {msg}";
                    messages.Add(fullMsg);
                    Console.WriteLine(fullMsg);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
            finally
            {
                string leaveMsg = $"[SERVER]: {username} вийшов з чату";
                messages.Add(leaveMsg);
                Console.WriteLine(leaveMsg);

                client.Close();
            }
        }

        static async Task Main()
        {
            TcpListener server = new TcpListener(IPAddress.Any, 8888);
            server.Start();

            Console.WriteLine("Сервер запущено на порті 8888");

            while (true)
            {
                var client = await server.AcceptTcpClientAsync();
                _ = HandleClient(client);
            }
        }
    }
}
