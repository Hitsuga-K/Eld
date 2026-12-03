namespace ConsoleApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelRequests, labelConnections, labelLogin, labelPassword, labelStatus;
        private System.Windows.Forms.NumericUpDown requestsBox, connectionsBox;
        private System.Windows.Forms.TextBox loginBox, passwordBox, logBox;
        private System.Windows.Forms.Button startButton, stopButton, saveButton, addUserButton;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.labelRequests = new System.Windows.Forms.Label(); this.labelConnections = new System.Windows.Forms.Label();
            this.labelLogin = new System.Windows.Forms.Label(); this.labelPassword = new System.Windows.Forms.Label(); this.labelStatus = new System.Windows.Forms.Label();
            this.requestsBox = new System.Windows.Forms.NumericUpDown(); this.connectionsBox = new System.Windows.Forms.NumericUpDown();
            this.loginBox = new System.Windows.Forms.TextBox(); this.passwordBox = new System.Windows.Forms.TextBox(); this.logBox = new System.Windows.Forms.TextBox();
            this.startButton = new System.Windows.Forms.Button(); this.stopButton = new System.Windows.Forms.Button(); this.saveButton = new System.Windows.Forms.Button(); this.addUserButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.requestsBox)).BeginInit(); ((System.ComponentModel.ISupportInitialize)(this.connectionsBox)).BeginInit(); this.SuspendLayout();
            this.labelRequests.AutoSize = true; this.labelRequests.Location = new System.Drawing.Point(15, 18); this.labelRequests.Text = "Запросов за подключение:";
            this.requestsBox.Location = new System.Drawing.Point(180, 15); this.requestsBox.Minimum = 1; this.requestsBox.Maximum = 1000; this.requestsBox.Value = 5;
            this.labelConnections.AutoSize = true; this.labelConnections.Location = new System.Drawing.Point(330, 18); this.labelConnections.Text = "Подключений одновременно:";
            this.connectionsBox.Location = new System.Drawing.Point(510, 15); this.connectionsBox.Minimum = 1; this.connectionsBox.Maximum = 1000; this.connectionsBox.Value = 10;
            this.saveButton.Location = new System.Drawing.Point(650, 13); this.saveButton.Size = new System.Drawing.Size(110, 28); this.saveButton.Text = "Применить"; this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            this.startButton.Location = new System.Drawing.Point(15, 55); this.startButton.Size = new System.Drawing.Size(110, 30); this.startButton.Text = "Запустить"; this.startButton.Click += new System.EventHandler(this.startButton_Click);
            this.stopButton.Location = new System.Drawing.Point(135, 55); this.stopButton.Size = new System.Drawing.Size(110, 30); this.stopButton.Text = "Остановить"; this.stopButton.Enabled = false; this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            this.labelStatus.AutoSize = true; this.labelStatus.Location = new System.Drawing.Point(270, 62); this.labelStatus.Text = "Сервер остановлен";
            this.labelLogin.AutoSize = true; this.labelLogin.Location = new System.Drawing.Point(15, 105); this.labelLogin.Text = "Новый логин:";
            this.loginBox.Location = new System.Drawing.Point(100, 102); this.loginBox.Size = new System.Drawing.Size(140, 23);
            this.labelPassword.AutoSize = true; this.labelPassword.Location = new System.Drawing.Point(260, 105); this.labelPassword.Text = "Пароль:";
            this.passwordBox.Location = new System.Drawing.Point(320, 102); this.passwordBox.Size = new System.Drawing.Size(140, 23); this.passwordBox.UseSystemPasswordChar = true;
            this.addUserButton.Location = new System.Drawing.Point(475, 99); this.addUserButton.Size = new System.Drawing.Size(130, 29); this.addUserButton.Text = "Добавить пользователя"; this.addUserButton.Click += new System.EventHandler(this.addUserButton_Click);
            this.logBox.Location = new System.Drawing.Point(15, 145); this.logBox.Multiline = true; this.logBox.ReadOnly = true; this.logBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical; this.logBox.Size = new System.Drawing.Size(745, 330);
            this.ClientSize = new System.Drawing.Size(780, 495); this.Controls.AddRange(new System.Windows.Forms.Control[] { labelRequests, requestsBox, labelConnections, connectionsBox, saveButton, startButton, stopButton, labelStatus, labelLogin, loginBox, labelPassword, passwordBox, addUserButton, logBox });
            this.Text = "Сервер курса валют"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.requestsBox)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.connectionsBox)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
