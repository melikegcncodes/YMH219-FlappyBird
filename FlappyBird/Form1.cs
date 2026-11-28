using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private double dikeyHiz;
        private int skor;
        private bool engel1PuanVerildi;
        private bool engel2PuanVerildi;
        private int engel1BaslangicX;
        private int engel2BaslangicX;
        public Form1()
        {
            InitializeComponent();
            engel1BaslangicX = pnlEngel1Ust.Left;
            engel2BaslangicX = pnlEngel2Ust.Left;
        }

        private void pnlOyun_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnYeniOyun_Click(object sender, EventArgs e)
        {
            picKus.Top = 150;
            dikeyHiz = 0;
            pnlEngel1Ust.Left = engel1BaslangicX;
            pnlEngel1Alt.Left = engel1BaslangicX;
            pnlEngel2Ust.Left = engel2BaslangicX;
            pnlEngel2Alt.Left = engel2BaslangicX;
            skor = 0;
            lblSkor.Text = "Skor: 0";
            engel1PuanVerildi = false;
            engel2PuanVerildi = false;
            tmrOyun.Start();
        }

        private void tmrOyun_Tick(object sender, EventArgs e)
        {
            dikeyHiz += 0.5;
            picKus.Top += Convert.ToInt32(dikeyHiz);
            pnlEngel1Ust.Left -= 3;
            pnlEngel1Alt.Left -= 3;
            pnlEngel2Ust.Left -= 3;
            pnlEngel2Alt.Left -= 3;

            if (pnlEngel1Ust.Right <= 0)
            {
                pnlEngel1Ust.Left = pnlOyun.ClientSize.Width;
                pnlEngel1Alt.Left = pnlOyun.ClientSize.Width;
                engel1PuanVerildi = false;
            }
            if (pnlEngel2Ust.Right <= 0)
            {
                pnlEngel2Ust.Left = pnlOyun.ClientSize.Width;
                pnlEngel2Alt.Left = pnlOyun.ClientSize.Width;
                engel2PuanVerildi = false;
            }

            if (picKus.Bottom >= pnlZemin.Top)
            {
                picKus.Top = pnlZemin.Top - picKus.Height;
                tmrOyun.Stop();
                MessageBox.Show("Game Over");
            }
            else if (picKus.Bounds.IntersectsWith(pnlEngel1Ust.Bounds)
                || picKus.Bounds.IntersectsWith(pnlEngel1Alt.Bounds)
                || picKus.Bounds.IntersectsWith(pnlEngel2Ust.Bounds)
                || picKus.Bounds.IntersectsWith(pnlEngel2Alt.Bounds))
            {
                tmrOyun.Stop();
                MessageBox.Show("Game Over");
            }
            if (!tmrOyun.Enabled)
            {
                return;
            }

            if (!engel1PuanVerildi && pnlEngel1Ust.Right <= picKus.Left)
            {
                skor++;
                engel1PuanVerildi = true;
            }

            if (!engel2PuanVerildi && pnlEngel2Ust.Right <= picKus.Left)
            {
                skor++;
                engel2PuanVerildi = true;
            }

            lblSkor.Text = $"Skor: {skor}";
        }


        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (tmrOyun.Enabled && e.KeyCode == Keys.Space)
            {
                dikeyHiz = -8;
                e.SuppressKeyPress = true;
            }
        }
    }
}
