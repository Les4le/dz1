using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp38
{
    public class Client
    {
        static async Task Main()
        {
            TcpClient client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", 8888);

            var stream = client.GetStream();
            var reader = new StreamReader(stream, Encoding.UTF8);
            var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            Console.Write("Введіть username: ");
            string username = Console.ReadLine();
            await writer.WriteLineAsync(username);

            Console.WriteLine("Підключено!");
            Console.WriteLine("Команди:");
            Console.WriteLine("/refresh — оновити чат");
            Console.WriteLine("/exit — вийти");

            _ = Task.Run(async () =>
            {
                while (true)
                {
                    string response = await reader.ReadLineAsync();
                    if (response == null) break;
                    Console.WriteLine(response);
                }
            });

            while (true)
            {
                string input = Console.ReadLine();

                if (input == "/exit")
                    break;

                await writer.WriteLineAsync(input);
            }

            client.Close();
        }
    }
}
