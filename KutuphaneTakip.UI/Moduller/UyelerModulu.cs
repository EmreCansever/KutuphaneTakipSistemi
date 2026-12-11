using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneTakip.Business;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.UI.Formlar;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Moduller
{
    /// <summary>
    /// Üye listesi (üstte) ve seçilen üyenin ödünç geçmişi (altta) — ana/detay görünümü.
    /// Pasif üyeler gri, gecikmiş kitabı olan üyeler kırmızı gösterilir.
    /// </summary>
    public class UyelerModulu : ModulTemeli
    {
        private readonly GridControl izgara;
        private readonly GridView gorunum;
        private readonly GridControl gecmisIzgarasi;
        private readonly GridView gecmisGorunumu;
        private readonly GroupControl grpGecmis = new() { Text = "Seçili üyenin ödünç geçmişi", Dock = DockStyle.Fill };
        private bool sutunlarHazir;
        private bool gecmisSutunlariHazir;

        public UyelerModulu(KutuphaneUygulamasi uygulama) : base(uygulama)
        {
            (izgara, gorunum) = IzgaraYardimcisi.Olustur();
            (gecmisIzgarasi, gecmisGorunumu) = IzgaraYardimcisi.Olustur(aramaPaneli: false);
            gecmisGorunumu.OptionsView.ShowGroupPanel = false;
            grpGecmis.Controls.Add(gecmisIzgarasi);

            var bolucu = new SplitContainerControl
            {
                Dock = DockStyle.Fill,
                Horizontal = false,
                SplitterPosition = 420
            };
            bolucu.Panel1.Controls.Add(izgara);
            bolucu.Panel2.Controls.Add(grpGecmis);
            Controls.Add(bolucu);

            IzgaraYardimcisi.CiftTiklama(gorunum, Duzenle);
            gorunum.FocusedRowChanged += (s, e) => GecmisiGoster();
            gorunum.RowStyle += (s, e) =>
            {
                if (e.RowHandle < 0 || gorunum.GetRow(e.RowHandle) is not UyeListeOgesi u)
                    return;
                if (!u.AktifMi)
                {
                    e.Appearance.ForeColor = Color.Gray;
                    e.HighPriority = true;
                }
                else if (u.GecikmisKitap > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(255, 235, 238);
                    e.HighPriority = true;
                }
            };
            gecmisGorunumu.RowStyle += OduncSatirRengi.Uygula;
        }

        public override string Baslik => "Üyeler";
        public override bool KayitIslemleriVar => true;
        public override GridControl AnaIzgara => izgara;

        public override void Yenile()
        {
            izgara.DataSource = Uygulama.Uyeler.Listele();
            if (!sutunlarHazir)
            {
                IzgaraYardimcisi.Sutunlar(gorunum,
                    (nameof(UyeListeOgesi.UyeNo), "Üye No"),
                    (nameof(UyeListeOgesi.AdSoyad), "Ad Soyad"),
                    (nameof(UyeListeOgesi.UyelikTuruMetni), "Üyelik"),
                    (nameof(UyeListeOgesi.Telefon), "Telefon"),
                    (nameof(UyeListeOgesi.Eposta), "E-posta"),
                    (nameof(UyeListeOgesi.UyelikBaslangic), "Üyelik Başlangıcı"),
                    (nameof(UyeListeOgesi.AktifMi), "Aktif"),
                    (nameof(UyeListeOgesi.ElindekiKitap), "Elindeki"),
                    (nameof(UyeListeOgesi.GecikmisKitap), "Gecikmiş"),
                    (nameof(UyeListeOgesi.ToplamOdunc), "Toplam Ödünç"),
                    (nameof(UyeListeOgesi.ToplamCeza), "Toplam Ceza (₺)"));
                gorunum.Columns[nameof(UyeListeOgesi.ToplamCeza)].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gorunum.Columns[nameof(UyeListeOgesi.ToplamCeza)].DisplayFormat.FormatString = "n2";
                sutunlarHazir = true;
            }
            GecmisiGoster();
        }

        private void GecmisiGoster()
        {
            if (IzgaraYardimcisi.SeciliSatir<UyeListeOgesi>(gorunum) is not UyeListeOgesi u)
            {
                gecmisIzgarasi.DataSource = null;
                return;
            }
            grpGecmis.Text = $"{u.AdSoyad} ({u.UyeNo}) — ödünç geçmişi";
            gecmisIzgarasi.DataSource = Uygulama.Oduncler.UyeGecmisi(u.Id);
            if (!gecmisSutunlariHazir)
            {
                IzgaraYardimcisi.Sutunlar(gecmisGorunumu,
                    (nameof(OduncListeOgesi.KitapAdi), "Kitap"),
                    (nameof(OduncListeOgesi.Yazar), "Yazar"),
                    (nameof(OduncListeOgesi.VerilisTarihi), "Veriliş"),
                    (nameof(OduncListeOgesi.SonTeslimTarihi), "Son Teslim"),
                    (nameof(OduncListeOgesi.IadeTarihi), "İade"),
                    (nameof(OduncListeOgesi.DurumMetni), "Durum"),
                    (nameof(OduncListeOgesi.GecikmeGunu), "Gecikme (gün)"),
                    (nameof(OduncListeOgesi.Ceza), "Ceza (₺)"));
                gecmisSutunlariHazir = true;
            }
        }

        public override void Yeni()
        {
            using var form = new UyeForm(Uygulama);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                Yenile();
        }

        public override void Duzenle()
        {
            if (IzgaraYardimcisi.SeciliSatir<UyeListeOgesi>(gorunum) is not UyeListeOgesi secili)
                return;
            Guvenli(() =>
            {
                var uye = Uygulama.Uyeler.Getir(secili.Id);
                if (uye == null)
                    return;
                using var form = new UyeForm(Uygulama, uye);
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    Yenile();
            });
        }

        public override void Sil()
        {
            if (IzgaraYardimcisi.SeciliSatir<UyeListeOgesi>(gorunum) is not UyeListeOgesi secili)
                return;
            if (!Mesaj.Onay(FindForm(), $"{secili.AdSoyad} ({secili.UyeNo}) silinsin mi?\n\nÖdünç geçmişi olan üyeler silinmez, pasif yapılır."))
                return;
            Guvenli(() =>
            {
                bool silindi = Uygulama.Uyeler.SilVeyaPasiflestir(secili.Id);
                Yenile();
                Mesaj.Bilgi(FindForm(), silindi ? "Üye silindi." : "Üyenin ödünç geçmişi olduğu için silinmedi, pasif yapıldı.");
            });
        }
    }
}
