using System.Text.Json;

namespace KutuphaneTakip.DataAccess.Baglam
{
    /// <summary>
    /// Veritabanı dosyasının yolunu belirler. Bağlantı bilgisi koda gömülmez:
    /// uygulama klasöründeki <c>appsettings.json</c> (repoya yüklenmez) okunur, yoksa varsayılan yol kullanılır.
    /// </summary>
    public static class VeritabaniAyarlari
    {
        public const string AyarDosyasiAdi = "appsettings.json";

        public static string VarsayilanVeritabaniYolu => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KutuphaneTakip", "kutuphane.db");

        /// <summary>SQLite bağlantı dizesini döndürür ve veritabanı klasörünü oluşturur.</summary>
        public static string BaglantiDizesi()
        {
            string yol = AyardanVeritabaniYolu() ?? VarsayilanVeritabaniYolu;
            string? klasor = Path.GetDirectoryName(Path.GetFullPath(yol));
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);
            return $"Data Source={yol}";
        }

        private static string? AyardanVeritabaniYolu()
        {
            string ayarYolu = Path.Combine(AppContext.BaseDirectory, AyarDosyasiAdi);
            if (!File.Exists(ayarYolu))
                return null;
            try
            {
                using JsonDocument belge = JsonDocument.Parse(File.ReadAllText(ayarYolu));
                if (belge.RootElement.TryGetProperty("VeritabaniYolu", out JsonElement deger) && deger.ValueKind == JsonValueKind.String)
                {
                    string? yol = deger.GetString();
                    if (!string.IsNullOrWhiteSpace(yol))
                        return Environment.ExpandEnvironmentVariables(yol);
                }
            }
            catch (JsonException)
            {
                // bozuk ayar dosyası: varsayılan yol kullanılır
            }
            return null;
        }
    }
}
