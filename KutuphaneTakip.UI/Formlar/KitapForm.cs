using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using KutuphaneTakip.Business;
using KutuphaneTakip.Entities.Varliklar;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Formlar
{
    /// <summary>Kitap ekleme / düzenleme penceresi.</summary>
    public class KitapForm : XtraForm
    {
        private readonly KutuphaneUygulamasi uygulama;
        private readonly Kitap kitap;
        private readonly bool yeniKayit;

        private readonly TextEdit txtIsbn = new();
        private readonly TextEdit txtAd = new();
        private readonly LookUpEdit lkpYazar = new();
        private readonly LookUpEdit lkpKategori = new();
        private readonly LookUpEdit lkpYayinevi = new();
        private readonly SpinEdit spnYil = new();
        private readonly SpinEdit spnSayfa = new();
        private readonly SpinEdit spnStok = new();
        private readonly TextEdit txtRaf = new();
        private readonly MemoEdit memOzet = new();
        private readonly SimpleButton btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton btnIptal = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

        public KitapForm(KutuphaneUygulamasi uygulama, Kitap? kitap = null)
        {
            this.uygulama = uygulama;
            yeniKayit = kitap == null;
            this.kitap = kitap ?? new Kitap { StokAdedi = 1 };

            Text = yeniKayit ? "Yeni Kitap" : $"Kitap Düzenle — {this.kitap.Ad}";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            FormBoyutu.Ayarla(this, 560, 560);

            ArayuzuOlustur();
            Doldur();
            FormClosed += (s, e) =>
            {
                if (DialogResult != DialogResult.OK && !yeniKayit)
                    uygulama.Kitaplar.GeriAl(this.kitap);
            };
        }

        private void ArayuzuOlustur()
        {
            txtIsbn.Properties.MaxLength = 17;
            txtIsbn.Properties.NullValuePrompt = "978XXXXXXXXXX";
            txtAd.Properties.MaxLength = 150;

            Lookup(lkpYazar, uygulama.Yazarlar.Listele(), nameof(Yazar.AdSoyad));
            Lookup(lkpKategori, uygulama.Kategoriler.Listele(), nameof(Kategori.Ad));
            Lookup(lkpYayinevi, uygulama.Yayinevleri.Listele(), nameof(Yayinevi.Ad));
            lkpYayinevi.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;

            Spin(spnYil, 1450, DateTime.Today.Year);
            Spin(spnSayfa, 1, 10000);
            Spin(spnStok, 1, 999);
            txtRaf.Properties.MaxLength = 20;
            memOzet.Properties.MaxLength = 1000;

            btnKaydet.Click += (s, e) => Kaydet();

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);
            layout.AddItem("ISBN", txtIsbn);
            layout.AddItem("Kitap adı", txtAd);
            layout.AddItem("Yazar", lkpYazar);
            layout.AddItem("Kategori", lkpKategori);
            layout.AddItem("Yayınevi", lkpYayinevi);
            layout.AddItem("Yayın yılı", spnYil);
            layout.AddItem("Sayfa sayısı", spnSayfa);
            layout.AddItem("Stok (kopya)", spnStok);
            layout.AddItem("Raf no", txtRaf);
            LayoutControlItem ozet = layout.AddItem("Özet", memOzet);
            // Yüksek DPI ekranlarda ezilmemesi için ölçekli en küçük boyut; boş alanı özet kutusu doldurur
            ozet.TextLocation = DevExpress.Utils.Locations.Top;
            ozet.SizeConstraintsType = SizeConstraintsType.Custom;
            ozet.MinSize = new Size(Olcek.S(100), Olcek.S(90));
            ozet.MaxSize = new Size(0, 0);
            LayoutControlItem kaydet = layout.AddItem(string.Empty, btnKaydet);
            kaydet.TextVisible = false;
            layout.AddItem(string.Empty, btnIptal, kaydet, DevExpress.XtraLayout.Utils.InsertType.Right).TextVisible = false;

            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
        }

        private static void Lookup<T>(LookUpEdit lkp, List<T> veri, string gosterilen)
        {
            lkp.Properties.DataSource = veri;
            lkp.Properties.DisplayMember = gosterilen;
            lkp.Properties.ValueMember = "Id";
            lkp.Properties.NullText = "— seçin —";
            lkp.Properties.Columns.Clear();
            lkp.Properties.Columns.Add(new LookUpColumnInfo(gosterilen, "Ad"));
            lkp.Properties.ShowHeader = false;
            lkp.Properties.SearchMode = SearchMode.AutoFilter;
        }

        private static void Spin(SpinEdit spin, int min, int max)
        {
            spin.Properties.IsFloatValue = false;
            spin.Properties.MinValue = min;
            spin.Properties.MaxValue = max;
            spin.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        }

        private void Doldur()
        {
            txtIsbn.Text = kitap.Isbn;
            txtAd.Text = kitap.Ad;
            lkpYazar.EditValue = kitap.YazarId > 0 ? kitap.YazarId : null;
            lkpKategori.EditValue = kitap.KategoriId > 0 ? kitap.KategoriId : null;
            lkpYayinevi.EditValue = kitap.YayineviId;
            spnYil.EditValue = kitap.YayinYili;
            spnSayfa.EditValue = kitap.SayfaSayisi;
            spnStok.EditValue = kitap.StokAdedi;
            txtRaf.Text = kitap.RafNo;
            memOzet.Text = kitap.Ozet;
        }

        private void Kaydet()
        {
            try
            {
                kitap.Isbn = txtIsbn.Text;
                kitap.Ad = txtAd.Text;
                kitap.YazarId = lkpYazar.EditValue is int y ? y : 0;
                kitap.KategoriId = lkpKategori.EditValue is int k ? k : 0;
                kitap.YayineviId = lkpYayinevi.EditValue as int?;
                kitap.YayinYili = spnYil.EditValue == null ? null : Convert.ToInt32(spnYil.EditValue);
                kitap.SayfaSayisi = spnSayfa.EditValue == null ? null : Convert.ToInt32(spnSayfa.EditValue);
                kitap.StokAdedi = spnStok.EditValue == null ? 0 : Convert.ToInt32(spnStok.EditValue);
                kitap.RafNo = txtRaf.Text;
                kitap.Ozet = string.IsNullOrWhiteSpace(memOzet.Text) ? null : memOzet.Text.Trim();

                if (yeniKayit)
                    uygulama.Kitaplar.Ekle(kitap);
                else
                    uygulama.Kitaplar.Guncelle(kitap);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Mesaj.Goster(this, ex);
            }
        }
    }
}
