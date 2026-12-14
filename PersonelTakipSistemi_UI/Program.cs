using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_Business.Helper;
using PersonelTakipSistemi_DataAccess.Concrete;
using PersonelTakipSistemi_Entites.Model;
using PersonelTakipSistemi_UI.Formlar.AnaEkran;
using PersonelTakipSistemi_UI.Formlar.Personeller;
using PersonelTakipSistemi_UI.Formlar.YoneticiGiris;

namespace PersonelTakipSistemi_UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new YoneticiGirisForm());
        }
    }
}