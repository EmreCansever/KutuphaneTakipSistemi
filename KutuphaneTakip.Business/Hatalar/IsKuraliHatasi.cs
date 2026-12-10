namespace KutuphaneTakip.Business.Hatalar
{
    /// <summary>
    /// Bir iş kuralı ihlal edildiğinde fırlatılır (ör. üyenin kitap sınırı dolu).
    /// Mesajı doğrudan kullanıcıya gösterilebilir.
    /// </summary>
    public class IsKuraliHatasi : Exception
    {
        public IsKuraliHatasi(string mesaj) : base(mesaj) { }
    }

    /// <summary>Girilen verilerde bir veya daha fazla doğrulama hatası olduğunda fırlatılır.</summary>
    public class DogrulamaHatasi : IsKuraliHatasi
    {
        public DogrulamaHatasi(IReadOnlyList<string> hatalar)
            : base("Lütfen aşağıdaki alanları düzeltin:\n• " + string.Join("\n• ", hatalar))
        {
            Hatalar = hatalar;
        }

        public IReadOnlyList<string> Hatalar { get; }
    }
}
