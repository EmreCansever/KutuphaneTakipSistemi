using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using KutuphaneTakip.Business;
using KutuphaneTakip.UI.Yardimcilar;

namespace KutuphaneTakip.UI.Moduller
{
    public abstract class ModulTemeli : XtraUserControl
    {
        protected ModulTemeli(KutuphaneUygulamasi uygulama)
        {
            Uygulama = uygulama;
            Dock = DockStyle.Fill;
        }

        protected KutuphaneUygulamasi Uygulama { get; }

        public abstract string Baslik { get; }

        public abstract void Yenile();

        public virtual bool KayitIslemleriVar => false;
        public virtual void Yeni() { }
        public virtual void Duzenle() { }
        public virtual void Sil() { }

        public virtual GridControl? AnaIzgara => null;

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
