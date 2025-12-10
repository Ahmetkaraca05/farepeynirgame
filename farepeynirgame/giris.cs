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
    public partial class giris : Form
    {
        public giris()
        {
            InitializeComponent();
        }

        private void giris_Load(object sender, EventArgs e)
        {

        }

        private void kullanıcı_buton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fareyle peyniri yakalayın!!!");
            MessageBox.Show("W,A,S,D ile fareyi yönetmeye başlayın!!!");
            Oyun o = new Oyun();
            o.Show();
           
        }

        private void pc_button_Click(object sender, EventArgs e)
        {
            MessageBox.Show(" Bilgisayarın Fareyle peyniri yakalamasını izleyin!!!!");
            MessageBox.Show(" TC2 butonuna basarak oyunu başlatın!!!!");
            pc_oyun po = new pc_oyun();
            po.Show();
            

        }
    }
}
