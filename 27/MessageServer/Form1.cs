using System;
using System.Windows.Forms;

namespace MessageServer
{
    public partial class Form1 : Form
    {
        private MessageServerCore server;
        public Form1() { InitializeComponent(); this.FormClosing += Form1_FormClosing; }

        private void startButton_Click(object sender, EventArgs e)
        {
            try
            {
                server = new MessageServerCore();
                server.MessageReceived += AddMessage;
                server.StatusChanged += SetStatus;
                server.Start((int)portBox.Value);
                startButton.Enabled = false; stopButton.Enabled = true;
            }
            catch (Exception error) { MessageBox.Show("Не удалось запустить сервер: " + error.Message); server = null; }
        }
        private void stopButton_Click(object sender, EventArgs e) { StopServer(); }
        private void sendButton_Click(object sender, EventArgs e)
        {
            if (server == null || messageBox.Text.Trim() == "") return;
            string text = messageBox.Text;
            server.SendMessage(text);
            messageBox.Clear();
            if (text == "Bye") sendButton.Enabled = false;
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
            bool humanServer = server != null && (server.CurrentMode == "HH" || server.CurrentMode == "CH");
            sendButton.Enabled = text.Contains("Клиент подключён") && humanServer;
        }
        private void StopServer()
        {
            if (server != null) { server.Stop(); server = null; }
            startButton.Enabled = true; stopButton.Enabled = false; sendButton.Enabled = false;
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e) { StopServer(); }
    }
}
