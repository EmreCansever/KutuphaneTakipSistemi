using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using KutuphaneTakip.AI;
using KutuphaneTakip.AI.Modeller;
using KutuphaneTakip.Business;
using KutuphaneTakip.UI.YapayZeka;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Moduller
{
    /// <summary>
    /// ML.NET ile çalışan iki yapay zekâ özelliğinin ekranı:
    /// 1) Üyeye kişisel kitap önerisi (Matrix Factorization), 2) aktif ödünçler için gecikme riski (FastTree).
    /// Üçüncü sekmede modellerin ayrılmış test verisindeki başarı ölçütleri gösterilir.
    /// </summary>
    public class YapayZekaModulu : ModulTemeli
    {
        private readonly YapayZekaYoneticisi yz = YapayZekaYoneticisi.Ornek;
        private readonly XtraTabControl sekmeler = new() { Dock = DockStyle.Fill };

        // Öneri sekmesi
        private readonly SearchLookUpEdit slkUye = new();
        private readonly GridControl izgaraOneri;
        private readonly GridView gorunumOneri;
        private readonly LabelControl lblOneriBilgi = new();

        // Risk sekmesi
        private readonly GridControl izgaraRisk;
        private readonly GridView gorunumRisk;

        // Model bilgisi sekmesi
        private readonly MemoEdit memModel = new() { Dock = DockStyle.Fill };

        private bool oneriSutunlari, riskSutunlari;

        private record UyeSecim(int Id, string UyeNo, string AdSoyad, string Uyelik);

        public YapayZekaModulu(KutuphaneUygulamasi uygulama) : base(uygulama)
        {
            (izgaraOneri, gorunumOneri) = IzgaraYardimcisi.Olustur(aramaPaneli: false);
            (izgaraRisk, gorunumRisk) = IzgaraYardimcisi.Olustur();
            gorunumOneri.OptionsView.ShowGroupPanel = false;

            sekmeler.TabPages.Add(OneriSayfasi());
            sekmeler.TabPages.Add(RiskSayfasi());
            sekmeler.TabPages.Add(ModelSayfasi());
            sekmeler.SelectedPageChanged += (s, e) => Guvenli(AktifSekmeyiYenile);

            Controls.Add(sekmeler);
            Controls.Add(UstPanel());
        }

        public override string Baslik => "Yapay Zekâ";
        public override GridControl? AnaIzgara => sekmeler.SelectedTabPageIndex switch
        {
            0 => izgaraOneri,
            1 => izgaraRisk,
            _ => null
        };

        public override void Yenile()
        {
            yz.Hazirla(Uygulama);
            AktifSekmeyiYenile();
        }

        // ---------- Arayüz ----------

        private PanelControl UstPanel()
        {
            var panel = new PanelControl { Dock = DockStyle.Top, Height = Olcek.S(56) };
            var btnEgit = new SimpleButton { Text = "🧠 Modelleri Yeniden Eğit", Bounds = new Rectangle(Olcek.S(8), Olcek.S(10), Olcek.S(230), Olcek.S(36)) };
            btnEgit.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEgit.Click += (s, e) => Guvenli(() =>
            {
                List<ModelOlcutleri> olcutler = yz.Egit(Uygulama);
                AktifSekmeyiYenile();
                Mesaj.Bilgi(FindForm(), "Modeller güncel ödünç geçmişiyle yeniden eğitildi.\n\n" +
                    string.Join("\n\n", olcutler.Select(o => o.ToString())));
            });
            var lbl = new LabelControl
            {
                Text = "Modeller kütüphanenin ödünç geçmişinden öğrenir (ML.NET). Yeni ödünçler biriktikçe yeniden eğitebilirsiniz.",
                Location = new Point(Olcek.S(252), Olcek.S(20))
            };
            lbl.Appearance.ForeColor = Color.DimGray;
            panel.Controls.Add(btnEgit);
            panel.Controls.Add(lbl);
            return panel;
        }

        private XtraTabPage OneriSayfasi()
        {
            var sayfa = new XtraTabPage { Text = "📚 Kitap Önerisi" };
            var ust = new PanelControl { Dock = DockStyle.Top, Height = Olcek.S(84) };

            var lblUye = new LabelControl { Text = "Üye:", Location = new Point(Olcek.S(10), Olcek.S(16)) };
            slkUye.Bounds = new Rectangle(Olcek.S(50), Olcek.S(12), Olcek.S(380), Olcek.S(28));
            slkUye.Properties.DisplayMember = nameof(UyeSecim.AdSoyad);
            slkUye.Properties.ValueMember = nameof(UyeSecim.Id);
            slkUye.Properties.NullText = "Öneri yapılacak üyeyi seçin";
            slkUye.Properties.PopupFormSize = new Size(Olcek.S(560), Olcek.S(340));
            slkUye.Properties.View.OptionsView.ShowIndicator = false;
            slkUye.Popup += (s, e) =>
            {
                if (slkUye.Properties.View.Columns[nameof(UyeSecim.Id)] is DevExpress.XtraGrid.Columns.GridColumn id)
                    id.Visible = false;
            };
            slkUye.EditValueChanged += (s, e) => Guvenli(OnerileriGoster);

            lblOneriBilgi.Location = new Point(Olcek.S(10), Olcek.S(52));
            lblOneriBilgi.Appearance.ForeColor = Color.SteelBlue;
            lblOneriBilgi.Text = "Seçilen üyenin geçmişine ve benzer okuyuculara göre rafta bulunan kitaplar önerilir.";

            ust.Controls.Add(lblUye);
            ust.Controls.Add(slkUye);
            ust.Controls.Add(lblOneriBilgi);
            sayfa.Controls.Add(izgaraOneri);
            sayfa.Controls.Add(ust);
            return sayfa;
        }

        private XtraTabPage RiskSayfasi()
        {
            var sayfa = new XtraTabPage { Text = "⚠ Gecikme Riski" };
            gorunumRisk.RowStyle += (s, e) =>
            {
                if (e.RowHandle < 0 || gorunumRisk.GetRow(e.RowHandle) is not RiskSatiri r)
                    return;
                Color? renk = r.RiskSeviyesi switch
                {
                    "Gecikti" => Color.FromArgb(255, 205, 210),
                    "Yüksek" => Color.FromArgb(255, 224, 178),
                    "Orta" => Color.FromArgb(255, 249, 196),
                    _ => null
                };
                if (renk != null)
                {
                    e.Appearance.BackColor = renk.Value;
                    e.HighPriority = true;
                }
            };
            sayfa.Controls.Add(izgaraRisk);
            return sayfa;
        }

        private XtraTabPage ModelSayfasi()
        {
            var sayfa = new XtraTabPage { Text = "📈 Model Başarısı" };
            memModel.Properties.ReadOnly = true;
            memModel.Properties.ScrollBars = ScrollBars.Vertical;
            memModel.Font = new Font("Consolas", 10.5F);
            sayfa.Controls.Add(memModel);
            return sayfa;
        }

        // ---------- Veriler ----------

        private void AktifSekmeyiYenile()
        {
            switch (sekmeler.SelectedTabPageIndex)
            {
                case 0:
                    slkUye.Properties.DataSource = Uygulama.Uyeler.AktifUyeler()
                        .Select(u => new UyeSecim(u.Id, u.UyeNo, u.AdSoyad, u.RolAciklamasi)).ToList();
                    OnerileriGoster();
                    break;
                case 1:
                    RiskleriGoster();
                    break;
                default:
                    ModelBilgisiniGoster();
                    break;
            }
        }

        private void OnerileriGoster()
        {
            if (slkUye.EditValue is not int uyeId)
            {
                izgaraOneri.DataSource = null;
                return;
            }
            izgaraOneri.DataSource = yz.Onerilerini(Uygulama, uyeId);
            if (!oneriSutunlari)
            {
                IzgaraYardimcisi.Sutunlar(gorunumOneri,
                    (nameof(KitapOnerisi.KitapAdi), "Önerilen Kitap"),
                    (nameof(KitapOnerisi.Yazar), "Yazar"),
                    (nameof(KitapOnerisi.Kategori), "Kategori"),
                    (nameof(KitapOnerisi.Puan), "Uygunluk Puanı"),
                    (nameof(KitapOnerisi.Neden), "Neden Önerildi?"));
                gorunumOneri.Columns[nameof(KitapOnerisi.Puan)].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gorunumOneri.Columns[nameof(KitapOnerisi.Puan)].DisplayFormat.FormatString = "0.000";
                oneriSutunlari = true;
            }
            gorunumOneri.BestFitColumns();
        }

        private void RiskleriGoster()
        {
            izgaraRisk.DataSource = yz.RiskListesi(Uygulama);
            if (riskSutunlari)
                return;
            IzgaraYardimcisi.Sutunlar(gorunumRisk,
                (nameof(RiskSatiri.KitapAdi), "Kitap"),
                (nameof(RiskSatiri.UyeNo), "Üye No"),
                (nameof(RiskSatiri.UyeAdSoyad), "Üye"),
                (nameof(RiskSatiri.Uyelik), "Üyelik"),
                (nameof(RiskSatiri.SonTeslimTarihi), "Son Teslim"),
                (nameof(RiskSatiri.KalanGun), "Kalan Gün"),
                (nameof(RiskSatiri.RiskYuzdesi), "Gecikme Olasılığı (%)"),
                (nameof(RiskSatiri.RiskSeviyesi), "Risk"),
                (nameof(RiskSatiri.Aciklama), "Etkenler"));
            riskSutunlari = true;
        }

        private void ModelBilgisiniGoster()
        {
            var satirlar = new List<string>
            {
                "YAPAY ZEKÂ MODELLERİ (ML.NET 4)",
                "================================",
                "",
                "1) Kitap Önerisi — Matrix Factorization (one-class, örtük geri bildirim)",
                "   Üye × kitap ödünç matrisinden 'benzer okuyucular' ilişkisini öğrenir.",
                "   Değerlendirme: her üyenin son okuduğu kitap ayrılır; model kalanlarla eğitilir ve",
                "   bu kitabın ilk 10 öneride çıkma oranı (HitRate@10) ölçülür.",
                "",
                "2) Gecikme Riski — FastTree (karar ağaçları, ikili sınıflandırma)",
                "   Özellikler: üyelik türü, kategori, sayfa sayısı, ödünç süresi, ay,",
                "   üyenin o tarihe kadarki ödünç sayısı ve gecikme oranı.",
                "   Değerlendirme: verinin %20'si test için ayrılır (AUC, doğruluk, F1, recall).",
                ""
            };
            foreach (var model in new IYapayZekaModeli[] { yz.Oneri, yz.Risk })
            {
                satirlar.Add($"• {model.Ad}");
                if (model.SonOlcutler is ModelOlcutleri o)
                {
                    satirlar.Add($"    Eğitim: {o.EgitimZamani:dd.MM.yyyy HH:mm}  ({o.EgitimKayitSayisi} eğitim / {o.TestKayitSayisi} test kaydı)");
                    foreach (var (ad, deger) in o.Olcutler)
                        satirlar.Add($"    {ad,-34}: {deger:0.000}");
                }
                else
                {
                    satirlar.Add(model.HazirMi
                        ? "    Model diskten yüklendi. Ölçütleri görmek için 'Modelleri Yeniden Eğit'e basın."
                        : "    Model henüz hazır değil.");
                }
                satirlar.Add("");
            }
            satirlar.Add($"Model dosyaları: {ModelTemeli.ModelKlasoru}");
            memModel.Text = string.Join(Environment.NewLine, satirlar);
        }
    }
}
