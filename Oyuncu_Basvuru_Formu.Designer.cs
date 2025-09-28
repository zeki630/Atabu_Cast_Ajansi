namespace Atabu_Cast_Ajansi
{
    partial class Oyuncu_Basvuru_Formu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Oyuncu_Basvuru_Formu));
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            maskedTextBox1 = new MaskedTextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label2 = new Label();
            button1 = new Button();
            label3 = new Label();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            comboBox2 = new ComboBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(11, 11);
            label1.Name = "label1";
            label1.Size = new Size(317, 25);
            label1.TabIndex = 0;
            label1.Text = "Cast Ajans Oyuncu Başvuru Formu";
            // 
            // textBox1
            // 
            textBox1.CharacterCasing = CharacterCasing.Upper;
            textBox1.Location = new Point(11, 60);
            textBox1.MaxLength = 50;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "ADINIZ";
            textBox1.Size = new Size(490, 27);
            textBox1.TabIndex = 1;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // textBox2
            // 
            textBox2.CharacterCasing = CharacterCasing.Upper;
            textBox2.Location = new Point(11, 109);
            textBox2.MaxLength = 50;
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "SOYADINIZ";
            textBox2.Size = new Size(490, 27);
            textBox2.TabIndex = 2;
            textBox2.KeyPress += textBox2_KeyPress;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "+1  ABD, Birleşik Devletleri", "\t+1 340  ABD Virjin Adaları", "\t+1 670  Kuzey Mariana Adaları", "\t+1 671  Guam", "\t+1 684  Amerikan Samoası", "\t+1 787 ve +1 939  Porto Riko", "+1  Kanada", "+1 264  Anguilla", "+1 268  Antigua ve Barbuda", "+1 242  Bahamalar", "+1 246  Barbados", "+1 441  Bermuda", "+1 284  Britanya Virjin Adaları", "+1 345  Cayman Adaları", "+1 767  Dominika", "+1 809, +1 829 ve +1 849  Dominik Cumhuriyeti", "+1 473  Grenada", "+1 658 ve +1 876  Jamaika", "+1 664  Montserrat", "+1 869  Saint Kitts ve Nevis", "+1 758  Saint Lucia", "+1 784  Saint Vincent ve Grenadinler", "+1 721  Sint Maarten", "+1 868  Trinidad ve Tobago", "+1 649  Turks ve Caicos Adaları", "+20 -  Mısır", "+211 -  Güney Sudan", "+212 -  Fas", "+213 -  Cezayir", "+216 -  Tunus", "+218 -  Libya", "+220 -  Gambiya", "+221 -  Senegal", "+222 -  Moritanya", "+223 -  Mali", "+224 -  Gine", "+225 -  Fildişi Sahili", "+226 -  Burkina Faso", "+227 -  Nijer", "+228 -  Togo", "+229 -  Benin", "+230 -  Mauritius", "+231 -  Liberya", "+232 -  Sierra Leone", "+233 -  Gana", "+234 -  Nijerya", "+235 -  Çad", "+236 -  Orta Afrika Cumhuriyeti", "+237 -  Kamerun", "+238 -  Yeşil Burun Adaları", "+239 -  São Tomé ve Príncipe", "+240 -  Ekvator Ginesi", "+241 -  Gabon", "+242 -  Kongo Cumhuriyeti", "+243 -  Kongo DC", "+244 -  Angola", "+245 -  Gine-Bissau", "+246 -  Britanya Hint Okyanusu Toprakları", "+247 -  Ascension Adası", "+248 -  Seyşeller", "+249 -  Sudan", "+250 -  Ruanda", "+251 -  Etiyopya", "+252 -  Somali", "+253 -  Cibuti", "+254 -  Kenya", "+255 -  Tanzanya", "+256 -  Uganda", "+257 -  Burundi", "+258 -  Mozambik", "+260 -  Zambiya", "+261 -  Madagaskar", "+262 -  Réunion; ayrıca  Mayotte", "+263 -  Zimbabve", "+264 -  Namibya", "+265 -  Malavi", "+266 -  Lesotho", "+267 -  Botsvana", "+268 -  Esvatini", "+269 -  Komorlar ", "+27 -  Güney Afrika", "+290 -  Saint Helena,  Tristan da Cunha", "+291 -  Eritre", "+297 -  Aruba", "+298 -  Faroe Adaları", "+299 -  Grönland", "+30 -  Yunanistan", "+31 -  Hollanda", "+32 -  Belçika", "+33 -  Fransa", "+34 -  İspanya", "+350 -  Cebelitarık", "+351 -  Portekiz", "+352 -  Lüksemburg", "+353 -  İrlanda", "+354 -  İzlanda", "+355 -  Arnavutluk", "+356 -  Malta", "+357 -  Kıbrıs Cumhuriyeti", "+358 -  Finlandiya", "\t+358 18 -  Åland", "+359 -  Bulgaristan", "+36 -  Macaristan", "+370 -  Litvanya", "+371 -  Letonya", "+372 -  Estonya", "+373 -  Moldova", "+374 -  Ermenistan", "+375 -  Belarus", "+376 -  Andorra", "+377 -  Monako", "+378 -  San Marino", "+380 -  Ukrayna", "+381 -  Sırbistan", "+382 -  Karadağ", "+383 -  Kosova", "+385 -  Hırvatistan", "+386 -  Slovenya", "+387 -  Bosna-Hersek", "+389 -  Kuzey Makedonya", "+39 -  İtalya", "\t+39 06698 -  Vatikan", "+40 -  Romanya", "+41 -   İsviçre", "+420 -  Çekya", "+421 -  Slovakya", "+423 -  Lihtenştayn", "+43 -  Avusturya", "+44 -  Birleşik Krallık", "\t+44 1481 -  Guernsey", "\t+44 1534 -  Jersey", "\t+44 1624 -  Man Adası", "+45 -  Danimarka", "+46 -  İsveç", "+47 -  Norveç", "\t+47 79 - Svalbard", "+48 -  Polonya", "+49 -  Almanya", "+500 -  Falkland Adaları", "+501 -  Belize", "+502 -  Guatemala", "+503 -  El Salvador", "+504 -  Honduras", "+505 -  Nikaragua", "+506 -  Kosta Rika", "+507 -  Panama", "+508 -  Saint Pierre ve Miquelon", "+509 -  Haiti", "+51 -  Peru", "+52 -  Meksika", "+53 -  Küba", "+54 -  Arjantin", "+55 -  Brezilya", "+56 -  Şili", "+57 -  Kolombiya", "+58 -  Venezuela", "+590 -  Guadeloupe,  Saint Barthélemy, Saint Martin", "+591 -  Bolivya", "+592 -  Guyana", "+593 -  Ekvador", "+594 -  Fransız Guyanası", "+595 -  Paraguay", "+596 -  Martinik", "+597 -  Surinam", "+598 -  Uruguay", "+599 - Eski Hollanda Antilleri", "\t+599 3 -  Saint Eustatius", "\t+599 4 -  Saba (ada)", "\t+599 7 -  Bonaire", "\t+599 9 -  Curaçao", "+60 -  Malezya", "+61 -  Avustralya", "\t+61 8 9162 -  Cocos Adaları", "\t+61 8 9164 -  Christmas Adası", "+62 -  Endonezya", "+63 -  Filipinler", "+64 -  Yeni Zelanda", "+65 -  Singapur", "+66 -  Tayland", "+670 -  Doğu Timor", "+672 1 - Avustralya Antarktik Bölgesi", "+672 3 -  Norfolk Adası", "+673 -  Brunei", "+674 -  Nauru", "+675 -  Papua Yeni Gine", "+676 -  Tonga", "+677 -  Solomon Adaları", "+678 -  Vanuatu", "+679 -  Fiji", "+680 -  Palau", "+681 -  Wallis ve Futuna", "+682 -  Cook Adaları", "+683 -  Niue", "+685 -  Samoa", "+686 -  Kiribati", "+687 -  Yeni Kaledonya", "+688 -  Tuvalu", "+689 -  Fransız Polinezyası", "+690 -  Tokelau", "+691 -  Mikronezya Federal Devletleri", "+692 -  Marshall Adaları", "+7 6xx, 7xx -  Kazakistan", "+7 -  Rusya", "+7 840, +7 940  Abhazya", "+7 850, +7 9298  Güney Osetya", "+81 -  Japonya", "+82 -  Güney Kore", "+84 -  Vietnam", "+850 -  Kuzey Kore", "+852 -  Hong Kong", "+853 -  Makao", "+855 -  Kamboçya", "+856 -  Laos", "+86 -  Çin", "+880 -  Bangladeş", "+886 -  Tayvan", "+90 -  Türkiye", "\t+90 392 -  Kuzey Kıbrıs", "+91 -  Hindistan", "+92 -  Pakistan", "+93 -  Afganistan", "+94 -  Sri Lanka", "+95 -  Myanmar", "+960 -  Maldivler", "+961 -  Lübnan", "+962 -  Ürdün", "+963 -  Suriye", "+964 -  Irak", "+965 -  Kuveyt", "+966 -  Suudi Arabistan", "+967 -  Yemen", "+968 -  Umman", "+970 -  Filistin", "+971 -  Birleşik Arap Emirlikleri", "+972 -  İsrail", "+973 -  Bahreyn", "+974 -  Katar", "+975 -  Bhutan", "+976 -  Moğolistan", "+977 -    Nepal", "+98 -  İran", "+992 -  Tacikistan", "+993 -  Türkmenistan", "+994 -  Azerbaycan", "+995 -  GEO", "\t+995 34 -  Güney Osetya", "\t+995 44 -  Abhazya", "+996 -  Kırgızistan", "+998-  Özbekistan" });
            comboBox1.Location = new Point(11, 309);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(428, 28);
            comboBox1.TabIndex = 6;
            comboBox1.Text = "+90 - Türkiye";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(446, 309);
            maskedTextBox1.Mask = "(999) 000-0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(342, 27);
            maskedTextBox1.TabIndex = 7;
            maskedTextBox1.Enter += maskedTextBox1_Enter;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(11, 160);
            textBox3.MaxLength = 3;
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "YAŞINIZ";
            textBox3.Size = new Size(490, 27);
            textBox3.TabIndex = 3;
            textBox3.KeyPress += textBox3_KeyPress;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(11, 211);
            textBox4.MaxLength = 3;
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "BOYUNUZ(CM CİNSİNDEN)";
            textBox4.Size = new Size(490, 27);
            textBox4.TabIndex = 4;
            textBox4.KeyPress += textBox4_KeyPress;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(11, 260);
            textBox5.MaxLength = 3;
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "KİLONUZ(KİLOGRAM CİNSİNDEN)";
            textBox5.Size = new Size(490, 27);
            textBox5.TabIndex = 5;
            textBox5.KeyPress += textBox5_KeyPress;
            // 
            // textBox6
            // 
            textBox6.CharacterCasing = CharacterCasing.Upper;
            textBox6.Location = new Point(11, 360);
            textBox6.MaxLength = 50;
            textBox6.Name = "textBox6";
            textBox6.PlaceholderText = "UYRUĞUNUZ";
            textBox6.Size = new Size(777, 27);
            textBox6.TabIndex = 8;
            textBox6.KeyPress += textBox6_KeyPress;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(11, 451);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(75, 24);
            radioButton1.TabIndex = 9;
            radioButton1.TabStop = true;
            radioButton1.Text = "KADIN";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(93, 451);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(73, 24);
            radioButton2.TabIndex = 10;
            radioButton2.TabStop = true;
            radioButton2.Text = "ERKEK";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(11, 411);
            label2.Name = "label2";
            label2.Size = new Size(108, 25);
            label2.TabIndex = 13;
            label2.Text = "Cinsiyetiniz";
            // 
            // button1
            // 
            button1.BackColor = Color.Lime;
            button1.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(309, 500);
            button1.Name = "button1";
            button1.Size = new Size(152, 105);
            button1.TabIndex = 11;
            button1.Text = "Kayıt Ol";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(-1, 477);
            label3.Name = "label3";
            label3.Size = new Size(789, 20);
            label3.TabIndex = 15;
            label3.Text = "----------------------------------------------------------------------------------------------------------------------------------";
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            button2.Location = new Point(712, 552);
            button2.Name = "button2";
            button2.Size = new Size(75, 53);
            button2.TabIndex = 12;
            button2.Text = "İptal";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(507, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(280, 280);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Diyaloglu", "Model", "Manken", "Özel Yüz" });
            comboBox2.Location = new Point(637, 432);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(670, 403);
            label4.Name = "label4";
            label4.Size = new Size(92, 25);
            label4.TabIndex = 18;
            label4.Text = "Cast Türü";
            // 
            // Oyuncu_Basvuru_Formu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 617);
            Controls.Add(label4);
            Controls.Add(comboBox2);
            Controls.Add(pictureBox1);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(maskedTextBox1);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Oyuncu_Basvuru_Formu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Oyuncu Başvuru Formu";
            FormClosing += Oyuncu_Basvuru_Formu_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private MaskedTextBox maskedTextBox1;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Label label2;
        private Button button1;
        private Label label3;
        private Button button2;
        private PictureBox pictureBox1;
        private ComboBox comboBox2;
        private Label label4;
    }
}