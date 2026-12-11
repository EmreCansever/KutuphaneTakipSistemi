namespace KutuphaneTakip.UI.Yardimcilar
{
    /// <summary>
    /// Kod ile yerleştirilen denetimlerin boyutlarını ekran DPI'ına göre ölçekler.
    /// (Bir UserControl yapıcı metodunda henüz forma eklenmediği için kendi DeviceDpi değeri 96 döner;
    /// bu yüzden ekranın gerçek DPI değeri bir kez okunup saklanır.)
    /// </summary>
    public static class Olcek
    {
        private static readonly Lazy<float> carpan = new(() =>
        {
            using Graphics g = Graphics.FromHwnd(IntPtr.Zero);
            return g.DpiX / 96f;
        });

        public static float Carpan => carpan.Value;

        /// <summary>96 DPI'a göre verilen piksel değerini geçerli ekran için ölçekler.</summary>
        public static int S(int piksel) => (int)Math.Round(piksel * Carpan);
    }
}
