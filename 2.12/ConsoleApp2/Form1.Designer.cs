namespace ConsoleApp2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelAddress, labelPort, labelLogin, labelPassword, labelFrom, labelTo, labelStatus;
        private System.Windows.Forms.TextBox addressBox, loginBox, passwordBox, resultBox;
        private System.Windows.Forms.NumericUpDown portBox;
        private System.Windows.Forms.ComboBox fromBox, toBox;
        private System.Windows.Forms.Button connectButton, disconnectButton, rateButton;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.labelAddress = new System.Windows.Forms.Label(); this.labelPort = new System.Windows.Forms.Label(); this.labelLogin = new System.Windows.Forms.Label(); this.labelPassword = new System.Windows.Forms.Label(); this.labelFrom = new System.Windows.Forms.Label(); this.labelTo = new System.Windows.Forms.Label(); this.labelStatus = new System.Windows.Forms.Label();
            this.addressBox = new System.Windows.Forms.TextBox(); this.loginBox = new System.Windows.Forms.TextBox(); this.passwordBox = new System.Windows.Forms.TextBox(); this.resultBox = new System.Windows.Forms.TextBox();
            this.portBox = new System.Windows.Forms.NumericUpDown(); this.fromBox = new System.Windows.Forms.ComboBox(); this.toBox = new System.Windows.Forms.ComboBox();
            this.connectButton = new System.Windows.Forms.Button(); this.disconnectButton = new System.Windows.Forms.Button(); this.rateButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.portBox)).BeginInit(); this.SuspendLayout();
            this.labelAddress.AutoSize = true; this.labelAddress.Location = new System.Drawing.Point(15, 20); this.labelAddress.Text = "IP-адрес";
            this.addressBox.Location = new System.Drawing.Point(85, 17); this.addressBox.Size = new System.Drawing.Size(145, 23); this.addressBox.Text = "127.0.0.1";
            this.labelPort.AutoSize = true; this.labelPort.Location = new System.Drawing.Point(245, 20); this.labelPort.Text = "Порт";
            this.portBox.Location = new System.Drawing.Point(285, 17); this.portBox.Maximum = 65535; this.portBox.Minimum = 1; this.portBox.Value = 5000;
            this.labelLogin.AutoSize = true; this.labelLogin.Location = new System.Drawing.Point(15, 60); this.labelLogin.Text = "Логин";
            this.loginBox.Location = new System.Drawing.Point(85, 57); this.loginBox.Size = new System.Drawing.Size(145, 23);
            this.labelPassword.AutoSize = true; this.labelPassword.Location = new System.Drawing.Point(245, 60); this.labelPassword.Text = "Пароль";
            this.passwordBox.Location = new System.Drawing.Point(305, 57); this.passwordBox.Size = new System.Drawing.Size(145, 23); this.passwordBox.UseSystemPasswordChar = true;
            this.connectButton.Location = new System.Drawing.Point(15, 100); this.connectButton.Size = new System.Drawing.Size(120, 32); this.connectButton.Text = "Подключиться"; this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            this.disconnectButton.Location = new System.Drawing.Point(145, 100); this.disconnectButton.Size = new System.Drawing.Size(120, 32); this.disconnectButton.Text = "Отключиться"; this.disconnectButton.Enabled = false; this.disconnectButton.Click += new System.EventHandler(this.disconnectButton_Click);
            this.labelStatus.AutoSize = true; this.labelStatus.Location = new System.Drawing.Point(285, 108); this.labelStatus.Text = "Не подключено";
            this.labelFrom.AutoSize = true; this.labelFrom.Location = new System.Drawing.Point(15, 160); this.labelFrom.Text = "Из валюты";
            this.fromBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.fromBox.Items.AddRange(new object[] { "USD", "EUR", "RUB" }); this.fromBox.SelectedIndex = 0; this.fromBox.Location = new System.Drawing.Point(100, 157); this.fromBox.Size = new System.Drawing.Size(100, 23);
            this.labelTo.AutoSize = true; this.labelTo.Location = new System.Drawing.Point(220, 160); this.labelTo.Text = "В валюту";
            this.toBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.toBox.Items.AddRange(new object[] { "USD", "EUR", "RUB" }); this.toBox.SelectedIndex = 1; this.toBox.Location = new System.Drawing.Point(290, 157); this.toBox.Size = new System.Drawing.Size(100, 23);
            this.rateButton.Location = new System.Drawing.Point(410, 153); this.rateButton.Size = new System.Drawing.Size(120, 32); this.rateButton.Text = "Получить курс"; this.rateButton.Enabled = false; this.rateButton.Click += new System.EventHandler(this.rateButton_Click);
            this.resultBox.Location = new System.Drawing.Point(15, 205); this.resultBox.Multiline = true; this.resultBox.ReadOnly = true; this.resultBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical; this.resultBox.Size = new System.Drawing.Size(515, 220);
            this.ClientSize = new System.Drawing.Size(550, 445); this.Controls.AddRange(new System.Windows.Forms.Control[] { labelAddress, addressBox, labelPort, portBox, labelLogin, loginBox, labelPassword, passwordBox, connectButton, disconnectButton, labelStatus, labelFrom, fromBox, labelTo, toBox, rateButton, resultBox });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Клиент курса валют";
            ((System.ComponentModel.ISupportInitialize)(this.portBox)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
