using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ConsoleApp1
{
    internal class Program
    {
        static List<Client> clients = new List<Client>();
        static List<Account> accounts = new List<Account>();
        static List<Ban> bans = new List<Ban>();
        static List<string> forbidden = new List<string> { "Хз", "Гойда" };
        static object locker = new object();

        static void Main(string[] args)
        {
            LoadAccounts();
            Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            server.Bind(new IPEndPoint(IPAddress.Any, 5000));
            server.Listen(20);
            Console.WriteLine("Сервер чата запущен. Порт 5000.");
            Console.WriteLine("Администратор: admin, пароль: admin");

            while (true)
            {
                Socket socket = server.Accept();
                Thread thread = new Thread(() => HandleClient(socket));
                thread.Start();
            }
        }

        static void HandleClient(Socket socket)
        {
            Client client = null;
            try
            {
                string command = ReceiveText(socket);
                string[] auth = command.Split('|');
                if (auth.Length != 3) { SendText(socket, "ERROR|Неверный запрос."); socket.Close(); return; }
                string login = auth[1];
                string password = auth[2];

                lock (locker)
                {
                    if (command.StartsWith("REGISTER|"))
                    {
                        if (FindAccount(login) != null) { SendText(socket, "ERROR|Такой логин уже занят."); socket.Close(); return; }
                        accounts.Add(new Account { Login = login, Password = password });
                        SaveAccounts();
                    }
                    else if (command.StartsWith("LOGIN|"))
                    {
                        Account account = FindAccount(login);
                        if (account == null || account.Password != password) { SendText(socket, "ERROR|Неверный логин или пароль."); socket.Close(); return; }
                    }
                    else { SendText(socket, "ERROR|Выберите вход или регистрацию."); socket.Close(); return; }

                    foreach (Ban ban in bans)
                    {
                        if (ban.Login == login && ban.Until > DateTime.Now)
                        { SendText(socket, "ERROR|Вы заблокированы до " + ban.Until.ToString("G")); socket.Close(); return; }
                    }
                    foreach (Client connected in clients)
                    {
                        if (connected.Login == login) { SendText(socket, "ERROR|Этот пользователь уже в чате."); socket.Close(); return; }
                    }

                    client = new Client { Socket = socket, Login = login, Admin = login == "admin" };
                    clients.Add(client);
                }

                SendText(socket, "OK|" + login + "|" + (client.Admin ? "1" : "0"));
                Broadcast("INFO|" + login + " вошёл в чат.", "", null);
                while (true)
                {
                    string message = ReceiveText(socket);
                    if (message == "") break;
                    ProcessMessage(client, message);
                }
            }
            catch { }
            finally
            {
                if (client != null)
                {
                    lock (locker) clients.Remove(client);
                    Broadcast("INFO|" + client.Login + " вышел из чата.", "", null);
                }
                try { socket.Close(); } catch { }
            }
        }

        static void ProcessMessage(Client sender, string text)
        {
            string[] parts = text.Split(new char[] { '|' }, 4);
            if (parts.Length == 0) return;
            if (parts[0] == "CHAT" && parts.Length >= 3)
            {
                string message = Censor(parts[2], sender.Login);
                Broadcast("MESSAGE|" + sender.Login + "|" + sender.Room + "|" + message, sender.Room, sender);
            }
            else if (parts[0] == "PRIVATE" && parts.Length >= 3)
            {
                string receiverName = parts[1];
                string message = Censor(parts[2], sender.Login);
                Client receiver = FindClient(receiverName);
                if (receiver == null) SendText(sender.Socket, "INFO|Пользователь не найден или не в сети.");
                else
                {
                    SendText(receiver.Socket, "PRIVATE|" + sender.Login + "|" + message);
                    SendText(sender.Socket, "PRIVATE|Вы -> " + receiver.Login + "|" + message);
                }
            }
            else if (parts[0] == "ROOM" && parts.Length >= 2)
            {
                sender.Room = parts[1];
                SendText(sender.Socket, "INFO|Вы вошли в комнату " + sender.Room + ".");
                Broadcast("INFO|" + sender.Login + " вошёл в комнату " + sender.Room + ".", sender.Room, sender);
            }
            else if (parts[0] == "ADMIN" && sender.Admin && parts.Length >= 3)
            {
                AdminCommand(parts);
            }
        }

        static string Censor(string message, string login)
        {
            string[] words = message.Split(' ');
            bool foundBadWord = false;
            for (int i = 0; i < words.Length; i++)
            {
                string cleanWord = words[i].Trim(',', '.', '!', '?', ':', ';').ToLower();
                if (forbidden.Contains(cleanWord)) { words[i] = "###"; foundBadWord = true; }
            }
            if (foundBadWord)
            {
                Console.WriteLine("Цензура: пользователь " + login + " отправил запрещённое слово.");
                foreach (Client admin in clients) if (admin.Admin) SendText(admin.Socket, "CENSOR|" + login + "|" + message);
            }
            return string.Join(" ", words);
        }

        static void AdminCommand(string[] parts)
        {
            string action = parts[1];
            string login = parts[2];
            if (action == "DELETE")
            {
                lock (locker)
                {
                    Account account = FindAccount(login);
                    if (account != null && login != "admin") { accounts.Remove(account); SaveAccounts(); }
                }
                Client target = FindClient(login);
                if (target != null) { SendText(target.Socket, "KICK|Ваш аккаунт удалён администратором."); target.Socket.Close(); }
                SendAdmins("INFO|Аккаунт " + login + " удалён.");
            }
            else if (action == "BAN" && parts.Length >= 4)
            {
                int minutes;
                if (!int.TryParse(parts[3], out minutes) || minutes < 1) minutes = 1;
                DateTime until = DateTime.Now.AddMinutes(minutes);
                lock (locker) bans.Add(new Ban { Login = login, Until = until });
                Client target = FindClient(login);
                if (target != null) { SendText(target.Socket, "KICK|Вы заблокированы до " + until.ToString("G")); target.Socket.Close(); }
                SendAdmins("INFO|Пользователь " + login + " заблокирован на " + minutes + " мин.");
            }
            else if (action == "WORD" && parts.Length >= 3)
            {
                string word = login.ToLower();
                if (!forbidden.Contains(word)) forbidden.Add(word);
                SendAdmins("INFO|Слово добавлено в список запрещённых.");
            }
        }

        static void Broadcast(string message, string room, Client sender)
        {
            List<Client> copy;
            lock (locker) copy = new List<Client>(clients);
            foreach (Client client in copy)
            {
                if (room == "" || client.Room == room) SendText(client.Socket, message);
            }
        }

        static void SendAdmins(string message)
        {
            List<Client> copy;
            lock (locker) copy = new List<Client>(clients);
            foreach (Client client in copy) if (client.Admin) SendText(client.Socket, message);
        }

        static Client FindClient(string login)
        {
            lock (locker) foreach (Client client in clients) if (client.Login == login) return client;
            return null;
        }
        static Account FindAccount(string login)
        {
            foreach (Account account in accounts) if (account.Login == login) return account;
            return null;
        }
        static void LoadAccounts()
        {
            if (File.Exists("users.txt"))
            {
                foreach (string line in File.ReadAllLines("users.txt"))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2) accounts.Add(new Account { Login = parts[0], Password = parts[1] });
                }
            }
            if (FindAccount("admin") == null) accounts.Add(new Account { Login = "admin", Password = "admin" });
            SaveAccounts();
        }
        static void SaveAccounts()
        {
            List<string> lines = new List<string>();
            foreach (Account account in accounts) lines.Add(account.Login + "|" + account.Password);
            File.WriteAllLines("users.txt", lines.ToArray());
        }
        static void SendText(Socket socket, string message)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message + "\n");
                int sent = 0;
                while (sent < data.Length) sent += socket.Send(data, sent, data.Length - sent, SocketFlags.None);
            }
            catch { }
        }
        static string ReceiveText(Socket socket)
        {
            byte[] data = new byte[4096];
            int count = 0;
            byte[] one = new byte[1];
            while (true)
            {
                if (socket.Receive(one) == 0) return "";
                if (one[0] == 10) break;
                if (one[0] != 13 && count < data.Length) data[count++] = one[0];
            }
            return Encoding.UTF8.GetString(data, 0, count);
        }

        class Client { public Socket Socket; public string Login; public string Room = "Общий"; public bool Admin; }
        class Account { public string Login; public string Password; }
        class Ban { public string Login; public DateTime Until; }
    }
}
