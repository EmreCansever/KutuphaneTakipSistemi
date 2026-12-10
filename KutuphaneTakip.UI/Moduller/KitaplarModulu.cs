using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneTakip.Business;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.UI.Formlar;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Moduller
{
    /// <summary>Kitap listesi: arama, gruplama, ekleme/düzenleme/silme. Rafta kalmayan kitaplar renklendirilir.</summary>
    public class KitaplarModulu : ModulTemeli
    {
        private readonly GridControl izgara;
        private readonly GridView gorunum;
        private bool sutunlarHazir;

        public KitaplarModulu(KutuphaneUygulamasi uygulama) : base(uygulama)
        {
            (izgara, gorunum) = IzgaraYardimcisi.Olustur();
            Controls.Add(izgara);
            IzgaraYardimcisi.CiftTiklama(gorunum, Duzenle);
            gorunum.RowStyle += (s, e) =>
            {
                if (e.RowHandle >= 0 && gorunum.GetRow(e.RowHandle) is KitapListeOgesi k && k.Mevcut == 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(255, 235, 238);
                    e.HighPriority = true;
                }
            };
        }

        public override string Baslik => "Kitaplar";
        public override bool KayitIslemleriVar => true;
        public override GridControl AnaIzgara => izgara;

        public override void Yenile()
        {
            izgara.DataSource = Uygulama.Kitaplar.Listele();
            if (!sutunlarHazir)
            {
                IzgaraYardimcisi.Sutunlar(gorunum,
                    (nameof(KitapListeOgesi.Isbn), "ISBN"),
                    (nameof(KitapListeOgesi.Ad), "Kitap Adı"),
                    (nameof(KitapListeOgesi.Yazar), "Yazar"),
                    (nameof(KitapListeOgesi.Kategori), "Kategori"),
                    (nameof(KitapListeOgesi.Yayinevi), "Yayınevi"),
                    (nameof(KitapListeOgesi.YayinYili), "Yıl"),
                    (nameof(KitapListeOgesi.SayfaSayisi), "Sayfa"),
                    (nameof(KitapListeOgesi.RafNo), "Raf"),
                    (nameof(KitapListeOgesi.Stok), "Stok"),
                    (nameof(KitapListeOgesi.Mevcut), "Rafta"),
                    (nameof(KitapListeOgesi.ToplamOdunc), "Toplam Ödünç"));
                sutunlarHazir = true;
            }
        }

        public override void Yeni()
        {
            using var form = new KitapForm(Uygulama);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                Yenile();
        }

        public override void Duzenle()
        {
            if (IzgaraYardimcisi.SeciliSatir<KitapListeOgesi>(gorunum) is not KitapListeOgesi secili)
                return;
            Guvenli(() =>
            {
                var kitap = Uygulama.Kitaplar.Getir(secili.Id);
                if (kitap == null)
                    return;
                using var form = new KitapForm(Uygulama, kitap);
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    Yenile();
            });
        }

        public override void Sil()
        {
            if (IzgaraYardimcisi.SeciliSatir<KitapListeOgesi>(gorunum) is not KitapListeOgesi secili)
                return;
            if (!Mesaj.Onay(FindForm(), $"\"{secili.Ad}\" kitabı silinsin mi?"))
                return;
            Guvenli(() =>
            {
                Uygulama.Kitaplar.Sil(secili.Id);
                Yenile();
            });
        }
    }
}
