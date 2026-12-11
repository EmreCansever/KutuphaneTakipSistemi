using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using KutuphaneTakip.Business;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Moduller
{
    /// <summary>
    /// Açılış ekranı: üstte anlık özet kartları, altta DevExpress ChartControl ile dört grafik
    /// (aylık ödünç, kategori dağılımı, en çok okunanlar, üyelik türüne göre gecikme oranı).
    /// </summary>
    public class GostergePaneliModulu : ModulTemeli
    {
        private readonly FlowLayoutPanel kartlar;
        private readonly ChartControl grfAylik;
        private readonly ChartControl grfKategori;
        private readonly ChartControl grfEnCok;
        private readonly ChartControl grfGecikme;

        public GostergePaneliModulu(KutuphaneUygulamasi uygulama) : base(uygulama)
        {
            kartlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 130,
                Padding = new Padding(10),
                WrapContents = false,
                AutoScroll = true
            };

            grfAylik = Grafik("Son 12 Ayda Verilen Ödünç Sayısı", ViewType.Bar);
            grfKategori = Grafik("Kategorilere Göre Ödünç Dağılımı", ViewType.Doughnut);
            grfEnCok = Grafik("En Çok Okunan 10 Kitap", ViewType.Bar);
            grfGecikme = Grafik("Üyelik Türüne Göre Gecikme Oranı (%)", ViewType.Bar);

            var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(Olcek.S(6)) };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.Controls.Add(grfAylik, 0, 0);
            tablo.Controls.Add(grfKategori, 1, 0);
            tablo.Controls.Add(grfEnCok, 0, 1);
            tablo.Controls.Add(grfGecikme, 1, 1);

            Controls.Add(tablo);
            Controls.Add(kartlar);
        }

        public override string Baslik => "Gösterge Paneli";

        public override void Yenile()
        {
            KartlariDoldur(Uygulama.Istatistik.Ozet());

            Bagla(grfAylik, Uygulama.Istatistik.AylikOduncSayilari(), "{V}");
            Bagla(grfKategori, Uygulama.Istatistik.KategoriDagilimi(), "{VP:P0}");
            // En çok okunanlar yatay çubuk: en büyük değer en üstte görünsün diye ters sıralanır
            Bagla(grfEnCok, Uygulama.Istatistik.EnCokOkunanlar().AsEnumerable().Reverse().ToList(), "{V}");
            Bagla(grfGecikme, Uygulama.Istatistik.UyelikTuruneGoreGecikmeOrani(), "%{V}");

            if (grfEnCok.Diagram is XYDiagram yatay)
            {
                yatay.Rotated = true;
                // Kitap adlarının hepsi görünsün (çakışan etiketler gizlenmesin)
                yatay.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
            }
            if (grfKategori.Series.Count > 0)
                grfKategori.Legend.Visibility = DefaultBoolean.True;
        }

        private static ChartControl Grafik(string baslik, ViewType tur)
        {
            var grafik = new ChartControl { Dock = DockStyle.Fill, Margin = new Padding(Olcek.S(4)) };
            grafik.Titles.Add(new ChartTitle { Text = baslik });
            grafik.Legend.Visibility = DefaultBoolean.False;
            grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
            grafik.Legend.AlignmentVertical = LegendAlignmentVertical.Center;

            var seri = new Series(baslik, tur)
            {
                ArgumentDataMember = nameof(AdDeger.Ad),
                LabelsVisibility = DefaultBoolean.True
            };
            seri.ValueDataMembers.AddRange(nameof(AdDeger.Deger));
            grafik.Series.Add(seri);
            return grafik;
        }

        private static void Bagla(ChartControl grafik, List<AdDeger> veri, string etiketKalibi)
        {
            Series seri = grafik.Series[0];
            seri.DataSource = veri;
            seri.Label.TextPattern = etiketKalibi;
            seri.LegendTextPattern = "{A}";
        }

        private void KartlariDoldur(OzetBilgi o)
        {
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

            var lblDeger = new LabelControl { Text = deger, Location = new Point(14, 14) };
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
