using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using KutuphaneTakip.Business.Servisler;
using KutuphaneTakip.Entities.Ortak;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Formlar
{
    /// <summary>
    /// Tanım formunda gösterilecek bir alanın tarifi: başlık, değeri okuyan/yazan temsilciler (delegate)
    /// ve basit doğrulama bilgileri. Aynı form bu tariflerle kategori, yazar ve yayınevi için kullanılır.
    /// </summary>
    public record TanimAlani<T>(
        string Baslik,
        Func<T, string?> Oku,
        Action<T, string> Yaz,
        bool Zorunlu = false,
        int MaksUzunluk = 100,
        (int Min, int Max)? SayiAraligi = null);

    /// <summary>Generic ekleme/düzenleme penceresi. Alanlar TanimAlani listesinden otomatik oluşturulur.</summary>
    public class TanimForm<T> : XtraForm where T : BaseEntity, new()
    {
        private readonly TanimServisi<T> servis;
        private readonly IReadOnlyList<TanimAlani<T>> alanlar;
        private readonly T varlik;
        private readonly List<TextEdit> kutular = new();

        public TanimForm(TanimServisi<T> servis, IReadOnlyList<TanimAlani<T>> alanlar, T? varlik = null)
        {
            this.servis = servis;
            this.alanlar = alanlar;
            this.varlik = varlik ?? new T();

            Text = (varlik == null ? "Yeni " : "Düzenle — ") + servis.VarlikAdi;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            FormBoyutu.Ayarla(this, 460, 70 + alanlar.Count * 34 + 50);
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);

            foreach (TanimAlani<T> alan in alanlar)
            {
                var kutu = new TextEdit { Text = alan.Oku(varlik) ?? "" };
                kutu.Properties.MaxLength = alan.MaksUzunluk;
                if (alan.SayiAraligi != null)
                    kutu.Properties.NullValuePrompt = $"{alan.SayiAraligi.Value.Min}–{alan.SayiAraligi.Value.Max}";
                kutular.Add(kutu);
                layout.AddItem(alan.Baslik + (alan.Zorunlu ? " *" : ""), kutu);
            }

            var btnKaydet = new SimpleButton { Text = "Kaydet" };
            var btnIptal = new SimpleButton { Text = "Vazgeç", DialogResult = DialogResult.Cancel };
            btnKaydet.Click += (s, e) => Kaydet();
            layout.AddItem(new EmptySpaceItem());
            LayoutControlItem kaydet = layout.AddItem(string.Empty, btnKaydet);
            kaydet.TextVisible = false;
            layout.AddItem(string.Empty, btnIptal, kaydet, DevExpress.XtraLayout.Utils.InsertType.Right).TextVisible = false;
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
        }

        private List<string> Dogrula()
        {
            var hatalar = new List<string>();
            for (int i = 0; i < alanlar.Count; i++)
            {
                TanimAlani<T> alan = alanlar[i];
                string deger = kutular[i].Text.Trim();
                if (alan.Zorunlu && deger.Length == 0)
                    hatalar.Add($"{alan.Baslik} boş bırakılamaz.");
                if (alan.SayiAraligi is (int min, int max) && deger.Length > 0 &&
                    (!int.TryParse(deger, out int sayi) || sayi < min || sayi > max))
                    hatalar.Add($"{alan.Baslik} {min} ile {max} arasında bir sayı olmalıdır.");
            }
            return hatalar;
        }

        private void Kaydet()
        {
            List<string> hatalar = Dogrula();
            if (hatalar.Count > 0)
            {
                Mesaj.Uyari(this, "Lütfen bilgileri düzeltin:\n• " + string.Join("\n• ", hatalar));
                return;
            }

            try
            {
                for (int i = 0; i < alanlar.Count; i++)
                    alanlar[i].Yaz(varlik, kutular[i].Text.Trim());
                servis.Kaydet(varlik);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Başarısız kayıttan sonra bellekteki nesne eski hâline döner; kullanıcı girdisi kutularda kalır
                servis.GeriAl(varlik);
                Mesaj.Goster(this, ex);
            }
        }
    }
}
