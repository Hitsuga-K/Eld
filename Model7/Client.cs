using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp1
{
    internal class CaesarClient
    {
        public void Start()
        {
            Console.Write("Адрес сервера (Enter для 127.0.0.1): ");
            string host = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(host)) host = "127.0.0.1";

            int port = ReadNumber("Порт сервера: ");
            int shift = ReadNumber("Сдвиг шифра: ");

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    client.Connect(host, port);
                    using (NetworkStream stream = client.GetStream())
                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8))
                    {
                        writer.AutoFlush = true;
                        writer.WriteLine(shift);

                        if (reader.ReadLine() != "OK")
                        {
                            Console.WriteLine("Сервер не принял сдвиг.");
                            return;
                        }

                        Console.WriteLine("Введите текст. Для отключения введите /exit.");
                        while (true)
                        {
                            Console.Write("Текст: ");
                            string message = Console.ReadLine();
                            if (message == null || message == "/exit")
                            {
                                writer.WriteLine("/exit");
                                break;
                            }

                            writer.WriteLine(message);
                            string encrypted = reader.ReadLine();
                            if (encrypted == null) break;
                            Console.WriteLine("Зашифрованный текст: " + encrypted);
                        }
                    }
                }
            }
            catch (SocketException)
            {
                Console.WriteLine("Не удалось подключиться к серверу.");
            }
            catch (IOException)
            {
                Console.WriteLine("Соединение с сервером закрыто.");
            }
        }

        private int ReadNumber(string text)
        {
            int number;
            Console.Write(text);
            while (!Int32.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Введите целое число: ");
            }
            return number;
        }
    }
}
