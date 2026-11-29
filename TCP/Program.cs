using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1 - Сервер");
            Console.WriteLine("2 - Клиент");
            Console.Write("Выберите программу: ");
            string choice = Console.ReadLine();

            if (choice == "1") StartServer();
            else if (choice == "2") StartClient();
        }

        static void StartServer()
        {
            int port = ReadNumber("Порт: ", 1, 65535);
            int maxClients = ReadNumber("Максимум клиентов: ", 1, 1000);
            int maxRequests = ReadNumber("Максимум запросов за сессию: ", 1, 1000);

            CurrencyServer server = new CurrencyServer(port, maxClients, maxRequests);
            server.Start();

            Console.WriteLine("Команды: add имя пароль, quit");
            while (true)
            {
                string command = Console.ReadLine();
                if (command == null || command.ToLower() == "quit")
                {
                    server.Stop();
                    break;
                }

                string[] words = command.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 3 && words[0] == "add")
                    server.AddUser(words[1], words[2]);
                else
                    Console.WriteLine("Команда: add имя пароль или quit");
            }
        }

        static void StartClient()
        {
            Console.Write("Адрес сервера (Enter для 127.0.0.1): ");
            string host = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(host)) host = "127.0.0.1";

            int port = ReadNumber("Порт: ", 1, 65535);
            Console.Write("Имя пользователя: ");
            string name = Console.ReadLine();
            Console.Write("Пароль: ");
            string password = Console.ReadLine();

            CurrencyClient client = new CurrencyClient();
            client.Start(host, port, name, password);
        }

        static int ReadNumber(string message, int min, int max)
        {
            int number;
            Console.Write(message);
            while (!Int32.TryParse(Console.ReadLine(), out number) || number < min || number > max)
            {
                Console.Write("Введите число от " + min + " до " + max + ": ");
            }
            return number;
        }
    }

    internal class CurrencyServer
    {
        private TcpListener listener;
        private int maxClients;
        private int maxRequests;
        private int clients;
        private bool running;
        private object locker = new object();
        private Dictionary<string, string> users = new Dictionary<string, string>();
        private Dictionary<string, DateTime> blockedUsers = new Dictionary<string, DateTime>();

        public CurrencyServer(int port, int maxClients, int maxRequests)
        {
            listener = new TcpListener(IPAddress.Any, port);
            this.maxClients = maxClients;
            this.maxRequests = maxRequests;
        }

        public void Start()
        {
            listener.Start();
            running = true;
            Thread thread = new Thread(WaitForClients);
            thread.IsBackground = true;
            thread.Start();
            Console.WriteLine("Сервер запущен.");
        }

        public void Stop()
        {
            running = false;
            listener.Stop();
            Console.WriteLine("Сервер остановлен.");
        }

        public void AddUser(string name, string password)
        {
            lock (locker) users[name] = password;
            Console.WriteLine("Пользователь добавлен.");
        }

        private void WaitForClients()
        {
            while (running)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    lock (locker)
                    {
                        if (clients >= maxClients)
                        {
                            StreamWriter busyWriter = new StreamWriter(client.GetStream(), Encoding.UTF8);
                            busyWriter.AutoFlush = true;
                            busyWriter.WriteLine("BUSY");
                            client.Close();
                            continue;
                        }
                        clients++;
                    }

                    Thread thread = new Thread(() => WorkWithClient(client));
                    thread.IsBackground = true;
                    thread.Start();
                }
                catch (SocketException)
                {
                    if (running) Console.WriteLine("Ошибка подключения.");
                }
            }
        }

        private void WorkWithClient(TcpClient client)
        {
            string name = "";
            bool loggedIn = false;
            try
            {
                NetworkStream stream = client.GetStream();
                StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);
                writer.AutoFlush = true;
                writer.WriteLine("LOGIN");

                string[] login = reader.ReadLine().Split('|');
                name = login[0];
                string savedPassword;
                lock (locker)
                {
                    DateTime blockedUntil;
                    if (blockedUsers.TryGetValue(name, out blockedUntil) && blockedUntil > DateTime.Now)
                    {
                        int seconds = (int)(blockedUntil - DateTime.Now).TotalSeconds + 1;
                        writer.WriteLine("WAIT|" + seconds);
                        return;
                    }
                    if (login.Length != 2 || !users.TryGetValue(name, out savedPassword) || savedPassword != login[1])
                    {
                        writer.WriteLine("BAD_LOGIN");
                        return;
                    }
                }

                loggedIn = true;
                WriteLog(name + " подключился");
                writer.WriteLine("OK");
                int requests = 0;
                string request;

                while ((request = reader.ReadLine()) != null && request != "EXIT")
                {
                    string[] currencies = request.ToUpper().Split(' ');
                    double rate;
                    if (currencies.Length != 2 || !Rate.TryGet(currencies[0], currencies[1], out rate))
                    {
                        writer.WriteLine("ERROR");
                        continue;
                    }

                    requests++;
                    writer.WriteLine("RATE|" + currencies[0] + "|" + currencies[1] + "|" + rate.ToString("F4", CultureInfo.InvariantCulture));
                    WriteLog(name + " запросил " + currencies[0] + " " + currencies[1]);

                    if (requests >= maxRequests)
                    {
                        lock (locker) blockedUsers[name] = DateTime.Now.AddMinutes(1);
                        writer.WriteLine("LIMIT");
                        break;
                    }
                    writer.WriteLine("MORE");
                }
                reader.Dispose();
                writer.Dispose();
            }
            catch (Exception)
            {
            }
            finally
            {
                client.Close();
                lock (locker) clients--;
                if (loggedIn) WriteLog(name + " отключился");
            }
        }

        private void WriteLog(string text)
        {
            lock (locker)
            {
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + text;
                Console.WriteLine(line);
                File.AppendAllText("server.log", line + Environment.NewLine, Encoding.UTF8);
            }
        }
    }

    internal static class Rate
    {
        public static bool TryGet(string first, string second, out double result)
        {
            if (first == "EURO") first = "EUR";
            if (second == "EURO") second = "EUR";

            double firstValue = ValueInDollars(first);
            double secondValue = ValueInDollars(second);
            result = 0;
            if (firstValue == 0 || secondValue == 0) return false;
            result = firstValue / secondValue;
            return true;
        }

        private static double ValueInDollars(string currency)
        {
            if (currency == "USD") return 1.0;
            if (currency == "EUR") return 1.08;
            if (currency == "RUB") return 0.011;
            return 0;
        }
    }
}
