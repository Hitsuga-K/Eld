using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Адрес сервера (Enter — 127.0.0.1): ");
            string address = Console.ReadLine();
            if (address == "") address = "127.0.0.1";

            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                socket.Connect(IPAddress.Parse(address), 5000);
                Console.WriteLine("Соединение с сервером установлено.");
                Console.WriteLine("Режим: 1 — человек-компьютер, 2 — компьютер-компьютер, 3 — человек-человек");
                string choice = Console.ReadLine();
                string mode = "HC";
                if (choice == "2") mode = "CC";
                if (choice == "3") mode = "HH";

                Console.Write("Ваше имя: ");
                string name = Console.ReadLine();
                if (name == "") name = "Игрок";
                Console.Write("Сколько игр будет в матче? ");
                int games;
                if (!int.TryParse(Console.ReadLine(), out games) || games < 1) games = 3;
                if (games > 10) games = 10;

                SendText(socket, mode);
                SendText(socket, name);
                SendText(socket, games.ToString());

                while (true)
                {
                    string message = ReceiveText(socket);
                    if (message == "" || message == "END") break;
                    string[] parts = message.Split(new char[] { '|' }, 2);
                    string command = parts[0];
                    string text = "";
                    if (parts.Length > 1) text = parts[1];
                    Console.WriteLine(text);

                    if (command == "PICK" || command == "DRAW")
                    {
                        SendText(socket, Console.ReadLine());
                    }
                }

                socket.Close();
                Console.WriteLine("Игра завершена, соединение закрыто.");
                Console.ReadLine();
            }
            catch (Exception error)
            {
                Console.WriteLine("Ошибка подключения: " + error.Message);
                Console.ReadLine();
            }
        }

        static void SendText(Socket socket, string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text + "\n");
            int sent = 0;
            while (sent < data.Length)
            {
                sent += socket.Send(data, sent, data.Length - sent, SocketFlags.None);
            }
        }

        static string ReceiveText(Socket socket)
        {
            byte[] oneByte = new byte[1];
            byte[] data = new byte[4096];
            int count = 0;
            while (true)
            {
                int received = socket.Receive(oneByte);
                if (received == 0) return "";
                if (oneByte[0] == 10) break;
                if (oneByte[0] != 13 && count < data.Length) data[count++] = oneByte[0];
            }
            return Encoding.UTF8.GetString(data, 0, count);
        }
    }
}
