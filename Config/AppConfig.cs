using System.IO;

namespace Projekat.Config
{
    // Singleton pattern
    public class AppConfig
    {
        private static AppConfig instanca = null;

        private static object lockObjekat = new object();

        // podaci iz config fajla
        public string NazivBrenda { get; private set; }
        public string KonekcioniString { get; private set; }
        public string TipBaze { get; private set; }

        private AppConfig()
        {
        }

        public static AppConfig Instanca
        {
            get
            {
                if (instanca == null)
                {
                    lock (lockObjekat)
                    {
                        if (instanca == null)
                        {
                            instanca = new AppConfig();
                        }
                    }
                }
                return instanca;
            }
        }

        public void Ucitaj(string putanja = "config.txt")
        {
            string[] linije = File.ReadAllLines(putanja);
            NazivBrenda = linije[0].Trim();
            KonekcioniString = linije[1].Trim();

            if (KonekcioniString.ToLower().Contains("mysql"))
            {
                TipBaze = "mysql";
            }
            else if ((KonekcioniString.ToLower().Contains("host=") || KonekcioniString.ToLower().Contains("port=5432")))
            {
                TipBaze = "postgresql";
            }
            else
            {
                TipBaze = "mssql";
            }
        }
    }
}
