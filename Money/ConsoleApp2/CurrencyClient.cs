using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp2
{
    public class CurrencyClient
    {
        private Socket socket;
        public bool Connected { get; private set; }

        public string Connect(string address, int port, string login, string password)
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Connect(IPAddress.Parse(address), port);
            SendText("LOGIN|" + login + "|" + password);
            string answer = ReceiveText();
            if (answer == "OK")
            {
                Connected = true;
                return "OK";
            }
            Disconnect();
            string[] parts = answer.Split(new char[] { '|' }, 2);
            if (parts.Length > 1) return parts[1];
            return "Сервер отклонил подключение.";
        }

        public string GetRate(string currencies, out bool limitReached)
        {
            limitReached = false;
            SendText(currencies);
            string answer = ReceiveText();
            string[] parts = answer.Split(new char[] { '|' }, 3);
            string result = answer;
            if (parts.Length > 1) result = parts[1];
            if (parts.Length > 2 && parts[2] == "LIMIT")
            {
                limitReached = true;
                Connected = false;
            }
            return result;
        }

        public void Disconnect()
        {
            Connected = false;
            if (socket != null)
            {
                try { socket.Close(); } catch { }
                socket = null;
            }
        }

        private void SendText(string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text + "\n");
            int sent = 0;
            while (sent < data.Length)
            {
                sent += socket.Send(data, sent, data.Length - sent, SocketFlags.None);
            }
        }

        private string ReceiveText()
        {
            byte[] data = new byte[4096];
            byte[] oneByte = new byte[1];
            int count = 0;
            while (true)
            {
                if (socket.Receive(oneByte) == 0) return "Сервер закрыл соединение.";
                if (oneByte[0] == 10) break;
                if (oneByte[0] != 13 && count < data.Length) data[count++] = oneByte[0];
            }
            return Encoding.UTF8.GetString(data, 0, count);
        }
    }
}
