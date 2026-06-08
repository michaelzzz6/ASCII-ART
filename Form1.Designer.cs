namespace ASCII_ART
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnNacistObrazek = new Button();
            btnKonvertovat = new Button();
            btnUlozit = new Button();
            btnKopirovat = new Button();
            btnOtevritTxt = new Button();
            btnReset = new Button();
            lblSirka = new Label();
            nudSirka = new NumericUpDown();
            lblInvertovat = new Label();
            chkInvertovat = new CheckBox();
            lblHloubka = new Label();
            trkHloubka = new TrackBar();
            lblHloubkaHodnota = new Label();
            lblCharset = new Label();
            cmbCharset = new ComboBox();
            picNahled = new PictureBox();
            lblStav = new Label();
            lblInfo = new Label();
            pnlNastaveni = new Panel();
            pnlNahled = new Panel();
            ((System.ComponentModel.ISupportInitialize)nudSirka).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkHloubka).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picNahled).BeginInit();
            pnlNastaveni.SuspendLayout();
            pnlNahled.SuspendLayout();
            SuspendLayout();

            btnNacistObrazek.BackColor = Color.FromArgb(52, 152, 219);
            btnNacistObrazek.FlatStyle = FlatStyle.Flat;
            btnNacistObrazek.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNacistObrazek.ForeColor = Color.White;
            btnNacistObrazek.Location = new Point(12, 12);
            btnNacistObrazek.Name = "btnNacistObrazek";
            btnNacistObrazek.Size = new Size(296, 36);
            btnNacistObrazek.TabIndex = 0;
            btnNacistObrazek.Text = "📂 NAČÍST OBRÁZEK (Ctrl+O)";
            btnNacistObrazek.UseVisualStyleBackColor = false;
            btnNacistObrazek.Click += BtnNacistObrazek_Click;

            btnKonvertovat.BackColor = Color.FromArgb(46, 204, 113);
            btnKonvertovat.FlatStyle = FlatStyle.Flat;
            btnKonvertovat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKonvertovat.ForeColor = Color.White;
            btnKonvertovat.Location = new Point(12, 56);
            btnKonvertovat.Name = "btnKonvertovat";
            btnKonvertovat.Size = new Size(296, 36);
            btnKonvertovat.TabIndex = 1;
            btnKonvertovat.Text = "🎨 PŘEVÉST NA ASCII (Ctrl+E)";
            btnKonvertovat.UseVisualStyleBackColor = false;
            btnKonvertovat.Click += BtnKonvertovat_Click;

            btnUlozit.BackColor = Color.FromArgb(52, 73, 94);
            btnUlozit.FlatStyle = FlatStyle.Flat;
            btnUlozit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUlozit.ForeColor = Color.White;
            btnUlozit.Location = new Point(12, 100);
            btnUlozit.Name = "btnUlozit";
            btnUlozit.Size = new Size(296, 30);
            btnUlozit.TabIndex = 2;
            btnUlozit.Text = "💾 ULOŽIT (Ctrl+S)";
            btnUlozit.UseVisualStyleBackColor = false;
            btnUlozit.Click += BtnUlozit_Click;

            btnKopirovat.BackColor = Color.FromArgb(155, 89, 182);
            btnKopirovat.FlatStyle = FlatStyle.Flat;
            btnKopirovat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKopirovat.ForeColor = Color.White;
            btnKopirovat.Location = new Point(12, 138);
            btnKopirovat.Name = "btnKopirovat";
            btnKopirovat.Size = new Size(296, 30);
            btnKopirovat.TabIndex = 3;
            btnKopirovat.Text = "📋 KOPÍROVAT (Ctrl+C)";
            btnKopirovat.UseVisualStyleBackColor = false;
            btnKopirovat.Click += BtnKopirovat_Click;

            btnOtevritTxt.BackColor = Color.FromArgb(26, 188, 156);
            btnOtevritTxt.FlatStyle = FlatStyle.Flat;
            btnOtevritTxt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOtevritTxt.ForeColor = Color.White;
            btnOtevritTxt.Location = new Point(12, 176);
            btnOtevritTxt.Name = "btnOtevritTxt";
            btnOtevritTxt.Size = new Size(296, 30);
            btnOtevritTxt.TabIndex = 4;
            btnOtevritTxt.Text = "📄 OTEVŘÍT VÝSTUP";
            btnOtevritTxt.UseVisualStyleBackColor = false;
            btnOtevritTxt.Click += BtnOtevritTxt_Click;

            btnReset.BackColor = Color.FromArgb(231, 76, 60);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(12, 214);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(296, 30);
            btnReset.TabIndex = 5;
            btnReset.Text = "🔄 RESETOVAT";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += BtnReset_Click;

            lblSirka.AutoSize = true;
            lblSirka.Font = new Font("Segoe UI", 9F);
            lblSirka.Location = new Point(12, 251);
            lblSirka.Name = "lblSirka";
            lblSirka.Size = new Size(44, 15);
            lblSirka.TabIndex = 6;
            lblSirka.Text = "Šířka:";

            nudSirka.Font = new Font("Segoe UI", 9F);
            nudSirka.Location = new Point(12, 269);
            nudSirka.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudSirka.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            nudSirka.Name = "nudSirka";
            nudSirka.Size = new Size(150, 23);
            nudSirka.TabIndex = 7;
            nudSirka.Value = new decimal(new int[] { 120, 0, 0, 0 });
            nudSirka.ValueChanged += NudSirka_ValueChanged;

            lblHloubka.AutoSize = true;
            lblHloubka.Font = new Font("Segoe UI", 9F);
            lblHloubka.Location = new Point(12, 298);
            lblHloubka.Name = "lblHloubka";
            lblHloubka.Size = new Size(59, 15);
            lblHloubka.TabIndex = 8;
            lblHloubka.Text = "Hloubka:";

            trkHloubka.Location = new Point(12, 316);
            trkHloubka.Maximum = 25;
            trkHloubka.Minimum = 1;
            trkHloubka.Name = "trkHloubka";
            trkHloubka.Size = new Size(200, 45);
            trkHloubka.TabIndex = 9;
            trkHloubka.Value = 10;
            trkHloubka.Scroll += TrkHloubka_Scroll;

            lblHloubkaHodnota.AutoSize = true;
            lblHloubkaHodnota.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHloubkaHodnota.Location = new Point(218, 316);
            lblHloubkaHodnota.Name = "lblHloubkaHodnota";
            lblHloubkaHodnota.Size = new Size(25, 19);
            lblHloubkaHodnota.TabIndex = 10;
            lblHloubkaHodnota.Text = "10";

            lblCharset.AutoSize = true;
            lblCharset.Font = new Font("Segoe UI", 9F);
            lblCharset.Location = new Point(12, 358);
            lblCharset.Name = "lblCharset";
            lblCharset.Size = new Size(45, 15);
            lblCharset.TabIndex = 13;
            lblCharset.Text = "Znaky:";

            cmbCharset.BackColor = Color.White;
            cmbCharset.Font = new Font("Segoe UI", 9F);
            cmbCharset.FormattingEnabled = true;
            cmbCharset.Location = new Point(12, 376);
            cmbCharset.Name = "cmbCharset";
            cmbCharset.Size = new Size(296, 23);
            cmbCharset.TabIndex = 14;

            lblInvertovat.AutoSize = true;
            lblInvertovat.Font = new Font("Segoe UI", 9F);
            lblInvertovat.Location = new Point(12, 407);
            lblInvertovat.Name = "lblInvertovat";
            lblInvertovat.Size = new Size(66, 15);
            lblInvertovat.TabIndex = 11;
            lblInvertovat.Text = "Inverze:";

            chkInvertovat.AutoSize = true;
            chkInvertovat.Location = new Point(90, 407);
            chkInvertovat.Name = "chkInvertovat";
            chkInvertovat.Size = new Size(15, 14);
            chkInvertovat.TabIndex = 12;

            picNahled.BackColor = Color.White;
            picNahled.Location = new Point(10, 10);
            picNahled.Name = "picNahled";
            picNahled.Size = new Size(220, 180);
            picNahled.SizeMode = PictureBoxSizeMode.Zoom;
            picNahled.TabIndex = 15;
            picNahled.TabStop = false;
            picNahled.Visible = false;

            lblStav.AutoSize = true;
            lblStav.Font = new Font("Segoe UI", 9F);
            lblStav.Location = new Point(12, 426);
            lblStav.Name = "lblStav";
            lblStav.Size = new Size(64, 15);
            lblStav.TabIndex = 17;
            lblStav.Text = "Připraveno";

            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 7F);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Location = new Point(12, 451);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(250, 12);
            lblInfo.TabIndex = 18;
            lblInfo.Text = "Přetáhněte obrázek pro načtení | ASCII Art Generator";

            pnlNastaveni.BackColor = SystemColors.Control;
            pnlNastaveni.Controls.Add(btnNacistObrazek);
            pnlNastaveni.Controls.Add(btnKonvertovat);
            pnlNastaveni.Controls.Add(btnUlozit);
            pnlNastaveni.Controls.Add(btnKopirovat);
            pnlNastaveni.Controls.Add(btnOtevritTxt);
            pnlNastaveni.Controls.Add(btnReset);
            pnlNastaveni.Controls.Add(lblSirka);
            pnlNastaveni.Controls.Add(nudSirka);
            pnlNastaveni.Controls.Add(lblHloubka);
            pnlNastaveni.Controls.Add(trkHloubka);
            pnlNastaveni.Controls.Add(lblHloubkaHodnota);
            pnlNastaveni.Controls.Add(lblCharset);
            pnlNastaveni.Controls.Add(cmbCharset);
            pnlNastaveni.Controls.Add(lblInvertovat);
            pnlNastaveni.Controls.Add(chkInvertovat);
            pnlNastaveni.Controls.Add(lblStav);
            pnlNastaveni.Controls.Add(lblInfo);
            pnlNastaveni.Dock = DockStyle.Left;
            pnlNastaveni.Location = new Point(0, 0);
            pnlNastaveni.Name = "pnlNastaveni";
            pnlNastaveni.Size = new Size(320, 500);
            pnlNastaveni.TabIndex = 0;

            pnlNahled.BackColor = Color.Transparent;
            pnlNahled.Controls.Add(picNahled);
            pnlNahled.Location = new Point(320, 0);
            pnlNahled.Name = "pnlNahled";
            pnlNahled.Size = new Size(480, 500);
            pnlNahled.TabIndex = 10;

            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(pnlNahled);
            Controls.Add(pnlNastaveni);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ASCII Art Generator";
            DragDrop += Form1_DragDrop;
            DragEnter += Form1_DragEnter;
            KeyDown += Form1_KeyDown;

            ((System.ComponentModel.ISupportInitialize)nudSirka).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkHloubka).EndInit();
            ((System.ComponentModel.ISupportInitialize)picNahled).EndInit();
            pnlNastaveni.ResumeLayout(false);
            pnlNastaveni.PerformLayout();
            pnlNahled.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Button btnNacistObrazek;
        private Button btnKonvertovat;
        private Button btnUlozit;
        private Button btnKopirovat;
        private Button btnOtevritTxt;
        private Button btnReset;
        private Label lblSirka;
        private NumericUpDown nudSirka;
        private Label lblInvertovat;
        private CheckBox chkInvertovat;
        private Label lblHloubka;
        private TrackBar trkHloubka;
        private Label lblHloubkaHodnota;
        private Label lblCharset;
        private ComboBox cmbCharset;
        private PictureBox picNahled;
        private Label lblStav;
        private Label lblInfo;
        private Panel pnlNastaveni;
        private Panel pnlNahled;
    }
}

