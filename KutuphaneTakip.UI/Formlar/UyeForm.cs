using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using KutuphaneTakip.Business;
using KutuphaneTakip.Business.Politikalar;
using KutuphaneTakip.Entities.Enumlar;
using KutuphaneTakip.Entities.Varliklar;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Formlar
{
    /// <summary>Üye ekleme / düzenleme penceresi. Seçilen üyelik türünün ödünç kuralları anlık gösterilir.</summary>
    public class UyeForm : XtraForm
    {
        private readonly KutuphaneUygulamasi uygulama;
        private readonly Uye uye;
        private readonly bool yeniKayit;

        private readonly TextEdit txtUyeNo = new();
        private readonly TextEdit txtAd = new();
        private readonly TextEdit txtSoyad = new();
        private readonly LookUpEdit lkpTur = new();
        private readonly LabelControl lblPolitika = new();
        private readonly TextEdit txtTelefon = new();
        private readonly TextEdit txtEposta = new();
        private readonly DateEdit dtBaslangic = new();
        private readonly CheckEdit chkAktif = new() { Text = "Üyelik aktif" };
        private readonly SimpleButton btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton btnIptal = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

        private record TurSecenegi(UyelikTuru Deger, string Ad);

        public UyeForm(KutuphaneUygulamasi uygulama, Uye? uye = null)
        {
            this.uygulama = uygulama;
            yeniKayit = uye == null;
            this.uye = uye ?? new Uye { UyeNo = uygulama.Uyeler.SonrakiUyeNo(), UyelikTuru = UyelikTuru.Ogrenci };

            Text = yeniKayit ? "Yeni Üye" : $"Üye Düzenle — {this.uye.AdSoyad}";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            FormBoyutu.Ayarla(this, 520, 440);

            ArayuzuOlustur();
            Doldur();
            FormClosed += (s, e) =>
            {
                if (DialogResult != DialogResult.OK && !yeniKayit)
                    uygulama.Uyeler.GeriAl(this.uye);
            };
        }

        private void ArayuzuOlustur()
        {
            txtUyeNo.Properties.ReadOnly = true;
            txtAd.Properties.MaxLength = 50;
            txtSoyad.Properties.MaxLength = 50;
            txtTelefon.Properties.MaxLength = 20;
            txtTelefon.Properties.NullValuePrompt = "05XX XXX XX XX";
            txtEposta.Properties.MaxLength = 100;
            txtEposta.Properties.NullValuePrompt = "ornek@eposta.com";

            var turler = Enum.GetValues<UyelikTuru>()
                .Select(t => new TurSecenegi(t, OduncPolitikasiFabrikasi.Getir(t).Ad))
                .ToList();
            lkpTur.Properties.DataSource = turler;
            lkpTur.Properties.DisplayMember = nameof(TurSecenegi.Ad);
            lkpTur.Properties.ValueMember = nameof(TurSecenegi.Deger);
            lkpTur.Properties.Columns.Add(new LookUpColumnInfo(nameof(TurSecenegi.Ad), "Tür"));
            lkpTur.Properties.ShowHeader = false;
            lkpTur.EditValueChanged += (s, e) => PolitikayiGoster();

            lblPolitika.Appearance.ForeColor = Color.SteelBlue;
            lblPolitika.AutoSizeMode = LabelAutoSizeMode.Vertical;

            btnKaydet.Click += (s, e) => Kaydet();

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);
            layout.AddItem("Üye no", txtUyeNo);
            layout.AddItem("Ad", txtAd);
            layout.AddItem("Soyad", txtSoyad);
            layout.AddItem("Üyelik türü", lkpTur);
            layout.AddItem(string.Empty, lblPolitika).TextVisible = false;
            layout.AddItem("Telefon", txtTelefon);
            layout.AddItem("E-posta", txtEposta);
            layout.AddItem("Üyelik başlangıcı", dtBaslangic);
            layout.AddItem(string.Empty, chkAktif).TextVisible = false;
            LayoutControlItem kaydet = layout.AddItem(string.Empty, btnKaydet);
            kaydet.TextVisible = false;
            layout.AddItem(string.Empty, btnIptal, kaydet, DevExpress.XtraLayout.Utils.InsertType.Right).TextVisible = false;

            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
        }

        private void Doldur()
        {
            txtUyeNo.Text = uye.UyeNo;
            txtAd.Text = uye.Ad;
            txtSoyad.Text = uye.Soyad;
            lkpTur.EditValue = uye.UyelikTuru;
            txtTelefon.Text = uye.Telefon;
            txtEposta.Text = uye.Eposta;
            dtBaslangic.DateTime = uye.UyelikBaslangic;
            chkAktif.Checked = uye.AktifMi;
            PolitikayiGoster();
        }

        private void PolitikayiGoster()
        {
            if (lkpTur.EditValue is UyelikTuru tur)
                lblPolitika.Text = "ℹ " + OduncPolitikasiFabrikasi.Getir(tur);
        }

        private void Kaydet()
        {
            try
            {
                uye.Ad = txtAd.Text;
                uye.Soyad = txtSoyad.Text;
                uye.UyelikTuru = lkpTur.EditValue is UyelikTuru tur ? tur : UyelikTuru.Standart;
                uye.Telefon = txtTelefon.Text;
                uye.Eposta = txtEposta.Text;
                uye.UyelikBaslangic = dtBaslangic.DateTime == DateTime.MinValue ? DateTime.Today : dtBaslangic.DateTime.Date;
                uye.AktifMi = chkAktif.Checked;

                if (yeniKayit)
                    uygulama.Uyeler.Ekle(uye);
                else
                    uygulama.Uyeler.Guncelle(uye);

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
