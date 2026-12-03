using System;
using System.Windows.Forms;

namespace Module5App
{
    public partial class Form1 : Form
    {
        private ApiService api = new ApiService();
        private MailService mail = new MailService();
        private string lastMovieResult = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void weatherButton_Click(object sender, EventArgs e)
        {
            weatherButton.Enabled = false;
            weatherResultBox.Text = "Получаю данные...";
            try { weatherResultBox.Text = api.GetWeather(cityBox.Text, weatherKeyBox.Text); }
            catch (Exception error) { weatherResultBox.Text = "Не удалось получить погоду." + Environment.NewLine + error.Message; }
            finally { weatherButton.Enabled = true; }
        }

        private void movieButton_Click(object sender, EventArgs e)
        {
            movieButton.Enabled = false;
            movieResultBox.Text = "Ищу фильм...";
            try
            {
                lastMovieResult = api.GetMovie(titleBox.Text, movieKeyBox.Text);
                movieResultBox.Text = lastMovieResult;
                sendMailButton.Enabled = true;
                mailStatusLabel.Text = "Результат готов к отправке.";
            }
            catch (Exception error)
            {
                lastMovieResult = "";
                movieResultBox.Text = "Не удалось найти фильм." + Environment.NewLine + error.Message;
                sendMailButton.Enabled = false;
                mailStatusLabel.Text = "Сначала найдите фильм.";
            }
            finally { movieButton.Enabled = true; }
        }

        private void sendMailButton_Click(object sender, EventArgs e)
        {
            if (lastMovieResult == "")
            {
                MessageBox.Show("Сначала найдите фильм.");
                return;
            }
            try
            {
                mail.SendMovieResult(smtpHostBox.Text, (int)smtpPortBox.Value,
                    smtpUserBox.Text, smtpPasswordBox.Text, sslCheckBox.Checked,
                    recipientBox.Text, subjectBox.Text, bodyBox.Text, lastMovieResult);
                mailStatusLabel.Text = "Письмо отправлено.";
                MessageBox.Show("Письмо отправлено. Результат приложен отдельным TXT-файлом.");
            }
            catch (Exception error)
            {
                mailStatusLabel.Text = "Не удалось отправить письмо.";
                MessageBox.Show("Ошибка отправки письма: " + error.Message);
            }
        }
    }
}
