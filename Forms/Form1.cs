using rule34Winforms.Models;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Windows.Forms;
using System.Xml.Serialization;
using LibVLCSharp.Shared;


// в будущем переписать на json 
namespace rule34Winforms
{
    public partial class Form1 : Form
    {

        private TextBox SearchQ;
        private Button SearchBut;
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


        // для видео
        private LibVLC _libVLC;
        private MediaPlayer _mediaPlayer;
        private string[] extensions = { ".mp4", ".gif" };
        private bool _isLooping = false;

        public Form1()
        {
            try
            {
                InitializeComponent();
                FileInfo file = new FileInfo(@".env");
                try
                {
                    using (FileStream fs = new FileStream(file.FullName, FileMode.CreateNew))
                    {
                        using (StreamWriter writer = new StreamWriter(fs))
                        {
                            writer.WriteLine("API_KEY=");
                            writer.Write("USER_ID=");
                        }
                    }
                }
                catch
                {
                }

                string? api_key = Environment.GetEnvironmentVariable("API_KEY");
                string? user_id = Environment.GetEnvironmentVariable("USER_ID");

                if (string.IsNullOrEmpty(api_key) || string.IsNullOrEmpty(user_id))
                {
                    MessageBox.Show($"Внимание: API_KEY или USER_ID не найдены в .env или переменных среды!", "Ошибка конфигурации");
                }

                rule34Url = $"https://api.rule34.xxx/index.php?&api_key={api_key}&user_id={user_id}&page=dapi&s=post&q=index";

                // для видео 
                Core.Initialize();
                string[] options = new string[]
                {
                    "--quiet",
                    "--swscale-mode=2",
                    "--avcodec-hw=d3d11va"
                };

                _libVLC = new LibVLC(options);
                _mediaPlayer = new MediaPlayer(_libVLC);

                _mediaPlayer.EndReached += (sender, e) =>
                {
                    if (_isLooping)
                    {
                        // Выполняем перезапуск асинхронно, с небольшим отступом от потока событий VLC
                        Task.Run(async () =>
                        {
                            //await Task.Delay(100); // Даем VLC завершить внутреннюю сессию
                            _mediaPlayer.Stop();
                            _mediaPlayer.Play();   // Перезапускаем текущее media заново
                        });
                    }
                };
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
                // https://api.rule34.xxx/index.php?&api_key=fb58e3189dba7c457ad21103aeea05eff3fa1de8394cbab24a97eb14f98b3939aed2231bcee0ca06a0ace545c4c99d2d6ed2891b737e4bcae44c69d02a2aa8f2&user_id=6383613&page=dapi&s=post&q=index&tags=video&limit=20&pid=1
                string xmlContent = await client.GetStringAsync(rule34Url + $"&tags={currentTags}&limit={Getlimit}&pid={currentPage}");

                //MessageBox.Show(xmlContent.Substring(0, Math.Min(xmlContent.Length, 2000)));
                //MessageBox.Show(xmlContent);
                //Console.WriteLine(xmlContent);

                // Передаем текст в десериализатор
                return DeserializePosts(xmlContent);
            }
            catch (Exception ex)
            {
                // Если нет интернета или упал сайт выведется это окно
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
            PictureInfo.Visible = true;
        }

        private async Task ShowVideo(string videoUrl)
        {
            try
            {
                _isLooping = true;
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }

                // Останавливаем предыдущий поток перед загрузкой нового
                if (_mediaPlayer.IsPlaying)
                {
                    _mediaPlayer.Stop();
                }

                _mediaPlayer.Hwnd = pictureBox1.Handle;

                // Опции буферизации для мгновенного старта
                using (var media = new Media(_libVLC, new Uri(videoUrl)))
                {
                    media.AddOption(":http-user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
                    media.AddOption(":http-referrer=https://rule34.xxx/");
                    media.AddOption(":network-caching=300");
                    _mediaPlayer.Play(media);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении видео: {ex.Message}\n{videoUrl}");
            }
        }
        private async Task ShowPhoto(string photoUrl)
        {
            try
            {
                _isLooping = false;
                if (_mediaPlayer != null)
                {
                    if (_mediaPlayer.IsPlaying)
                    {
                        _mediaPlayer.Stop();
                    }
                    _mediaPlayer.Hwnd = IntPtr.Zero; // Отключаем рендер плеера с PictureBox
                }

                // 2. Используем ваш привычный метод асинхронной загрузки картинки
                pictureBox1.LoadAsync(photoUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении картинки: {ex.Message}\n{photoUrl}");
            }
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
                }
                else if (currentPage != 0 && page == 0)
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
                pictureBox1.Image = Res.Resources.Loading;

                string url = SelectPost.sample_url;
                Uri uri = new Uri(url);
                string extension = Path.GetExtension(uri.AbsolutePath);

                if (extensions.Contains(extension))
                {
                    await ShowVideo(url);
                }
                else
                {
                    await ShowPhoto(url);
                }


                ScoreValue.Text = SelectPost.score.ToString();
                created_atValue.Text = SelectPost.created_at;
                TagsValue.Text = SelectPost.tags;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении: {ex.Message}");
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
    }
}
