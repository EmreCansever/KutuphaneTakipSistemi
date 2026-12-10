using DevExpress.XtraEditors;
using KutuphaneTakip.Business;
using KutuphaneTakip.Business.Modeller;

namespace KutuphaneTakip.UI.Moduller
{
    /// <summary>Açılış ekranı: kütüphanenin anlık özet bilgileri (kartlar).</summary>
    public class GostergePaneliModulu : ModulTemeli
    {
        private readonly FlowLayoutPanel kartlar = new() { Dock = DockStyle.Top, Height = 130, Padding = new Padding(10), WrapContents = false, AutoScroll = true };

        public GostergePaneliModulu(KutuphaneUygulamasi uygulama) : base(uygulama)
        {
            Controls.Add(kartlar);
        }

        public override string Baslik => "Gösterge Paneli";

        public override void Yenile()
        {
            OzetBilgi o = Uygulama.Istatistik.Ozet();
            kartlar.SuspendLayout();
            kartlar.Controls.Clear();
            kartlar.Controls.Add(Kart("Kitap Başlığı", o.KitapBasligi.ToString(), Color.FromArgb(33, 150, 243)));
            kartlar.Controls.Add(Kart("Toplam Kopya", o.ToplamKopya.ToString(), Color.FromArgb(0, 150, 136)));
            kartlar.Controls.Add(Kart("Ödünçte", o.OduncteOlan.ToString(), Color.FromArgb(255, 152, 0)));
            kartlar.Controls.Add(Kart("Gecikmiş", o.GecikmisOdunc.ToString(), Color.FromArgb(229, 57, 53)));
            kartlar.Controls.Add(Kart("Aktif Üye", o.AktifUye.ToString(), Color.FromArgb(103, 58, 183)));
            kartlar.Controls.Add(Kart("Bu Ay Verilen", o.BuAyVerilen.ToString(), Color.FromArgb(76, 175, 80)));
            kartlar.Controls.Add(Kart("Bu Ay Ceza", $"{o.BuAyCeza:0.##} ₺", Color.FromArgb(121, 85, 72)));
            kartlar.ResumeLayout();
        }

        private static PanelControl Kart(string baslik, string deger, Color renk)
        {
            var panel = new PanelControl { Width = 170, Height = 100, Margin = new Padding(6) };
            panel.Appearance.BackColor = renk;
            panel.Appearance.Options.UseBackColor = true;
            panel.LookAndFeel.UseDefaultLookAndFeel = false;
            panel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            var lblDeger = new LabelControl { Text = deger, Location = new Point(14, 14), AutoSizeMode = LabelAutoSizeMode.Default };
            lblDeger.Appearance.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblDeger.Appearance.ForeColor = Color.White;
            var lblBaslik = new LabelControl { Text = baslik, Location = new Point(16, 66) };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 10F);
            lblBaslik.Appearance.ForeColor = Color.White;
            panel.Controls.Add(lblDeger);
            panel.Controls.Add(lblBaslik);
            return panel;
        }
    }
}
