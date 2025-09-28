namespace Atabu_Cast_Ajansi
{
    partial class Yonetmen_Girisi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Yonetmen_Girisi));
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox4 = new TextBox();
            linkLabel1 = new LinkLabel();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Lime;
            button1.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(12, 429);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(171, 100);
            button1.TabIndex = 5;
            button1.Text = "Giriş";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            button2.Location = new Point(617, 429);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(171, 100);
            button2.TabIndex = 7;
            button2.Text = "Çıkış";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(105, 91);
            label1.Name = "label1";
            label1.Size = new Size(159, 41);
            label1.TabIndex = 2;
            label1.Text = "Yönetmen:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(181, 284);
            label2.Name = "label2";
            label2.Size = new Size(83, 41);
            label2.TabIndex = 3;
            label2.Text = "Şifre:";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.LightSalmon;
            textBox1.CharacterCasing = CharacterCasing.Upper;
            textBox1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(270, 85);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.MaxLength = 50;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "ismi..";
            textBox1.Size = new Size(364, 47);
            textBox1.TabIndex = 1;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.LightSalmon;
            textBox4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            textBox4.Location = new Point(270, 277);
            textBox4.Margin = new Padding(3, 4, 3, 4);
            textBox4.MaxLength = 50;
            textBox4.Name = "textBox4";
            textBox4.PasswordChar = '*';
            textBox4.Size = new Size(364, 47);
            textBox4.TabIndex = 4;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            linkLabel1.Location = new Point(222, 550);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(386, 35);
            linkLabel1.TabIndex = 6;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Üye değil misiniz? Buraya tıklayın!";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.LightSalmon;
            textBox2.CharacterCasing = CharacterCasing.Upper;
            textBox2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            textBox2.Location = new Point(270, 148);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.MaxLength = 50;
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "soyismi..";
            textBox2.Size = new Size(364, 47);
            textBox2.TabIndex = 2;
            textBox2.KeyPress += textBox2_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(105, 154);
            label3.Name = "label3";
            label3.Size = new Size(159, 41);
            label3.TabIndex = 7;
            label3.Text = "Yönetmen:";
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.LightSalmon;
            textBox3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            textBox3.Location = new Point(270, 213);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.MaxLength = 2;
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "yaşı..";
            textBox3.Size = new Size(364, 47);
            textBox3.TabIndex = 3;
            textBox3.KeyPress += textBox3_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(105, 216);
            label4.Name = "label4";
            label4.Size = new Size(159, 41);
            label4.TabIndex = 8;
            label4.Text = "Yönetmen:";
            // 
            // Yonetmen_Girisi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 617);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(linkLabel1);
            Controls.Add(textBox4);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "Yonetmen_Girisi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yönetmen Girişi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox4;
        private LinkLabel linkLabel1;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
    }
}