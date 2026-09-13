using System.Reflection;
using System.Resources;

namespace rule34Winforms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            
            SearchQ = new TextBox();
            SearchBut = new Button();
            pictureBox1 = new PictureBox();
            LeafLeft = new Button();
            LeafRight = new Button();
            numericUpDown1 = new NumericUpDown();
            label1 = new Label();
            PictureInfo = new GroupBox();
            TagsValue = new Label();
            created_atValue = new Label();
            ScoreValue = new Label();
            created_at = new Label();
            tags = new Label();
            score = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            PictureInfo.SuspendLayout();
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(533, 463);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 7;
            label1.Visible = false;
            // 
            // PictureInfo
            // 
            PictureInfo.Controls.Add(TagsValue);
            PictureInfo.Controls.Add(created_atValue);
            PictureInfo.Controls.Add(ScoreValue);
            PictureInfo.Controls.Add(created_at);
            PictureInfo.Controls.Add(tags);
            PictureInfo.Controls.Add(score);
            PictureInfo.Location = new Point(21, 41);
            PictureInfo.Name = "PictureInfo";
            PictureInfo.Size = new Size(325, 446);
            PictureInfo.TabIndex = 8;
            PictureInfo.TabStop = false;
            PictureInfo.Text = "Информации о картинке";
            PictureInfo.Visible = false;
            // 
            // TagsValue
            // 
            TagsValue.Location = new Point(68, 85);
            TagsValue.Name = "TagsValue";
            TagsValue.Size = new Size(251, 290);
            TagsValue.TabIndex = 5;
            // 
            // created_atValue
            // 
            created_atValue.AutoSize = true;
            created_atValue.Location = new Point(68, 52);
            created_atValue.Name = "created_atValue";
            created_atValue.Size = new Size(0, 15);
            created_atValue.TabIndex = 4;
            // 
            // ScoreValue
            // 
            ScoreValue.AutoSize = true;
            ScoreValue.Location = new Point(68, 19);
            ScoreValue.Name = "ScoreValue";
            ScoreValue.Size = new Size(0, 15);
            ScoreValue.TabIndex = 3;
            // 
            // created_at
            // 
            created_at.AutoSize = true;
            created_at.Location = new Point(6, 52);
            created_at.Name = "created_at";
            created_at.Size = new Size(55, 15);
            created_at.TabIndex = 2;
            created_at.Text = "Создана:";
            // 
            // tags
            // 
            tags.AutoSize = true;
            tags.Location = new Point(6, 85);
            tags.Name = "tags";
            tags.Size = new Size(34, 15);
            tags.TabIndex = 1;
            tags.Text = "Тэги:";
            // 
            // score
            // 
            score.AutoSize = true;
            score.Location = new Point(6, 19);
            score.Name = "score";
            score.Size = new Size(56, 15);
            score.TabIndex = 0;
            score.Text = "Отметка:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(895, 502);
            Controls.Add(PictureInfo);
            Controls.Add(label1);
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
            PictureInfo.ResumeLayout(false);
            PictureInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private NumericUpDown numericUpDown1;
        private Label label1;
        private GroupBox PictureInfo;
        private Label TagsValue;
        private Label created_atValue;
        private Label ScoreValue;
        private Label created_at;
        private Label tags;
        private Label score;
    }
}
