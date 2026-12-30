namespace KutuphaneTakip.UI.Yardimcilar
{
    public static class FormBoyutu
    {
        public static void Ayarla(Form form, int genislik, int yukseklik)
        {
            float olcek = form.DeviceDpi / 96f;
            form.ClientSize = new Size((int)(genislik * olcek), (int)(yukseklik * olcek));
        }
    }
}
