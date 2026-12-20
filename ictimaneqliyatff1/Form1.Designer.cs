using System.Drawing;
using System.Windows.Forms;

namespace ictimaneqliyatff1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();

            this.pnlHeader = new Panel();
            this.lblBasliq = new Label();
            this.lblTarif = new Label();

            this.pnlTabs = new Panel();
            this.btnTabEsas = new Button();
            this.btnTabTarixce = new Button();
            this.btnTabMarsrutlar = new Button();
            this.pnlTabAltXett = new Panel();

            this.pnlContent = new Panel();

            // Səhifə 1: Əsas səhifə
            this.pageEsas = new Panel();

            // Sol kart
            this.pnlSol = new Panel();
            this.pnlSolBar = new Panel();
            this.lblKartlarBasliq = new Label();
            this.lstKartlar = new ListBox();
            this.pnlLine1 = new Panel();
            this.lblBalansBasliq = new Label();
            this.lblOdenisUsulu = new Label();
            this.cmbOdenisUsulu = new ComboBox();
            this.lblOdenisInfo = new Label();
            this.txtOdenisInfo = new TextBox();
            this.lblMebleg = new Label();
            this.numMebleg = new NumericUpDown();
            this.btnBalansArtir = new Button();
            this.pnlLine2 = new Panel();
            this.lblYeniKartBasliq = new Label();
            this.lblAdSoyad = new Label();
            this.txtAdSoyad = new TextBox();
            this.lblTelefon = new Label();
            this.txtTelefon = new TextBox();
            this.lblTelNumune = new Label();
            this.lblIlkinBalans = new Label();
            this.numIlkinBalans = new NumericUpDown();
            this.lblNovbetiNomre = new Label();
            this.btnYeniKart = new Button();

            // Sağ kart
            this.pnlSag = new Panel();
            this.pnlSagBar = new Panel();
            this.lblSeferBasliq = new Label();
            this.lblHaradan = new Label();
            this.cmbHaradan = new ComboBox();
            this.lblHaraya = new Label();
            this.cmbHaraya = new ComboBox();
            this.lblMarsrutlarBasliq = new Label();
            this.btnYerdeyis = new Button();
            this.lstMarsrutlar = new ListBox();
            this.pnlSeciliKart = new Panel();
            this.lblSeciliKart = new Label();
            this.btnKartiVur = new Button();
            this.pnlNetice = new Panel();
            this.lblNetice = new Label();

            // Səhifə 2: Tarixçə
            this.pageTarixce = new Panel();
            this.pnlTarixce = new Panel();
            this.pnlTarixceBar = new Panel();
            this.lblTarixceBasliq = new Label();
            this.grid = new DataGridView();
            this.colTarix = new DataGridViewTextBoxColumn();
            this.colKart = new DataGridViewTextBoxColumn();
            this.colMarsrut = new DataGridViewTextBoxColumn();
            this.colHaradan = new DataGridViewTextBoxColumn();
            this.colHaraya = new DataGridViewTextBoxColumn();
            this.colQiymet = new DataGridViewTextBoxColumn();
            this.colUsul = new DataGridViewTextBoxColumn();
            this.lblCemi = new Label();

            // Səhifə 3: Bütün marşrutlar
            this.pageMarsrutlar = new Panel();
            this.pnlMarsrutlar = new Panel();
            this.pnlMarsrutlarBar = new Panel();
            this.lblButunBasliq = new Label();
            this.tree = new TreeView();

            this.pnlHeader.SuspendLayout();
            this.pnlTabs.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pageEsas.SuspendLayout();
            this.pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMebleg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIlkinBalans)).BeginInit();
            this.pnlSag.SuspendLayout();
            this.pnlSeciliKart.SuspendLayout();
            this.pnlNetice.SuspendLayout();
            this.pageTarixce.SuspendLayout();
            this.pnlTarixce.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.pageMarsrutlar.SuspendLayout();
            this.pnlMarsrutlar.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(11, 48, 86);
            this.pnlHeader.Controls.Add(this.lblTarif);
            this.pnlHeader.Controls.Add(this.lblBasliq);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(980, 56);
            this.pnlHeader.TabIndex = 0;

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            this.lblBasliq.ForeColor = Color.White;
            this.lblBasliq.Location = new Point(20, 15);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Size = new Size(280, 25);
            this.lblBasliq.TabIndex = 0;
            this.lblBasliq.Text = "Bakı İctimai Nəqliyyat Sistemi";

            this.lblTarif.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTarif.Font = new Font("Segoe UI", 9.5F);
            this.lblTarif.ForeColor = Color.FromArgb(196, 216, 238);
            this.lblTarif.Location = new Point(700, 18);
            this.lblTarif.Name = "lblTarif";
            this.lblTarif.Size = new Size(260, 20);
            this.lblTarif.TabIndex = 1;
            this.lblTarif.Text = "Gediş haqqı: 0.50 AZN (vahid tarif)";
            this.lblTarif.TextAlign = ContentAlignment.MiddleRight;

            // pnlTabs
            this.pnlTabs.BackColor = Color.FromArgb(18, 63, 109);
            this.pnlTabs.Controls.Add(this.pnlTabAltXett);
            this.pnlTabs.Controls.Add(this.btnTabMarsrutlar);
            this.pnlTabs.Controls.Add(this.btnTabTarixce);
            this.pnlTabs.Controls.Add(this.btnTabEsas);
            this.pnlTabs.Dock = DockStyle.Top;
            this.pnlTabs.Location = new Point(0, 56);
            this.pnlTabs.Name = "pnlTabs";
            this.pnlTabs.Size = new Size(980, 42);
            this.pnlTabs.TabIndex = 1;

            this.btnTabEsas.BackColor = Color.FromArgb(30, 86, 144);
            this.btnTabEsas.Cursor = Cursors.Hand;
            this.btnTabEsas.FlatAppearance.BorderSize = 0;
            this.btnTabEsas.FlatStyle = FlatStyle.Flat;
            this.btnTabEsas.Font = new Font("Segoe UI", 9.6F, FontStyle.Bold);
            this.btnTabEsas.ForeColor = Color.White;
            this.btnTabEsas.Location = new Point(20, 0);
            this.btnTabEsas.Name = "btnTabEsas";
            this.btnTabEsas.Size = new Size(165, 42);
            this.btnTabEsas.TabIndex = 0;
            this.btnTabEsas.Text = "Kartlar və Marşrut";
            this.btnTabEsas.UseVisualStyleBackColor = false;
            this.btnTabEsas.Click += new System.EventHandler(this.btnTabEsas_Click);

            this.btnTabTarixce.BackColor = Color.FromArgb(18, 63, 109);
            this.btnTabTarixce.Cursor = Cursors.Hand;
            this.btnTabTarixce.FlatAppearance.BorderSize = 0;
            this.btnTabTarixce.FlatStyle = FlatStyle.Flat;
            this.btnTabTarixce.Font = new Font("Segoe UI", 9.6F);
            this.btnTabTarixce.ForeColor = Color.FromArgb(190, 212, 236);
            this.btnTabTarixce.Location = new Point(185, 0);
            this.btnTabTarixce.Name = "btnTabTarixce";
            this.btnTabTarixce.Size = new Size(140, 42);
            this.btnTabTarixce.TabIndex = 1;
            this.btnTabTarixce.Text = "Səfər tarixçəsi";
            this.btnTabTarixce.UseVisualStyleBackColor = false;
            this.btnTabTarixce.Click += new System.EventHandler(this.btnTabTarixce_Click);

            this.btnTabMarsrutlar.BackColor = Color.FromArgb(18, 63, 109);
            this.btnTabMarsrutlar.Cursor = Cursors.Hand;
            this.btnTabMarsrutlar.FlatAppearance.BorderSize = 0;
            this.btnTabMarsrutlar.FlatStyle = FlatStyle.Flat;
            this.btnTabMarsrutlar.Font = new Font("Segoe UI", 9.6F);
            this.btnTabMarsrutlar.ForeColor = Color.FromArgb(190, 212, 236);
            this.btnTabMarsrutlar.Location = new Point(325, 0);
            this.btnTabMarsrutlar.Name = "btnTabMarsrutlar";
            this.btnTabMarsrutlar.Size = new Size(155, 42);
            this.btnTabMarsrutlar.TabIndex = 2;
            this.btnTabMarsrutlar.Text = "Bütün marşrutlar";
            this.btnTabMarsrutlar.UseVisualStyleBackColor = false;
            this.btnTabMarsrutlar.Click += new System.EventHandler(this.btnTabMarsrutlar_Click);

            this.pnlTabAltXett.BackColor = Color.FromArgb(230, 138, 0);
            this.pnlTabAltXett.Location = new Point(20, 39);
            this.pnlTabAltXett.Name = "pnlTabAltXett";
            this.pnlTabAltXett.Size = new Size(165, 3);
            this.pnlTabAltXett.TabIndex = 3;

            // pnlContent
            this.pnlContent.BackColor = Color.FromArgb(220, 228, 238);
            this.pnlContent.Controls.Add(this.pageEsas);
            this.pnlContent.Controls.Add(this.pageTarixce);
            this.pnlContent.Controls.Add(this.pageMarsrutlar);
            this.pnlContent.Dock = DockStyle.Fill;
            this.pnlContent.Location = new Point(0, 98);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new Padding(20, 18, 20, 18);
            this.pnlContent.Size = new Size(980, 582);
            this.pnlContent.TabIndex = 2;

            // pageEsas
            this.pageEsas.BackColor = Color.FromArgb(220, 228, 238);
            this.pageEsas.Controls.Add(this.pnlSag);
            this.pageEsas.Controls.Add(this.pnlSol);
            this.pageEsas.Dock = DockStyle.Fill;
            this.pageEsas.Location = new Point(20, 18);
            this.pageEsas.Name = "pageEsas";
            this.pageEsas.Size = new Size(940, 546);
            this.pageEsas.TabIndex = 0;

            // pnlSol (Sol kart: Kartlar, Balans artırma, Yeni kart alma)
            this.pnlSol.BackColor = Color.White;
            this.pnlSol.BorderStyle = BorderStyle.FixedSingle;
            this.pnlSol.Controls.Add(this.btnYeniKart);
            this.pnlSol.Controls.Add(this.lblNovbetiNomre);
            this.pnlSol.Controls.Add(this.numIlkinBalans);
            this.pnlSol.Controls.Add(this.lblIlkinBalans);
            this.pnlSol.Controls.Add(this.lblTelNumune);
            this.pnlSol.Controls.Add(this.txtTelefon);
            this.pnlSol.Controls.Add(this.lblTelefon);
            this.pnlSol.Controls.Add(this.txtAdSoyad);
            this.pnlSol.Controls.Add(this.lblAdSoyad);
            this.pnlSol.Controls.Add(this.lblYeniKartBasliq);
            this.pnlSol.Controls.Add(this.pnlLine2);
            this.pnlSol.Controls.Add(this.btnBalansArtir);
            this.pnlSol.Controls.Add(this.numMebleg);
            this.pnlSol.Controls.Add(this.lblMebleg);
            this.pnlSol.Controls.Add(this.txtOdenisInfo);
            this.pnlSol.Controls.Add(this.lblOdenisInfo);
            this.pnlSol.Controls.Add(this.cmbOdenisUsulu);
            this.pnlSol.Controls.Add(this.lblOdenisUsulu);
            this.pnlSol.Controls.Add(this.lblBalansBasliq);
            this.pnlSol.Controls.Add(this.pnlLine1);
            this.pnlSol.Controls.Add(this.lstKartlar);
            this.pnlSol.Controls.Add(this.lblKartlarBasliq);
            this.pnlSol.Controls.Add(this.pnlSolBar);
            this.pnlSol.Location = new Point(0, 0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new Size(456, 544);
            this.pnlSol.TabIndex = 0;

            this.pnlSolBar.BackColor = Color.FromArgb(18, 63, 109);
            this.pnlSolBar.Dock = DockStyle.Top;
            this.pnlSolBar.Location = new Point(0, 0);
            this.pnlSolBar.Name = "pnlSolBar";
            this.pnlSolBar.Size = new Size(454, 4);
            this.pnlSolBar.TabIndex = 0;

            this.lblKartlarBasliq.AutoSize = true;
            this.lblKartlarBasliq.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblKartlarBasliq.ForeColor = Color.FromArgb(11, 48, 86);
            this.lblKartlarBasliq.Location = new Point(20, 14);
            this.lblKartlarBasliq.Name = "lblKartlarBasliq";
            this.lblKartlarBasliq.Size = new Size(85, 21);
            this.lblKartlarBasliq.TabIndex = 1;
            this.lblKartlarBasliq.Text = "Kartlarım";

            this.lstKartlar.BorderStyle = BorderStyle.FixedSingle;
            this.lstKartlar.Font = new Font("Segoe UI", 9.2F);
            this.lstKartlar.HorizontalScrollbar = true;
            this.lstKartlar.ItemHeight = 16;
            this.lstKartlar.Location = new Point(20, 42);
            this.lstKartlar.Name = "lstKartlar";
            this.lstKartlar.Size = new Size(416, 104);
            this.lstKartlar.TabIndex = 2;
            this.lstKartlar.SelectedIndexChanged += new System.EventHandler(this.lstKartlar_SelectedIndexChanged);

            this.pnlLine1.BackColor = Color.FromArgb(214, 223, 236);
            this.pnlLine1.Location = new Point(20, 156);
            this.pnlLine1.Name = "pnlLine1";
            this.pnlLine1.Size = new Size(416, 1);
            this.pnlLine1.TabIndex = 3;

            this.lblBalansBasliq.AutoSize = true;
            this.lblBalansBasliq.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblBalansBasliq.ForeColor = Color.FromArgb(11, 48, 86);
            this.lblBalansBasliq.Location = new Point(20, 165);
            this.lblBalansBasliq.Name = "lblBalansBasliq";
            this.lblBalansBasliq.Size = new Size(190, 19);
            this.lblBalansBasliq.TabIndex = 4;
            this.lblBalansBasliq.Text = "Balans artır (seçili karta)";

            this.lblOdenisUsulu.Location = new Point(20, 194);
            this.lblOdenisUsulu.Name = "lblOdenisUsulu";
            this.lblOdenisUsulu.Size = new Size(145, 20);
            this.lblOdenisUsulu.TabIndex = 5;
            this.lblOdenisUsulu.Text = "Ödəniş üsulu:";

            this.cmbOdenisUsulu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOdenisUsulu.Location = new Point(176, 191);
            this.cmbOdenisUsulu.Name = "cmbOdenisUsulu";
            this.cmbOdenisUsulu.Size = new Size(260, 24);
            this.cmbOdenisUsulu.TabIndex = 6;
            this.cmbOdenisUsulu.SelectedIndexChanged += new System.EventHandler(this.cmbOdenisUsulu_SelectedIndexChanged);

            this.lblOdenisInfo.Location = new Point(20, 225);
            this.lblOdenisInfo.Name = "lblOdenisInfo";
            this.lblOdenisInfo.Size = new Size(154, 20);
            this.lblOdenisInfo.TabIndex = 7;
            this.lblOdenisInfo.Text = "Kart nömrəsi (16 rəqəm):";

            this.txtOdenisInfo.Location = new Point(176, 222);
            this.txtOdenisInfo.MaxLength = 25;
            this.txtOdenisInfo.Name = "txtOdenisInfo";
            this.txtOdenisInfo.Size = new Size(260, 24);
            this.txtOdenisInfo.TabIndex = 8;

            this.lblMebleg.Location = new Point(20, 256);
            this.lblMebleg.Name = "lblMebleg";
            this.lblMebleg.Size = new Size(145, 20);
            this.lblMebleg.TabIndex = 9;
            this.lblMebleg.Text = "Məbləğ (AZN):";

            this.numMebleg.DecimalPlaces = 2;
            this.numMebleg.Location = new Point(176, 253);
            this.numMebleg.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numMebleg.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMebleg.Name = "numMebleg";
            this.numMebleg.Size = new Size(120, 25);
            this.numMebleg.TabIndex = 10;
            this.numMebleg.Value = new decimal(new int[] { 5, 0, 0, 0 });

            this.btnBalansArtir.BackColor = Color.FromArgb(34, 150, 84);
            this.btnBalansArtir.Cursor = Cursors.Hand;
            this.btnBalansArtir.FlatAppearance.BorderSize = 0;
            this.btnBalansArtir.FlatStyle = FlatStyle.Flat;
            this.btnBalansArtir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnBalansArtir.ForeColor = Color.White;
            this.btnBalansArtir.Location = new Point(306, 250);
            this.btnBalansArtir.Name = "btnBalansArtir";
            this.btnBalansArtir.Size = new Size(130, 31);
            this.btnBalansArtir.TabIndex = 11;
            this.btnBalansArtir.Text = "Balans artır";
            this.btnBalansArtir.UseVisualStyleBackColor = false;
            this.btnBalansArtir.Click += new System.EventHandler(this.btnBalansArtir_Click);

            this.pnlLine2.BackColor = Color.FromArgb(214, 223, 236);
            this.pnlLine2.Location = new Point(20, 294);
            this.pnlLine2.Name = "pnlLine2";
            this.pnlLine2.Size = new Size(416, 1);
            this.pnlLine2.TabIndex = 12;

            this.lblYeniKartBasliq.AutoSize = true;
            this.lblYeniKartBasliq.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblYeniKartBasliq.ForeColor = Color.FromArgb(11, 48, 86);
            this.lblYeniKartBasliq.Location = new Point(20, 304);
            this.lblYeniKartBasliq.Name = "lblYeniKartBasliq";
            this.lblYeniKartBasliq.Size = new Size(92, 19);
            this.lblYeniKartBasliq.TabIndex = 13;
            this.lblYeniKartBasliq.Text = "Yeni kart al";

            this.lblAdSoyad.Location = new Point(20, 336);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new Size(145, 20);
            this.lblAdSoyad.TabIndex = 14;
            this.lblAdSoyad.Text = "Ad və Soyad:";

            this.txtAdSoyad.Location = new Point(176, 333);
            this.txtAdSoyad.MaxLength = 60;
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new Size(260, 24);
            this.txtAdSoyad.TabIndex = 15;

            this.lblTelefon.Location = new Point(20, 369);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new Size(145, 20);
            this.lblTelefon.TabIndex = 16;
            this.lblTelefon.Text = "Telefon nömrəsi:";

            this.txtTelefon.Location = new Point(176, 366);
            this.txtTelefon.MaxLength = 20;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new Size(260, 24);
            this.txtTelefon.TabIndex = 17;

            this.lblTelNumune.Font = new Font("Segoe UI", 7.8F);
            this.lblTelNumune.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblTelNumune.Location = new Point(176, 392);
            this.lblTelNumune.Name = "lblTelNumune";
            this.lblTelNumune.Size = new Size(260, 16);
            this.lblTelNumune.TabIndex = 18;
            this.lblTelNumune.Text = "Nümunə: 0501234567 və ya +994501234567";

            this.lblIlkinBalans.Location = new Point(20, 417);
            this.lblIlkinBalans.Name = "lblIlkinBalans";
            this.lblIlkinBalans.Size = new Size(145, 20);
            this.lblIlkinBalans.TabIndex = 19;
            this.lblIlkinBalans.Text = "İlkin balans (AZN):";

            this.numIlkinBalans.DecimalPlaces = 2;
            this.numIlkinBalans.Location = new Point(176, 414);
            this.numIlkinBalans.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numIlkinBalans.Name = "numIlkinBalans";
            this.numIlkinBalans.Size = new Size(260, 25);
            this.numIlkinBalans.TabIndex = 20;

            this.lblNovbetiNomre.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            this.lblNovbetiNomre.ForeColor = Color.FromArgb(18, 63, 109);
            this.lblNovbetiNomre.Location = new Point(20, 448);
            this.lblNovbetiNomre.Name = "lblNovbetiNomre";
            this.lblNovbetiNomre.Size = new Size(416, 20);
            this.lblNovbetiNomre.TabIndex = 21;
            this.lblNovbetiNomre.Text = "Növbəti kart nömrəsi: BK-1002";

            this.btnYeniKart.BackColor = Color.FromArgb(18, 63, 109);
            this.btnYeniKart.Cursor = Cursors.Hand;
            this.btnYeniKart.FlatAppearance.BorderSize = 0;
            this.btnYeniKart.FlatStyle = FlatStyle.Flat;
            this.btnYeniKart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnYeniKart.ForeColor = Color.White;
            this.btnYeniKart.Location = new Point(20, 476);
            this.btnYeniKart.Name = "btnYeniKart";
            this.btnYeniKart.Size = new Size(416, 42);
            this.btnYeniKart.TabIndex = 22;
            this.btnYeniKart.Text = "Yeni kart al";
            this.btnYeniKart.UseVisualStyleBackColor = false;
            this.btnYeniKart.Click += new System.EventHandler(this.btnYeniKart_Click);

            // pnlSag (Sağ kart: Səfər və Uyğun Marşrutlar)
            this.pnlSag.BackColor = Color.White;
            this.pnlSag.BorderStyle = BorderStyle.FixedSingle;
            this.pnlSag.Controls.Add(this.pnlNetice);
            this.pnlSag.Controls.Add(this.btnKartiVur);
            this.pnlSag.Controls.Add(this.pnlSeciliKart);
            this.pnlSag.Controls.Add(this.lstMarsrutlar);
            this.pnlSag.Controls.Add(this.btnYerdeyis);
            this.pnlSag.Controls.Add(this.lblMarsrutlarBasliq);
            this.pnlSag.Controls.Add(this.cmbHaraya);
            this.pnlSag.Controls.Add(this.lblHaraya);
            this.pnlSag.Controls.Add(this.cmbHaradan);
            this.pnlSag.Controls.Add(this.lblHaradan);
            this.pnlSag.Controls.Add(this.lblSeferBasliq);
            this.pnlSag.Controls.Add(this.pnlSagBar);
            this.pnlSag.Location = new Point(484, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new Size(456, 544);
            this.pnlSag.TabIndex = 1;

            this.pnlSagBar.BackColor = Color.FromArgb(230, 138, 0);
            this.pnlSagBar.Dock = DockStyle.Top;
            this.pnlSagBar.Location = new Point(0, 0);
            this.pnlSagBar.Name = "pnlSagBar";
            this.pnlSagBar.Size = new Size(454, 4);
            this.pnlSagBar.TabIndex = 0;

            this.lblSeferBasliq.AutoSize = true;
            this.lblSeferBasliq.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblSeferBasliq.ForeColor = Color.FromArgb(11, 48, 86);
            this.lblSeferBasliq.Location = new Point(20, 14);
            this.lblSeferBasliq.Name = "lblSeferBasliq";
            this.lblSeferBasliq.Size = new Size(215, 21);
            this.lblSeferBasliq.TabIndex = 1;
            this.lblSeferBasliq.Text = "Səfər və Uyğun Marşrutlar";

            this.lblHaradan.Location = new Point(20, 46);
            this.lblHaradan.Name = "lblHaradan";
            this.lblHaradan.Size = new Size(260, 18);
            this.lblHaradan.TabIndex = 2;
            this.lblHaradan.Text = "Haradan (metro və ya qəsəbə):";

            this.cmbHaradan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHaradan.Location = new Point(20, 67);
            this.cmbHaradan.Name = "cmbHaradan";
            this.cmbHaradan.Size = new Size(416, 24);
            this.cmbHaradan.TabIndex = 3;
            this.cmbHaradan.SelectedIndexChanged += new System.EventHandler(this.cmbHaradan_SelectedIndexChanged);

            this.lblHaraya.Location = new Point(20, 102);
            this.lblHaraya.Name = "lblHaraya";
            this.lblHaraya.Size = new Size(260, 18);
            this.lblHaraya.TabIndex = 4;
            this.lblHaraya.Text = "Haraya (metro və ya qəsəbə):";

            this.cmbHaraya.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHaraya.Location = new Point(20, 123);
            this.cmbHaraya.Name = "cmbHaraya";
            this.cmbHaraya.Size = new Size(416, 24);
            this.cmbHaraya.TabIndex = 5;
            this.cmbHaraya.SelectedIndexChanged += new System.EventHandler(this.cmbHaraya_SelectedIndexChanged);

            this.lblMarsrutlarBasliq.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblMarsrutlarBasliq.ForeColor = Color.FromArgb(11, 48, 86);
            this.lblMarsrutlarBasliq.Location = new Point(20, 160);
            this.lblMarsrutlarBasliq.Name = "lblMarsrutlarBasliq";
            this.lblMarsrutlarBasliq.Size = new Size(310, 18);
            this.lblMarsrutlarBasliq.TabIndex = 6;
            this.lblMarsrutlarBasliq.Text = "Uyğun avtobus və metro marşrutları:";

            this.btnYerdeyis.BackColor = Color.FromArgb(240, 244, 250);
            this.btnYerdeyis.Cursor = Cursors.Hand;
            this.btnYerdeyis.FlatStyle = FlatStyle.Flat;
            this.btnYerdeyis.Font = new Font("Segoe UI", 8.5F);
            this.btnYerdeyis.ForeColor = Color.FromArgb(18, 63, 109);
            this.btnYerdeyis.Location = new Point(352, 155);
            this.btnYerdeyis.Name = "btnYerdeyis";
            this.btnYerdeyis.Size = new Size(84, 24);
            this.btnYerdeyis.TabIndex = 7;
            this.btnYerdeyis.Text = "⇅ Dəyiş";
            this.btnYerdeyis.UseVisualStyleBackColor = false;
            this.btnYerdeyis.Click += new System.EventHandler(this.btnYerdeyis_Click);

            this.lstMarsrutlar.BorderStyle = BorderStyle.FixedSingle;
            this.lstMarsrutlar.Font = new Font("Segoe UI", 9.2F);
            this.lstMarsrutlar.HorizontalScrollbar = true;
            this.lstMarsrutlar.ItemHeight = 16;
            this.lstMarsrutlar.Location = new Point(20, 184);
            this.lstMarsrutlar.Name = "lstMarsrutlar";
            this.lstMarsrutlar.Size = new Size(416, 124);
            this.lstMarsrutlar.TabIndex = 8;

            this.pnlSeciliKart.BackColor = Color.FromArgb(243, 246, 251);
            this.pnlSeciliKart.BorderStyle = BorderStyle.FixedSingle;
            this.pnlSeciliKart.Controls.Add(this.lblSeciliKart);
            this.pnlSeciliKart.Location = new Point(20, 320);
            this.pnlSeciliKart.Name = "pnlSeciliKart";
            this.pnlSeciliKart.Size = new Size(416, 54);
            this.pnlSeciliKart.TabIndex = 9;

            this.lblSeciliKart.Font = new Font("Segoe UI", 9.2F);
            this.lblSeciliKart.ForeColor = Color.FromArgb(30, 48, 72);
            this.lblSeciliKart.Location = new Point(10, 6);
            this.lblSeciliKart.Name = "lblSeciliKart";
            this.lblSeciliKart.Size = new Size(394, 40);
            this.lblSeciliKart.TabIndex = 0;
            this.lblSeciliKart.Text = "Seçili kart yoxdur.";
            this.lblSeciliKart.TextAlign = ContentAlignment.MiddleLeft;

            this.btnKartiVur.BackColor = Color.FromArgb(230, 138, 0);
            this.btnKartiVur.Cursor = Cursors.Hand;
            this.btnKartiVur.FlatAppearance.BorderSize = 0;
            this.btnKartiVur.FlatStyle = FlatStyle.Flat;
            this.btnKartiVur.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnKartiVur.ForeColor = Color.White;
            this.btnKartiVur.Location = new Point(20, 386);
            this.btnKartiVur.Name = "btnKartiVur";
            this.btnKartiVur.Size = new Size(416, 44);
            this.btnKartiVur.TabIndex = 10;
            this.btnKartiVur.Text = "Kartı vur (0.50 AZN)";
            this.btnKartiVur.UseVisualStyleBackColor = false;
            this.btnKartiVur.Click += new System.EventHandler(this.btnKartiVur_Click);

            this.pnlNetice.BackColor = Color.FromArgb(238, 243, 249);
            this.pnlNetice.BorderStyle = BorderStyle.FixedSingle;
            this.pnlNetice.Controls.Add(this.lblNetice);
            this.pnlNetice.Location = new Point(20, 442);
            this.pnlNetice.Name = "pnlNetice";
            this.pnlNetice.Size = new Size(416, 80);
            this.pnlNetice.TabIndex = 11;

            this.lblNetice.Font = new Font("Segoe UI", 9.2F);
            this.lblNetice.ForeColor = Color.FromArgb(62, 82, 108);
            this.lblNetice.Location = new Point(10, 6);
            this.lblNetice.Name = "lblNetice";
            this.lblNetice.Size = new Size(394, 66);
            this.lblNetice.TabIndex = 0;
            this.lblNetice.Text = "Haradan və Haraya seçin, uyğun marşrutu işarələyib\n\"Kartı vur\" düyməsini sıxın.";
            this.lblNetice.TextAlign = ContentAlignment.MiddleLeft;

            // pageTarixce
            this.pageTarixce.BackColor = Color.FromArgb(220, 228, 238);
            this.pageTarixce.Controls.Add(this.pnlTarixce);
            this.pageTarixce.Dock = DockStyle.Fill;
            this.pageTarixce.Location = new Point(20, 18);
            this.pageTarixce.Name = "pageTarixce";
            this.pageTarixce.Size = new Size(940, 546);
            this.pageTarixce.TabIndex = 1;
            this.pageTarixce.Visible = false;

            this.pnlTarixce.BackColor = Color.White;
            this.pnlTarixce.BorderStyle = BorderStyle.FixedSingle;
            this.pnlTarixce.Controls.Add(this.lblCemi);
            this.pnlTarixce.Controls.Add(this.grid);
            this.pnlTarixce.Controls.Add(this.lblTarixceBasliq);
            this.pnlTarixce.Controls.Add(this.pnlTarixceBar);
            this.pnlTarixce.Dock = DockStyle.Fill;
            this.pnlTarixce.Location = new Point(0, 0);
            this.pnlTarixce.Name = "pnlTarixce";
            this.pnlTarixce.Size = new Size(940, 546);
            this.pnlTarixce.TabIndex = 0;

            this.pnlTarixceBar.BackColor = Color.FromArgb(18, 63, 109);
            this.pnlTarixceBar.Dock = DockStyle.Top;
            this.pnlTarixceBar.Location = new Point(0, 0);
            this.pnlTarixceBar.Name = "pnlTarixceBar";
            this.pnlTarixceBar.Size = new Size(938, 4);
            this.pnlTarixceBar.TabIndex = 0;

            this.lblTarixceBasliq.AutoSize = true;
            this.lblTarixceBasliq.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTarixceBasliq.ForeColor = Color.FromArgb(11, 48, 86);
            this.lblTarixceBasliq.Location = new Point(20, 16);
            this.lblTarixceBasliq.Name = "lblTarixceBasliq";
            this.lblTarixceBasliq.Size = new Size(125, 21);
            this.lblTarixceBasliq.TabIndex = 1;
            this.lblTarixceBasliq.Text = "Səfər tarixçəsi";

            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            altRowStyle.BackColor = Color.FromArgb(243, 246, 251);
            this.grid.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = Color.White;
            this.grid.BorderStyle = BorderStyle.FixedSingle;
            headerStyle.BackColor = Color.FromArgb(18, 63, 109);
            headerStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            this.grid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.grid.ColumnHeadersHeight = 36;
            this.grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new DataGridViewColumn[] {
                this.colTarix,
                this.colKart,
                this.colMarsrut,
                this.colHaradan,
                this.colHaraya,
                this.colQiymet,
                this.colUsul
            });
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 9F);
            cellStyle.ForeColor = Color.FromArgb(20, 35, 56);
            cellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = Color.FromArgb(11, 48, 86);
            this.grid.DefaultCellStyle = cellStyle;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Location = new Point(20, 48);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 30;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new Size(898, 444);
            this.grid.TabIndex = 2;

            this.colTarix.FillWeight = 18F;
            this.colTarix.HeaderText = "Tarix";
            this.colTarix.Name = "colTarix";
            this.colTarix.ReadOnly = true;

            this.colKart.FillWeight = 11F;
            this.colKart.HeaderText = "Kart";
            this.colKart.Name = "colKart";
            this.colKart.ReadOnly = true;

            this.colMarsrut.FillWeight = 22F;
            this.colMarsrut.HeaderText = "Marşrut";
            this.colMarsrut.Name = "colMarsrut";
            this.colMarsrut.ReadOnly = true;

            this.colHaradan.FillWeight = 14F;
            this.colHaradan.HeaderText = "Haradan";
            this.colHaradan.Name = "colHaradan";
            this.colHaradan.ReadOnly = true;

            this.colHaraya.FillWeight = 14F;
            this.colHaraya.HeaderText = "Haraya";
            this.colHaraya.Name = "colHaraya";
            this.colHaraya.ReadOnly = true;

            this.colQiymet.FillWeight = 9F;
            this.colQiymet.HeaderText = "Qiymət";
            this.colQiymet.Name = "colQiymet";
            this.colQiymet.ReadOnly = true;

            this.colUsul.FillWeight = 12F;
            this.colUsul.HeaderText = "Üsul";
            this.colUsul.Name = "colUsul";
            this.colUsul.ReadOnly = true;

            this.lblCemi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblCemi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCemi.ForeColor = Color.FromArgb(11, 48, 86);
            this.lblCemi.Location = new Point(20, 504);
            this.lblCemi.Name = "lblCemi";
            this.lblCemi.Size = new Size(600, 22);
            this.lblCemi.TabIndex = 3;
            this.lblCemi.Text = "Cəmi səfər: 0  |  Ümumi xərc: 0.00 AZN";

            // pageMarsrutlar
            this.pageMarsrutlar.BackColor = Color.FromArgb(220, 228, 238);
            this.pageMarsrutlar.Controls.Add(this.pnlMarsrutlar);
            this.pageMarsrutlar.Dock = DockStyle.Fill;
            this.pageMarsrutlar.Location = new Point(20, 18);
            this.pageMarsrutlar.Name = "pageMarsrutlar";
            this.pageMarsrutlar.Size = new Size(940, 546);
            this.pageMarsrutlar.TabIndex = 2;
            this.pageMarsrutlar.Visible = false;

            this.pnlMarsrutlar.BackColor = Color.White;
            this.pnlMarsrutlar.BorderStyle = BorderStyle.FixedSingle;
            this.pnlMarsrutlar.Controls.Add(this.tree);
            this.pnlMarsrutlar.Controls.Add(this.lblButunBasliq);
            this.pnlMarsrutlar.Controls.Add(this.pnlMarsrutlarBar);
            this.pnlMarsrutlar.Dock = DockStyle.Fill;
            this.pnlMarsrutlar.Location = new Point(0, 0);
            this.pnlMarsrutlar.Name = "pnlMarsrutlar";
            this.pnlMarsrutlar.Size = new Size(940, 546);
            this.pnlMarsrutlar.TabIndex = 0;

            this.pnlMarsrutlarBar.BackColor = Color.FromArgb(18, 63, 109);
            this.pnlMarsrutlarBar.Dock = DockStyle.Top;
            this.pnlMarsrutlarBar.Location = new Point(0, 0);
            this.pnlMarsrutlarBar.Name = "pnlMarsrutlarBar";
            this.pnlMarsrutlarBar.Size = new Size(938, 4);
            this.pnlMarsrutlarBar.TabIndex = 0;

            this.lblButunBasliq.AutoSize = true;
            this.lblButunBasliq.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblButunBasliq.ForeColor = Color.FromArgb(11, 48, 86);
            this.lblButunBasliq.Location = new Point(20, 16);
            this.lblButunBasliq.Name = "lblButunBasliq";
            this.lblButunBasliq.Size = new Size(280, 21);
            this.lblButunBasliq.TabIndex = 1;
            this.lblButunBasliq.Text = "Bütün avtobus və metro marşrutları";

            this.tree.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.tree.BorderStyle = BorderStyle.FixedSingle;
            this.tree.Font = new Font("Segoe UI", 9.8F);
            this.tree.ItemHeight = 24;
            this.tree.Location = new Point(20, 48);
            this.tree.Name = "tree";
            this.tree.Size = new Size(898, 476);
            this.tree.TabIndex = 2;

            // Form1
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(220, 228, 238);
            this.ClientSize = new Size(980, 680);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTabs);
            this.Controls.Add(this.pnlHeader);
            this.Font = new Font("Segoe UI", 9.2F);
            this.MinimumSize = new Size(996, 719);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Bakı İctimai Nəqliyyat Sistemi";
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTabs.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pageEsas.ResumeLayout(false);
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMebleg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIlkinBalans)).EndInit();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.pnlSeciliKart.ResumeLayout(false);
            this.pnlNetice.ResumeLayout(false);
            this.pageTarixce.ResumeLayout(false);
            this.pnlTarixce.ResumeLayout(false);
            this.pnlTarixce.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.pageMarsrutlar.ResumeLayout(false);
            this.pnlMarsrutlar.ResumeLayout(false);
            this.pnlMarsrutlar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblBasliq;
        private Label lblTarif;

        private Panel pnlTabs;
        private Button btnTabEsas;
        private Button btnTabTarixce;
        private Button btnTabMarsrutlar;
        private Panel pnlTabAltXett;

        private Panel pnlContent;

        private Panel pageEsas;
        private Panel pnlSol;
        private Panel pnlSolBar;
        private Label lblKartlarBasliq;
        private ListBox lstKartlar;
        private Panel pnlLine1;
        private Label lblBalansBasliq;
        private Label lblOdenisUsulu;
        private ComboBox cmbOdenisUsulu;
        private Label lblOdenisInfo;
        private TextBox txtOdenisInfo;
        private Label lblMebleg;
        private NumericUpDown numMebleg;
        private Button btnBalansArtir;
        private Panel pnlLine2;
        private Label lblYeniKartBasliq;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblTelNumune;
        private Label lblIlkinBalans;
        private NumericUpDown numIlkinBalans;
        private Label lblNovbetiNomre;
        private Button btnYeniKart;

        private Panel pnlSag;
        private Panel pnlSagBar;
        private Label lblSeferBasliq;
        private Label lblHaradan;
        private ComboBox cmbHaradan;
        private Label lblHaraya;
        private ComboBox cmbHaraya;
        private Label lblMarsrutlarBasliq;
        private Button btnYerdeyis;
        private ListBox lstMarsrutlar;
        private Panel pnlSeciliKart;
        private Label lblSeciliKart;
        private Button btnKartiVur;
        private Panel pnlNetice;
        private Label lblNetice;

        private Panel pageTarixce;
        private Panel pnlTarixce;
        private Panel pnlTarixceBar;
        private Label lblTarixceBasliq;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colTarix;
        private DataGridViewTextBoxColumn colKart;
        private DataGridViewTextBoxColumn colMarsrut;
        private DataGridViewTextBoxColumn colHaradan;
        private DataGridViewTextBoxColumn colHaraya;
        private DataGridViewTextBoxColumn colQiymet;
        private DataGridViewTextBoxColumn colUsul;
        private Label lblCemi;

        private Panel pageMarsrutlar;
        private Panel pnlMarsrutlar;
        private Panel pnlMarsrutlarBar;
        private Label lblButunBasliq;
        private TreeView tree;
    }
}