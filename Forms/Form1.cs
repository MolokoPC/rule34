using System.IO;
using System.Xml.Serialization;
using System.Windows.Forms;
using rule34Winforms.Models;


// в будущем переписать на json 
namespace rule34Winforms
{
    public partial class Form1 : Form
    {
        private TextBox SearchQ;
        private Button SearchBut;
        private Button button1;
        private PictureBox pictureBox1;
        private Button LeafLeft;
        private Button LeafRight;

        private HttpClient client = new HttpClient();

        private string rule34Url;

        private posts posts;
        private int selectPostId = 0;
        private int currentPage = 0;
        private string currentTags = "";
        //private int maxPostid = posts.count;

        private postsPost SelectPost;

        private int Getlimit = 1000;
        private int limit = 999;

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

        private async Task<posts> ParsePosts()
        {
            try
            {
                // Скачиваем XML по ссылке + теги
                string xmlContent = await client.GetStringAsync(rule34Url + $"&tags={currentTags}&limit={Getlimit}&pid={currentPage}");

                //MessageBox.Show(xmlContent.Substring(0, Math.Min(xmlContent.Length, 2000)));
                //MessageBox.Show(xmlContent);
                //Console.WriteLine(xmlContent);

                // Передаем текст в десериализатор
                return DeserializePosts(xmlContent);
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
            currentTags = SearchQ.Text;
            posts = await ParsePosts();


            if (posts is null || posts.count == 0)
            {
                MessageBox.Show("По этому тэгу ничего не найдено", "Внимание");
                SearchBut.Enabled = true;
                return;
            }
            SearchBut.Enabled = true;

            limit = posts.count - 1;

            numericUpDown1.Maximum = limit;// posts.count-1;


            await Update();

            LeafLeft.Enabled = true;
            LeafRight.Enabled = true;

            pictureBox1.Visible = true;
            LeafLeft.Visible = true;
            LeafRight.Visible = true;
            numericUpDown1.Visible = true;
            label1.Visible = true;
        }

        private async Task Update()
        {
            try
            {
                int page = selectPostId / 1000;

                //Console.WriteLine($"selectPostId={selectPostId}, page={page}, currentPage={currentPage}, limit={limit}, posts.count={posts?.count}");

                numericUpDown1.ValueChanged -= numericUpDown1_ValueChanged;
                numericUpDown1.Value = selectPostId;
                numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;

                if (currentPage == 0 && page == 0)
                {
                    //Console.WriteLine($"Условие: currentPage == 0 && page == 0 (первая страница)");
                    SelectPost = posts.post[selectPostId];
                }else if (currentPage != 0 && page == 0)
                {
                    currentPage = 0;
                    posts = await ParsePosts();
                    SelectPost = posts.post[selectPostId];
                }
                else if (currentPage == page)
                {
                    //Console.WriteLine($"Условие: currentPage == page (та же страница)");
                    SelectPost = posts.post[selectPostId % (page * 1000)];
                }
                else
                {
                    //Console.WriteLine($"Условие: else (новая страница, загружаем с API)");
                    currentPage = page;
                    posts = await ParsePosts();
                    SelectPost = posts.post[selectPostId % (page * 1000)];
                }

                //Console.WriteLine($"SelectPost.id={SelectPost?.id}, SelectPost.sample_url={SelectPost?.sample_url}");
                label1.Text = $"{selectPostId}/{posts.count}";
                pictureBox1.LoadAsync(SelectPost.sample_url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении картинки: {ex.Message}");
            }
        }

        private async void LeafLeft_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectPostId <= 0)
                {
                    LeafLeft.Enabled = false;
                    return;
                }

                LeafRight.Enabled = true;
                selectPostId -= 1;
                await Update();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void LeafRight_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectPostId >= limit)
                {
                    LeafRight.Enabled = false;
                    return;
                }

