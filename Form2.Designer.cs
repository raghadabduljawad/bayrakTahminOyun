namespace bayrakTahminOyun
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            lblPuan = new Label();
            button5 = new Button();
            lblSeviye = new Label();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            çıkışToolStripMenuItem = new ToolStripMenuItem();
            timer1 = new System.Windows.Forms.Timer(components);
            lblSure = new Label();
            lblCevap = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(157, 53);
            label1.Name = "label1";
            label1.Size = new Size(582, 57);
            label1.TabIndex = 0;
            label1.Text = "Bu bayrak hangi ülkeye aittir ?";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.tr;
            pictureBox1.Location = new Point(315, 129);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(236, 157);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(235, 376);
            button1.Name = "button1";
            button1.Size = new Size(131, 40);
            button1.TabIndex = 2;
            button1.Text = "Türkiye";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(488, 376);
            button2.Name = "button2";
            button2.Size = new Size(131, 40);
            button2.TabIndex = 3;
            button2.Text = "Almanya ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(488, 309);
            button3.Name = "button3";
            button3.Size = new Size(131, 40);
            button3.TabIndex = 4;
            button3.Text = "Türkmenistan";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(235, 309);
            button4.Name = "button4";
            button4.Size = new Size(131, 40);
            button4.TabIndex = 5;
            button4.Text = "Fransa ";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // lblPuan
            // 
            lblPuan.AutoSize = true;
            lblPuan.Location = new Point(808, 376);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(76, 30);
            lblPuan.TabIndex = 6;
            lblPuan.Text = "puan:0";
            lblPuan.Click += lblPuan_Click;
            // 
            // button5
            // 
            button5.Location = new Point(716, 416);
            button5.Name = "button5";
            button5.Size = new Size(168, 40);
            button5.TabIndex = 7;
            button5.Text = "sonraki soru ";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // lblSeviye
            // 
            lblSeviye.AutoSize = true;
            lblSeviye.Location = new Point(799, 333);
            lblSeviye.Name = "lblSeviye";
            lblSeviye.Size = new Size(85, 30);
            lblSeviye.TabIndex = 8;
            lblSeviye.Text = "seviye:1";
            lblSeviye.Click += lblSeviye_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(28, 28);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, çıkışToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(896, 38);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(85, 34);
            toolStripMenuItem1.Text = "Menü";
            // 
            // çıkışToolStripMenuItem
            // 
            çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            çıkışToolStripMenuItem.Size = new Size(70, 34);
            çıkışToolStripMenuItem.Text = "çıkış";
            çıkışToolStripMenuItem.Click += çıkışToolStripMenuItem_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSure.Location = new Point(687, 281);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(114, 38);
            lblSure.TabIndex = 10;
            lblSure.Text = "süre: 10";
            // 
            // lblCevap
            // 
            lblCevap.AutoSize = true;
            lblCevap.Location = new Point(650, 349);
            lblCevap.Name = "lblCevap";
            lblCevap.Size = new Size(0, 30);
            lblCevap.TabIndex = 11;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.lll;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(896, 468);
            Controls.Add(lblCevap);
            Controls.Add(lblSure);
            Controls.Add(lblSeviye);
            Controls.Add(button5);
            Controls.Add(lblPuan);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label lblPuan;
        private Button button5;
        private Label lblSeviye;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem çıkışToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private Label lblSure;
        private Label lblCevap;
    }
}