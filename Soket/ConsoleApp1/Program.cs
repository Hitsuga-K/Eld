using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Socket server = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp
            );

            server.Bind(new IPEndPoint(IPAddress.Any, 5000));

            server.Listen(10);

            Console.WriteLine("Сервер запущен!");
            Console.WriteLine("Ожидание клиента...");

            while (true)
            {
                Socket client = server.Accept();

                Console.WriteLine("Клиент подключился!");

                byte[] buffer = new byte[1024];

                int count = client.Receive(buffer);

                string data = Encoding.UTF8.GetString(buffer, 0, count);

                int index = data.IndexOf('\n');

                if (index != -1)
                {
                    int shift = int.Parse(data.Substring(0, index));

                    string message = data.Substring(index + 1);

                    string encrypted = Encrypt(message, shift);


                    Console.WriteLine("Получено: " + message);
                    Console.WriteLine("Сдвиг: " + shift);
                    Console.WriteLine("Зашифровано: " + encrypted);

                    byte[] answer = Encoding.UTF8.GetBytes(encrypted);

                    client.Send(answer);
                }

                client.Close();

                Console.WriteLine("Клиент отключился.");
            }
        }

        static string Encrypt(string text, int shift)
        {
            string lower = "abcdefghijklmnopqrstuvwxyz";
            string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            string ruLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            string ruUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

            string result = "";

            for (int i = 0; i < text.Length; i++)
            {
                char symbol = text[i];

                string alphabet = "";

                if (lower.Contains(symbol))
                    alphabet = lower;

                if (upper.Contains(symbol))
                    alphabet = upper;

                if (ruLower.Contains(symbol))
                    alphabet = ruLower;

                if (ruUpper.Contains(symbol))
                    alphabet = ruUpper;

                if (alphabet != "")
                {
                    int position = alphabet.IndexOf(symbol);

                    int newPosition = (position + shift) % alphabet.Length;

                    if (newPosition < 0)
                        newPosition += alphabet.Length;

                    result += alphabet[newPosition];
                }
                else
                {
                    result += symbol;
                }
            }

            return result;
        }
    }
}