                LeafLeft.Enabled = true;
                selectPostId += 1;
                await Update();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"selectPostId: {selectPostId}\n" +
                $"currentPage: {currentPage}\n" +
                $"currentTags: {currentTags}\n" +
                $"limit: {limit}\n" +
                $"Getlimit: {Getlimit}\n" +
                $"posts.count: {posts?.count}\n" +
                $"posts.offset: {posts?.offset}\n" +
                $"posts.post.Length: {posts?.post?.Length}\n" +
                $"SelectPost.id: {SelectPost?.id}\n" +
                $"SelectPost.tags: {SelectPost?.tags}\n" +
                $"rule34Url: {rule34Url}"
            );
        }

        private async void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                selectPostId = Convert.ToInt32(numericUpDown1.Value);
                await Update();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void InitializeComponent()
        {
            SearchQ = new TextBox();
            SearchBut = new Button();
            pictureBox1 = new PictureBox();
            LeafLeft = new Button();
            LeafRight = new Button();
            numericUpDown1 = new NumericUpDown();
            button1 = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            this.score = new Label();
            this.tags = new Label();
            this.created_at = new Label();
            this.label5 = new Label();
            this.label6 = new Label();
            this.label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // SearchQ
            // 
            SearchQ.Location = new Point(21, 12);
            SearchQ.Name = "SearchQ";
            SearchQ.PlaceholderText = "Введите тэги через пробел";
            SearchQ.Size = new Size(325, 23);
            SearchQ.TabIndex = 0;
            // 
            // SearchBut
            // 
            SearchBut.Location = new Point(352, 12);
            SearchBut.Name = "SearchBut";
            SearchBut.Size = new Size(524, 23);
            SearchBut.TabIndex = 1;
            SearchBut.Text = "Поиск";
            SearchBut.UseVisualStyleBackColor = true;
            SearchBut.Click += SearchBut_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(352, 41);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(524, 378);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // LeafLeft
            // 
            LeafLeft.Location = new Point(352, 425);
            LeafLeft.Name = "LeafLeft";
            LeafLeft.Size = new Size(175, 62);
            LeafLeft.TabIndex = 3;
            LeafLeft.Text = "<";
            LeafLeft.UseVisualStyleBackColor = true;
            LeafLeft.Visible = false;
            LeafLeft.Click += LeafLeft_Click;
            // 
            // LeafRight
            // 
            LeafRight.Location = new Point(701, 425);
            LeafRight.Name = "LeafRight";
            LeafRight.Size = new Size(175, 62);
            LeafRight.TabIndex = 4;
            LeafRight.Text = ">";
            LeafRight.UseVisualStyleBackColor = true;
            LeafRight.Visible = false;
            LeafRight.Click += LeafRight_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(533, 425);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(162, 23);
            numericUpDown1.TabIndex = 5;
            numericUpDown1.Visible = false;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // button1
            // 
            button1.Location = new Point(1180, 464);
            button1.Name = "button1";
            button1.Size = new Size(100, 23);
            button1.TabIndex = 6;
            button1.Text = "Debug";
            button1.UseVisualStyleBackColor = true;
            button1.Visible = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(533, 463);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 7;
            label1.Visible = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(this.label7);
            groupBox1.Controls.Add(this.label6);
            groupBox1.Controls.Add(this.label5);
            groupBox1.Controls.Add(this.created_at);
            groupBox1.Controls.Add(this.tags);
            groupBox1.Controls.Add(this.score);
            groupBox1.Location = new Point(21, 41);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(325, 446);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Информации о картинке";
            groupBox1.Visible = false;
            // 
            // score
            // 
            this.score.AutoSize = true;
            this.score.Location = new Point(6, 19);
            this.score.Name = "score";
            this.score.Size = new Size(56, 15);
            this.score.TabIndex = 0;
            this.score.Text = "Отметка:";
            // 
            // tags
            // 
            this.tags.AutoSize = true;
            this.tags.Location = new Point(6, 85);
            this.tags.Name = "tags";
            this.tags.Size = new Size(34, 15);
            this.tags.TabIndex = 1;
            this.tags.Text = "Тэги:";
            // 
            // created_at
            // 
            this.created_at.AutoSize = true;
            this.created_at.Location = new Point(6, 52);
            this.created_at.Name = "created_at";
            this.created_at.Size = new Size(55, 15);
            this.created_at.TabIndex = 2;
            this.created_at.Text = "Создана:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new Point(68, 19);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0, 15);
            this.label5.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new Point(68, 52);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0, 15);
            this.label6.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new Point(68, 85);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0, 15);
            this.label7.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1292, 502);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(numericUpDown1);
            Controls.Add(LeafRight);
            Controls.Add(LeafLeft);
            Controls.Add(pictureBox1);
            Controls.Add(SearchBut);
            Controls.Add(button1);
            Controls.Add(SearchQ);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
