using System.Security.Cryptography;

namespace KutuphaneTakip.DataAccess.Guvenlik
{
    /// <summary>
    /// Parolaları PBKDF2 (SHA-256, 100.000 tekrar) ile tuzlayarak özetler. Düz metin parola hiçbir yerde saklanmaz.
    /// </summary>
    public static class ParolaYardimcisi
    {
        private const int TuzUzunlugu = 16;
        private const int OzetUzunlugu = 32;
        private const int Tekrar = 100_000;

        public static (string Ozet, string Tuz) Ozetle(string parola)
        {
            byte[] tuz = RandomNumberGenerator.GetBytes(TuzUzunlugu);
            byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(parola, tuz, Tekrar, HashAlgorithmName.SHA256, OzetUzunlugu);
            return (Convert.ToBase64String(ozet), Convert.ToBase64String(tuz));
        }

        public static bool Dogrula(string parola, string kayitliOzet, string kayitliTuz)
        {
            try
            {
                byte[] tuz = Convert.FromBase64String(kayitliTuz);
                byte[] beklenen = Convert.FromBase64String(kayitliOzet);
                byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(parola, tuz, Tekrar, HashAlgorithmName.SHA256, beklenen.Length);
                return CryptographicOperations.FixedTimeEquals(ozet, beklenen);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
