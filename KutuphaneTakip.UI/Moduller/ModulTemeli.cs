using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using KutuphaneTakip.Business;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Moduller
{
    /// <summary>
    /// Ana pencerede gösterilen her ekranın (modülün) soyut temel sınıfı.
    /// Ribbon'daki ortak butonlar (Yeni, Düzenle, Sil, Yenile, Dışa aktar) aktif modülün
    /// bu sanal metotlarını çağırır; her modül kendi davranışını tanımlar (çok biçimlilik).
    /// </summary>
    public abstract class ModulTemeli : XtraUserControl
    {
        protected ModulTemeli(KutuphaneUygulamasi uygulama)
        {
            Uygulama = uygulama;
            Dock = DockStyle.Fill;
        }

        protected KutuphaneUygulamasi Uygulama { get; }

        public abstract string Baslik { get; }

        /// <summary>Ekrandaki verileri veritabanından yeniden yükler.</summary>
        public abstract void Yenile();

        public virtual bool KayitIslemleriVar => false;
        public virtual void Yeni() { }
        public virtual void Duzenle() { }
        public virtual void Sil() { }

        /// <summary>Excel/PDF/yazdırma için kullanılacak ana ızgara (yoksa null).</summary>
        public virtual GridControl? AnaIzgara => null;

        /// <summary>Hata yakalama kalıbını tek yerde toplar: işlem hata verirse kullanıcıya anlamlı mesaj gösterilir.</summary>
        protected void Guvenli(Action islem)
        {
            try
            {
                islem();
            }
            catch (Exception ex)
            {
                Mesaj.Goster(FindForm(), ex);
            }
        }
    }
}
