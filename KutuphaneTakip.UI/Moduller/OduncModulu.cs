using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneTakip.Business;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.Entities.Enumlar;
using KutuphaneTakip.UI.Formlar;
using KutuphaneTakip.UI.YapayZeka;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Moduller
{
    /// <summary>Ödünç verme, iade alma ve süre uzatma ekranı. Kayıtlar duruma göre renklendirilir.</summary>
    public class OduncModulu : ModulTemeli
    {
        private readonly GridControl izgara;
        private readonly GridView gorunum;
        private readonly RadioGroup rgFiltre = new();
        private bool sutunlarHazir;

        public OduncModulu(KutuphaneUygulamasi uygulama) : base(uygulama)
        {
            (izgara, gorunum) = IzgaraYardimcisi.Olustur();
            gorunum.RowStyle += OduncSatirRengi.Uygula;

            // Üst araç çubuğu: denetimler DPI'ya göre ölçeklenmiş sabit konumlarla yerleştirilir
            var ust = new PanelControl { Dock = DockStyle.Top, Height = S(56) };
            int x = S(8);
            // Butonlar DevExpress'in hazır simgeleriyle (emoji her yazı tipinde görünmüyor)
            foreach (var (metin, simge, tikla) in new (string, string, EventHandler)[]
            {
                ("Ödünç Ver", "Add", (s, e) => Yeni()),
                ("İade Al", "Undo", (s, e) => IadeAl()),
                ("Süre Uzat", "Redo", (s, e) => SureUzat())
            })
            {
                SimpleButton b = Buton(metin, tikla);
                b.ImageOptions.ImageUri.Uri = simge;
                b.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
                b.Bounds = new Rectangle(x, S(10), S(140), S(36));
                ust.Controls.Add(b);
                x += S(148);
            }

            rgFiltre.Properties.Items.AddRange(new[]
            {
                new RadioGroupItem(0, "Aktif ödünçler"),
                new RadioGroupItem(1, "Yalnızca gecikmişler"),
                new RadioGroupItem(2, "Tüm kayıtlar")
            });
            rgFiltre.Properties.Columns = 3;
            rgFiltre.EditValue = 0;
            rgFiltre.Bounds = new Rectangle(x + S(20), S(10), S(480), S(36));
            rgFiltre.EditValueChanged += (s, e) => Yenile();
            ust.Controls.Add(rgFiltre);

            Controls.Add(izgara);
            Controls.Add(ust);
            IzgaraYardimcisi.CiftTiklama(gorunum, IadeAl);
        }

        private SimpleButton Buton(string metin, EventHandler tikla)
        {
            var b = new SimpleButton { Text = metin };
            b.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            b.Click += tikla;
            return b;
        }

        private static int S(int deger) => Olcek.S(deger);

        public override string Baslik => "Ödünç İşlemleri";
        public override bool KayitIslemleriVar => true;
        public override GridControl AnaIzgara => izgara;

        public override void Yenile()
        {
            int filtre = rgFiltre.EditValue is int f ? f : 0;
            izgara.DataSource = filtre switch
            {
                1 => Uygulama.Oduncler.Gecikmisler(),
                2 => Uygulama.Oduncler.Listele(sadeceAktifler: false),
                _ => Uygulama.Oduncler.Listele(sadeceAktifler: true)
            };
            if (!sutunlarHazir)
            {
                IzgaraYardimcisi.Sutunlar(gorunum,
                    (nameof(OduncListeOgesi.KitapAdi), "Kitap"),
                    (nameof(OduncListeOgesi.Yazar), "Yazar"),
                    (nameof(OduncListeOgesi.UyeNo), "Üye No"),
                    (nameof(OduncListeOgesi.UyeAdSoyad), "Üye"),
                    (nameof(OduncListeOgesi.UyelikTuru), "Üyelik"),
                    (nameof(OduncListeOgesi.VerilisTarihi), "Veriliş"),
                    (nameof(OduncListeOgesi.SonTeslimTarihi), "Son Teslim"),
                    (nameof(OduncListeOgesi.IadeTarihi), "İade"),
                    (nameof(OduncListeOgesi.DurumMetni), "Durum"),
                    (nameof(OduncListeOgesi.GecikmeGunu), "Gecikme (gün)"),
                    (nameof(OduncListeOgesi.Ceza), "Ceza (₺)"),
                    (nameof(OduncListeOgesi.Personel), "İşlemi Yapan"));
                sutunlarHazir = true;
            }
        }

        /// <summary>Ribbon'daki "Yeni" = yeni ödünç kaydı.</summary>
        public override void Yeni()
        {
            using var form = new OduncVerForm(Uygulama);
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;
            Yenile();
            Mesaj.Bilgi(FindForm(), "Kitap ödünç verildi." + RiskNotu(form.OlusanOduncId));
        }

        /// <summary>
        /// Yapay zekâ modeli hazırsa yeni ödüncün gecikme riskini görevliye bilgi olarak ekler.
        /// Model yoksa veya tahmin yapılamazsa ödünç işlemi etkilenmez (sadece not eklenmez).
        /// </summary>
        private string RiskNotu(int? oduncId)
        {
            if (oduncId == null)
                return "";
            try
            {
                var yz = YapayZekaYoneticisi.Ornek;
                if (!yz.Risk.HazirMi)
                    yz.Risk.DiskteVarsaYukle();
                RiskSatiri? r = yz.RiskTahmini(Uygulama, oduncId.Value);
                if (r == null)
                    return "";
                string uyari = r.RiskSeviyesi == "Yüksek" ? "\nÜyeye teslim tarihini hatırlatmanız önerilir." : "";
                return $"\n\nYapay zekâ gecikme riski tahmini: {r.RiskSeviyesi} (%{r.RiskYuzdesi:0})\nEtkenler: {r.Aciklama}{uyari}";
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>Ribbon'daki "Düzenle" = seçili ödünç için süre uzatma.</summary>
        public override void Duzenle() => SureUzat();

        /// <summary>Ödünç kayıtları geçmiş olarak saklanır; silme yerine iade alınır.</summary>
        public override void Sil() =>
            Mesaj.Bilgi(FindForm(), "Ödünç kayıtları kütüphane geçmişi olarak saklandığı için silinmez.\nKitap geri geldiyse \"İade Al\" kullanın.");

        private OduncListeOgesi? SeciliAktif()
        {
            if (IzgaraYardimcisi.SeciliSatir<OduncListeOgesi>(gorunum) is not OduncListeOgesi o)
            {
                Mesaj.Uyari(FindForm(), "Önce listeden bir ödünç kaydı seçin.");
                return null;
            }
            if (o.IadeTarihi != null)
            {
                Mesaj.Uyari(FindForm(), "Seçili kayıt zaten iade edilmiş.");
                return null;
            }
            return o;
        }

        private void IadeAl()
        {
            if (SeciliAktif() is not OduncListeOgesi o)
                return;
            string cezaBilgisi = o.Durum == OduncDurumu.Gecikmis
                ? $"\n\n⚠ {o.GecikmeGunu} gün gecikme var. Uygulanacak ceza: {o.Ceza:0.##} ₺"
                : "\n\nGecikme yok, ceza uygulanmayacak.";
            if (!Mesaj.Onay(FindForm(), $"\"{o.KitapAdi}\" — {o.UyeAdSoyad}\nİade alınsın mı?{cezaBilgisi}"))
                return;
            Guvenli(() =>
            {
                decimal ceza = Uygulama.Oduncler.IadeAl(o.Id);
                Yenile();
                Mesaj.Bilgi(FindForm(), ceza > 0 ? $"İade alındı. Tahsil edilecek ceza: {ceza:0.##} ₺" : "İade alındı.");
            });
        }

        private void SureUzat()
        {
            if (SeciliAktif() is not OduncListeOgesi o)
                return;
            Guvenli(() =>
            {
                DateTime yeniTarih = Uygulama.Oduncler.SureUzat(o.Id);
                Yenile();
                Mesaj.Bilgi(FindForm(), $"Süre uzatıldı. Yeni son teslim tarihi: {yeniTarih:dd.MM.yyyy}");
            });
        }
    }
}
