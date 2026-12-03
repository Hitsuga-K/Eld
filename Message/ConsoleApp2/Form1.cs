using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ConsoleApp2
{
    public partial class Form1 : Form
    {
        Socket socket;

        public Form1()
        {
            InitializeComponent();
            SetChatControls(false);
            SetAdminControls(false);
            this.FormClosing += Form1_FormClosing;
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            ConnectToChat(true);
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            ConnectToChat(false);
        }

        private void ConnectToChat(bool register)
        {
            try
            {
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socket.Connect(IPAddress.Parse(addressBox.Text), 5000);

                string command;
                if (register) command = "REGISTER|";
                else command = "LOGIN|";
                command = command + Clean(loginBox.Text) + "|" + Clean(passwordBox.Text);
                SendText(command);

                string answer = ReceiveText();
                string[] parts = answer.Split('|');
                if (parts.Length < 2 || parts[0] != "OK")
                {
                    if (parts.Length > 1) MessageBox.Show(parts[1]);
                    else MessageBox.Show("Не удалось войти в чат.");
                    socket.Close();
                    socket = null;
                    return;
                }

                this.Text = "Чат — " + parts[1];
                statusLabel.Text = "Вы вошли в чат.";
                SetChatControls(true);
                if (parts.Length > 2 && parts[2] == "1") SetAdminControls(true);

                Thread thread = new Thread(ReceiveMessages);
                thread.IsBackground = true;
                thread.Start();
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось подключиться: " + error.Message);
                if (socket != null) socket.Close();
                socket = null;
            }
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            if (messageBox.Text.Trim() == "") return;
            SendCommand("CHAT|" + Clean(roomBox.Text) + "|" + Clean(messageBox.Text));
            messageBox.Clear();
        }

        private void roomButton_Click(object sender, EventArgs e)
        {
            if (roomBox.Text.Trim() != "") SendCommand("ROOM|" + Clean(roomBox.Text));
        }

        private void privateButton_Click(object sender, EventArgs e)
        {
            if (messageBox.Text.Trim() == "" || privateBox.Text.Trim() == "") return;
            SendCommand("PRIVATE|" + Clean(privateBox.Text) + "|" + Clean(messageBox.Text));
            messageBox.Clear();
        }

        private void banButton_Click(object sender, EventArgs e)
        {
            SendCommand("ADMIN|BAN|" + Clean(adminUserBox.Text) + "|" + Clean(minutesBox.Text));
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            SendCommand("ADMIN|DELETE|" + Clean(adminUserBox.Text));
        }

        private void wordButton_Click(object sender, EventArgs e)
        {
            SendCommand("ADMIN|WORD|" + Clean(wordBox.Text));
        }

        private void SetChatControls(bool enabled)
        {
            chatBox.Enabled = enabled;
            messageBox.Enabled = enabled;
            sendButton.Enabled = enabled;
            roomBox.Enabled = enabled;
            roomButton.Enabled = enabled;
            privateBox.Enabled = enabled;
            privateButton.Enabled = enabled;
        }

        private void SetAdminControls(bool enabled)
        {
            adminUserBox.Enabled = enabled;
            minutesBox.Enabled = enabled;
            banButton.Enabled = enabled;
            deleteButton.Enabled = enabled;
            wordBox.Enabled = enabled;
            wordButton.Enabled = enabled;
        }

        private void SendCommand(string command)
        {
            if (socket == null || !socket.Connected)
            {
                MessageBox.Show("Сначала войдите в чат.");
                return;
            }
            try { SendText(command); }
            catch { statusLabel.Text = "Соединение с сервером потеряно."; }
        }

        private void ReceiveMessages()
        {
            try
            {
                while (true)
                {
                    string message = ReceiveText();
                    if (message == "") break;
                    string[] parts = message.Split(new char[] { '|' }, 4);
                    string line = message;

                    if (parts[0] == "MESSAGE" && parts.Length >= 4)
                        line = "[" + parts[2] + "] " + parts[1] + ": " + parts[3];
                    else if (parts[0] == "PRIVATE" && parts.Length >= 3)
                        line = "[Личное] " + parts[1] + ": " + parts[2];
                    else if (parts[0] == "INFO" && parts.Length >= 2)
                        line = parts[1];
                    else if (parts[0] == "CENSOR" && parts.Length >= 3)
                        line = "[Администратору] Запрещённое сообщение от " + parts[1] + ": " + parts[2];
                    else if (parts[0] == "KICK" && parts.Length >= 2)
                        line = parts[1];

                    ShowMessage(line);
                }
            }
            catch { ShowMessage("Соединение с сервером закрыто."); }
        }

        private void ShowMessage(string message)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string>(ShowMessage), message);
                return;
            }
            chatBox.AppendText(message + Environment.NewLine);
        }

        private string Clean(string text)
        {
            return text.Replace("|", " ").Replace("\r", " ").Replace("\n", " ");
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
            byte[] one = new byte[1];
            int count = 0;
            while (true)
            {
                if (socket.Receive(one) == 0) return "";
                if (one[0] == 10) break;
                if (one[0] != 13 && count < data.Length) data[count++] = one[0];
            }
            return Encoding.UTF8.GetString(data, 0, count);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (socket != null) socket.Close();
        }
    }
}
