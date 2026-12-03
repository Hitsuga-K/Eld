using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace MessageServer
{
    public class MessageServerCore
    {
        public event Action<string> MessageReceived;
        public event Action<string> StatusChanged;
        private Socket listener;
        private Socket client;
        private object socketLock = new object();
        private string mode = "HH";
        private Random random = new Random();
        private string[] phrases = { "Привет!", "Как дела?", "Хорошо.", "Понятно.", "Bye" };

        public string CurrentMode { get { return mode; } }

        public void Start(int port)
        {
            listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Any, port));
            listener.Listen(10);
            Thread thread = new Thread(AcceptClients); thread.IsBackground = true; thread.Start();
            RaiseStatus("Ожидание клиента на порту " + port);
        }

        public void Stop()
        {
            try { listener.Close(); } catch { }
            lock (socketLock) { try { if (client != null) client.Close(); } catch { } client = null; }
            RaiseStatus("Сервер остановлен");
        }

        public void SendMessage(string text)
        {
            Socket current;
            lock (socketLock) current = client;
            if (current == null) return;
            if (text == "Bye")
            {
                SendText(current, "BYE|Сервер попрощался.");
                RaiseMessage("Сервер: Bye");
                CloseClient(current);
            }
            else
            {
                SendText(current, "MSG|" + text);
                RaiseMessage("Сервер: " + text);
            }
        }

        private void AcceptClients()
        {
            while (true)
            {
                Socket accepted;
                try { accepted = listener.Accept(); } catch { return; }
                lock (socketLock)
                {
                    if (client != null)
                    {
                        SendText(accepted, "ERROR|Сервер уже общается с другим клиентом.");
                        accepted.Close();
                        continue;
                    }
                    client = accepted;
                }
                Thread thread = new Thread(() => HandleClient(accepted)); thread.IsBackground = true; thread.Start();
            }
        }

        private void HandleClient(Socket connected)
        {
            try
            {
                string[] first = ReceiveText(connected).Split('|');
                if (first.Length < 2 || first[0] != "MODE") { SendText(connected, "ERROR|Не выбран режим."); return; }
                mode = first[1];
                SendText(connected, "READY|" + mode);
                RaiseStatus("Клиент подключён. Режим: " + ModeName(mode));

                while (true)
                {
                    string message = ReceiveText(connected);
                    if (message == "") break;
                    string[] parts = message.Split(new char[] { '|' }, 2);
                    if (parts.Length < 2 || parts[0] != "MSG") continue;
                    string text = parts[1];
                    RaiseMessage("Клиент: " + text);
                    if (text == "Bye")
                    {
                        SendText(connected, "BYE|Клиент попрощался.");
                        break;
                    }

                    if (mode == "HC" || mode == "CC")
                    {
                        string answer = RandomPhrase();
                        RaiseMessage("Сервер: " + answer);
                        if (answer == "Bye") { SendText(connected, "BYE|Сервер попрощался."); break; }
                        SendText(connected, "MSG|" + answer);
                    }
                }
            }
            catch { }
            finally { CloseClient(connected); }
        }

        private string RandomPhrase()
        {
            lock (random) return phrases[random.Next(phrases.Length)];
        }
        private string ModeName(string value)
        {
            if (value == "HC") return "Человек-клиент — компьютер-сервер";
            if (value == "CH") return "Компьютер-клиент — человек-сервер";
            if (value == "CC") return "Компьютер-клиент — компьютер-сервер";
            return "Человек-клиент — человек-сервер";
        }
        private void CloseClient(Socket connected)
        {
            lock (socketLock)
            {
                if (client == connected) client = null;
            }
            try { connected.Close(); } catch { }
            RaiseStatus("Клиент отключён");
        }
        private void RaiseMessage(string text) { Action<string> handler = MessageReceived; if (handler != null) handler(text); }
        private void RaiseStatus(string text) { Action<string> handler = StatusChanged; if (handler != null) handler(text); }
        private void SendText(Socket socket, string text)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(text + "\n"); int sent = 0;
                while (sent < data.Length) sent += socket.Send(data, sent, data.Length - sent, SocketFlags.None);
            }
            catch { }
        }
        private string ReceiveText(Socket socket)
        {
            byte[] data = new byte[4096]; byte[] one = new byte[1]; int count = 0;
            while (true)
            {
                if (socket.Receive(one) == 0) return "";
                if (one[0] == 10) break;
                if (one[0] != 13 && count < data.Length) data[count++] = one[0];
            }
            return Encoding.UTF8.GetString(data, 0, count);
        }
    }
}
