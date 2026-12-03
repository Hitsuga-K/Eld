using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ConsoleApp1
{
    public class CurrencyServer
    {
        public event Action<string> LogReceived;
        private List<User> users = new List<User>();
        private List<Socket> connections = new List<Socket>();
        private Dictionary<string, DateTime> blockedUsers = new Dictionary<string, DateTime>();
        private object locker = new object();
        private Socket listener;
        private int maxRequests = 5;
        private int maxConnections = 10;
        private int currentConnections = 0;
        private string usersFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.txt");
        private string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "connections.log");

        public CurrencyServer()
        {
            LoadUsers();
        }

        public void Start()
        {
            listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Any, 5000));
            listener.Listen(100);
            Thread acceptThread = new Thread(AcceptClients);
            acceptThread.IsBackground = true;
            acceptThread.Start();
            AddLog("Сервер запущен на порту 5000.");
        }

        public void SetMaxRequests(int count)
        {
            lock (locker) maxRequests = count;
        }

        public void SetMaxConnections(int count)
        {
            lock (locker) maxConnections = count;
        }

        public string AddUser(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return "Логин и пароль не должны быть пустыми.";
            if (login.Contains("|") || password.Contains("|"))
                return "Символ | нельзя использовать.";

            lock (locker)
            {
                foreach (User user in users)
                    if (user.Login == login) return "Такой логин уже есть.";
                users.Add(new User { Login = login, Password = password });
                SaveUsers();
            }
            return "Пользователь добавлен.";
        }

        public string GetStatus()
        {
            lock (locker)
                return "Подключено клиентов: " + currentConnections + "/" + maxConnections +
                    ". Запросов на одного клиента: " + maxRequests + ".";
        }

        public void Stop()
        {
            try { listener.Close(); } catch { }
            lock (locker)
            {
                foreach (Socket socket in connections)
                    try { socket.Close(); } catch { }
            }
        }

        private void AcceptClients()
        {
            while (true)
            {
                Socket socket;
                try { socket = listener.Accept(); }
                catch { return; }

                lock (locker)
                {
                    if (currentConnections >= maxConnections)
                    {
                        SendText(socket, "BUSY|Сервер занят. Попробуйте подключиться позже.");
                        socket.Close();
                        continue;
                    }
                    currentConnections++;
                    connections.Add(socket);
                }

                Thread clientThread = new Thread(() => HandleClient(socket));
                clientThread.IsBackground = true;
                clientThread.Start();
            }
        }

        private void HandleClient(Socket socket)
        {
            string login = "неизвестный пользователь";
            bool loggedIn = false;
            DateTime connectionTime = DateTime.Now;
            try
            {
                string[] loginData = ReceiveText(socket).Split('|');
                if (loginData.Length != 3 || loginData[0] != "LOGIN")
                {
                    SendText(socket, "ERROR|Нужно отправить логин и пароль.");
                    return;
                }

                login = loginData[1];
                string password = loginData[2];
                lock (locker)
                {
                    if (blockedUsers.ContainsKey(login) && blockedUsers[login] > DateTime.Now)
                    {
                        SendText(socket, "ERROR|Попробуйте подключиться через минуту.");
                        return;
                    }
                    if (blockedUsers.ContainsKey(login)) blockedUsers.Remove(login);

                    bool found = false;
                    foreach (User user in users)
                        if (user.Login == login && user.Password == password) found = true;
                    if (!found)
                    {
                        SendText(socket, "ERROR|Неправильный логин или пароль.");
                        return;
                    }
                }

                loggedIn = true;
                connectionTime = DateTime.Now;
                AddLog("Подключился: " + login + "; время: " + connectionTime.ToString("G"));
                SendText(socket, "OK");

                int requestCount = 0;
                while (true)
                {
                    string request = ReceiveText(socket);
                    if (request == "") break;
                    requestCount++;

                    string result;
                    bool isValid = CalculateRate(request, out result);
                    if (isValid) AddLog("Курс валют, пользователь " + login + ": " + request + "; ответ: " + result);
                    else AddLog("Неверный запрос от " + login + ": " + request);

                    bool limitReached;
                    lock (locker) limitReached = requestCount >= maxRequests;
                    if (limitReached)
                    {
                        lock (locker) blockedUsers[login] = DateTime.Now.AddMinutes(1);
                    }

                    if (isValid)
                        SendText(socket, "RESULT|" + result + (limitReached ? "|LIMIT" : ""));
                    else
                        SendText(socket, "ERROR|" + result + (limitReached ? "|LIMIT" : ""));

                    if (limitReached) break;
                }
            }
            catch { }
            finally
            {
                if (loggedIn) AddLog("Отключился: " + login + "; время: " + DateTime.Now.ToString("G"));
                lock (locker)
                {
                    currentConnections--;
                    connections.Remove(socket);
                }
                try { socket.Close(); } catch { }
            }
        }

        private bool CalculateRate(string request, out string answer)
        {
            string[] currencies = request.ToUpper().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (currencies.Length != 2)
            {
                answer = "Введите две валюты через пробел, например USD EUR.";
                return false;
            }

            double fromRate = GetCurrencyRate(currencies[0]);
            double toRate = GetCurrencyRate(currencies[1]);
            if (fromRate == 0 || toRate == 0)
            {
                answer = "Неизвестная валюта. Доступны USD, EUR и RUB.";
                return false;
            }

            double result = toRate / fromRate;
            answer = "1 " + currencies[0] + " = " + result.ToString("0.####") + " " + currencies[1];
            return true;
        }

        private double GetCurrencyRate(string currency)
        {
            if (currency == "USD") return 1;
            if (currency == "EUR") return 0.92;
            if (currency == "RUB") return 92;
            return 0;
        }

        private void LoadUsers()
        {
            if (File.Exists(usersFile))
            {
                foreach (string line in File.ReadAllLines(usersFile))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2) users.Add(new User { Login = parts[0], Password = parts[1] });
                }
            }
            if (users.Count == 0)
            {
                users.Add(new User { Login = "user", Password = "pass" });
                SaveUsers();
            }
        }

        private void SaveUsers()
        {
            List<string> lines = new List<string>();
            foreach (User user in users) lines.Add(user.Login + "|" + user.Password);
            File.WriteAllLines(usersFile, lines.ToArray());
        }

        private void AddLog(string line)
        {
            string fullLine = DateTime.Now.ToString("G") + " — " + line;
            lock (locker) File.AppendAllText(logFile, fullLine + Environment.NewLine);
            Action<string> handler = LogReceived;
            if (handler != null) handler(fullLine);
        }

        private void SendText(Socket socket, string text)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(text + "\n");
                int sent = 0;
                while (sent < data.Length)
                    sent += socket.Send(data, sent, data.Length - sent, SocketFlags.None);
            }
            catch { }
        }

        private string ReceiveText(Socket socket)
        {
            byte[] data = new byte[4096];
            byte[] oneByte = new byte[1];
            int count = 0;
            while (true)
            {
                if (socket.Receive(oneByte) == 0) return "";
                if (oneByte[0] == 10) break;
                if (oneByte[0] != 13 && count < data.Length) data[count++] = oneByte[0];
            }
            return Encoding.UTF8.GetString(data, 0, count);
        }

        private class User { public string Login; public string Password; }
    }
}
