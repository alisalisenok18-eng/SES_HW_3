using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace SES_HW_3.Server
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Серверное приложение");

            var dbHelper = new DatabaseHelper();
            try
            {
                await dbHelper.InitializeDatabaseAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось инициализировать БД: {ex.Message}");
                return;
            }

            const int BufferSize = 65507;
            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Bind(new IPEndPoint(IPAddress.Loopback, 11000));

            Console.WriteLine("Сервер запущен на порту 11000");
            Console.WriteLine("Ожидание сообщений");

            while (true)
            {
                var clientEndPoint = new IPEndPoint(IPAddress.Any, 0);
                var buffer = new byte[BufferSize];

                try
                {
                    var result = await socket.ReceiveFromAsync(buffer, clientEndPoint);
                    await ProcessMessageAsync(socket, buffer, result.ReceivedBytes, result.RemoteEndPoint, dbHelper);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при получении сообщения: {ex.Message}");
                }
            }
        }

        static async Task ProcessMessageAsync(Socket socket, byte[] buffer, int receivedBytes,
                                              EndPoint clientEndPoint, DatabaseHelper dbHelper)
        {
            try
            {
                string receivedMessage = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                Console.WriteLine($"Получены данные: {receivedMessage}");

                Animal animal = Animal.FromString(receivedMessage);

                await dbHelper.SaveAnimalAsync(animal);

                string responseMessage = $"Животное '{animal.Name}' успешно сохранено (ID: {animal.Id})";
                byte[] responseBytes = Encoding.UTF8.GetBytes(responseMessage);

                await socket.SendToAsync(
                    responseBytes,
                    SocketFlags.None,
                    clientEndPoint);

                Console.WriteLine($"Отправлен ответ: {responseMessage}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки сообщения: {ex.Message}");

                string errorMessage = $"Ошибка: {ex.Message}";
                byte[] errorBytes = Encoding.UTF8.GetBytes(errorMessage);

                await socket.SendToAsync(
                    errorBytes,
                    SocketFlags.None,
                    clientEndPoint);
            }
        }
    }
}