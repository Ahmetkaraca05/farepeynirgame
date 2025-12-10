using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace farepeynirgame
{
    public partial class pc_oyun : Form
    {
        List<Point> cozumYolu = new List<Point>();
        HashSet<string> ziyaretEdilenler = new HashSet<string>();
        Random rnd = new Random();

        int hedefNoktaSirasi = 0;
        int hiz = 5;
        int hamleSayisi = 0;

        public pc_oyun()
        {
            InitializeComponent();
        }

        private void pc_oyun_Load(object sender, EventArgs e)
        {
           
        }

        private void testcase2btn_Click(object sender, EventArgs e)
        {
            
            cozumYolu.Clear();
            ziyaretEdilenler.Clear();
            hedefNoktaSirasi = 0;
            hamleSayisi = 0;
            label1.Text = "0";

            
            cozumYolu.Add(new Point(fareboxpc.Left, fareboxpc.Top));

            
            bool yolBulundu = YolBul(fareboxpc.Left, fareboxpc.Top);

            if (yolBulundu)
            {
                MessageBox.Show("Test Case 2 başarılı :) Yol bulundu Fare peynire koşuyor !!!", "Başarılı");
               

                timer1.Interval = 15;
                timer1.Tick -= Timer1_Tick;
                timer1.Tick += Timer1_Tick;
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Yol Bulunamadı!!!!!!", "Hata");
            }
        }

      
        private bool YolBul(int x, int y)
        {
            Rectangle sanalFare = new Rectangle(x, y, fareboxpc.Width, fareboxpc.Height);
            if (sanalFare.IntersectsWith(peynirboxpc.Bounds))
            {
                return true;
            }

            int adim = 25;

            var yonler = new List<Point>
            {
                new Point(0, -adim),
                new Point(0, adim),
                new Point(-adim, 0),
                new Point(adim, 0)
            };

            yonler = yonler.OrderBy(a => rnd.Next()).ToList();

            foreach (var yon in yonler)
            {
                int yeniX = x + yon.X;
              int yeniY = y + yon.Y;

                string konumKey = (yeniX / 10) + "," + (yeniY / 10);

                if (!ziyaretEdilenler.Contains(konumKey))
                {
                    if (HareketEdebilirMi(yeniX, yeniY))
                    {
                        ziyaretEdilenler.Add(konumKey);
                        cozumYolu.Add(new Point(yeniX, yeniY));

                        if (YolBul(yeniX, yeniY))
                        {
                            return true;
                        }
                        cozumYolu.RemoveAt(cozumYolu.Count - 1);
                    }
                }
            }
            return false;
        }

      
        private bool HareketEdebilirMi(int x, int y)
        {
            if (x < 0 || y < 0 ||
                x + fareboxpc.Width > this.ClientSize.Width ||
                y + fareboxpc.Height > this.ClientSize.Height) return false;

            int tolerans = 5;

            Rectangle testKutusu = new Rectangle(
                x + tolerans,
                y + tolerans,
               fareboxpc.Width - (tolerans * 2),
              fareboxpc.Height - (tolerans * 2));

            foreach (Control nesne in this.Controls)
            {
                if (nesne is PictureBox && nesne != fareboxpc && nesne != peynirboxpc)
                {
     if (testKutusu.IntersectsWith(nesne.Bounds)) return false;
                }
            }
            return true;
        }

        
        private void Timer1_Tick(object sender, EventArgs e)
        {
            
            if (hedefNoktaSirasi >= cozumYolu.Count)
            {
                timer1.Stop();

    MessageBox.Show("Test Başarılı! Toplam Hamle: " + hamleSayisi, "Sonuç");

       this.Close();

                return;
            }

            Point hedef = cozumYolu[hedefNoktaSirasi];

         if (fareboxpc.Left < hedef.X) fareboxpc.Left += Math.Min(hiz, hedef.X - fareboxpc.Left);
        else if (fareboxpc.Left > hedef.X) fareboxpc.Left -= Math.Min(hiz, fareboxpc.Left - hedef.X);

       if (fareboxpc.Top < hedef.Y) fareboxpc.Top += Math.Min(hiz, hedef.Y - fareboxpc.Top);
        else if (fareboxpc.Top > hedef.Y) fareboxpc.Top -= Math.Min(hiz, fareboxpc.Top - hedef.Y);

            if (fareboxpc.Location == hedef)
            {
                hedefNoktaSirasi++;
                if (hedefNoktaSirasi > 1)
                {
                    hamleSayisi++;
                    label1.Text = hamleSayisi.ToString();
                }
            }
        }
    }
}
