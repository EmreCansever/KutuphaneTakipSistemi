using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using KutuphaneTakip.Business;
using KutuphaneTakip.UI.Formlar;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            Application.ThreadException += (s, e) => Mesaj.BeklenmeyenHata(null, e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                    Mesaj.BeklenmeyenHata(null, ex);
            };

            using var uygulama = new KutuphaneUygulamasi();
            try
            {
                SplashScreenManager.ShowDefaultWaitForm("Kütüphane Takip Sistemi", "Veritabanı hazırlanıyor...");
                uygulama.VeritabaniniHazirla();
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseDefaultWaitForm();
                Mesaj.Hata(null, "Veritabanı açılamadı. Uygulama kapatılacak.\n\nAyrıntı: " + ex.Message);
                return;
            }
            SplashScreenManager.CloseDefaultWaitForm();

            using (var giris = new GirisForm(uygulama))
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new AnaForm(uygulama));
        }
    }
}
