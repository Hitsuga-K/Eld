namespace Module5App
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage weatherPage, moviePage;
        private System.Windows.Forms.Label weatherKeyLabel, cityLabel, weatherNoteLabel, movieKeyLabel, titleLabel;
        private System.Windows.Forms.Label smtpHostLabel, smtpPortLabel, smtpUserLabel, smtpPasswordLabel, recipientLabel, subjectLabel, bodyLabel, mailStatusLabel;
        private System.Windows.Forms.TextBox weatherKeyBox, cityBox, weatherResultBox, movieKeyBox, titleBox, movieResultBox;
        private System.Windows.Forms.TextBox smtpHostBox, smtpUserBox, smtpPasswordBox, recipientBox, subjectBox, bodyBox;
        private System.Windows.Forms.NumericUpDown smtpPortBox;
        private System.Windows.Forms.CheckBox sslCheckBox;
        private System.Windows.Forms.Button weatherButton, movieButton, sendMailButton;

        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl(); this.weatherPage = new System.Windows.Forms.TabPage(); this.moviePage = new System.Windows.Forms.TabPage();
            this.weatherKeyLabel = new System.Windows.Forms.Label(); this.cityLabel = new System.Windows.Forms.Label(); this.weatherNoteLabel = new System.Windows.Forms.Label();
            this.movieKeyLabel = new System.Windows.Forms.Label(); this.titleLabel = new System.Windows.Forms.Label();
            this.smtpHostLabel = new System.Windows.Forms.Label(); this.smtpPortLabel = new System.Windows.Forms.Label(); this.smtpUserLabel = new System.Windows.Forms.Label(); this.smtpPasswordLabel = new System.Windows.Forms.Label(); this.recipientLabel = new System.Windows.Forms.Label(); this.subjectLabel = new System.Windows.Forms.Label(); this.bodyLabel = new System.Windows.Forms.Label(); this.mailStatusLabel = new System.Windows.Forms.Label();
            this.weatherKeyBox = new System.Windows.Forms.TextBox(); this.cityBox = new System.Windows.Forms.TextBox(); this.weatherResultBox = new System.Windows.Forms.TextBox();
            this.movieKeyBox = new System.Windows.Forms.TextBox(); this.titleBox = new System.Windows.Forms.TextBox(); this.movieResultBox = new System.Windows.Forms.TextBox();
            this.smtpHostBox = new System.Windows.Forms.TextBox(); this.smtpUserBox = new System.Windows.Forms.TextBox(); this.smtpPasswordBox = new System.Windows.Forms.TextBox(); this.recipientBox = new System.Windows.Forms.TextBox(); this.subjectBox = new System.Windows.Forms.TextBox(); this.bodyBox = new System.Windows.Forms.TextBox();
            this.smtpPortBox = new System.Windows.Forms.NumericUpDown(); this.sslCheckBox = new System.Windows.Forms.CheckBox();
            this.weatherButton = new System.Windows.Forms.Button(); this.movieButton = new System.Windows.Forms.Button(); this.sendMailButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.smtpPortBox)).BeginInit(); this.tabControl.SuspendLayout(); this.weatherPage.SuspendLayout(); this.moviePage.SuspendLayout(); this.SuspendLayout();
            // Weather tab
            this.weatherKeyLabel.AutoSize = true; this.weatherKeyLabel.Location = new System.Drawing.Point(15, 18); this.weatherKeyLabel.Text = "Ключ OpenWeatherMap:";
            this.weatherKeyBox.Location = new System.Drawing.Point(165, 15); this.weatherKeyBox.Size = new System.Drawing.Size(265, 23);
            this.cityLabel.AutoSize = true; this.cityLabel.Location = new System.Drawing.Point(15, 57); this.cityLabel.Text = "Город:";
            this.cityBox.Location = new System.Drawing.Point(165, 54); this.cityBox.Size = new System.Drawing.Size(265, 23);
            this.weatherButton.Location = new System.Drawing.Point(450, 51); this.weatherButton.Size = new System.Drawing.Size(160, 30); this.weatherButton.Text = "Узнать погоду"; this.weatherButton.Click += new System.EventHandler(this.weatherButton_Click);
            this.weatherNoteLabel.AutoSize = true; this.weatherNoteLabel.Location = new System.Drawing.Point(15, 92); this.weatherNoteLabel.Text = "Для прогноза на 7 дней нужен доступ OpenWeather One Call 3.0.";
            this.weatherResultBox.Location = new System.Drawing.Point(15, 120); this.weatherResultBox.Multiline = true; this.weatherResultBox.ReadOnly = true; this.weatherResultBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical; this.weatherResultBox.Size = new System.Drawing.Size(825, 475);
            this.weatherPage.Controls.AddRange(new System.Windows.Forms.Control[] { weatherKeyLabel, weatherKeyBox, cityLabel, cityBox, weatherButton, weatherNoteLabel, weatherResultBox });
            // Movie tab
            this.movieKeyLabel.AutoSize = true; this.movieKeyLabel.Location = new System.Drawing.Point(15, 16); this.movieKeyLabel.Text = "Ключ OMDb:";
            this.movieKeyBox.Location = new System.Drawing.Point(110, 13); this.movieKeyBox.Size = new System.Drawing.Size(250, 23);
            this.titleLabel.AutoSize = true; this.titleLabel.Location = new System.Drawing.Point(380, 16); this.titleLabel.Text = "Фильм:";
            this.titleBox.Location = new System.Drawing.Point(430, 13); this.titleBox.Size = new System.Drawing.Size(245, 23);
            this.movieButton.Location = new System.Drawing.Point(690, 10); this.movieButton.Size = new System.Drawing.Size(140, 30); this.movieButton.Text = "Найти фильм"; this.movieButton.Click += new System.EventHandler(this.movieButton_Click);
            this.movieResultBox.Location = new System.Drawing.Point(15, 50); this.movieResultBox.Multiline = true; this.movieResultBox.ReadOnly = true; this.movieResultBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical; this.movieResultBox.Size = new System.Drawing.Size(825, 235);
            this.smtpHostLabel.AutoSize = true; this.smtpHostLabel.Location = new System.Drawing.Point(15, 305); this.smtpHostLabel.Text = "SMTP-сервер:";
            this.smtpHostBox.Location = new System.Drawing.Point(110, 302); this.smtpHostBox.Size = new System.Drawing.Size(190, 23);
            this.smtpPortLabel.AutoSize = true; this.smtpPortLabel.Location = new System.Drawing.Point(320, 305); this.smtpPortLabel.Text = "Порт:";
            this.smtpPortBox.Location = new System.Drawing.Point(365, 302); this.smtpPortBox.Minimum = 1; this.smtpPortBox.Maximum = 65535; this.smtpPortBox.Value = 587;
            this.sslCheckBox.AutoSize = true; this.sslCheckBox.Location = new System.Drawing.Point(455, 304); this.sslCheckBox.Text = "SSL"; this.sslCheckBox.Checked = true;
            this.smtpUserLabel.AutoSize = true; this.smtpUserLabel.Location = new System.Drawing.Point(15, 342); this.smtpUserLabel.Text = "Почта отправителя:";
            this.smtpUserBox.Location = new System.Drawing.Point(135, 339); this.smtpUserBox.Size = new System.Drawing.Size(245, 23);
            this.smtpPasswordLabel.AutoSize = true; this.smtpPasswordLabel.Location = new System.Drawing.Point(400, 342); this.smtpPasswordLabel.Text = "Пароль:";
            this.smtpPasswordBox.Location = new System.Drawing.Point(465, 339); this.smtpPasswordBox.Size = new System.Drawing.Size(210, 23); this.smtpPasswordBox.UseSystemPasswordChar = true;
            this.recipientLabel.AutoSize = true; this.recipientLabel.Location = new System.Drawing.Point(15, 380); this.recipientLabel.Text = "Кому:";
            this.recipientBox.Location = new System.Drawing.Point(110, 377); this.recipientBox.Size = new System.Drawing.Size(270, 23);
            this.subjectLabel.AutoSize = true; this.subjectLabel.Location = new System.Drawing.Point(400, 380); this.subjectLabel.Text = "Тема:";
            this.subjectBox.Location = new System.Drawing.Point(465, 377); this.subjectBox.Size = new System.Drawing.Size(300, 23); this.subjectBox.Text = "Результат поиска фильма";
            this.bodyLabel.AutoSize = true; this.bodyLabel.Location = new System.Drawing.Point(15, 420); this.bodyLabel.Text = "Текст письма:";
            this.bodyBox.Location = new System.Drawing.Point(110, 417); this.bodyBox.Multiline = true; this.bodyBox.Size = new System.Drawing.Size(655, 95);
            this.sendMailButton.Location = new System.Drawing.Point(635, 535); this.sendMailButton.Size = new System.Drawing.Size(130, 32); this.sendMailButton.Text = "Отправить письмо"; this.sendMailButton.Enabled = false; this.sendMailButton.Click += new System.EventHandler(this.sendMailButton_Click);
            this.mailStatusLabel.AutoSize = true; this.mailStatusLabel.Location = new System.Drawing.Point(15, 542); this.mailStatusLabel.Text = "Сначала найдите фильм.";
            this.moviePage.Controls.AddRange(new System.Windows.Forms.Control[] { movieKeyLabel, movieKeyBox, titleLabel, titleBox, movieButton, movieResultBox, smtpHostLabel, smtpHostBox, smtpPortLabel, smtpPortBox, sslCheckBox, smtpUserLabel, smtpUserBox, smtpPasswordLabel, smtpPasswordBox, recipientLabel, recipientBox, subjectLabel, subjectBox, bodyLabel, bodyBox, sendMailButton, mailStatusLabel });
            // Form
            this.tabControl.Controls.Add(this.weatherPage); this.tabControl.Controls.Add(this.moviePage); this.tabControl.Location = new System.Drawing.Point(12, 12); this.tabControl.Size = new System.Drawing.Size(860, 630);
            this.weatherPage.Text = "Погода"; this.moviePage.Text = "Фильмы и почта";
            this.ClientSize = new System.Drawing.Size(884, 654); this.Controls.Add(this.tabControl); this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Погода и фильмы";
            ((System.ComponentModel.ISupportInitialize)(this.smtpPortBox)).EndInit(); this.tabControl.ResumeLayout(false); this.weatherPage.ResumeLayout(false); this.weatherPage.PerformLayout(); this.moviePage.ResumeLayout(false); this.moviePage.PerformLayout(); this.ResumeLayout(false);
        }
    }
}
