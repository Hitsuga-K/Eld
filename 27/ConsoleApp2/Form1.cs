using System;
using System.Windows.Forms;

namespace ConsoleApp2
{
    public partial class Form1 : Form
    {
        private CurrencyClient client = new CurrencyClient();

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            try
            {
                string answer = client.Connect(addressBox.Text, (int)portBox.Value, loginBox.Text, passwordBox.Text);
                if (answer != "OK")
                {
                    MessageBox.Show(answer);
                    return;
                }
                labelStatus.Text = "Подключено";
                connectButton.Enabled = false;
                disconnectButton.Enabled = true;
                rateButton.Enabled = true;
                resultBox.AppendText("Подключение установлено." + Environment.NewLine);
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось подключиться: " + error.Message);
                client.Disconnect();
            }
        }

        private void disconnectButton_Click(object sender, EventArgs e)
        {
            DisconnectClient();
        }

        private void rateButton_Click(object sender, EventArgs e)
        {
            if (!client.Connected) return;
            try
            {
                bool limitReached;
                string answer = client.GetRate(fromBox.Text + " " + toBox.Text, out limitReached);
                resultBox.AppendText(answer + Environment.NewLine);
                if (limitReached)
                {
                    resultBox.AppendText("Лимит запросов исчерпан. Подключение будет доступно через минуту." + Environment.NewLine);
                    DisconnectClient();
                }
            }
            catch (Exception error)
            {
                resultBox.AppendText("Ошибка: " + error.Message + Environment.NewLine);
                DisconnectClient();
            }
        }

        private void DisconnectClient()
        {
            client.Disconnect();
            labelStatus.Text = "Не подключено";
            connectButton.Enabled = true;
            disconnectButton.Enabled = false;
            rateButton.Enabled = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            client.Disconnect();
        }
    }
}
