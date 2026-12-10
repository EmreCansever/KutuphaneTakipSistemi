using DevExpress.XtraEditors;
using KutuphaneTakip.Business.Hatalar;

namespace KutuphaneTakip.UI.Yardimcilar
{
    /// <summary>Tüm formlarda aynı görünümde mesaj kutuları göstermek için yardımcı sınıf.</summary>
    public static class Mesaj
    {
        private const string Baslik = "Kütüphane Takip Sistemi";

        public static void Bilgi(IWin32Window? sahip, string metin) =>
            XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Uyari(IWin32Window? sahip, string metin) =>
            XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Hata(IWin32Window? sahip, string metin) =>
            XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Onay(IWin32Window? sahip, string metin) =>
            XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>
        /// İş kuralı / doğrulama hatalarını uyarı olarak, diğerlerini hata olarak gösterir.
        /// Formlarda try/catch bloklarının ortak noktası.
        /// </summary>
        public static void Goster(IWin32Window? sahip, Exception ex)
        {
            if (ex is IsKuraliHatasi)
                Uyari(sahip, ex.Message);
            else
                BeklenmeyenHata(sahip, ex);
        }

        public static void BeklenmeyenHata(IWin32Window? sahip, Exception ex) =>
            Hata(sahip, "Beklenmeyen bir hata oluştu. İşlem tamamlanamadı.\n\n" + ex.GetBaseException().Message);
    }
}
