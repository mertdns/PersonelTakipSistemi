using System;
using System.Collections.Generic;
using System.Text;

namespace PersonelTakipSistemi_UI.Helper
{
    public class PersonelResimHelper
    {
        private static string HedefKlasor => Path.Combine(Application.StartupPath, "Resources", "Personel", "ProfileImages");

        public static string SeciliResmiKaydet(OpenFileDialog ofd, PictureBox pcb)
        {
            if (string.IsNullOrWhiteSpace(ofd.FileName) || !File.Exists(ofd.FileName))
                return null;

            Directory.CreateDirectory(HedefKlasor);

            string yeniDosyaAdi = $"{Guid.NewGuid()}-{Path.GetFileNameWithoutExtension(ofd.FileName)}{Path.GetExtension(ofd.FileName)}";
            string tamKayitYolu = Path.Combine(HedefKlasor, yeniDosyaAdi);

            File.Copy(ofd.FileName, tamKayitYolu, overwrite: true);
            pcb.ImageLocation = tamKayitYolu;

            return yeniDosyaAdi;
        }

        // resim seç
        public static void ResimSec(OpenFileDialog ofd, PictureBox pcb)
        {
            if (ofd.ShowDialog() == DialogResult.OK) 
            {
                pcb.ImageLocation = ofd.FileName;
            }
        }


        // Veritabanından gelen dosya adını picturebox'ta göster
        public static void Goster(PictureBox pcb, string dosyaAdi)
        {
            if (string.IsNullOrWhiteSpace(dosyaAdi))
            {
                pcb.ImageLocation = null;
                return;
            }

            string tamYol = Path.Combine(HedefKlasor, dosyaAdi);
            pcb.ImageLocation = File.Exists(tamYol) ? tamYol : null;
        }

        // picturebox'ı ve varsa diskteki dosyayı temizler
        public static void Sil(string dosyaAdi)
        {
            if (string.IsNullOrWhiteSpace(dosyaAdi)) return;

            string tamYol = Path.Combine(HedefKlasor, dosyaAdi);
            if (File.Exists(tamYol))
                File.Delete(tamYol);
        }
    }
}
