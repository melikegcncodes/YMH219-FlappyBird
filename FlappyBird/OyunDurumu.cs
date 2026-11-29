using System;

namespace FlappyBird
{
    // Oyunun skorunu, kuşun dikey hızını ve oyunun bitip bitmediğini tutar.
    public class OyunDurumu
    {
        public const double YerCekimi = 0.5;
        public const double ZiplamaHizi = -8;
        public const int EngelHizi = 3;
        public const int KusBaslangicY = 150;

        public double DikeyHiz { get; private set; }
        public int Skor { get; private set; }
        public bool OyunBitti { get; private set; } = true;

        public void YeniOyun()
        {
            DikeyHiz = 0;
            Skor = 0;
            OyunBitti = false;
        }

        // Her zamanlayıcı adımında hız yer çekimi kadar artar; kuşun ne kadar ineceği döndürülür.
        public int YerCekimiUygula()
        {
            DikeyHiz += YerCekimi;
            return Convert.ToInt32(DikeyHiz);
        }

        public void Zipla()
        {
            if (!OyunBitti) DikeyHiz = ZiplamaHizi;
        }

        public void PuanEkle()
        {
            if (!OyunBitti) Skor++;
        }

        public void Bitir()
        {
            OyunBitti = true;
        }
    }
}
