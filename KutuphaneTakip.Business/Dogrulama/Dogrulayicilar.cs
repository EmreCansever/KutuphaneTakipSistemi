using System.Text.RegularExpressions;
using KutuphaneTakip.Business.Hatalar;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Dogrulama
{
    /// <summary>Bir varlığın kurallara uygunluğunu kontrol eden genel sözleşme.</summary>
    public interface IDogrulayici<in T>
    {
        List<string> Dogrula(T varlik);
    }

    public static class DogrulayiciUzantilari
    {
        /// <summary>Hata varsa tümünü tek bir DogrulamaHatasi ile fırlatır.</summary>
        public static void DogrulaVeFirlat<T>(this IDogrulayici<T> dogrulayici, T varlik)
        {
            List<string> hatalar = dogrulayici.Dogrula(varlik);
            if (hatalar.Count > 0)
                throw new DogrulamaHatasi(hatalar);
        }
    }

    public class KitapDogrulayici : IDogrulayici<Kitap>
    {
        public List<string> Dogrula(Kitap k)
        {
            var hatalar = new List<string>();
            if (string.IsNullOrWhiteSpace(k.Ad))
                hatalar.Add("Kitap adı boş olamaz.");
            if (!IsbnGecerliMi(k.Isbn))
                hatalar.Add("ISBN geçersiz (10 veya 13 haneli ve kontrol hanesi doğru olmalı).");
            if (k.KategoriId <= 0)
                hatalar.Add("Kategori seçilmelidir.");
            if (k.YazarId <= 0)
                hatalar.Add("Yazar seçilmelidir.");
            if (k.YayinYili is int yil && (yil < 1450 || yil > DateTime.Today.Year))
                hatalar.Add($"Yayın yılı 1450 ile {DateTime.Today.Year} arasında olmalıdır.");
            if (k.SayfaSayisi is int sayfa && (sayfa < 1 || sayfa > 10000))
                hatalar.Add("Sayfa sayısı 1 ile 10000 arasında olmalıdır.");
            if (k.StokAdedi < 1)
                hatalar.Add("Stok adedi en az 1 olmalıdır.");
            return hatalar;
        }

        /// <summary>ISBN-10 veya ISBN-13 kontrol hanesini doğrular (tire ve boşluklar yok sayılır).</summary>
        public static bool IsbnGecerliMi(string? isbn)
        {
            string s = (isbn ?? "").Replace("-", "").Replace(" ", "").ToUpperInvariant();
            if (s.Length == 13 && s.All(char.IsDigit))
            {
                int toplam = 0;
                for (int i = 0; i < 12; i++)
                    toplam += (s[i] - '0') * (i % 2 == 0 ? 1 : 3);
                return (10 - toplam % 10) % 10 == s[12] - '0';
            }
            if (s.Length == 10 && s[..9].All(char.IsDigit) && (char.IsDigit(s[9]) || s[9] == 'X'))
            {
                int toplam = 0;
                for (int i = 0; i < 9; i++)
                    toplam += (s[i] - '0') * (10 - i);
                toplam += s[9] == 'X' ? 10 : s[9] - '0';
                return toplam % 11 == 0;
            }
            return false;
        }
    }

    public class UyeDogrulayici : IDogrulayici<Uye>
    {
        private static readonly Regex EpostaDeseni = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex TelefonDeseni = new(@"^0?5\d{9}$", RegexOptions.Compiled);

        public List<string> Dogrula(Uye u)
        {
            var hatalar = new List<string>();
            if (string.IsNullOrWhiteSpace(u.Ad))
                hatalar.Add("Ad boş olamaz.");
            if (string.IsNullOrWhiteSpace(u.Soyad))
                hatalar.Add("Soyad boş olamaz.");
            if (!string.IsNullOrWhiteSpace(u.Eposta) && !EpostaDeseni.IsMatch(u.Eposta))
                hatalar.Add("E-posta adresi geçerli değil.");
            if (!string.IsNullOrWhiteSpace(u.Telefon) && !TelefonDeseni.IsMatch(TelefonuSadelestir(u.Telefon)))
                hatalar.Add("Telefon numarası 05XX XXX XX XX biçiminde olmalıdır.");
            if (string.IsNullOrWhiteSpace(u.Telefon) && string.IsNullOrWhiteSpace(u.Eposta))
                hatalar.Add("İletişim için telefon veya e-posta bilgisinden en az biri girilmelidir.");
            return hatalar;
        }

        public static string TelefonuSadelestir(string telefon) =>
            new string(telefon.Where(char.IsDigit).ToArray());
    }

    public class TanimDogrulayici : IDogrulayici<(string Ad, string Alan)>
    {
        public List<string> Dogrula((string Ad, string Alan) t)
        {
            var hatalar = new List<string>();
            if (string.IsNullOrWhiteSpace(t.Ad))
                hatalar.Add($"{t.Alan} adı boş olamaz.");
            else if (t.Ad.Trim().Length > 60)
                hatalar.Add($"{t.Alan} adı en fazla 60 karakter olabilir.");
            return hatalar;
        }
    }
}
