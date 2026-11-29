using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1 - Запустить сервер");
            Console.WriteLine("2 - Запустить клиент");
            Console.Write("Выберите режим: ");
            string choice = Console.ReadLine();

            if (choice == "1") StartServer();
            else if (choice == "2") new CaesarClient().Start();
            else Console.WriteLine("Нужно выбрать 1 или 2.");
        }

        static void StartServer()
        {
            int port = ReadPort();
            TcpListener server = new TcpListener(IPAddress.Any, port);
            server.Start();
            Console.WriteLine("Сервер запущен. Чтобы остановить его, нажмите Ctrl+C.");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("Подключился клиент.");
                WorkWithClient(client);
                Console.WriteLine("Клиент отключился. Ожидание следующего подключения.");
            }
        }

        static int ReadPort()
        {
            int port;
            Console.Write("Введите порт (например, 5000): ");
            while (!Int32.TryParse(Console.ReadLine(), out port) || port < 1 || port > 65535)
            {
                Console.Write("Введите число от 1 до 65535: ");
            }
            return port;
        }

        static void WorkWithClient(TcpClient client)
        {
            using (client)
            using (NetworkStream stream = client.GetStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8))
            {
                writer.AutoFlush = true;

                int shift;
                if (!Int32.TryParse(reader.ReadLine(), out shift))
                {
                    writer.WriteLine("ERROR");
                    return;
                }

                writer.WriteLine("OK");
                string message;
                while ((message = reader.ReadLine()) != null && message != "/exit")
                {
                    string encrypted = CaesarCipher.Encrypt(message, shift);
                    writer.WriteLine(encrypted);
                    SaveToLog(shift, message, encrypted);
                }
            }
        }

        static void SaveToLog(int shift, string message, string encrypted)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                " | Сдвиг: " + shift +
                " | Отправлено: " + message +
                " | Зашифровано: " + encrypted;

            File.AppendAllText("messages.log", line + Environment.NewLine, Encoding.UTF8);
            Console.WriteLine(line);
        }
    }

    internal static class CaesarCipher
    {
        private const string English = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Russian = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public static string Encrypt(string text, int shift)
        {
            StringBuilder result = new StringBuilder();
            foreach (char letter in text)
            {
                char encrypted = ShiftLetter(letter, English, shift);
                if (encrypted == letter)
                    encrypted = ShiftLetter(letter, Russian, shift);
                result.Append(encrypted);
            }
            return result.ToString();
        }

        private static char ShiftLetter(char letter, string alphabet, int shift)
        {
            bool isLower = Char.IsLower(letter);
            string letters = isLower ? alphabet.ToLower() : alphabet;
            int position = letters.IndexOf(letter);
            if (position < 0) return letter;

            int newPosition = (position + shift) % letters.Length;
            if (newPosition < 0) newPosition += letters.Length;
            return letters[newPosition];
        }
    }
}
