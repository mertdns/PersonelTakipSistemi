using Microsoft.EntityFrameworkCore.Query.Internal;
using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_DTO.DTOs.Bolum;

namespace PersonelTakipSistemi_UI.Helper
{
    public class BolumHelper
    {
        public static List<BolumListDTO> Bolumler { get; private set; }
        
        public static async Task BolumleriYukleAsync(ComboBox cmbBolumler, IBolumService bolumService, string displayMember = "BolumAd", string valueMember = "Id")
        {
            Bolumler = await bolumService.SListele();

            var seciliBolumId = cmbBolumler.SelectedValue;

            cmbBolumler.Text = "";
            cmbBolumler.DisplayMember = displayMember;
            cmbBolumler.ValueMember = valueMember;
            cmbBolumler.DataSource = Bolumler;

            if (seciliBolumId != null)
            {
                cmbBolumler.SelectedValue = seciliBolumId;
            }
        }

        public static List<BolumListDTO> DisktenFiltrele(Func<BolumListDTO, bool> kural)
        {
            ArgumentNullException.ThrowIfNull(kural);

            return Bolumler
                .Where(kural)
                .Select(x => new BolumListDTO
                {
                    Id = x.Id,
                    BolumAd = x.BolumAd
                })
                .ToList();
        }

        public static void TxtBolumAraKeyDown(ComboBox cmbBolumler, KeyEventArgs e, Action<object, EventArgs> CmbBolumlerSelectionChangeCommitted)
        {
            if (e.KeyCode is Keys.Enter or Keys.Escape)
            {
                e.SuppressKeyPress = true;
                cmbBolumler.DroppedDown = false;
                return;
            }

            if (e.KeyCode is Keys.Down)
            {
                if (cmbBolumler.SelectedIndex == cmbBolumler.Items.Count - 1)
                {
                    cmbBolumler.SelectedIndex = 0;
                }
                else
                {
                    cmbBolumler.SelectedIndex++;
                }
            }

            if (e.KeyCode is Keys.Up)
            {
                if (cmbBolumler.SelectedIndex is 0)
                {
                    cmbBolumler.SelectedIndex = cmbBolumler.Items.Count - 1;
                }
                else
                {
                    cmbBolumler.SelectedIndex--;
                }
            }

            CmbBolumlerSelectionChangeCommitted(null, EventArgs.Empty);
        }
    }
}
