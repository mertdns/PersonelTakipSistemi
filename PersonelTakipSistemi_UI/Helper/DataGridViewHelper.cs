
namespace PersonelTakipSistemi_UI.Helper
{
    public static class DataGridViewHelper
    {
        public static void KolonGizle(DataGridView dgw, string gizlenecekKolonAdi)
        {
            if (string.IsNullOrWhiteSpace(gizlenecekKolonAdi)) return;

            if (dgw.Columns[gizlenecekKolonAdi] is { } kolon)
            {
                kolon.Visible = false;
            }
        }
    }
}
