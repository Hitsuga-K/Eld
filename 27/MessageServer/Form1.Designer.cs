namespace MessageServer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelPort, statusLabel;
        private System.Windows.Forms.NumericUpDown portBox;
        private System.Windows.Forms.TextBox logBox, messageBox;
        private System.Windows.Forms.Button startButton, stopButton, sendButton;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.labelPort = new System.Windows.Forms.Label(); this.statusLabel = new System.Windows.Forms.Label(); this.portBox = new System.Windows.Forms.NumericUpDown(); this.logBox = new System.Windows.Forms.TextBox(); this.messageBox = new System.Windows.Forms.TextBox(); this.startButton = new System.Windows.Forms.Button(); this.stopButton = new System.Windows.Forms.Button(); this.sendButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.portBox)).BeginInit(); this.SuspendLayout();
            this.labelPort.AutoSize = true; this.labelPort.Location = new System.Drawing.Point(15, 20); this.labelPort.Text = "Порт";
            this.portBox.Location = new System.Drawing.Point(60, 17); this.portBox.Minimum = 1; this.portBox.Maximum = 65535; this.portBox.Value = 5001;
            this.startButton.Location = new System.Drawing.Point(155, 14); this.startButton.Size = new System.Drawing.Size(110, 30); this.startButton.Text = "Запустить"; this.startButton.Click += new System.EventHandler(this.startButton_Click);
            this.stopButton.Location = new System.Drawing.Point(275, 14); this.stopButton.Size = new System.Drawing.Size(110, 30); this.stopButton.Text = "Остановить"; this.stopButton.Enabled = false; this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            this.statusLabel.AutoSize = true; this.statusLabel.Location = new System.Drawing.Point(405, 22); this.statusLabel.Text = "Сервер остановлен";
            this.logBox.Location = new System.Drawing.Point(15, 60); this.logBox.Size = new System.Drawing.Size(650, 330); this.logBox.Multiline = true; this.logBox.ReadOnly = true; this.logBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.messageBox.Location = new System.Drawing.Point(15, 410); this.messageBox.Size = new System.Drawing.Size(520, 25);
            this.sendButton.Location = new System.Drawing.Point(545, 407); this.sendButton.Size = new System.Drawing.Size(120, 30); this.sendButton.Text = "Отправить"; this.sendButton.Enabled = false; this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            this.ClientSize = new System.Drawing.Size(685, 460); this.Controls.AddRange(new System.Windows.Forms.Control[] { labelPort, portBox, startButton, stopButton, statusLabel, logBox, messageBox, sendButton });
            this.Text = "Сервер обмена сообщениями"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.portBox)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
