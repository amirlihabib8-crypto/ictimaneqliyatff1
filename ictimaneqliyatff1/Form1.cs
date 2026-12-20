using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ictimaneqliyatff1
{
    public partial class Form1 : Form
    {
        // Tək standart gediş haqqı (tələbə endirimi yoxdur)
        decimal GedisHaqqi = 0.50m;

        // Məlumatların saxlandığı sadə mətn faylları
        string kartlarFayli = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kartlar.txt");
        string seferlerFayli = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "seferler.txt");

        // Proqramda istifadə olunan siyahılar
        List<Kart> kartlar = new List<Kart>();
        List<Marsrut> marsrutlar = new List<Marsrut>();
        List<Marsrut> tapilanMarsrutlar = new List<Marsrut>();

        int seferSayi = 0;
        decimal umumiXerc = 0;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();

            // 1. Metro və avtobus marşrutlarını siyahıya əlavə edirik
            MarsrutlariHazirla();

            // 2. Ödəniş üsullarını doldururuq
            cmbOdenisUsulu.Items.Add("Bank kartı");
            cmbOdenisUsulu.Items.Add("Birbank");
            cmbOdenisUsulu.Items.Add("m10");
            cmbOdenisUsulu.SelectedIndex = 0;

            // 3. Bütün dayanacaqları (metro + qəsəbələr) siyahıya yığırıq
            DayanacaqlariDoldur();
            AgaciDoldur();

            // 4. Kartları və səfər tarixçəsini fayldan oxuyuruq
            KartlariYukle();
            if (kartlar.Count == 0)
            {
                // İlk açılışda test etmək üçün 1 nümunə kart
                Kart numuneKart = new Kart();
                numuneKart.Nomre = "BK-1001";
                numuneKart.AdSoyad = "Əli Məmmədov";
                numuneKart.Telefon = "0501234567";
                numuneKart.Balans = 5.00m;
                kartlar.Add(numuneKart);
            }

            SeferleriYukle();
            KartlariGoster();
            SehifeAc(pageEsas, btnTabEsas);
        }

        // ---------------- MARŞRUTLAR (metro + Bakı qəsəbələri) ----------------
        private void MarsrutlariHazirla()
        {
            // Metro xətləri
            MarsrutElaveEt("M1 Qırmızı xətt (Metro)", new string[]
            {
                "İçərişəhər", "Sahil", "28 May", "Gənclik", "Nəriman Nərimanov",
                "Ulduz", "Koroğlu", "Qara Qarayev", "Neftçilər",
                "Xalqlar Dostluğu", "Əhmədli", "Həzi Aslanov"
            });

            MarsrutElaveEt("M2 Yaşıl xətt (Metro)", new string[]
            {
                "Dərnəgül", "Azadlıq prospekti", "Nəsimi", "Memar Əcəmi",
                "20 Yanvar", "İnşaatçılar", "Elmlər Akademiyası", "Nizami",
                "28 May", "Gənclik", "Nəriman Nərimanov", "Ulduz", "Koroğlu",
                "Qara Qarayev", "Neftçilər", "Xalqlar Dostluğu", "Əhmədli", "Həzi Aslanov"
            });

            MarsrutElaveEt("M3 Bənövşəyi xətt (Metro)", new string[]
            {
                "Xocəsən", "Avtovağzal", "Memar Əcəmi", "8 Noyabr"
            });

            // Avtobus marşrutları (Bakı qəsəbələri daxil — nümunə siyahı)
            MarsrutElaveEt("Avtobus H1 (Hava limanı xətti)", new string[]
            {
                "28 May", "Koroğlu", "Suraxanı", "Binə", "Hava limanı"
            });

            MarsrutElaveEt("Avtobus 136 (Mərdəkan - Şüvəlan)", new string[]
            {
                "Qara Qarayev", "Koroğlu", "Binə", "Şüvəlan", "Mərdəkan"
            });

            MarsrutElaveEt("Avtobus 107 (Buzovna - Maştağa)", new string[]
            {
                "Koroğlu", "Sabunçu", "Zabrat", "Maştağa", "Buzovna"
            });

            MarsrutElaveEt("Avtobus 141 (Buzovna - Bilgəh)", new string[]
            {
                "Koroğlu", "Buzovna", "Bilgəh"
            });

            MarsrutElaveEt("Avtobus 173 (Pirşağı - Nardaran)", new string[]
            {
                "Koroğlu", "Sabunçu", "Zabrat", "Pirşağı", "Nardaran"
            });

            MarsrutElaveEt("Avtobus 175 (Hövsan xətti)", new string[]
            {
                "28 May", "Xətai", "Əhmədli", "Həzi Aslanov", "Hövsan"
            });

            MarsrutElaveEt("Avtobus 140 (Bakıxanov - Qaraçuxur)", new string[]
            {
                "Neftçilər", "Bakıxanov", "Suraxanı", "Qaraçuxur", "Yeni Günəşli"
            });

            MarsrutElaveEt("Avtobus 64 (Yeni Günəşli - Əhmədli)", new string[]
            {
                "Xalqlar Dostluğu", "Əhmədli", "Köhnə Günəşli", "Yeni Günəşli"
            });

            MarsrutElaveEt("Avtobus 40 (Sabunçu - Əmircan - Suraxanı)", new string[]
            {
                "Nəriman Nərimanov", "Bakıxanov", "Sabunçu", "Bülbülə", "Əmircan", "Suraxanı"
            });

            MarsrutElaveEt("Avtobus 113 (Qara Qarayev - Zabrat)", new string[]
            {
                "Qara Qarayev", "Bakıxanov", "Sabunçu", "Zabrat"
            });

            MarsrutElaveEt("Avtobus 125 (Bayıl - Lökbatan)", new string[]
            {
                "28 May", "Sahil", "Bayıl", "Bibiheybət", "Lökbatan"
            });

            MarsrutElaveEt("Avtobus 205 (Elmlər - Badamdar)", new string[]
            {
                "28 May", "İçərişəhər", "Elmlər Akademiyası", "Badamdar"
            });

            MarsrutElaveEt("Avtobus 119 (Biləcəri - Xırdalan - Masazır)", new string[]
            {
                "20 Yanvar", "Avtovağzal", "Biləcəri", "Xırdalan", "Masazır"
            });

            MarsrutElaveEt("Avtobus 108 (Binəqədi - Mehdiabad)", new string[]
            {
                "Azadlıq prospekti", "Dərnəgül", "Binəqədi", "Mehdiabad"
            });

            MarsrutElaveEt("Avtobus 199 (Xırdalan - Saray - Sumqayıt)", new string[]
            {
                "20 Yanvar", "Avtovağzal", "Xırdalan", "Saray", "Sumqayıt"
            });
        }

        private void MarsrutElaveEt(string ad, string[] dayanacaqlar)
        {
            Marsrut m = new Marsrut();
            m.Ad = ad;
            m.Dayanacaqlar = dayanacaqlar;
            marsrutlar.Add(m);
        }

        private void DayanacaqlariDoldur()
        {
            List<string> butunDayanacaqlar = new List<string>();

            for (int i = 0; i < marsrutlar.Count; i++)
            {
                string[] d = marsrutlar[i].Dayanacaqlar;
                for (int j = 0; j < d.Length; j++)
                {
                    if (!butunDayanacaqlar.Contains(d[j]))
                    {
                        butunDayanacaqlar.Add(d[j]);
                    }
                }
            }

            butunDayanacaqlar.Sort();

            cmbHaradan.Items.Clear();
            cmbHaraya.Items.Clear();

            for (int i = 0; i < butunDayanacaqlar.Count; i++)
            {
                cmbHaradan.Items.Add(butunDayanacaqlar[i]);
                cmbHaraya.Items.Add(butunDayanacaqlar[i]);
            }

            // Açılışda dərhal uyğun marşrutlar görünsün deyə
            cmbHaradan.SelectedItem = "Koroğlu";
            cmbHaraya.SelectedItem = "Binə";
        }

        private void AgaciDoldur()
        {
            tree.Nodes.Clear();

            for (int i = 0; i < marsrutlar.Count; i++)
            {
                Marsrut m = marsrutlar[i];
                TreeNode node = tree.Nodes.Add(m.Ad);
                node.NodeFont = new Font("Segoe UI", 9.8F, FontStyle.Bold);

                if (m.Ad.StartsWith("M1"))
                {
                    node.ForeColor = Color.FromArgb(192, 42, 42);
                }
                else if (m.Ad.StartsWith("M2"))
                {
                    node.ForeColor = Color.FromArgb(26, 134, 68);
                }
                else if (m.Ad.StartsWith("M3"))
                {
                    node.ForeColor = Color.FromArgb(124, 58, 173);
                }
                else
                {
                    node.ForeColor = Color.FromArgb(18, 63, 109);
                }

                for (int j = 0; j < m.Dayanacaqlar.Length; j++)
                {
                    TreeNode child = node.Nodes.Add(m.Dayanacaqlar[j]);
                    child.ForeColor = Color.FromArgb(51, 65, 85);
                }
            }

            tree.ExpandAll();
        }

        // ---------------- UYĞUN MARŞRUT AXTARIŞI ----------------
        private int DayanacaqIndeksi(Marsrut m, string axtarilan)
        {
            for (int i = 0; i < m.Dayanacaqlar.Length; i++)
            {
                if (m.Dayanacaqlar[i] == axtarilan)
                {
                    return i;
                }
            }
            return -1;
        }

        private void UygunMarsrutlariTap()
        {
            lstMarsrutlar.Items.Clear();
            tapilanMarsrutlar.Clear();

            if (cmbHaradan.SelectedIndex == -1 || cmbHaraya.SelectedIndex == -1)
            {
                return;
            }

            string haradan = cmbHaradan.Text;
            string haraya = cmbHaraya.Text;

            if (haradan == haraya)
            {
                NeticeGoster(false, "Haradan və Haraya eyni məntəqə ola bilməz.");
                return;
            }

            // Birbaşa marşrutları tapırıq
            for (int i = 0; i < marsrutlar.Count; i++)
            {
                Marsrut m = marsrutlar[i];
                int baslangic = DayanacaqIndeksi(m, haradan);
                int son = DayanacaqIndeksi(m, haraya);

                if (baslangic != -1 && son != -1)
                {
                    int say = Math.Abs(son - baslangic);
                    tapilanMarsrutlar.Add(m);
                    lstMarsrutlar.Items.Add(m.Ad + "  (" + say + " dayanacaq)");
                }
            }

            if (lstMarsrutlar.Items.Count > 0)
            {
                lstMarsrutlar.SelectedIndex = 0;
                lblNetice.ForeColor = Color.FromArgb(62, 82, 108);
                pnlNetice.BackColor = Color.FromArgb(238, 243, 249);
                lblNetice.Text = lstMarsrutlar.Items.Count + " uyğun marşrut tapıldı.\nSiyahıdan seçib \"Kartı vur\" düyməsini sıxın.";
            }
            else
            {
                // Birbaşa yoxdursa, 1 keçidlə gediş yolunu yoxlayırıq
                string kecid = KecidTap(haradan, haraya);
                if (kecid != "")
                {
                    NeticeGoster(false, "Birbaşa marşrut yoxdur.\n" + kecid);
                }
                else
                {
                    NeticeGoster(false, "Bu iki məntəqə arasında uyğun marşrut tapılmadı.");
                }
            }
        }

        private string KecidTap(string haradan, string haraya)
        {
            for (int i = 0; i < marsrutlar.Count; i++)
            {
                Marsrut birinci = marsrutlar[i];
                if (DayanacaqIndeksi(birinci, haradan) == -1)
                {
                    continue;
                }

                for (int j = 0; j < marsrutlar.Count; j++)
                {
                    if (i == j)
                    {
                        continue;
                    }

                    Marsrut ikinci = marsrutlar[j];
                    if (DayanacaqIndeksi(ikinci, haraya) == -1)
                    {
                        continue;
                    }

                    // İki marşrutun ortaq dayanacağını axtarırıq
                    for (int k = 0; k < birinci.Dayanacaqlar.Length; k++)
                    {
                        string ortaq = birinci.Dayanacaqlar[k];
                        if (ortaq == haradan || ortaq == haraya)
                        {
                            continue;
                        }

                        if (DayanacaqIndeksi(ikinci, ortaq) != -1)
                        {
                            return "Keçidlə: " + birinci.Ad + " → " + ortaq + " → " + ikinci.Ad;
                        }
                    }
                }
            }
            return "";
        }

        // ---------------- YOXLAMA (VALIDASİYA) METODLARI ----------------
        private bool AdSoyadDuzgundurmu(string adSoyad, out string xeta)
        {
            xeta = "";

            if (adSoyad == "")
            {
                xeta = "Ad və soyad boş ola bilməz!";
                return false;
            }

            string[] hisseler = adSoyad.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (hisseler.Length < 2)
            {
                xeta = "Həm ad, həm də soyad yazılmalıdır! (Məs: Əli Məmmədov)";
                return false;
            }

            for (int i = 0; i < adSoyad.Length; i++)
            {
                char c = adSoyad[i];
                if (!char.IsLetter(c) && c != ' ')
                {
                    xeta = "Ad və soyadda yalnız hərflər olmalıdır!";
                    return false;
                }
            }

            return true;
        }

        private bool TelefonDuzgundurmu(string daxilEdilen, out string temizTel, out string xeta)
        {
            temizTel = "";
            xeta = "";

            string tel = daxilEdilen.Trim();
            tel = tel.Replace(" ", "");
            tel = tel.Replace("-", "");
            tel = tel.Replace("(", "");
            tel = tel.Replace(")", "");

            if (tel == "")
            {
                xeta = "Telefon nömrəsi boş ola bilməz!";
                return false;
            }

            // +994501234567 və ya 994501234567 formasını 0501234567 edirik
            if (tel.StartsWith("+994"))
            {
                tel = "0" + tel.Substring(4);
            }
            else if (tel.StartsWith("994") && tel.Length == 12)
            {
                tel = "0" + tel.Substring(3);
            }

            // Hamısının rəqəm olub-olmadığını yoxlayırıq
            for (int i = 0; i < tel.Length; i++)
            {
                if (!char.IsDigit(tel[i]))
                {
                    xeta = "Telefon nömrəsi yalnız rəqəmlərdən ibarət olmalıdır!";
                    return false;
                }
            }

            // Azərbaycan nömrəsi 10 rəqəm olmalıdır (0XXXXXXXXX)
            if (tel.Length != 10)
            {
                xeta = "Azərbaycan nömrəsi 10 rəqəm olmalıdır! (Məs: 0501234567)";
                return false;
            }

            // Operator kodunu yoxlayırıq
            string prefiks = tel.Substring(0, 3);
            if (prefiks != "050" && prefiks != "051" && prefiks != "055" &&
                prefiks != "070" && prefiks != "077" && prefiks != "099" &&
                prefiks != "010" && prefiks != "060")
            {
                xeta = "Operator kodu yanlışdır!\nİcazə verilən kodlar: 050, 051, 055, 070, 077, 099, 010, 060";
                return false;
            }

            temizTel = tel;
            return true;
        }

        private bool BankKartDuzgundurmu(string daxilEdilen, out string temizKart, out string xeta)
        {
            temizKart = "";
            xeta = "";

            string kart = daxilEdilen.Trim();
            kart = kart.Replace(" ", "");
            kart = kart.Replace("-", "");

            if (kart == "")
            {
                xeta = "Bank kartının nömrəsi boş ola bilməz!";
                return false;
            }

            // Hamısının ədəd (rəqəm) olduğunu yoxlayırıq
            for (int i = 0; i < kart.Length; i++)
            {
                if (!char.IsDigit(kart[i]))
                {
                    xeta = "Kart nömrəsi yalnız ədədlərdən (rəqəmlərdən) ibarət olmalıdır!";
                    return false;
                }
            }

            // Tam 16 rəqəm olduğunu yoxlayırıq
            if (kart.Length != 16)
            {
                xeta = "Kart nömrəsi tam 16 rəqəmdən ibarət olmalıdır!";
                return false;
            }

            temizKart = kart;
            return true;
        }

        // ---------------- DÜYMƏLƏR ----------------
        private void btnYeniKart_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string xeta;

            if (!AdSoyadDuzgundurmu(adSoyad, out xeta))
            {
                MessageBox.Show(xeta, "Ad Soyad xətası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdSoyad.Focus();
                return;
            }

            string temizTel;
            if (!TelefonDuzgundurmu(txtTelefon.Text, out temizTel, out xeta))
            {
                MessageBox.Show(xeta, "Telefon nömrəsi xətası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }

            // Eyni telefon nömrəsi ilə təkrar kart açılmasın
            for (int i = 0; i < kartlar.Count; i++)
            {
                if (kartlar[i].Telefon == temizTel)
                {
                    MessageBox.Show("Bu telefon nömrəsi ilə artıq kart qeydiyyatdadır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            Kart yeniKart = new Kart();
            yeniKart.Nomre = YeniKartNomresiTap();
            yeniKart.AdSoyad = adSoyad;
            yeniKart.Telefon = temizTel;
            yeniKart.Balans = numIlkinBalans.Value;

            kartlar.Add(yeniKart);
            KartlariSaxla();
            KartlariGoster();

            // Yeni yaradılan kartı seçili et
            lstKartlar.SelectedIndex = lstKartlar.Items.Count - 1;

            txtAdSoyad.Clear();
            txtTelefon.Clear();
            numIlkinBalans.Value = 0;

            DutSesi(true);
            NeticeGoster(true, "Yeni kart yaradıldı: " + yeniKart.Nomre + "\nSahibi: " + yeniKart.AdSoyad + "  |  Tel: " + yeniKart.Telefon);
        }

        private void btnBalansArtir_Click(object sender, EventArgs e)
        {
            if (lstKartlar.SelectedIndex == -1)
            {
                MessageBox.Show("Əvvəlcə siyahıdan kart seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string usul = cmbOdenisUsulu.Text;
            string odenisMelumat = "";
            string xeta;

            if (usul == "m10")
            {
                string temizTel;
                if (!TelefonDuzgundurmu(txtOdenisInfo.Text, out temizTel, out xeta))
                {
                    MessageBox.Show(xeta, "m10 nömrə xətası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOdenisInfo.Focus();
                    return;
                }
                odenisMelumat = "m10 (" + temizTel + ")";
            }
            else
            {
                string temizKart;
                if (!BankKartDuzgundurmu(txtOdenisInfo.Text, out temizKart, out xeta))
                {
                    MessageBox.Show(xeta, "Kart nömrəsi xətası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOdenisInfo.Focus();
                    return;
                }
                string son4 = temizKart.Substring(12, 4);
                odenisMelumat = usul + " (**** " + son4 + ")";
            }

            Kart secili = kartlar[lstKartlar.SelectedIndex];
            decimal mebleg = numMebleg.Value;
            secili.Balans = secili.Balans + mebleg;

            KartlariSaxla();
            KartlariGoster();
            txtOdenisInfo.Clear();

            DutSesi(true);
            NeticeGoster(true,
                "Balans artırıldı: +" + mebleg.ToString("0.00") + " AZN\n" +
                "Ödəniş: " + odenisMelumat + "  |  Yeni balans: " + secili.Balans.ToString("0.00") + " AZN");
        }

        private void btnKartiVur_Click(object sender, EventArgs e)
        {
            if (lstKartlar.SelectedIndex == -1)
            {
                MessageBox.Show("Əvvəlcə soldan kart seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbHaradan.Text == cmbHaraya.Text)
            {
                MessageBox.Show("Haradan və Haraya eyni məntəqə ola bilməz!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lstMarsrutlar.SelectedIndex == -1 || tapilanMarsrutlar.Count == 0)
            {
                MessageBox.Show("Zəhmət olmasa uyğun bir marşrut seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kart seciliKart = kartlar[lstKartlar.SelectedIndex];
            Marsrut seciliMarsrut = tapilanMarsrutlar[lstMarsrutlar.SelectedIndex];

            if (seciliKart.Balans < GedisHaqqi)
            {
                DutSesi(false);
                NeticeGoster(false,
                    "Balans kifayət deyil! (" + seciliKart.Balans.ToString("0.00") + " AZN)\n" +
                    "Gediş haqqı: " + GedisHaqqi.ToString("0.00") + " AZN. Balansı artırın.");
                return;
            }

            seciliKart.Balans = seciliKart.Balans - GedisHaqqi;
            KartlariSaxla();

            string tarix = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            string haradan = cmbHaradan.Text;
            string haraya = cmbHaraya.Text;
            string usul = "Nəqliyyat kartı";

            // Səfəri cədvəlin ən üst sətrinə əlavə edirik
            grid.Rows.Insert(0, tarix, seciliKart.Nomre, seciliMarsrut.Ad, haradan, haraya, GedisHaqqi.ToString("0.00"), usul);
            seferSayi = seferSayi + 1;
            umumiXerc = umumiXerc + GedisHaqqi;
            CeminiYenile();
            SeferleriSaxla();
            KartlariGoster();

            int kod = rnd.Next(1000, 9999);
            DutSesi(true);
            NeticeGoster(true,
                "Keçid təsdiqləndi!  Bilet kodu: #" + kod + "\n" +
                seciliMarsrut.Ad + "\n" +
                haradan + " → " + haraya + "  |  Qalan: " + seciliKart.Balans.ToString("0.00") + " AZN");
        }

        private void btnYerdeyis_Click(object sender, EventArgs e)
        {
            int indeks = cmbHaradan.SelectedIndex;
            cmbHaradan.SelectedIndex = cmbHaraya.SelectedIndex;
            cmbHaraya.SelectedIndex = indeks;
        }

        // ---------------- HADİSƏLƏR (EVENTS) ----------------
        private void lstKartlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeciliKartiGoster();
        }

        private void cmbOdenisUsulu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOdenisUsulu.Text == "m10")
            {
                lblOdenisInfo.Text = "m10 telefon nömrəsi:";
            }
            else
            {
                lblOdenisInfo.Text = "Kart nömrəsi (16 rəqəm):";
            }
            txtOdenisInfo.Clear();
        }

        private void cmbHaradan_SelectedIndexChanged(object sender, EventArgs e)
        {
            UygunMarsrutlariTap();
        }

        private void cmbHaraya_SelectedIndexChanged(object sender, EventArgs e)
        {
            UygunMarsrutlariTap();
        }

        private void btnTabEsas_Click(object sender, EventArgs e)
        {
            SehifeAc(pageEsas, btnTabEsas);
        }

        private void btnTabTarixce_Click(object sender, EventArgs e)
        {
            SehifeAc(pageTarixce, btnTabTarixce);
        }

        private void btnTabMarsrutlar_Click(object sender, EventArgs e)
        {
            SehifeAc(pageMarsrutlar, btnTabMarsrutlar);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            KartlariSaxla();
            SeferleriSaxla();
        }

        // ---------------- KÖMƏKÇİ METODLAR ----------------
        private void SehifeAc(Panel acilacaq, Button aktivButon)
        {
            pageEsas.Visible = false;
            pageTarixce.Visible = false;
            pageMarsrutlar.Visible = false;

            acilacaq.Visible = true;
            acilacaq.BringToFront();

            Button[] butonlar = new Button[] { btnTabEsas, btnTabTarixce, btnTabMarsrutlar };
            for (int i = 0; i < butonlar.Length; i++)
            {
                if (butonlar[i] == aktivButon)
                {
                    butonlar[i].BackColor = Color.FromArgb(30, 86, 144);
                    butonlar[i].ForeColor = Color.White;
                    butonlar[i].Font = new Font("Segoe UI", 9.6F, FontStyle.Bold);
                }
                else
                {
                    butonlar[i].BackColor = Color.FromArgb(18, 63, 109);
                    butonlar[i].ForeColor = Color.FromArgb(190, 212, 236);
                    butonlar[i].Font = new Font("Segoe UI", 9.6F, FontStyle.Regular);
                }
            }

            pnlTabAltXett.Left = aktivButon.Left;
            pnlTabAltXett.Width = aktivButon.Width;
            pnlTabAltXett.BringToFront();
        }

        private string YeniKartNomresiTap()
        {
            int enBoyuk = 1000;

            for (int i = 0; i < kartlar.Count; i++)
            {
                string nomre = kartlar[i].Nomre;
                if (nomre.StartsWith("BK-"))
                {
                    string ededHissesi = nomre.Substring(3);
                    int eded;
                    if (int.TryParse(ededHissesi, out eded))
                    {
                        if (eded > enBoyuk)
                        {
                            enBoyuk = eded;
                        }
                    }
                }
            }

            return "BK-" + (enBoyuk + 1).ToString();
        }

        private void KartlariGoster()
        {
            int secili = lstKartlar.SelectedIndex;
            lstKartlar.Items.Clear();

            for (int i = 0; i < kartlar.Count; i++)
            {
                Kart k = kartlar[i];
                string setir = k.Nomre + " | " + k.AdSoyad + " | " + k.Telefon + " | " + k.Balans.ToString("0.00") + " AZN";
                lstKartlar.Items.Add(setir);
            }

            if (lstKartlar.Items.Count > 0)
            {
                if (secili < 0 || secili >= lstKartlar.Items.Count)
                {
                    secili = 0;
                }
                lstKartlar.SelectedIndex = secili;
            }

            SeciliKartiGoster();
            NovbetiNomreniGoster();
        }

        private void SeciliKartiGoster()
        {
            int i = lstKartlar.SelectedIndex;
            if (i < 0 || i >= kartlar.Count)
            {
                lblSeciliKart.Text = "Seçili kart yoxdur.";
                return;
            }

            Kart k = kartlar[i];
            lblSeciliKart.Text =
                k.Nomre + "  —  " + k.AdSoyad + " (" + k.Telefon + ")\n" +
                "Balans: " + k.Balans.ToString("0.00") + " AZN  |  Gediş haqqı: " + GedisHaqqi.ToString("0.00") + " AZN";
        }

        private void NovbetiNomreniGoster()
        {
            lblNovbetiNomre.Text = "Növbəti kart nömrəsi: " + YeniKartNomresiTap() + " (avtomatik)";
        }

        private void CeminiYenile()
        {
            lblCemi.Text = "Cəmi səfər: " + seferSayi + "  |  Ümumi xərc: " + umumiXerc.ToString("0.00") + " AZN";
        }

        private void NeticeGoster(bool ugurlu, string mesaj)
        {
            if (ugurlu)
            {
                pnlNetice.BackColor = Color.FromArgb(226, 246, 233);
                lblNetice.ForeColor = Color.FromArgb(27, 132, 73);
            }
            else
            {
                pnlNetice.BackColor = Color.FromArgb(254, 235, 235);
                lblNetice.ForeColor = Color.FromArgb(192, 48, 56);
            }
            lblNetice.Text = mesaj;
        }

        private void DutSesi(bool ugurlu)
        {
            try
            {
                if (ugurlu)
                {
                    Console.Beep(1040, 120);
                }
                else
                {
                    Console.Beep(360, 120);
                    Console.Beep(280, 160);
                }
            }
            catch
            {
            }
        }

        // ---------------- FAYLA YAZMA VƏ OXUMA ----------------
        private void KartlariSaxla()
        {
            try
            {
                List<string> setirler = new List<string>();
                for (int i = 0; i < kartlar.Count; i++)
                {
                    Kart k = kartlar[i];
                    string s = k.Nomre + "|" + k.AdSoyad + "|" + k.Telefon + "|" + k.Balans.ToString(CultureInfo.InvariantCulture);
                    setirler.Add(s);
                }
                File.WriteAllLines(kartlarFayli, setirler, Encoding.UTF8);
            }
            catch
            {
            }
        }

        private void KartlariYukle()
        {
            kartlar.Clear();
            if (!File.Exists(kartlarFayli))
            {
                return;
            }

            try
            {
                string[] setirler = File.ReadAllLines(kartlarFayli, Encoding.UTF8);
                for (int i = 0; i < setirler.Length; i++)
                {
                    string[] hisseler = setirler[i].Split('|');
                    if (hisseler.Length == 4)
                    {
                        decimal balans;
                        if (decimal.TryParse(hisseler[3], NumberStyles.Any, CultureInfo.InvariantCulture, out balans))
                        {
                            Kart k = new Kart();
                            k.Nomre = hisseler[0];
                            k.AdSoyad = hisseler[1];
                            k.Telefon = hisseler[2];
                            k.Balans = balans;
                            kartlar.Add(k);
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private void SeferleriSaxla()
        {
            try
            {
                List<string> setirler = new List<string>();
                for (int i = 0; i < grid.Rows.Count; i++)
                {
                    DataGridViewRow row = grid.Rows[i];
                    string s =
                        row.Cells[0].Value + "|" +
                        row.Cells[1].Value + "|" +
                        row.Cells[2].Value + "|" +
                        row.Cells[3].Value + "|" +
                        row.Cells[4].Value + "|" +
                        row.Cells[5].Value + "|" +
                        row.Cells[6].Value;
                    setirler.Add(s);
                }
                File.WriteAllLines(seferlerFayli, setirler, Encoding.UTF8);
            }
            catch
            {
            }
        }

        private void SeferleriYukle()
        {
            grid.Rows.Clear();
            seferSayi = 0;
            umumiXerc = 0;

            if (!File.Exists(seferlerFayli))
            {
                return;
            }

            try
            {
                string[] setirler = File.ReadAllLines(seferlerFayli, Encoding.UTF8);
                for (int i = 0; i < setirler.Length; i++)
                {
                    string[] h = setirler[i].Split('|');
                    if (h.Length == 7)
                    {
                        grid.Rows.Add(h[0], h[1], h[2], h[3], h[4], h[5], h[6]);
                        seferSayi = seferSayi + 1;

                        decimal qiymet;
                        if (decimal.TryParse(h[5].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out qiymet))
                        {
                            umumiXerc = umumiXerc + qiymet;
                        }
                    }
                }
                CeminiYenile();
            }
            catch
            {
            }
        }
    }

    // ---------- Form1-in altında 2 kiçik sinif (ayrı Models.cs lazım deyil) ----------
    public class Kart
    {
        public string Nomre { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public decimal Balans { get; set; }
    }

    public class Marsrut
    {
        public string Ad { get; set; }
        public string[] Dayanacaqlar { get; set; }
    }
}