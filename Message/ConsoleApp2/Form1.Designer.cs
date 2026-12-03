namespace ConsoleApp2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelAddress;
        private System.Windows.Forms.Label labelLogin;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label labelRoom;
        private System.Windows.Forms.Label labelPrivate;
        private System.Windows.Forms.Label labelAdmin;
        private System.Windows.Forms.TextBox addressBox;
        private System.Windows.Forms.TextBox loginBox;
        private System.Windows.Forms.TextBox passwordBox;
        private System.Windows.Forms.TextBox chatBox;
        private System.Windows.Forms.TextBox messageBox;
        private System.Windows.Forms.TextBox roomBox;
        private System.Windows.Forms.TextBox privateBox;
        private System.Windows.Forms.TextBox adminUserBox;
        private System.Windows.Forms.TextBox minutesBox;
        private System.Windows.Forms.TextBox wordBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Button roomButton;
        private System.Windows.Forms.Button privateButton;
        private System.Windows.Forms.Button banButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button wordButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelAddress = new System.Windows.Forms.Label();
            this.labelLogin = new System.Windows.Forms.Label();
            this.labelPassword = new System.Windows.Forms.Label();
            this.labelRoom = new System.Windows.Forms.Label();
            this.labelPrivate = new System.Windows.Forms.Label();
            this.labelAdmin = new System.Windows.Forms.Label();
            this.addressBox = new System.Windows.Forms.TextBox();
            this.loginBox = new System.Windows.Forms.TextBox();
            this.passwordBox = new System.Windows.Forms.TextBox();
            this.chatBox = new System.Windows.Forms.TextBox();
            this.messageBox = new System.Windows.Forms.TextBox();
            this.roomBox = new System.Windows.Forms.TextBox();
            this.privateBox = new System.Windows.Forms.TextBox();
            this.adminUserBox = new System.Windows.Forms.TextBox();
            this.minutesBox = new System.Windows.Forms.TextBox();
            this.wordBox = new System.Windows.Forms.TextBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.registerButton = new System.Windows.Forms.Button();
            this.loginButton = new System.Windows.Forms.Button();
            this.sendButton = new System.Windows.Forms.Button();
            this.roomButton = new System.Windows.Forms.Button();
            this.privateButton = new System.Windows.Forms.Button();
            this.banButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.wordButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labels
            // 
            this.labelAddress.AutoSize = true; this.labelAddress.Location = new System.Drawing.Point(15, 20); this.labelAddress.Text = "Адрес";
            this.labelLogin.AutoSize = true; this.labelLogin.Location = new System.Drawing.Point(245, 20); this.labelLogin.Text = "Логин";
            this.labelPassword.AutoSize = true; this.labelPassword.Location = new System.Drawing.Point(445, 20); this.labelPassword.Text = "Пароль";
            this.labelRoom.AutoSize = true; this.labelRoom.Location = new System.Drawing.Point(15, 475); this.labelRoom.Text = "Комната";
            this.labelPrivate.AutoSize = true; this.labelPrivate.Location = new System.Drawing.Point(395, 475); this.labelPrivate.Text = "Личное сообщение: кому";
            this.labelAdmin.AutoSize = true; this.labelAdmin.Location = new System.Drawing.Point(15, 520); this.labelAdmin.Text = "Администратор";
            // 
            // text boxes
            // 
            this.addressBox.Location = new System.Drawing.Point(75, 17); this.addressBox.Size = new System.Drawing.Size(150, 23); this.addressBox.Text = "127.0.0.1";
            this.loginBox.Location = new System.Drawing.Point(300, 17); this.loginBox.Size = new System.Drawing.Size(130, 23);
            this.passwordBox.Location = new System.Drawing.Point(505, 17); this.passwordBox.Size = new System.Drawing.Size(130, 23); this.passwordBox.UseSystemPasswordChar = true;
            this.chatBox.Location = new System.Drawing.Point(15, 55); this.chatBox.Multiline = true; this.chatBox.ReadOnly = true; this.chatBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical; this.chatBox.Size = new System.Drawing.Size(805, 355);
            this.messageBox.Location = new System.Drawing.Point(15, 425); this.messageBox.Size = new System.Drawing.Size(575, 23);
            this.roomBox.Location = new System.Drawing.Point(85, 470); this.roomBox.Size = new System.Drawing.Size(155, 23); this.roomBox.Text = "Общий";
            this.privateBox.Location = new System.Drawing.Point(560, 470); this.privateBox.Size = new System.Drawing.Size(120, 23);
            this.adminUserBox.Location = new System.Drawing.Point(120, 515); this.adminUserBox.Size = new System.Drawing.Size(120, 23);
            this.minutesBox.Location = new System.Drawing.Point(245, 515); this.minutesBox.Size = new System.Drawing.Size(60, 23); this.minutesBox.Text = "10";
            this.wordBox.Location = new System.Drawing.Point(505, 515); this.wordBox.Size = new System.Drawing.Size(120, 23);
            // 
            // buttons
            // 
            this.registerButton.Location = new System.Drawing.Point(650, 15); this.registerButton.Size = new System.Drawing.Size(90, 28); this.registerButton.Text = "Регистрация"; this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
            this.loginButton.Location = new System.Drawing.Point(745, 15); this.loginButton.Size = new System.Drawing.Size(75, 28); this.loginButton.Text = "Войти"; this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            this.sendButton.Location = new System.Drawing.Point(600, 422); this.sendButton.Size = new System.Drawing.Size(115, 30); this.sendButton.Text = "В общий чат"; this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            this.roomButton.Location = new System.Drawing.Point(250, 466); this.roomButton.Size = new System.Drawing.Size(130, 30); this.roomButton.Text = "Войти в комнату"; this.roomButton.Click += new System.EventHandler(this.roomButton_Click);
            this.privateButton.Location = new System.Drawing.Point(690, 466); this.privateButton.Size = new System.Drawing.Size(75, 30); this.privateButton.Text = "Лично"; this.privateButton.Click += new System.EventHandler(this.privateButton_Click);
            this.banButton.Location = new System.Drawing.Point(310, 512); this.banButton.Size = new System.Drawing.Size(100, 30); this.banButton.Text = "Бан (мин.)"; this.banButton.Click += new System.EventHandler(this.banButton_Click);
            this.deleteButton.Location = new System.Drawing.Point(415, 512); this.deleteButton.Size = new System.Drawing.Size(80, 30); this.deleteButton.Text = "Удалить"; this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            this.wordButton.Location = new System.Drawing.Point(630, 512); this.wordButton.Size = new System.Drawing.Size(130, 30); this.wordButton.Text = "Запретить слово"; this.wordButton.Click += new System.EventHandler(this.wordButton_Click);
            this.statusLabel.AutoSize = true; this.statusLabel.Location = new System.Drawing.Point(15, 555); this.statusLabel.Text = "Введите данные и войдите в чат.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 590);
            this.Controls.Add(this.labelAddress); this.Controls.Add(this.labelLogin); this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.labelRoom); this.Controls.Add(this.labelPrivate); this.Controls.Add(this.labelAdmin);
            this.Controls.Add(this.addressBox); this.Controls.Add(this.loginBox); this.Controls.Add(this.passwordBox); this.Controls.Add(this.chatBox);
            this.Controls.Add(this.messageBox); this.Controls.Add(this.roomBox); this.Controls.Add(this.privateBox); this.Controls.Add(this.adminUserBox);
            this.Controls.Add(this.minutesBox); this.Controls.Add(this.wordBox); this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.registerButton); this.Controls.Add(this.loginButton); this.Controls.Add(this.sendButton); this.Controls.Add(this.roomButton);
            this.Controls.Add(this.privateButton); this.Controls.Add(this.banButton); this.Controls.Add(this.deleteButton); this.Controls.Add(this.wordButton);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Чат";
            this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
