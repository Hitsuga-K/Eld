using System;
using System.Windows.Forms;

namespace MessageClient
{
    public partial class Form1 : Form
    {
        private MessageClientCore client;
        private string[] modes = { "HH", "HC", "CH", "CC" };
        public Form1() { InitializeComponent(); this.FormClosing += Form1_FormClosing; }

        private void connectButton_Click(object sender, EventArgs e)
        {
            try
            {
                client = new MessageClientCore();
                client.MessageReceived += AddMessage;
                client.StatusChanged += SetStatus;
                string answer = client.Connect(addressBox.Text, (int)portBox.Value, modes[modeBox.SelectedIndex]);
                if (answer != "OK")
                {
                    MessageBox.Show(answer);
                    client.Disconnect(); client = null;
                    return;
                }
                connectButton.Enabled = false;
                disconnectButton.Enabled = true;
                bool humanClient = modeBox.SelectedIndex == 0 || modeBox.SelectedIndex == 1;
                messageBox.Enabled = humanClient;
                sendButton.Enabled = humanClient;
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось подключиться: " + error.Message);
                if (client != null) client.Disconnect();
                client = null;
            }
        }

        private void disconnectButton_Click(object sender, EventArgs e)
        {
            if (client != null) client.Disconnect();
            SetDisconnected();
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            if (client == null || !client.IsConnected || messageBox.Text.Trim() == "") return;
            string text = messageBox.Text;
            client.SendMessage(text);
            messageBox.Clear();
            if (text == "Bye") { sendButton.Enabled = false; messageBox.Enabled = false; }
        }

        private void AddMessage(string text)
        {
            if (InvokeRequired) { BeginInvoke(new Action<string>(AddMessage), text); return; }
            logBox.AppendText(text + Environment.NewLine);
        }
        private void SetStatus(string text)
        {
            if (InvokeRequired) { BeginInvoke(new Action<string>(SetStatus), text); return; }
            statusLabel.Text = text;
            if (text == "Соединение завершено") SetDisconnected();
        }
        private void SetDisconnected()
        {
            connectButton.Enabled = true; disconnectButton.Enabled = false; sendButton.Enabled = false; messageBox.Enabled = false;
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (client != null) client.Disconnect();
        }
    }
}
