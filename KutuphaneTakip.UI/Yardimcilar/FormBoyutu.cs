namespace KutuphaneTakip.UI.Yardimcilar
{
    /// <summary>
    /// Koddan oluşturulan pencereler yüksek DPI ekranlarda küçük kalmasın diye
    /// istemci alanını ekran ölçeğine göre büyütür.
    /// </summary>
    public static class FormBoyutu
    {
        public static void Ayarla(Form form, int genislik, int yukseklik)
        {
            float olcek = form.DeviceDpi / 96f;
            form.ClientSize = new Size((int)(genislik * olcek), (int)(yukseklik * olcek));
        }
    }
}
