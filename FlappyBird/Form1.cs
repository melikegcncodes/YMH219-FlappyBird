using System;
using System.Linq;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly OyunDurumu oyun = new OyunDurumu();
        private readonly EngelCifti[] engeller;

        public Form1()
        {
            InitializeComponent();
            engeller = new[]
            {
                new EngelCifti(pnlEngel1Ust, pnlEngel1Alt),
                new EngelCifti(pnlEngel2Ust, pnlEngel2Alt)
            };
        }

        private void pnlOyun_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnYeniOyun_Click(object sender, EventArgs e)
        {
            picKus.Top = OyunDurumu.KusBaslangicY;
            oyun.YeniOyun();
            foreach (EngelCifti engel in engeller)
            {
                engel.Sifirla();
            }
            lblSkor.Text = "Skor: 0";
            tmrOyun.Start();
        }

        private void tmrOyun_Tick(object sender, EventArgs e)
        {
            picKus.Top = Math.Max(0, picKus.Top + oyun.YerCekimiUygula());
            foreach (EngelCifti engel in engeller)
            {
                engel.SolaKaydir(OyunDurumu.EngelHizi, pnlOyun.ClientSize.Width);
            }

            if (picKus.Bottom >= pnlZemin.Top)
            {
                picKus.Top = pnlZemin.Top - picKus.Height;
                OyunuBitir();
                return;
            }

            if (engeller.Any(engel => engel.CarptiMi(picKus.Bounds)))
            {
                OyunuBitir();
                return;
            }

            foreach (EngelCifti engel in engeller)
            {
                if (engel.GecildiMi(picKus.Bounds)) oyun.PuanEkle();
            }
            lblSkor.Text = $"Skor: {oyun.Skor}";
        }

        private void OyunuBitir()
        {
            tmrOyun.Stop();
            oyun.Bitir();
            MessageBox.Show("Game Over");
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (tmrOyun.Enabled && e.KeyCode == Keys.Space)
            {
                oyun.Zipla();
                e.SuppressKeyPress = true;
            }
        }
    }
}
