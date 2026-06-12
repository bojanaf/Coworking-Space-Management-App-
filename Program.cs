using System;
using System.Windows.Forms;
using Projekat.BLL;
using Projekat.Config;
using Projekat.DAL;
using Projekat.Forms;

namespace Projekat
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                AppConfig.Instanca.Ucitaj("config.txt");

                DatabaseInitializator.InicijalizujBazu();

                AdminRepozitorijum adminRepo = new AdminRepozitorijum();
                if (adminRepo.GetByUsername("admin") == null)
                {
                    AuthServis auth = new AuthServis();
                    auth.KreirajAdmina("admin", "admin123");
                }

                LoginForma loginForma = new LoginForma();
                DialogResult rezultat = loginForma.ShowDialog();

                if (rezultat != DialogResult.OK)
                    return;

                GlavnaForma glavnaForma = new GlavnaForma();
                Application.Run(glavnaForma);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greska pri pokretanju:\n\n" + ex.Message + "\n\nProverite config.txt fajl.",
                    "Greska",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}

