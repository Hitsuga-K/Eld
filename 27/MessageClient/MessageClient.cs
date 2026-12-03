using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace MessageClient
{
    public class MessageClientCore
    {
        public event Action<string> MessageReceived;
        public event Action<string> StatusChanged;
        private Socket socket;
        private string mode;
        private bool connected;
        private object sendLock = new object();
        private Random random = new Random();
        private string[] phrases = { "Привет!", "Как дела?", "Хорошо.", "Понятно.", "Bye" };

        public bool IsConnected { get { return connected; } }

        public string Connect(string address, int port, string selectedMode)
        {
            mode = selectedMode;
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Connect(IPAddress.Parse(address), port);
            SendText("MODE|" + mode);
            string answer = ReceiveText();
            string[] parts = answer.Split(new char[] { '|' }, 2);
            if (parts.Length < 2 || parts[0] != "READY")
            {
                Disconnect();
                if (parts.Length > 1) return parts[1];
                return "Сервер не принял подключение.";
            }
            connected = true;
            RaiseStatus("Подключено. Режим: " + ModeName(mode));
            Thread receiveThread = new Thread(ReceiveMessages); receiveThread.IsBackground = true; receiveThread.Start();
            if (mode == "CH" || mode == "CC") SendRandomPhrase();
            return "OK";
        }

        public void SendMessage(string text)
        {
            if (!connected) return;
            SendText("MSG|" + text);
            RaiseMessage("Клиент: " + text);
        }

        public void Disconnect()
        {
            connected = false;
            if (socket != null) { try { socket.Close(); } catch { } socket = null; }
        }

        private void ReceiveMessages()
        {
            try
            {
                while (connected)
                {
                    string message = ReceiveText();
                    if (message == "") break;
                    string[] parts = message.Split(new char[] { '|' }, 2);
                    if (parts[0] == "BYE")
                    {
                        if (parts.Length > 1) RaiseMessage(parts[1]);
                        break;
                    }
                    if (parts[0] == "MSG" && parts.Length > 1)
                    {
                        RaiseMessage("Сервер: " + parts[1]);
                        if (parts[1] == "Bye") break;
                        if (mode == "CH" || mode == "CC")
                        {
                            Thread.Sleep(800);
                            SendRandomPhrase();
                        }
                    }
                    if (parts[0] == "ERROR" && parts.Length > 1) RaiseMessage(parts[1]);
                }
            }
            catch { }
            finally
            {
                connected = false;
                if (socket != null) { try { socket.Close(); } catch { } socket = null; }
                RaiseStatus("Соединение завершено");
            }
        }

        private void SendRandomPhrase()
        {
            string phrase;
            lock (random) phrase = phrases[random.Next(phrases.Length)];
            SendMessage(phrase);
        }
        private string ModeName(string value)
        {
            if (value == "HC") return "Человек-клиент — компьютер-сервер";
            if (value == "CH") return "Компьютер-клиент — человек-сервер";
            if (value == "CC") return "Компьютер-клиент — компьютер-сервер";
            return "Человек-клиент — человек-сервер";
        }
        private void RaiseMessage(string text) { Action<string> handler = MessageReceived; if (handler != null) handler(text); }
        private void RaiseStatus(string text) { Action<string> handler = StatusChanged; if (handler != null) handler(text); }
        private void SendText(string text)
        {
            if (socket == null) return;
            byte[] data = Encoding.UTF8.GetBytes(text + "\n");
            lock (sendLock)
            {
                int sent = 0;
                while (sent < data.Length) sent += socket.Send(data, sent, data.Length - sent, SocketFlags.None);
            }
        }
        private string ReceiveText()
        {
            byte[] data = new byte[4096]; byte[] one = new byte[1]; int count = 0;
            while (true)
            {
                if (socket == null || socket.Receive(one) == 0) return "";
                if (one[0] == 10) break;
                if (one[0] != 13 && count < data.Length) data[count++] = one[0];
            }
            return Encoding.UTF8.GetString(data, 0, count);
        }
    }
}
