namespace Atabu_Cast_Ajansi
{
    partial class Atabu_Cast_Ajansi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Atabu_Cast_Ajansi));
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Window;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Roboto Black", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Gold;
            label1.Location = new Point(14, 12);
            label1.Name = "label1";
            label1.Size = new Size(342, 48);
            label1.TabIndex = 0;
            label1.Text = "Atabu Cast Ajansı";
            // 
            // button1
            // 
            button1.BackColor = Color.Coral;
            button1.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(11, 505);
            button1.Name = "button1";
            button1.Size = new Size(153, 100);
            button1.TabIndex = 1;
            button1.Text = "Yönetmen Girişi";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Brown;
            button2.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            button2.ForeColor = Color.FromArgb(128, 128, 255);
            button2.Location = new Point(635, 12);
            button2.Name = "button2";
            button2.Size = new Size(153, 57);
            button2.TabIndex = 4;
            button2.Text = "ANASAYFA";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.BlueViolet;
            button3.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            button3.Location = new Point(633, 503);
            button3.Name = "button3";
            button3.Size = new Size(153, 100);
            button3.TabIndex = 5;
            button3.Text = "Çıkış";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Brown;
            button4.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            button4.ForeColor = Color.FromArgb(128, 128, 255);
            button4.Location = new Point(635, 75);
            button4.Name = "button4";
            button4.Size = new Size(153, 57);
            button4.TabIndex = 6;
            button4.Text = "KATALOG";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Brown;
            button5.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            button5.ForeColor = Color.FromArgb(128, 128, 255);
            button5.Location = new Point(635, 137);
            button5.Name = "button5";
            button5.Size = new Size(153, 57);
            button5.TabIndex = 7;
            button5.Text = "EĞİTİM";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Brown;
            button6.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            button6.ForeColor = Color.FromArgb(128, 128, 255);
            button6.Location = new Point(635, 200);
            button6.Name = "button6";
            button6.Size = new Size(153, 57);
            button6.TabIndex = 8;
            button6.Text = "BAŞVURU";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // Atabu_Cast_Ajansi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 617);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Atabu_Cast_Ajansi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş Formu";
            FormClosed += Atabu_Cast_Ajansi_FormClosed;
            Load += Atabu_Cast_Ajansi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}