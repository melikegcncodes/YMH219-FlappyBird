using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird
{
    // Aynı hizadaki üst ve alt engeli birlikte hareket ettirir, çarpışmayı ve geçişi kontrol eder.
    public class EngelCifti
    {
        private readonly Panel ust;
        private readonly Panel alt;
        private readonly int baslangicX;

        public bool PuanVerildi { get; private set; }

        public EngelCifti(Panel ust, Panel alt)
        {
            this.ust = ust;
            this.alt = alt;
            baslangicX = ust.Left;
        }

        public void Sifirla()
        {
            KonumAyarla(baslangicX);
            PuanVerildi = false;
        }

        // Engeli sola kaydırır; ekranın solundan tamamen çıkınca sağ kenara geri taşır.
        public void SolaKaydir(int miktar, int alanGenisligi)
        {
            KonumAyarla(ust.Left - miktar);

            if (ust.Right <= 0)
            {
                KonumAyarla(alanGenisligi);
                PuanVerildi = false;
            }
        }

        public bool CarptiMi(Rectangle kus)
        {
            return kus.IntersectsWith(ust.Bounds) || kus.IntersectsWith(alt.Bounds);
        }

        // Kuş engeli ilk kez tamamen geçtiğinde true döner; aynı geçiş için bir kez puan verilir.
        public bool GecildiMi(Rectangle kus)
        {
            if (PuanVerildi || ust.Right > kus.Left) return false;

            PuanVerildi = true;
            return true;
        }

        private void KonumAyarla(int x)
        {
            ust.Left = x;
            alt.Left = x;
        }
    }
}
