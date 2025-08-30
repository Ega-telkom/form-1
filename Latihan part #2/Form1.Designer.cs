namespace Latihan_part__2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            label1 = new Label();
            label2 = new Label();
            nik = new TextBox();
            nama = new TextBox();
            label3 = new Label();
            amalat = new TextBox();
            label4 = new Label();
            groupBox1 = new GroupBox();
            cmbKota = new ComboBox();
            groupBox3 = new GroupBox();
            cbBiasa = new CheckBox();
            cbBasket = new CheckBox();
            cbBrekebun = new CheckBox();
            groupBox2 = new GroupBox();
            cbperempuan = new RadioButton();
            cblaki = new RadioButton();
            button2 = new Button();
            hasil = new RichTextBox();
            trackBar1 = new TrackBar();
            statusStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 771);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(85, 20);
            toolStripStatusLabel1.Text = "My Biodata";
            toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Edwardian Script ITC", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Lime;
            label1.Location = new Point(50, 31);
            label1.Name = "label1";
            label1.Size = new Size(298, 71);
            label1.TabIndex = 4;
            label1.Text = "Tentang Siswa";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 26);
            label2.Name = "label2";
            label2.Size = new Size(33, 20);
            label2.TabIndex = 5;
            label2.Text = "NIK";
            label2.Click += label2_Click;
            // 
            // nik
            // 
            nik.BackColor = SystemColors.WindowFrame;
            nik.Font = new Font("Edwardian Script ITC", 24F);
            nik.ForeColor = Color.AliceBlue;
            nik.Location = new Point(74, 26);
            nik.Name = "nik";
            nik.Size = new Size(212, 55);
            nik.TabIndex = 6;
            // 
            // nama
            // 
            nama.BackColor = SystemColors.WindowFrame;
            nama.Font = new Font("Edwardian Script ITC", 24F);
            nama.ForeColor = Color.Yellow;
            nama.Location = new Point(74, 112);
            nama.Name = "nama";
            nama.Size = new Size(212, 55);
            nama.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(74, 89);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 7;
            label3.Text = "Nama";
            // 
            // amalat
            // 
            amalat.BackColor = SystemColors.WindowFrame;
            amalat.Font = new Font("Edwardian Script ITC", 24F);
            amalat.ForeColor = Color.Aqua;
            amalat.Location = new Point(35, 173);
            amalat.Multiline = true;
            amalat.Name = "amalat";
            amalat.Size = new Size(212, 60);
            amalat.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(252, 173);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 9;
            label4.Text = "Amalat";
            label4.Click += label4_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaption;
            groupBox1.Controls.Add(cmbKota);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(amalat);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(nama);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(nik);
            groupBox1.Location = new Point(50, 117);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(364, 634);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Isi datamu";
            // 
            // cmbKota
            // 
            cmbKota.FormattingEnabled = true;
            cmbKota.Items.AddRange(new object[] { "\\pwt", "philadelphia", "jakarta", "honkgong", "bangkok" });
            cmbKota.Location = new Point(35, 487);
            cmbKota.Name = "cmbKota";
            cmbKota.Size = new Size(151, 28);
            cmbKota.TabIndex = 15;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(cbBiasa);
            groupBox3.Controls.Add(cbBasket);
            groupBox3.Controls.Add(cbBrekebun);
            groupBox3.Location = new Point(35, 357);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(278, 102);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            groupBox3.Text = "hobi";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // cbBiasa
            // 
            cbBiasa.AutoSize = true;
            cbBiasa.Location = new Point(42, 66);
            cbBiasa.Name = "cbBiasa";
            cbBiasa.Size = new Size(125, 24);
            cbBiasa.TabIndex = 3;
            cbBiasa.Text = "manusia biasa";
            cbBiasa.UseVisualStyleBackColor = true;
            // 
            // cbBasket
            // 
            cbBasket.AutoSize = true;
            cbBasket.Location = new Point(173, 49);
            cbBasket.Name = "cbBasket";
            cbBasket.Size = new Size(74, 24);
            cbBasket.TabIndex = 2;
            cbBasket.Text = "basket";
            cbBasket.UseVisualStyleBackColor = true;
            cbBasket.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // cbBrekebun
            // 
            cbBrekebun.AutoSize = true;
            cbBrekebun.Location = new Point(64, 36);
            cbBrekebun.Name = "cbBrekebun";
            cbBrekebun.Size = new Size(93, 24);
            cbBrekebun.TabIndex = 1;
            cbBrekebun.Text = "berkebun";
            cbBrekebun.UseVisualStyleBackColor = true;
            cbBrekebun.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cbperempuan);
            groupBox2.Controls.Add(cblaki);
            groupBox2.Location = new Point(35, 249);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(278, 80);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "jenis kemalin";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // cbperempuan
            // 
            cbperempuan.AutoSize = true;
            cbperempuan.Location = new Point(129, 26);
            cbperempuan.Name = "cbperempuan";
            cbperempuan.Size = new Size(106, 24);
            cbperempuan.TabIndex = 1;
            cbperempuan.TabStop = true;
            cbperempuan.Text = "perempuan";
            cbperempuan.UseVisualStyleBackColor = true;
            cbperempuan.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // cblaki
            // 
            cblaki.AutoSize = true;
            cblaki.Location = new Point(11, 26);
            cblaki.Name = "cblaki";
            cblaki.Size = new Size(53, 24);
            cblaki.TabIndex = 0;
            cblaki.TabStop = true;
            cblaki.Text = "laki";
            cblaki.UseVisualStyleBackColor = true;
            cblaki.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // button2
            // 
            button2.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(0, 573);
            button2.Name = "button2";
            button2.Size = new Size(364, 61);
            button2.TabIndex = 12;
            button2.Text = "simpan >";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // hasil
            // 
            hasil.Cursor = Cursors.Cross;
            hasil.Font = new Font("Consolas", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            hasil.Location = new Point(431, 111);
            hasil.Name = "hasil";
            hasil.ReadOnly = true;
            hasil.ShortcutsEnabled = false;
            hasil.Size = new Size(339, 360);
            hasil.TabIndex = 12;
            hasil.Text = "";
            hasil.WordWrap = false;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(431, 31);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(144, 56);
            trackBar1.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 797);
            Controls.Add(trackBar1);
            Controls.Add(hasil);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(statusStrip1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Tentang siswa-siswi";
            Load += Form1_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private Label label1;
        private Label label2;
        private TextBox nik;
        private TextBox nama;
        private Label label3;
        private TextBox amalat;
        private Label label4;
        private GroupBox groupBox1;
        private Button button2;
        private RichTextBox hasil;
        private TrackBar trackBar1;
        private GroupBox groupBox2;
        private RadioButton cbperempuan;
        private RadioButton cblaki;
        private GroupBox groupBox3;
        private CheckBox cbBiasa;
        private CheckBox cbBasket;
        private CheckBox cbBrekebun;
        private ComboBox cmbKota;
    }
}
