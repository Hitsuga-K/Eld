using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace SearchApp
{
    public partial class Form1 : Form
    {
        private SearchService search = new SearchService();

        public Form1()
        {
            InitializeComponent();
            textResultsBox.Text = "Введите запрос и выберите одну или обе поисковые системы.";
        }

        private void textSearchButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textQueryBox.Text))
            {
                MessageBox.Show("Введите текст для поиска.");
                return;
            }
            if (!braveTextCheck.Checked && !googleTextCheck.Checked)
            {
                MessageBox.Show("Выберите хотя бы одну поисковую систему.");
                return;
            }

            textSearchButton.Enabled = false;
            textResultsBox.Text = "Ищу...";
            try
            {
                textResultsBox.Text = search.SearchText(textQueryBox.Text.Trim(), braveTextCheck.Checked,
                    braveKeyBox.Text.Trim(), googleTextCheck.Checked, googleKeyBox.Text.Trim());
            }
            catch (Exception error) { textResultsBox.Text = "Ошибка поиска: " + error.Message; }
            finally { textSearchButton.Enabled = true; }
        }

        private void imageSearchButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(imageQueryBox.Text))
            {
                MessageBox.Show("Введите текст для поиска изображений.");
                return;
            }
            if (!braveImagesCheck.Checked && !googleImagesCheck.Checked)
            {
                MessageBox.Show("Выберите хотя бы одну поисковую систему.");
                return;
            }

            imageSearchButton.Enabled = false;
            ClearImages();
            AddInfo("Ищу изображения...");
            try
            {
                var results = search.SearchImages(imageQueryBox.Text.Trim(), braveImagesCheck.Checked,
                    braveKeyBox.Text.Trim(), googleImagesCheck.Checked, googleKeyBox.Text.Trim());
                ClearImages();
                if (results.Count == 0) AddInfo("Поисковики не вернули изображения.");
                foreach (SearchImage result in results) AddImageCard(result);
            }
            catch (Exception error)
            {
                ClearImages();
                AddInfo("Ошибка поиска: " + error.Message);
            }
            finally { imageSearchButton.Enabled = true; }
        }

        private void ClearImages()
        {
            while (imagesPanel.Controls.Count > 0)
            {
                Control control = imagesPanel.Controls[0];
                imagesPanel.Controls.RemoveAt(0);
                control.Dispose();
            }
        }

        private void AddImageCard(SearchImage result)
        {
            if (string.IsNullOrWhiteSpace(result.ThumbnailUrl))
            {
                AddInfo("[" + result.Provider + "] " + result.Title);
                return;
            }

            Panel card = new Panel();
            card.Width = 195; card.Height = 205; card.BorderStyle = BorderStyle.FixedSingle;

            PictureBox picture = new PictureBox();
            picture.SetBounds(5, 5, 183, 145);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.BackColor = Color.Gainsboro;
            picture.Cursor = Cursors.Hand;
            picture.Tag = result.PageUrl;
            picture.Click += OpenResultPage;
            picture.LoadAsync(result.ThumbnailUrl);

            Label title = new Label();
            title.SetBounds(5, 153, 183, 45);
            title.Text = "[" + result.Provider + "] " + result.Title;
            title.AutoEllipsis = true;
            title.Cursor = Cursors.Hand;
            title.Tag = result.PageUrl;
            title.Click += OpenResultPage;

            card.Controls.Add(picture);
            card.Controls.Add(title);
            imagesPanel.Controls.Add(card);
        }

        private void AddInfo(string text)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.Margin = new Padding(8);
            label.Text = text;
            imagesPanel.Controls.Add(label);
        }

        private void OpenResultPage(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control == null || control.Tag == null) return;
            string url = Convert.ToString(control.Tag);
            if (url == "") return;
            try { Process.Start(url); }
            catch (Exception error) { MessageBox.Show("Не удалось открыть ссылку: " + error.Message); }
        }
    }
}
