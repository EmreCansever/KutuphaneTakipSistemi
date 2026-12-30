namespace KutuphaneTakip.UI.Yardimcilar
{
    public static class Olcek
    {
        private static readonly Lazy<float> carpan = new(() =>
        {
            using Graphics g = Graphics.FromHwnd(IntPtr.Zero);
            return g.DpiX / 96f;
        });

        public static float Carpan => carpan.Value;

        public static int S(int piksel) => (int)Math.Round(piksel * Carpan);
    }
}
