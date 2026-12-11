using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace KutuphaneTakip.UI.Yardimcilar
{
    /// <summary>Tüm modüllerdeki GridControl'leri aynı kurallarla hazırlayan yardımcı.</summary>
    public static class IzgaraYardimcisi
    {
        public static (GridControl Izgara, GridView Gorunum) Olustur(bool aramaPaneli = true)
        {
            var izgara = new GridControl { Dock = DockStyle.Fill };
            var gorunum = new GridView(izgara);
            izgara.MainView = gorunum;

            gorunum.OptionsBehavior.Editable = false;
            gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
            gorunum.OptionsView.ShowGroupPanel = true;
            gorunum.OptionsView.ColumnAutoWidth = false;
            gorunum.OptionsView.ShowAutoFilterRow = false;
            gorunum.OptionsFind.AlwaysVisible = aramaPaneli;
            gorunum.OptionsFind.FindNullPrompt = "Aramak için yazın...";
            gorunum.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            return (izgara, gorunum);
        }

        /// <summary>Sütun başlıklarını ve görünürlüğünü ayarlar; listede olmayan sütunlar gizlenir.</summary>
        public static void Sutunlar(GridView gorunum, params (string Alan, string Baslik)[] sutunlar)
        {
            gorunum.BeginUpdate();
            try
            {
                gorunum.PopulateColumns();
                foreach (DevExpress.XtraGrid.Columns.GridColumn kolon in gorunum.Columns)
                    kolon.Visible = false;

                // Sıra sondan başa doğru her sütunu en başa (0) koyarak verilir; böylece
                // görünür sütunların ara indeksleri birbirini kaydırmaz.
                var gorunenler = new List<DevExpress.XtraGrid.Columns.GridColumn>();
                foreach (var (alan, baslik) in sutunlar)
                {
                    var kolon = gorunum.Columns.ColumnByFieldName(alan);
                    if (kolon == null)
                        continue;
                    kolon.Caption = baslik;
                    gorunenler.Add(kolon);
                }
                for (int i = gorunenler.Count - 1; i >= 0; i--)
                    gorunenler[i].VisibleIndex = 0;
            }
            finally
            {
                gorunum.EndUpdate();
            }
            gorunum.BestFitColumns();
        }

        /// <summary>Satıra çift tıklanınca verilen işlemi çalıştırır (başlık/boş alan tıklamaları yok sayılır).</summary>
        public static void CiftTiklama(GridView gorunum, Action islem)
        {
            gorunum.DoubleClick += (s, e) =>
            {
                if (e is not DevExpress.Utils.DXMouseEventArgs fare)
                    return;
                GridHitInfo bilgi = gorunum.CalcHitInfo(fare.Location);
                if (bilgi.InRow || bilgi.InRowCell)
                    islem();
            };
        }

        public static T? SeciliSatir<T>(GridView gorunum) where T : class =>
            gorunum.GetFocusedRow() as T;
    }
}
