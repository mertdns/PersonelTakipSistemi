
namespace PersonelTakipSistemi_UI.Helper
{
    public static class DataGridViewHelper
    {
        public static void SutunGizle(DataGridView dgw, string sutunAd)
        {
            if (string.IsNullOrWhiteSpace(sutunAd)) return;

            if (dgw.Columns[sutunAd] is { } idKolonu)
            {
                idKolonu.Visible = false;
            }
        }
    }
}
