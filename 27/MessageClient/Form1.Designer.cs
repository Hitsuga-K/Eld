namespace MessageClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelAddress, labelPort, labelMode, statusLabel;
        private System.Windows.Forms.TextBox addressBox, logBox, messageBox;
        private System.Windows.Forms.NumericUpDown portBox;
        private System.Windows.Forms.ComboBox modeBox;
        private System.Windows.Forms.Button connectButton, disconnectButton, sendButton;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.labelAddress = new System.Windows.Forms.Label(); this.labelPort = new System.Windows.Forms.Label(); this.labelMode = new System.Windows.Forms.Label(); this.statusLabel = new System.Windows.Forms.Label();
            this.addressBox = new System.Windows.Forms.TextBox(); this.logBox = new System.Windows.Forms.TextBox(); this.messageBox = new System.Windows.Forms.TextBox();
            this.portBox = new System.Windows.Forms.NumericUpDown(); this.modeBox = new System.Windows.Forms.ComboBox(); this.connectButton = new System.Windows.Forms.Button(); this.disconnectButton = new System.Windows.Forms.Button(); this.sendButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.portBox)).BeginInit(); this.SuspendLayout();
            this.labelAddress.AutoSize = true; this.labelAddress.Location = new System.Drawing.Point(15, 20); this.labelAddress.Text = "IP-адрес";
            this.addressBox.Location = new System.Drawing.Point(85, 17); this.addressBox.Size = new System.Drawing.Size(130, 23); this.addressBox.Text = "127.0.0.1";
            this.labelPort.AutoSize = true; this.labelPort.Location = new System.Drawing.Point(230, 20); this.labelPort.Text = "Порт";
            this.portBox.Location = new System.Drawing.Point(270, 17); this.portBox.Minimum = 1; this.portBox.Maximum = 65535; this.portBox.Value = 5001;
            this.labelMode.AutoSize = true; this.labelMode.Location = new System.Drawing.Point(365, 20); this.labelMode.Text = "Режим";
            this.modeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.modeBox.Items.AddRange(new object[] { "Человек — человек", "Человек — компьютер", "Компьютер — человек", "Компьютер — компьютер" }); this.modeBox.SelectedIndex = 0; this.modeBox.Location = new System.Drawing.Point(415, 17); this.modeBox.Size = new System.Drawing.Size(210, 23);
            this.connectButton.Location = new System.Drawing.Point(15, 55); this.connectButton.Size = new System.Drawing.Size(120, 30); this.connectButton.Text = "Подключиться"; this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            this.disconnectButton.Location = new System.Drawing.Point(145, 55); this.disconnectButton.Size = new System.Drawing.Size(120, 30); this.disconnectButton.Text = "Отключиться"; this.disconnectButton.Enabled = false; this.disconnectButton.Click += new System.EventHandler(this.disconnectButton_Click);
            this.statusLabel.AutoSize = true; this.statusLabel.Location = new System.Drawing.Point(285, 63); this.statusLabel.Text = "Не подключено";
            this.logBox.Location = new System.Drawing.Point(15, 105); this.logBox.Size = new System.Drawing.Size(645, 315); this.logBox.Multiline = true; this.logBox.ReadOnly = true; this.logBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.messageBox.Location = new System.Drawing.Point(15, 435); this.messageBox.Size = new System.Drawing.Size(520, 25); this.messageBox.Enabled = false;
            this.sendButton.Location = new System.Drawing.Point(545, 432); this.sendButton.Size = new System.Drawing.Size(115, 30); this.sendButton.Text = "Отправить"; this.sendButton.Enabled = false; this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            this.ClientSize = new System.Drawing.Size(680, 480); this.Controls.AddRange(new System.Windows.Forms.Control[] { labelAddress, addressBox, labelPort, portBox, labelMode, modeBox, connectButton, disconnectButton, statusLabel, logBox, messageBox, sendButton });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Клиент обмена сообщениями";
            ((System.ComponentModel.ISupportInitialize)(this.portBox)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
