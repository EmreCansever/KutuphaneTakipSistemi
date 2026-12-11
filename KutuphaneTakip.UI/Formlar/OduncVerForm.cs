using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using KutuphaneTakip.Business;
using KutuphaneTakip.Business.Politikalar;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Formlar
{
    /// <summary>
    /// Ödünç verme penceresi: üye ve kitap aranarak seçilir, kurallar seçim anında kontrol edilip
    /// sorun varsa kırmızı, yoksa son teslim tarihiyle birlikte yeşil gösterilir.
    /// </summary>
    public class OduncVerForm : XtraForm
    {
        private readonly KutuphaneUygulamasi uygulama;
        private readonly SearchLookUpEdit slkUye = new();
        private readonly SearchLookUpEdit slkKitap = new();
        private readonly LabelControl lblKontrol = new();
        private readonly MemoEdit memNot = new();
        private readonly SimpleButton btnVer = new() { Text = "Ödünç Ver" };
        private readonly SimpleButton btnIptal = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

        private record UyeSecim(int Id, string UyeNo, string AdSoyad, string Uyelik);
        private record KitapSecim(int Id, string Ad, string Yazar, string Kategori, int Rafta);

        public OduncVerForm(KutuphaneUygulamasi uygulama, int? onSeciliUyeId = null)
        {
            this.uygulama = uygulama;
            Text = "Ödünç Ver";
            StartPosition = FormStartPosition.CenterParent;
            FormBoyutu.Ayarla(this, 640, 400);
            MinimizeBox = false;

            ArayuzuOlustur();
            if (onSeciliUyeId != null)
                slkUye.EditValue = onSeciliUyeId;
        }

        /// <summary>Ödünç verme sonrası oluşan kaydın kimliği (yapay zekâ risk tahmini için kullanılır).</summary>
        public int? OlusanOduncId { get; private set; }

        private void ArayuzuOlustur()
        {
            var uyeler = uygulama.Uyeler.AktifUyeler()
                .Select(u => new UyeSecim(u.Id, u.UyeNo, u.AdSoyad, u.RolAciklamasi)).ToList();
            var kitaplar = uygulama.Kitaplar.OduncVerilebilirler()
                .Select(k => new KitapSecim(k.Id, k.Ad, k.Yazar?.AdSoyad ?? "", k.Kategori?.Ad ?? "", k.MevcutAdet)).ToList();

            AramaKutusu(slkUye, uyeler, nameof(UyeSecim.AdSoyad), "Üye seçin (ad, soyad veya üye no ile arayın)");
            AramaKutusu(slkKitap, kitaplar, nameof(KitapSecim.Ad), "Kitap seçin (ad veya yazar ile arayın)");
            slkUye.EditValueChanged += (s, e) => Kontrol();
            slkKitap.EditValueChanged += (s, e) => Kontrol();

            lblKontrol.AutoSizeMode = LabelAutoSizeMode.None;
            lblKontrol.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKontrol.Text = "Üye ve kitap seçildiğinde ödünç kuralları kontrol edilir.";
            memNot.Properties.MaxLength = 250;
            btnVer.Enabled = false;
            btnVer.Click += (s, e) => Ver();

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);
            layout.AddItem("Üye", slkUye);
            layout.AddItem("Kitap", slkKitap);
            // Kontrol mesajı sabit yükseklikte; kalan boşluğu not alanı doldurur (yüksek DPI'da da)
            LayoutControlItem kontrol = layout.AddItem(string.Empty, lblKontrol);
            kontrol.TextVisible = false;
            kontrol.SizeConstraintsType = SizeConstraintsType.Custom;
            kontrol.MinSize = new Size(S(100), S(72));
            kontrol.MaxSize = new Size(0, S(72));
            LayoutControlItem not = layout.AddItem("Not (isteğe bağlı)", memNot);
            not.TextLocation = DevExpress.Utils.Locations.Top;
            not.SizeConstraintsType = SizeConstraintsType.Custom;
            not.MinSize = new Size(S(100), S(70));
            not.MaxSize = new Size(0, 0);
            LayoutControlItem ver = layout.AddItem(string.Empty, btnVer);
            ver.TextVisible = false;
            layout.AddItem(string.Empty, btnIptal, ver, DevExpress.XtraLayout.Utils.InsertType.Right).TextVisible = false;
            CancelButton = btnIptal;
        }

        private static int S(int deger) => Olcek.S(deger);

        private void AramaKutusu<T>(SearchLookUpEdit kutu, List<T> veri, string gosterilen, string ipucu)
        {
            kutu.Properties.DataSource = veri;
            kutu.Properties.DisplayMember = gosterilen;
            kutu.Properties.ValueMember = "Id";
            kutu.Properties.NullText = ipucu;
            kutu.Properties.PopupFormSize = new Size(S(600), S(340));
            GridView g = kutu.Properties.View;
            g.OptionsSelection.EnableAppearanceFocusedCell = false;
            g.OptionsView.ShowIndicator = false;
            // Kimlik sütunu kullanıcıya gösterilmez
            kutu.Popup += (s, e) =>
            {
                if (g.Columns["Id"] is DevExpress.XtraGrid.Columns.GridColumn id)
                    id.Visible = false;
            };
        }

        private void Kontrol()
        {
            btnVer.Enabled = false;
            if (slkUye.EditValue is not int uyeId || slkKitap.EditValue is not int kitapId)
                return;

            List<string> sorunlar = uygulama.Oduncler.OduncVerilebilirMi(kitapId, uyeId);
            if (sorunlar.Count > 0)
            {
                lblKontrol.Appearance.ForeColor = Color.Firebrick;
                lblKontrol.Text = "✖ Ödünç verilemez:\n• " + string.Join("\n• ", sorunlar);
                return;
            }

            var uye = uygulama.Uyeler.Getir(uyeId)!;
            IOduncPolitikasi politika = OduncPolitikasiFabrikasi.Getir(uye.UyelikTuru);
            lblKontrol.Appearance.ForeColor = Color.ForestGreen;
            lblKontrol.Text = $"✔ Uygun. {politika.Ad} üye: {politika.OduncGunSayisi} gün — son teslim {DateTime.Today.AddDays(politika.OduncGunSayisi):dd.MM.yyyy}\n" +
                              $"   Gecikmede günlük {politika.GunlukCeza:0.##} ₺ ceza uygulanır.";
            btnVer.Enabled = true;
        }

        private void Ver()
        {
            if (slkUye.EditValue is not int uyeId || slkKitap.EditValue is not int kitapId)
                return;
            try
            {
                var odunc = uygulama.Oduncler.OduncVer(kitapId, uyeId, uygulama.Oturum.AktifPersonel?.Id, memNot.Text);
                OlusanOduncId = odunc.Id;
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
