using DevExpress.XtraGrid.Views.Grid;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.Entities.Enumlar;

namespace KutuphaneTakip.UI.Yardimcilar
{
    public static class OduncSatirRengi
    {
        public static void Uygula(object? sender, RowStyleEventArgs e)
        {
            if (sender is not GridView gorunum || e.RowHandle < 0 || gorunum.GetRow(e.RowHandle) is not OduncListeOgesi o)
                return;
            switch (o.Durum)
            {
                case OduncDurumu.Gecikmis:
                    e.Appearance.BackColor = Color.FromArgb(255, 205, 210);
                    e.HighPriority = true;
                    break;
                case OduncDurumu.Oduncte:
                    e.Appearance.BackColor = Color.FromArgb(255, 249, 196);
                    e.HighPriority = true;
                    break;
                case OduncDurumu.GecIadeEdildi:
                    e.Appearance.ForeColor = Color.FromArgb(230, 81, 0);
                    break;
            }
        }
    }
}
