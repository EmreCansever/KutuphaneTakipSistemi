using KutuphaneTakip.AI.Modeller;
using KutuphaneTakip.Entities.Varliklar;
using Microsoft.ML;

namespace KutuphaneTakip.AI
{
    public abstract class ModelTemeli : IYapayZekaModeli
    {
        protected readonly MLContext Ml = new(seed: 219);
        protected ITransformer? Model;
        protected DataViewSchema? Sema;

        public static string ModelKlasoru => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KutuphaneTakip", "Modeller");

        public abstract string Ad { get; }
        protected abstract string DosyaAdi { get; }

        public bool HazirMi => Model != null;
        public ModelOlcutleri? SonOlcutler { get; protected set; }

        protected string DosyaYolu => Path.Combine(ModelKlasoru, DosyaAdi);

        public abstract ModelOlcutleri Egit(IReadOnlyList<Odunc> oduncGecmisi);

        protected abstract void ModelHazir();

        protected void Kaydet()
        {
            if (Model == null || Sema == null)
                return;
            Directory.CreateDirectory(ModelKlasoru);
            Ml.Model.Save(Model, Sema, DosyaYolu);
        }

        public bool DiskteVarsaYukle()
        {
            if (!File.Exists(DosyaYolu))
                return false;
            try
            {
                Model = Ml.Model.Load(DosyaYolu, out DataViewSchema sema);
                Sema = sema;
                ModelHazir();
                return true;
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is FormatException || ex is IOException || ex is ArgumentException)
            {
                Model = null;
                return false;
            }
        }
    }
}
