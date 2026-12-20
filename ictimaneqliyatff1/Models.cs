using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace ictimaneqliyatff1
{
    public class Card
    {
        public string Number { get; set; }
        public string Type { get; set; }
        public decimal Balance { get; set; }

        public override string ToString()
        {
            return Number + " (" + Type + ") — " + Balance.ToString("0.00") + " AZN";
        }
    }

    public class Ride
    {
        public DateTime Date { get; set; }
        public string CardNumber { get; set; }
        public string Line { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public decimal Price { get; set; }
        public string PaymentMethod { get; set; }
    }

    public class AppData
    {
        public string Owner { get; set; }
        public List<Card> Cards { get; set; }
        public List<Ride> Rides { get; set; }

        public AppData()
        {
            Owner = "";
            Cards = new List<Card>();
            Rides = new List<Ride>();
        }
    }

    public static class Metro
    {
        public static readonly Dictionary<string, string[]> Lines = new Dictionary<string, string[]>
        {
            {
                "M1 Qırmızı xətt",
                new string[]
                {
                    "İçərişəhər", "Sahil", "28 May", "Gənclik", "Nəriman Nərimanov",
                    "Ulduz", "Koroğlu", "Qara Qarayev", "Neftçilər",
                    "Xalqlar Dostluğu", "Əhmədli", "Həzi Aslanov"
                }
            },
            {
                "M2 Yaşıl xətt",
                new string[]
                {
                    "Dərnəgül", "Azadlıq prospekti", "Nəsimi", "Memar Əcəmi",
                    "20 Yanvar", "İnşaatçılar", "Elmlər Akademiyası", "Nizami",
                    "28 May", "Gənclik", "Nəriman Nərimanov", "Ulduz", "Koroğlu",
                    "Qara Qarayev", "Neftçilər", "Xalqlar Dostluğu", "Əhmədli", "Həzi Aslanov"
                }
            },
            {
                "M2 Xətai qolu",
                new string[]
                {
                    "Cəfər Cabbarlı", "Şah İsmayıl Xətai"
                }
            },
            {
                "M3 Bənövşəyi xətt",
                new string[]
                {
                    "Xocəsən", "Avtovağzal", "Memar Əcəmi", "8 Noyabr"
                }
            }
        };
    }

    public static class Storage
    {
        private static readonly string FilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "data.xml");

        public static AppData Load()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(AppData));
                    using (StreamReader sr = new StreamReader(FilePath, Encoding.UTF8))
                    {
                        AppData loaded = serializer.Deserialize(sr) as AppData;
                        if (loaded != null)
                        {
                            if (loaded.Owner == null) loaded.Owner = "";
                            if (loaded.Cards == null) loaded.Cards = new List<Card>();
                            if (loaded.Rides == null) loaded.Rides = new List<Ride>();
                            foreach (Ride r in loaded.Rides)
                            {
                                if (string.IsNullOrEmpty(r.PaymentMethod))
                                    r.PaymentMethod = "Kart";
                            }
                            return loaded;
                        }
                    }
                }
                catch
                {
                    // Fayl oxunmazsa ilkin məlumatla davam et
                }
            }

            AppData fresh = new AppData();
            fresh.Cards.Add(new Card { Number = "BK-1001", Type = "Adi", Balance = 5.00m });
            fresh.Cards.Add(new Card { Number = "BK-1002", Type = "Tələbə", Balance = 5.00m });
            return fresh;
        }

        public static void Save(AppData data)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(AppData));
                using (StreamWriter sw = new StreamWriter(FilePath, false, Encoding.UTF8))
                {
                    serializer.Serialize(sw, data);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumat yadda saxlanılarkən xəta baş verdi: " + ex.Message);
            }
        }

        public static string GenerateNextCardNumber(AppData data)
        {
            int maxNum = 1000;
            if (data != null && data.Cards != null)
            {
                foreach (Card c in data.Cards)
                {
                    if (string.IsNullOrEmpty(c.Number)) continue;
                    Match m = Regex.Match(c.Number.Trim(), @"^BK-(\d+)$", RegexOptions.IgnoreCase);
                    if (m.Success)
                    {
                        int val;
                        if (int.TryParse(m.Groups[1].Value, out val) && val > maxNum)
                            maxNum = val;
                    }
                }
            }

            int next = maxNum + 1;
            string candidate = "BK-" + next.ToString();
            while (data != null && data.Cards != null &&
                   data.Cards.Any(c => !string.IsNullOrEmpty(c.Number) &&
                                       c.Number.Equals(candidate, StringComparison.OrdinalIgnoreCase)))
            {
                next++;
                candidate = "BK-" + next.ToString();
            }

            return candidate;
        }
    }

    // Balans artırma pəncərəsi (m10 / Birbank / Bank kartı)
    public class PaymentDialog : Form
    {
        public string SelectedMethod { get; private set; }
        public string AccountInfo { get; private set; }

        private Panel pnlM10;
        private Panel pnlBirbank;
        private Panel pnlCard;
        private Label lblInputCaption;
        private Panel pnlInputWrap;
        private TextBox txtAccount;

        private readonly Color NavyDark = Color.FromArgb(11, 48, 86);
        private readonly Color M10Green = Color.FromArgb(0, 168, 120);
        private readonly Color BirbankRed = Color.FromArgb(217, 38, 50);
        private readonly Color BankBlue = Color.FromArgb(18, 63, 109);
        private readonly Color BorderMuted = Color.FromArgb(204, 214, 228);

        public PaymentDialog(string cardNumber, decimal amount)
        {
            SelectedMethod = "m10";
            AccountInfo = "";

            Text = "Balans artırma";
            ClientSize = new Size(416, 304);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(240, 244, 250);
            Font = new Font("Segoe UI", 9.5F);
            DoubleBuffered = true;

            Panel pnlHead = new Panel();
            pnlHead.BackColor = NavyDark;
            pnlHead.Dock = DockStyle.Top;
            pnlHead.Height = 62;

            Label lblTitle = new Label();
            lblTitle.Text = "Ödəniş üsulunu seçin";
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 11);

            Label lblSub = new Label();
            lblSub.Text = cardNumber + "  •  +" + amount.ToString("0.00") + " AZN";
            lblSub.Font = new Font("Segoe UI", 9.2F);
            lblSub.ForeColor = Color.FromArgb(196, 216, 238);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(21, 35);

            pnlHead.Controls.Add(lblTitle);
            pnlHead.Controls.Add(lblSub);
            Controls.Add(pnlHead);

            pnlM10 = CreateMethodCard("m10", "Mobil cüzdan", M10Green, 20);
            pnlBirbank = CreateMethodCard("Birbank", "Tətbiq / kart", BirbankRed, 148);
            pnlCard = CreateMethodCard("Bank kartı", "Visa / Master", BankBlue, 276);

            Controls.Add(pnlM10);
            Controls.Add(pnlBirbank);
            Controls.Add(pnlCard);

            lblInputCaption = new Label();
            lblInputCaption.AutoSize = true;
            lblInputCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblInputCaption.ForeColor = NavyDark;
            lblInputCaption.Location = new Point(20, 166);
            Controls.Add(lblInputCaption);

            pnlInputWrap = new Panel();
            pnlInputWrap.BackColor = Color.White;
            pnlInputWrap.Location = new Point(20, 189);
            pnlInputWrap.Size = new Size(376, 32);
            pnlInputWrap.Paint += (s, e) =>
            {
                using (Pen p = new Pen(BorderMuted, 1))
                    e.Graphics.DrawRectangle(p, 0, 0, pnlInputWrap.Width - 1, pnlInputWrap.Height - 1);
            };

            txtAccount = new TextBox();
            txtAccount.BorderStyle = BorderStyle.None;
            txtAccount.Font = new Font("Segoe UI", 10F);
            txtAccount.ForeColor = Color.FromArgb(20, 35, 56);
            txtAccount.Location = new Point(10, 6);
            txtAccount.Width = 356;
            pnlInputWrap.Controls.Add(txtAccount);
            pnlInputWrap.Click += (s, e) => txtAccount.Focus();
            Controls.Add(pnlInputWrap);

            Label lblDemo = new Label();
            lblDemo.Text = "Sınaq rejimi — real ödəniş tutulmur.";
            lblDemo.Font = new Font("Segoe UI", 8.2F);
            lblDemo.ForeColor = Color.FromArgb(108, 122, 142);
            lblDemo.AutoSize = true;
            lblDemo.Location = new Point(20, 227);
            Controls.Add(lblDemo);

            Button btnCancel = new Button();
            btnCancel.Text = "Ləğv et";
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = BorderMuted;
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = Color.FromArgb(55, 70, 90);
            btnCancel.Font = new Font("Segoe UI", 9.5F);
            btnCancel.Location = new Point(142, 252);
            btnCancel.Size = new Size(102, 36);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCancel);

            Button btnConfirm = new Button();
            btnConfirm.Text = "Ödənişi təsdiqlə";
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.BackColor = Color.FromArgb(34, 150, 84);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirm.Location = new Point(254, 252);
            btnConfirm.Size = new Size(142, 36);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Click += BtnConfirm_Click;
            Controls.Add(btnConfirm);

            AcceptButton = btnConfirm;
            CancelButton = btnCancel;

            SelectMethod("m10");
        }

        private Panel CreateMethodCard(string title, string sub, Color accent, int x)
        {
            Panel p = new Panel();
            p.Size = new Size(120, 72);
            p.Location = new Point(x, 78);
            p.BackColor = Color.White;
            p.Cursor = Cursors.Hand;
            p.Tag = title;

            Panel bar = new Panel();
            bar.BackColor = accent;
            bar.Dock = DockStyle.Top;
            bar.Height = 5;

            Label lblT = new Label();
            lblT.Text = title;
            lblT.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblT.ForeColor = accent;
            lblT.AutoSize = false;
            lblT.TextAlign = ContentAlignment.MiddleCenter;
            lblT.Location = new Point(4, 16);
            lblT.Size = new Size(112, 24);
            lblT.Cursor = Cursors.Hand;

            Label lblS = new Label();
            lblS.Text = sub;
            lblS.Font = new Font("Segoe UI", 8.2F);
            lblS.ForeColor = Color.FromArgb(95, 110, 128);
            lblS.AutoSize = false;
            lblS.TextAlign = ContentAlignment.MiddleCenter;
            lblS.Location = new Point(4, 41);
            lblS.Size = new Size(112, 18);
            lblS.Cursor = Cursors.Hand;

            EventHandler onClick = (s, e) => SelectMethod(title);
            p.Click += onClick;
            bar.Click += onClick;
            lblT.Click += onClick;
            lblS.Click += onClick;

            p.Paint += (s, e) =>
            {
                bool active = (SelectedMethod == title);
                using (Pen pen = new Pen(active ? accent : BorderMuted, active ? 2 : 1))
                {
                    int off = active ? 1 : 0;
                    e.Graphics.DrawRectangle(pen, off, off, p.Width - 1 - off * 2, p.Height - 1 - off * 2);
                }
            };

            p.Controls.Add(lblS);
            p.Controls.Add(lblT);
            p.Controls.Add(bar);
            return p;
        }

        private void SelectMethod(string method)
        {
            SelectedMethod = method;

            pnlM10.BackColor = method == "m10" ? Color.FromArgb(232, 250, 244) : Color.White;
            pnlBirbank.BackColor = method == "Birbank" ? Color.FromArgb(254, 236, 238) : Color.White;
            pnlCard.BackColor = method == "Bank kartı" ? Color.FromArgb(234, 242, 252) : Color.White;

            if (method == "m10")
            {
                lblInputCaption.Text = "m10 telefon nömrəsi:";
                txtAccount.Text = "050 123 45 67";
            }
            else if (method == "Birbank")
            {
                lblInputCaption.Text = "Birbank kartın son 4 rəqəmi:";
                txtAccount.Text = "4219";
            }
            else
            {
                lblInputCaption.Text = "Bank kartının son 4 rəqəmi:";
                txtAccount.Text = "8841";
            }

            pnlM10.Invalidate();
            pnlBirbank.Invalidate();
            pnlCard.Invalidate();
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccount.Text))
            {
                MessageBox.Show("Məlumatı daxil edin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccount.Focus();
                return;
            }

            AccountInfo = txtAccount.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}