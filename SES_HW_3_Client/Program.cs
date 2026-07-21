using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SES_HW_3.Client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Клиентское приложение");
            Console.WriteLine("Введите данные о животных в формате: Id|Name|Species|Age|Weight");
            Console.WriteLine("Для выхода введите 'exit'");
            Console.WriteLine();

            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            var serverEndPoint = new IPEndPoint(IPAddress.Loopback, 11000);
            var clientEndPoint = new IPEndPoint(IPAddress.Any, 0);

            while (true)
            {
                try
                {
                    var receiveBuffer = new byte[65507];

                    Console.Write("Введите данные: ");
                    string input = Console.ReadLine();

                    if (string.IsNullOrEmpty(input))
                        continue;

                    if (input.ToLower() == "exit")
                        break;

                    var parts = input.Split('|');
                    if (parts.Length != 4)
                    {
                        Console.WriteLine("Неверный формат! Используйте: Id|Name|Species|Age|Weight");
                        continue;
                    }

                    var animal = new Animal
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Species = parts[2],
                        Age = int.Parse(parts[3]),
                        Weight = double.Parse(parts[4]),
                        DateAdded = DateTime.Now
                    };

                    string message = animal.ToString();
                    byte[] sendBuffer = Encoding.UTF8.GetBytes(message);

                    Console.WriteLine($"Отправка данных: {message}");

                    await socket.SendToAsync(
                        sendBuffer,
                        SocketFlags.None,
                        serverEndPoint);

                    var result = await socket.ReceiveFromAsync(
                        receiveBuffer,
                        SocketFlags.None,
                        clientEndPoint);

                    string response = Encoding.UTF8.GetString(receiveBuffer, 0, result.ReceivedBytes);
                    Console.WriteLine($"Ответ сервера: {response}");
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

        }
    }
}