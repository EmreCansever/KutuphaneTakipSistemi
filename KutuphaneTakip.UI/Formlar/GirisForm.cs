using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using KutuphaneTakip.Business;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Formlar
{
    /// <summary>Personel giriş ekranı.</summary>
    public class GirisForm : XtraForm
    {
        private readonly KutuphaneUygulamasi uygulama;
        private readonly TextEdit txtKullanici = new();
        private readonly TextEdit txtParola = new();
        private readonly SimpleButton btnGiris = new();
        private readonly SimpleButton btnIptal = new();

        public GirisForm(KutuphaneUygulamasi uygulama)
        {
            this.uygulama = uygulama;
            Text = "Kütüphane Takip Sistemi — Giriş";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            FormBoyutu.Ayarla(this, 400, 240);

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);

            var lblBaslik = new LabelControl
            {
                Text = "📚 Kütüphane Takip Sistemi",
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 40
            };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            txtKullanici.Properties.NullValuePrompt = "Kullanıcı adı";
            txtKullanici.Properties.MaxLength = 30;
            txtParola.Properties.UseSystemPasswordChar = true;
            txtParola.Properties.NullValuePrompt = "Parola";

            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += (s, e) => GirisYap();
            btnIptal.Text = "Çıkış";
            btnIptal.DialogResult = DialogResult.Cancel;

            var lblIpucu = new LabelControl
            {
                Text = "Demo hesapları:  admin / admin123   •   gorevli / gorevli123",
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 22
            };
            lblIpucu.Appearance.ForeColor = Color.Gray;
            lblIpucu.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            layout.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(16);
            layout.AddItem(string.Empty, lblBaslik).TextVisible = false;
            layout.AddItem("Kullanıcı adı", txtKullanici);
            layout.AddItem("Parola", txtParola);
            LayoutControlItem giris = layout.AddItem(string.Empty, btnGiris);
            giris.TextVisible = false;
            layout.AddItem(string.Empty, btnIptal, giris, DevExpress.XtraLayout.Utils.InsertType.Right).TextVisible = false;
            layout.AddItem(string.Empty, lblIpucu).TextVisible = false;

            AcceptButton = btnGiris;
            CancelButton = btnIptal;
            Shown += (s, e) => txtKullanici.Focus();
        }

        private void GirisYap()
        {
            try
            {
                var personel = uygulama.Oturum.GirisYap(txtKullanici.Text, txtParola.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Mesaj.Goster(this, ex);
                txtParola.Text = "";
                txtParola.Focus();
            }
        }
    }
}
