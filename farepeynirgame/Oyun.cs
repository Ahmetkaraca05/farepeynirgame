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
    public partial class Oyun : Form
    {
        
     int hamleSayisi = 0;

        public Oyun()
        {
            InitializeComponent();
        }

        private void Oyun_Load(object sender, EventArgs e)
        {
            
            this.Focus();
        }

        private void Oyun_KeyDown(object sender, KeyEventArgs e)
        {
           int gidilecekMesafe = 50; 
          int xYonu = 0;
          int yYonu = 0;

            
          if (e.KeyCode == Keys.W) yYonu = -1;     
         else if (e.KeyCode == Keys.S) yYonu = 1;  
            else if (e.KeyCode == Keys.A) xYonu = -1; 
            else if (e.KeyCode == Keys.D) xYonu = 1;  
            else return; 

            
           
            for (int i = 0; i < gidilecekMesafe; i++)
            {
                
                if (HareketEdebilirMi(farebox.Left + xYonu, farebox.Top + yYonu))
                {
                    
                    farebox.Left += xYonu;
                    farebox.Top += yYonu;


                    if (farebox.Bounds.IntersectsWith(peynirBox.Bounds))
                    {
                        hamleSayisi++;
                     label1.Text = hamleSayisi.ToString();

                MessageBox.Show("Tebrikler!!! Peyniri yediniz \n Toplam Hamle: " + hamleSayisi, "BAŞARDINIZ");

                        this.Close(); 
                        return; 
                    }
                }
                else
                {
                  
                    break;
                }
            }

           
            HamleGuncelle();
        }

        
        private bool HareketEdebilirMi(int yeniX, int yeniY)
        {
            
            if (yeniX < 0 || yeniY < 0 ||
                yeniX + farebox.Width > this.ClientSize.Width ||
                yeniY + farebox.Height > this.ClientSize.Height)
            {
                return false;
            }

            
            
         int  tolerans = 1; 

         Rectangle hayaliKutu = new Rectangle(
                yeniX + tolerans,
                yeniY + tolerans,
                farebox.Width - (tolerans),
                farebox.Height - (tolerans)
            );

            
            foreach (Control nesne in this.Controls)
            {
               
                if (nesne is PictureBox && nesne != farebox && nesne.Name != "peynirBox")
                {
                   
                    if (hayaliKutu.IntersectsWith(nesne.Bounds))
                    {
                       return false; 
                    }
                }
            }

         return true; 

        }

       
        private void HamleGuncelle()
        {
        hamleSayisi++;
           label1.Text = hamleSayisi.ToString();
        }
    }
}