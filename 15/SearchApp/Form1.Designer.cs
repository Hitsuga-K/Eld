namespace SearchApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label braveKeyLabel, googleKeyLabel;
        private System.Windows.Forms.TextBox braveKeyBox, googleKeyBox;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage textPage, imagesPage;
        private System.Windows.Forms.Label textQueryLabel, imageQueryLabel;
        private System.Windows.Forms.TextBox textQueryBox, imageQueryBox, textResultsBox;
        private System.Windows.Forms.CheckBox braveTextCheck, googleTextCheck, braveImagesCheck, googleImagesCheck;
        private System.Windows.Forms.Button textSearchButton, imageSearchButton;
        private System.Windows.Forms.FlowLayoutPanel imagesPanel;

        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.braveKeyLabel = new System.Windows.Forms.Label(); this.googleKeyLabel = new System.Windows.Forms.Label();
            this.braveKeyBox = new System.Windows.Forms.TextBox(); this.googleKeyBox = new System.Windows.Forms.TextBox();
            this.tabs = new System.Windows.Forms.TabControl(); this.textPage = new System.Windows.Forms.TabPage(); this.imagesPage = new System.Windows.Forms.TabPage();
            this.textQueryLabel = new System.Windows.Forms.Label(); this.imageQueryLabel = new System.Windows.Forms.Label();
            this.textQueryBox = new System.Windows.Forms.TextBox(); this.imageQueryBox = new System.Windows.Forms.TextBox(); this.textResultsBox = new System.Windows.Forms.TextBox();
            this.braveTextCheck = new System.Windows.Forms.CheckBox(); this.googleTextCheck = new System.Windows.Forms.CheckBox(); this.braveImagesCheck = new System.Windows.Forms.CheckBox(); this.googleImagesCheck = new System.Windows.Forms.CheckBox();
            this.textSearchButton = new System.Windows.Forms.Button(); this.imageSearchButton = new System.Windows.Forms.Button(); this.imagesPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout(); this.tabs.SuspendLayout(); this.textPage.SuspendLayout(); this.imagesPage.SuspendLayout();
            // API keys
            this.braveKeyLabel.AutoSize = true; this.braveKeyLabel.Location = new System.Drawing.Point(15, 17); this.braveKeyLabel.Text = "Brave API key:";
            this.braveKeyBox.Location = new System.Drawing.Point(110, 14); this.braveKeyBox.Size = new System.Drawing.Size(330, 23);
            this.googleKeyLabel.AutoSize = true; this.googleKeyLabel.Location = new System.Drawing.Point(465, 17); this.googleKeyLabel.Text = "SerpApi key (для Google):";
            this.googleKeyBox.Location = new System.Drawing.Point(625, 14); this.googleKeyBox.Size = new System.Drawing.Size(420, 23);
            // Text search page
            this.textQueryLabel.AutoSize = true; this.textQueryLabel.Location = new System.Drawing.Point(15, 20); this.textQueryLabel.Text = "Что искать:";
            this.textQueryBox.Location = new System.Drawing.Point(95, 17); this.textQueryBox.Size = new System.Drawing.Size(540, 23);
            this.braveTextCheck.AutoSize = true; this.braveTextCheck.Location = new System.Drawing.Point(650, 19); this.braveTextCheck.Text = "Brave"; this.braveTextCheck.Checked = true;
            this.googleTextCheck.AutoSize = true; this.googleTextCheck.Location = new System.Drawing.Point(720, 19); this.googleTextCheck.Text = "Google"; this.googleTextCheck.Checked = true;
            this.textSearchButton.Location = new System.Drawing.Point(805, 14); this.textSearchButton.Size = new System.Drawing.Size(130, 30); this.textSearchButton.Text = "Искать текст"; this.textSearchButton.Click += new System.EventHandler(this.textSearchButton_Click);
            this.textResultsBox.Location = new System.Drawing.Point(15, 58); this.textResultsBox.Size = new System.Drawing.Size(1010, 575); this.textResultsBox.Multiline = true; this.textResultsBox.ReadOnly = true; this.textResultsBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textPage.Controls.AddRange(new System.Windows.Forms.Control[] { textQueryLabel, textQueryBox, braveTextCheck, googleTextCheck, textSearchButton, textResultsBox });
            // Image search page
            this.imageQueryLabel.AutoSize = true; this.imageQueryLabel.Location = new System.Drawing.Point(15, 20); this.imageQueryLabel.Text = "Какие картинки:";
            this.imageQueryBox.Location = new System.Drawing.Point(115, 17); this.imageQueryBox.Size = new System.Drawing.Size(520, 23);
            this.braveImagesCheck.AutoSize = true; this.braveImagesCheck.Location = new System.Drawing.Point(650, 19); this.braveImagesCheck.Text = "Brave"; this.braveImagesCheck.Checked = true;
            this.googleImagesCheck.AutoSize = true; this.googleImagesCheck.Location = new System.Drawing.Point(720, 19); this.googleImagesCheck.Text = "Google"; this.googleImagesCheck.Checked = true;
            this.imageSearchButton.Location = new System.Drawing.Point(805, 14); this.imageSearchButton.Size = new System.Drawing.Size(130, 30); this.imageSearchButton.Text = "Искать картинки"; this.imageSearchButton.Click += new System.EventHandler(this.imageSearchButton_Click);
            this.imagesPanel.Location = new System.Drawing.Point(15, 58); this.imagesPanel.Size = new System.Drawing.Size(1010, 575); this.imagesPanel.AutoScroll = true; this.imagesPanel.WrapContents = true;
            this.imagesPage.Controls.AddRange(new System.Windows.Forms.Control[] { imageQueryLabel, imageQueryBox, braveImagesCheck, googleImagesCheck, imageSearchButton, imagesPanel });
            // Form
            this.tabs.Controls.Add(this.textPage); this.tabs.Controls.Add(this.imagesPage); this.tabs.Location = new System.Drawing.Point(12, 48); this.tabs.Size = new System.Drawing.Size(1050, 670);
            this.textPage.Text = "Текстовый поиск"; this.imagesPage.Text = "Поиск изображений";
            this.ClientSize = new System.Drawing.Size(1075, 730); this.Controls.Add(this.braveKeyLabel); this.Controls.Add(this.braveKeyBox); this.Controls.Add(this.googleKeyLabel); this.Controls.Add(this.googleKeyBox); this.Controls.Add(this.tabs);
            this.Text = "Поиск в интернете"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.tabs.ResumeLayout(false); this.textPage.ResumeLayout(false); this.textPage.PerformLayout(); this.imagesPage.ResumeLayout(false); this.imagesPage.PerformLayout(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
