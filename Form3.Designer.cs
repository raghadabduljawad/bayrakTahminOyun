namespace bayrakTahminOyun
{
    partial class Form3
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
            label1 = new Label();
            lblSonuc = new Label();
            btnTekrar = new Button();
            btnİstatistikleri = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(201, 49);
            label1.Name = "label1";
            label1.Size = new Size(374, 74);
            label1.TabIndex = 0;
            label1.Text = "Oyun sonucu ";
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSonuc.Location = new Point(253, 183);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(280, 65);
            lblSonuc.TabIndex = 1;
            lblSonuc.Text = "puan: 0/100";
            // 
            // btnTekrar
            // 
            btnTekrar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTekrar.Location = new Point(112, 315);
            btnTekrar.Name = "btnTekrar";
            btnTekrar.Size = new Size(218, 55);
            btnTekrar.TabIndex = 3;
            btnTekrar.Text = "Tekrar oyna ";
            btnTekrar.UseVisualStyleBackColor = true;
            btnTekrar.Click += btnTekrar_Click;
            // 
            // btnİstatistikleri
            // 
            btnİstatistikleri.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnİstatistikleri.Location = new Point(505, 315);
            btnİstatistikleri.Name = "btnİstatistikleri";
            btnİstatistikleri.Size = new Size(219, 55);
            btnİstatistikleri.TabIndex = 4;
            btnİstatistikleri.Text = "İstatistikleri";
            btnİstatistikleri.UseVisualStyleBackColor = true;
            btnİstatistikleri.Click += btnİstatistikleri_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnİstatistikleri);
            Controls.Add(btnTekrar);
            Controls.Add(lblSonuc);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblSonuc;
        private Button btnTekrar;
        private Button btnİstatistikleri;
    }
}