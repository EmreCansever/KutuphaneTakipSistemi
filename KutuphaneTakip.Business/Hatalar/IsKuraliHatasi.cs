namespace KutuphaneTakip.Business.Hatalar
{
    public class IsKuraliHatasi : Exception
    {
        public IsKuraliHatasi(string mesaj) : base(mesaj) { }
    }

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
