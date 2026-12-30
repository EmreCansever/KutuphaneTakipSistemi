using System.IO;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using KutuphaneTakip.Business;
using KutuphaneTakip.Entities.Enumlar;
using KutuphaneTakip.UI.Moduller;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Formlar
{
    public class AnaForm : RibbonForm
    {
        private readonly KutuphaneUygulamasi uygulama;
        private readonly RibbonControl ribbon = new();
        private readonly RibbonStatusBar durumCubugu = new();
        private readonly PanelControl icerik = new() { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

        private readonly Dictionary<string, Func<ModulTemeli>> modulFabrikalari = new();
        private readonly Dictionary<string, ModulTemeli> acikModuller = new();
        private ModulTemeli? aktifModul;

        private readonly BarButtonItem btnYeni = new() { Caption = "Yeni" };
        private readonly BarButtonItem btnDuzenle = new() { Caption = "Düzenle" };
        private readonly BarButtonItem btnSil = new() { Caption = "Sil" };
        private readonly BarButtonItem btnYenile = new() { Caption = "Yenile" };
        private readonly BarButtonItem btnExcel = new() { Caption = "Excel'e Aktar" };
        private readonly BarButtonItem btnPdf = new() { Caption = "PDF'e Aktar" };
        private readonly BarButtonItem btnOnizleme = new() { Caption = "Yazdırma Önizleme" };
        private readonly BarStaticItem lblKullanici = new();
        private readonly BarStaticItem lblModul = new();
        private readonly BarStaticItem lblVeritabani = new();

        public AnaForm(KutuphaneUygulamasi uygulama)
        {
            this.uygulama = uygulama;
            Text = "Kütüphane Takip Sistemi";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 700);

            ModulleriTanimla();
            RibbonOlustur();

            Controls.Add(icerik);
            Controls.Add(durumCubugu);
            Controls.Add(ribbon);
            Ribbon = ribbon;
            StatusBar = durumCubugu;

            Shown += (s, e) => ModulAc("Gösterge Paneli");
        }

        private void ModulleriTanimla()
        {
            modulFabrikalari["Gösterge Paneli"] = () => new GostergePaneliModulu(uygulama);
            modulFabrikalari["Kitaplar"] = () => new KitaplarModulu(uygulama);
            modulFabrikalari["Üyeler"] = () => new UyelerModulu(uygulama);
            modulFabrikalari["Ödünç İşlemleri"] = () => new OduncModulu(uygulama);
            modulFabrikalari["Tanımlar"] = () => new TanimlarModulu(uygulama);
            modulFabrikalari["Yapay Zekâ"] = () => new YapayZekaModulu(uygulama);
        }

        private void RibbonOlustur()
        {
            ribbon.RibbonStyle = RibbonControlStyle.Office2019;
            ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;

            var sayfa = new RibbonPage("Ana Menü");
            var grpModuller = new RibbonPageGroup("Modüller") { AllowTextClipping = false };
            foreach (string ad in modulFabrikalari.Keys)
            {
                var b = Buton(ad, ModulSimgesi(ad));
                b.ItemClick += (s, e) => ModulAc(ad);
                grpModuller.ItemLinks.Add(b);
            }

            var grpIslemler = new RibbonPageGroup("Kayıt İşlemleri");
            SimgeAta(btnYeni, "Add");
            SimgeAta(btnDuzenle, "Edit");
            SimgeAta(btnSil, "Delete");
            SimgeAta(btnYenile, "Refresh");
            btnYeni.ItemClick += (s, e) => aktifModul?.Yeni();
            btnDuzenle.ItemClick += (s, e) => aktifModul?.Duzenle();
            btnSil.ItemClick += (s, e) => aktifModul?.Sil();
            btnYenile.ItemClick += (s, e) => AktifModuluYenile();
            grpIslemler.ItemLinks.AddRange(new BarItem[] { btnYeni, btnDuzenle, btnSil, btnYenile });

            var grpDisaAktar = new RibbonPageGroup("Dışa Aktar / Rapor");
            SimgeAta(btnExcel, "ExportToXLSX");
            SimgeAta(btnPdf, "ExportToPDF");
            SimgeAta(btnOnizleme, "Preview");
            btnExcel.ItemClick += (s, e) => DisaAktar("xlsx");
            btnPdf.ItemClick += (s, e) => DisaAktar("pdf");
            btnOnizleme.ItemClick += (s, e) => YazdirmaOnizleme();
            grpDisaAktar.ItemLinks.AddRange(new BarItem[] { btnExcel, btnPdf, btnOnizleme });

            var grpGorunum = new RibbonPageGroup("Görünüm");
            grpGorunum.ItemLinks.Add(new SkinDropDownButtonItem());

            sayfa.Groups.AddRange(new[] { grpModuller, grpIslemler, grpDisaAktar, grpGorunum });

            var hesapSayfasi = new RibbonPage("Hesap");
            var grpHesap = new RibbonPageGroup("Oturum");
            var btnParola = Buton("Parola Değiştir", "Security_Key");
            btnParola.ItemClick += (s, e) => ParolaDegistir();
            var btnCikis = Buton("Çıkış", "Close");
            btnCikis.ItemClick += (s, e) => Close();
            grpHesap.ItemLinks.AddRange(new BarItem[] { btnParola, btnCikis });
            hesapSayfasi.Groups.Add(grpHesap);

            ribbon.Pages.AddRange(new[] { sayfa, hesapSayfasi });

            var personel = uygulama.Oturum.AktifPersonel;
            lblKullanici.Caption = personel == null ? "" : $"👤 {personel.AdSoyad} ({personel.RolAciklamasi})";
            lblVeritabani.Caption = $"Veritabanı: {Path.GetFileName(uygulama.VeritabaniKonumu)}";
            lblVeritabani.Hint = uygulama.VeritabaniKonumu;
            ribbon.Items.AddRange(new BarItem[] { lblKullanici, lblModul, lblVeritabani });
            durumCubugu.Ribbon = ribbon;
            durumCubugu.ItemLinks.Add(lblKullanici);
            durumCubugu.ItemLinks.Add(lblModul, true);
            durumCubugu.ItemLinks.Add(lblVeritabani, true);

            btnSil.Enabled = personel?.Rol == PersonelRolu.Yonetici || personel?.Rol == PersonelRolu.Gorevli;
        }

        private BarButtonItem Buton(string baslik, string simge)
        {
            var b = new BarButtonItem { Caption = baslik, RibbonStyle = RibbonItemStyles.Large };
            SimgeAta(b, simge);
            ribbon.Items.Add(b);
            return b;
        }

        private void SimgeAta(BarButtonItem b, string simge)
        {
            b.RibbonStyle = RibbonItemStyles.Large;
            b.ImageOptions.ImageUri.Uri = simge;
            if (!ribbon.Items.Contains(b))
                ribbon.Items.Add(b);
        }

        private static string ModulSimgesi(string ad) => ad switch
        {
            "Gösterge Paneli" => "Home",
            "Kitaplar" => "BO_Product",
            "Üyeler" => "BO_Customer",
            "Ödünç İşlemleri" => "BO_Order",
            "Tanımlar" => "BO_Category",
            "Yapay Zekâ" => "BO_Lead",
            _ => "Info"
        };

        private void ModulAc(string ad)
        {
            try
            {
                if (!acikModuller.TryGetValue(ad, out ModulTemeli? modul))
                {
                    modul = modulFabrikalari[ad]();
                    acikModuller[ad] = modul;
                }

                icerik.SuspendLayout();
                icerik.Controls.Clear();
                icerik.Controls.Add(modul);
                icerik.ResumeLayout();
                aktifModul = modul;
                modul.Yenile();

                lblModul.Caption = $"Ekran: {modul.Baslik}";
                Text = $"Kütüphane Takip Sistemi — {modul.Baslik}";
                btnYeni.Enabled = btnDuzenle.Enabled = btnSil.Enabled = modul.KayitIslemleriVar;
                btnExcel.Enabled = btnPdf.Enabled = btnOnizleme.Enabled = modul.AnaIzgara != null;
            }
            catch (Exception ex)
            {
                Mesaj.Goster(this, ex);
            }
        }

        private void AktifModuluYenile()
        {
            try
            {
                aktifModul?.Yenile();
            }
            catch (Exception ex)
            {
                Mesaj.Goster(this, ex);
            }
        }

        private void DisaAktar(string tur)
        {
            GridControl? izgara = aktifModul?.AnaIzgara;
            if (izgara == null)
                return;

            using var dialog = new SaveFileDialog
            {
                Filter = tur == "xlsx" ? "Excel dosyası (*.xlsx)|*.xlsx" : "PDF dosyası (*.pdf)|*.pdf",
                FileName = $"{aktifModul!.Baslik.Replace(' ', '_')}_{DateTime.Now:yyyyMMdd_HHmm}.{tur}"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                if (tur == "xlsx")
                    izgara.ExportToXlsx(dialog.FileName);
                else
                {
                    using PrintableComponentLink link = RaporBaglantisi(izgara);
                    link.ExportToPdf(dialog.FileName);
                    link.PrintingSystem.Dispose();
                }
                if (Mesaj.Onay(this, "Dosya kaydedildi. Şimdi açılsın mı?"))
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Mesaj.Hata(this, "Dosya kaydedilemedi: " + ex.Message);
            }
        }

        private PrintableComponentLink RaporBaglantisi(GridControl izgara)
        {
            if (izgara.MainView is DevExpress.XtraGrid.Views.Grid.GridView gorunum)
                gorunum.OptionsPrint.AutoWidth = true;

            var ust = new PageHeaderArea { LineAlignment = BrickAlignment.Near };
            ust.Content.AddRange(new[] { $"Kütüphane Takip Sistemi — {aktifModul!.Baslik}", "", DateTime.Now.ToString("dd.MM.yyyy HH:mm") });
            var alt = new PageFooterArea { LineAlignment = BrickAlignment.Far };
            alt.Content.AddRange(new[] { "", "", "Sayfa [Page #] / [Pages #]" });

            var link = new PrintableComponentLink(new PrintingSystem())
            {
                Component = izgara,
                Landscape = true,
                PageHeaderFooter = new PageHeaderFooter(ust, alt)
            };
            link.CreateDocument();
            return link;
        }

        private void YazdirmaOnizleme()
        {
            GridControl? izgara = aktifModul?.AnaIzgara;
            if (izgara == null)
                return;
            RaporBaglantisi(izgara).ShowRibbonPreview(DevExpress.LookAndFeel.UserLookAndFeel.Default);
        }

        private void ParolaDegistir()
        {
            string? eski = XtraInputBox.Show(new XtraInputBoxArgs { Caption = "Parola Değiştir", Prompt = "Mevcut parola:", Editor = ParolaKutusu() }) as string;
            if (string.IsNullOrEmpty(eski))
                return;
            string? yeni = XtraInputBox.Show(new XtraInputBoxArgs { Caption = "Parola Değiştir", Prompt = "Yeni parola (en az 6 karakter):", Editor = ParolaKutusu() }) as string;
            if (string.IsNullOrEmpty(yeni))
                return;
            try
            {
                uygulama.Oturum.ParolaDegistir(eski, yeni);
                Mesaj.Bilgi(this, "Parolanız değiştirildi.");
            }
            catch (Exception ex)
            {
                Mesaj.Goster(this, ex);
            }
        }

        private static TextEdit ParolaKutusu()
        {
            var t = new TextEdit();
            t.Properties.UseSystemPasswordChar = true;
            return t;
        }
    }
}
