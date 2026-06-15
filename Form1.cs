using System.IO;
using System.Xml.Serialization;
using System.Windows.Forms;

namespace rule34Winforms
{
    public partial class Form1 : Form
    {
        private TextBox SearchQ;
        private Button SearchBut;
        private PictureBox pictureBox1;
        private Button LeafLeft;
        private Button LeafRight;

        
        private string rule34Url;

        private posts posts;
        private int selectPostId = 0;
        //private int maxPostid = posts.count;

        private postsPost SelectPost;

        private int limit = 1000;

        public Form1()
        {
            try
            {
                InitializeComponent();

                string? api_key = Environment.GetEnvironmentVariable("API_KEY");
                string? user_id = Environment.GetEnvironmentVariable("USER_ID");

                // Проверим, прочитались ли переменные
                if (string.IsNullOrEmpty(api_key) || string.IsNullOrEmpty(user_id))
                {
                    MessageBox.Show("Внимание: API_KEY или USER_ID не найдены в .env или переменных среды!", "Ошибка конфигурации");
                }

                rule34Url = $"https://api.rule34.xxx/index.php?&api_key={api_key}&user_id={user_id}&page=dapi&s=post&q=index";
            }
            catch (Exception ex)
            {
                // Если внутри конструктора что-то упадет, мы увидим окно с ошибкой
                MessageBox.Show($"Ошибка при запуске формы: {ex.Message}");
            }
        }
        public posts DeserializePosts(string xmlData)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(posts));
                using (StringReader reader = new StringReader(xmlData))
                {
                    return (posts)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {
                // Если XML не подошел под класс, покажем ошибку
                MessageBox.Show("Ошибка чтения данных: " + ex.Message);
                return null;
            }
        }

        private async Task<posts> ParsePosts(string tags)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Скачиваем XML по ссылке + теги
                    string xmlContent = await client.GetStringAsync(rule34Url + $"&tags={tags}");

                    //MessageBox.Show(xmlContent.Substring(0, Math.Min(xmlContent.Length, 2000)));
                    //MessageBox.Show(xmlContent);
                    //Console.WriteLine(xmlContent);

                    // Передаем текст в десериализатор
                    return DeserializePosts(xmlContent);
                }
            }
            catch (Exception ex)
            {
                // Если нет интернета или упал сайт, выведется это окно
                MessageBox.Show("Не удалось загрузить посты: " + ex.Message);
                return null;
            }
        }

        private async void SearchBut_Click(object sender, EventArgs e)
        {
            SearchBut.Enabled = false;
            if (string.IsNullOrEmpty(SearchQ.Text))
            {
                MessageBox.Show("Вы не ввели тэги!", "Внимание");
                SearchBut.Enabled = true;
                return;
            }

            posts = await ParsePosts(SearchQ.Text);
            SearchBut.Enabled = true;

            if (posts is null || posts.count == 0)
            {
                MessageBox.Show("По этому тэгу ничего не найдено", "Внимание");
                SearchBut.Enabled = true;
                return;
            }

            numericUpDown1.Maximum = limit;// posts.count-1;

            await UpdatePicture();

            pictureBox1.Visible = true;
            LeafLeft.Visible = true;
            LeafRight.Visible = true;
        }

        private async Task UpdatePicture()
        {
            numericUpDown1.Value = selectPostId;
            SelectPost = posts.post[selectPostId];
            pictureBox1.LoadAsync(SelectPost.sample_url);

        }

        private async void LeafLeft_Click(object sender, EventArgs e)
        {
            if (selectPostId <= 0)
            {
                LeafLeft.Enabled = false;
                return;
            }
            else
            {
                LeafRight.Enabled = true;
                selectPostId -= 1;
                await UpdatePicture();
            }
        }

        private async void LeafRight_Click(object sender, EventArgs e)
        {
            if (selectPostId >= limit)// posts.count-1
            {
                LeafRight.Enabled = false;
                return;
            }
            else
            {
                LeafLeft.Enabled = true;
                selectPostId += 1;
                await UpdatePicture();
            }
        }

        private async void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            selectPostId = Convert.ToInt32(numericUpDown1.Value);
            await UpdatePicture();
        }

        private void InitializeComponent()
        {
            SearchQ = new TextBox();
            SearchBut = new Button();
            pictureBox1 = new PictureBox();
            LeafLeft = new Button();
            LeafRight = new Button();
            numericUpDown1 = new NumericUpDown();
            this.label1 = new Label();
            this.numericUpDown2 = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // SearchQ
            // 
            SearchQ.Location = new Point(21, 12);
            SearchQ.Name = "SearchQ";
            SearchQ.PlaceholderText = "Введите тэги через пробел";
            SearchQ.Size = new Size(365, 23);
            SearchQ.TabIndex = 0;
            // 
            // SearchBut
            // 
            SearchBut.Location = new Point(392, 12);
            SearchBut.Name = "SearchBut";
            SearchBut.Size = new Size(405, 23);
            SearchBut.TabIndex = 1;
            SearchBut.Text = "Поиск";
            SearchBut.UseVisualStyleBackColor = true;
            SearchBut.Click += SearchBut_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(93, 87);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(614, 397);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // LeafLeft
            // 
            LeafLeft.Location = new Point(21, 251);
            LeafLeft.Name = "LeafLeft";
            LeafLeft.Size = new Size(75, 62);
            LeafLeft.TabIndex = 3;
            LeafLeft.Text = "<";
            LeafLeft.UseVisualStyleBackColor = true;
            LeafLeft.Visible = false;
            LeafLeft.Click += LeafLeft_Click;
            // 
            // LeafRight
            // 
            LeafRight.Location = new Point(713, 251);
            LeafRight.Name = "LeafRight";
            LeafRight.Size = new Size(75, 62);
            LeafRight.TabIndex = 4;
            LeafRight.Text = ">";
            LeafRight.UseVisualStyleBackColor = true;
            LeafRight.Visible = false;
            LeafRight.Click += LeafRight_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(713, 87);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(75, 23);
            numericUpDown1.TabIndex = 5;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new Point(803, 15);
            this.label1.Name = "label1";
            this.label1.Size = new Size(49, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "Лимит: ";
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new Point(858, 12);
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new Size(64, 23);
            this.numericUpDown2.TabIndex = 7;
            this.numericUpDown1.Value = limit;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1292, 675);
            Controls.Add(this.numericUpDown2);
            Controls.Add(this.label1);
            Controls.Add(numericUpDown1);
            Controls.Add(LeafRight);
            Controls.Add(LeafLeft);
            Controls.Add(pictureBox1);
            Controls.Add(SearchBut);
            Controls.Add(SearchQ);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
