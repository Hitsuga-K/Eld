using System;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class Form1 : Form
    {
        private CurrencyServer server;

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            try
            {
                server = new CurrencyServer();
                server.LogReceived += ShowLog;
                ApplySettings();
                server.Start();
                logBox.AppendText("Первый вход: логин user, пароль pass. Новые данные добавляются в этом окне." + Environment.NewLine);
                labelStatus.Text = "Сервер работает на порту 5000";
                startButton.Enabled = false;
                stopButton.Enabled = true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось запустить сервер: " + error.Message);
                server = null;
            }
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            StopServer();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            ApplySettings();
            labelStatus.Text = "Настройки применены";
        }

        private void addUserButton_Click(object sender, EventArgs e)
        {
            if (server == null)
            {
                MessageBox.Show("Сначала запустите сервер.");
                return;
            }
            string answer = server.AddUser(loginBox.Text, passwordBox.Text);
            MessageBox.Show(answer);
            loginBox.Clear();
            passwordBox.Clear();
        }

        private void ApplySettings()
        {
            if (server == null) return;
            server.SetMaxRequests((int)requestsBox.Value);
            server.SetMaxConnections((int)connectionsBox.Value);
        }

        private void ShowLog(string text)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string>(ShowLog), text);
                return;
            }
            logBox.AppendText(text + Environment.NewLine);
        }

        private void StopServer()
        {
            if (server != null)
            {
                server.Stop();
                server = null;
            }
            labelStatus.Text = "Сервер остановлен";
            startButton.Enabled = true;
            stopButton.Enabled = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopServer();
        }
    }
}
