using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using KutuphaneTakip.Business;
using KutuphaneTakip.Business.Servisler;
using KutuphaneTakip.Entities.Ortak;
using KutuphaneTakip.Entities.Varliklar;
using KutuphaneTakip.UI.Formlar;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Moduller
{
    /// <summary>
    /// Kategori, yazar ve yayınevi tanımlarının yönetildiği modül. Her sekme aynı generic
    /// TanimSekmesi&lt;T&gt; sınıfından oluşturulur; Ribbon butonları seçili sekmeye yönlendirilir.
    /// </summary>
    public class TanimlarModulu : ModulTemeli
    {
        private readonly XtraTabControl sekmeler = new() { Dock = DockStyle.Fill };
        private readonly List<TanimSekmesi> sekmeListesi = new();

        public TanimlarModulu(KutuphaneUygulamasi uygulama) : base(uygulama)
        {
            SekmeEkle(new TanimSekmesi<Kategori>(uygulama.Kategoriler, new TanimAlani<Kategori>[]
                {
                    new("Kategori adı", k => k.Ad, (k, v) => k.Ad = v, Zorunlu: true, MaksUzunluk: 60),
                    new("Açıklama", k => k.Aciklama, (k, v) => k.Aciklama = Bos(v), MaksUzunluk: 250)
                },
                (nameof(Kategori.Ad), "Kategori"), (nameof(Kategori.Aciklama), "Açıklama")), "Kategoriler");

            SekmeEkle(new TanimSekmesi<Yazar>(uygulama.Yazarlar, new TanimAlani<Yazar>[]
                {
                    new("Ad", y => y.Ad, (y, v) => y.Ad = v, Zorunlu: true, MaksUzunluk: 60),
                    new("Soyad", y => y.Soyad, (y, v) => y.Soyad = v, MaksUzunluk: 60),
                    new("Ülke", y => y.Ulke, (y, v) => y.Ulke = Bos(v), MaksUzunluk: 60),
                    new("Doğum yılı", y => y.DogumYili?.ToString(), (y, v) => y.DogumYili = v.Length == 0 ? null : int.Parse(v),
                        SayiAraligi: (1000, DateTime.Today.Year))
                },
                (nameof(Yazar.Ad), "Ad"), (nameof(Yazar.Soyad), "Soyad"), (nameof(Yazar.Ulke), "Ülke"),
                (nameof(Yazar.DogumYili), "Doğum Yılı")), "Yazarlar");

            SekmeEkle(new TanimSekmesi<Yayinevi>(uygulama.Yayinevleri, new TanimAlani<Yayinevi>[]
                {
                    new("Yayınevi adı", y => y.Ad, (y, v) => y.Ad = v, Zorunlu: true, MaksUzunluk: 80),
                    new("Şehir", y => y.Sehir, (y, v) => y.Sehir = Bos(v), MaksUzunluk: 60)
                },
                (nameof(Yayinevi.Ad), "Yayınevi"), (nameof(Yayinevi.Sehir), "Şehir")), "Yayınevleri");

            // Gizli sekmedeki ızgara henüz oluşturulmadığı için veriler sekme seçildiğinde yüklenir
            sekmeler.SelectedPageChanged += (s, e) => Aktif.Yenile();
            Controls.Add(sekmeler);
        }

        private static string? Bos(string v) => v.Length == 0 ? null : v;

        private void SekmeEkle(TanimSekmesi sekme, string baslik)
        {
            var sayfa = new XtraTabPage { Text = baslik };
            sekme.Dock = DockStyle.Fill;
            sayfa.Controls.Add(sekme);
            sekmeler.TabPages.Add(sayfa);
            sekmeListesi.Add(sekme);
        }

        private TanimSekmesi Aktif => sekmeListesi[Math.Max(0, sekmeler.SelectedTabPageIndex)];

        public override string Baslik => "Tanımlar";
        public override bool KayitIslemleriVar => true;
        public override GridControl AnaIzgara => Aktif.Izgara;

        public override void Yenile() => Aktif.Yenile();

        public override void Yeni() => Aktif.Yeni();
        public override void Duzenle() => Aktif.Duzenle();
        public override void Sil() => Aktif.Sil();
    }

    /// <summary>Sekmelerin ortak soyut tabanı; modül sekmeleri tür bilmeden bu arayüzle yönetir.</summary>
    public abstract class TanimSekmesi : XtraUserControl
    {
        public abstract GridControl Izgara { get; }
        public abstract void Yenile();
        public abstract void Yeni();
        public abstract void Duzenle();
        public abstract void Sil();
    }

    /// <summary>Tek bir tanım tablosunu (T) listeleyen ve ekleme/düzenleme/silme yapan generic sekme.</summary>
    public class TanimSekmesi<T> : TanimSekmesi where T : BaseEntity, new()
    {
        private const string KitapSayisiAlani = "KitapSayisi";

        private readonly TanimServisi<T> servis;
        private readonly IReadOnlyList<TanimAlani<T>> alanlar;
        private readonly (string Alan, string Baslik)[] sutunlar;
        private readonly GridControl izgara;
        private readonly GridView gorunum;
        private Dictionary<int, int> kitapSayilari = new();
        private bool sutunlarHazir;

        public TanimSekmesi(TanimServisi<T> servis, IReadOnlyList<TanimAlani<T>> alanlar, params (string Alan, string Baslik)[] sutunlar)
        {
            this.servis = servis;
            this.alanlar = alanlar;
            this.sutunlar = sutunlar;
            (izgara, gorunum) = IzgaraYardimcisi.Olustur();
            gorunum.OptionsView.ShowGroupPanel = false;
            gorunum.CustomUnboundColumnData += (s, e) =>
            {
                if (e.IsGetData && e.Column.FieldName == KitapSayisiAlani && e.Row is T satir)
                    e.Value = kitapSayilari.GetValueOrDefault(satir.Id);
            };
            IzgaraYardimcisi.CiftTiklama(gorunum, Duzenle);
            Controls.Add(izgara);
        }

        public override GridControl Izgara => izgara;

        public override void Yenile()
        {
            kitapSayilari = servis.KitapSayilari();
            izgara.DataSource = servis.Listele();
            if (sutunlarHazir)
                return;

            IzgaraYardimcisi.Sutunlar(gorunum, sutunlar);
            // Kayıtta saklanmayan, hesaplanan sütun: bu tanımı kullanan kitap sayısı
            var kolon = new GridColumn
            {
                FieldName = KitapSayisiAlani,
                Caption = "Kitap Sayısı",
                UnboundDataType = typeof(int),
                Visible = true
            };
            gorunum.Columns.Add(kolon);
            kolon.VisibleIndex = sutunlar.Length;
            kolon.BestFit();
            sutunlarHazir = true;
        }

        private T? Secili() => gorunum.GetFocusedRow() as T;

        public override void Yeni()
        {
            using var form = new TanimForm<T>(servis, alanlar);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                Yenile();
        }

        public override void Duzenle()
        {
            if (Secili() is not T secili)
                return;
            using var form = new TanimForm<T>(servis, alanlar, secili);
            form.ShowDialog(FindForm());
            Yenile();
        }

        public override void Sil()
        {
            if (Secili() is not T secili)
                return;
            if (!Mesaj.Onay(FindForm(), $"Seçili {servis.VarlikAdi.ToLower()} kaydı silinsin mi?"))
                return;
            try
            {
                servis.Sil(secili);
                Yenile();
            }
            catch (Exception ex)
            {
                Mesaj.Goster(FindForm(), ex);
            }
        }
    }
}
