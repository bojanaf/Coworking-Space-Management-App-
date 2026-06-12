using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using Projekat.DAL;
using Projekat.Models;

namespace Projekat.Reports
{
    public enum IzvestajInterval
    {
        JedanSat,
        PetSati,
        JedanDan,
        JednaNedelja,
        JedanMesec
    }

   
    public interface IIzvestajFormat
    {
        string Ekstenzija { get; }
        string Generisi(List<User> korisnici, List<Resource> resursi,
                        Dictionary<int, double> satiPoKorisniku,
                        Dictionary<int, double> satiPoResursu,
                        int godina, int mesec,
                        ClanstvoRepozitorijum clanstvoRepo);
    }

    
    public class CsvFormat : IIzvestajFormat
    {
        public string Ekstenzija => "csv";

        public string Generisi(List<User> korisnici, List<Resource> resursi,
                               Dictionary<int, double> satiPoKorisniku,
                               Dictionary<int, double> satiPoResursu,
                               int godina, int mesec,
                               ClanstvoRepozitorijum clanstvoRepo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Mesecni izvestaj - " + godina.ToString() + "/" + mesec.ToString("D2"));
            sb.AppendLine("Generisan: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine();

            sb.AppendLine("=== KORISCENJE PO KORISNICIMA ===");
            sb.AppendLine("ID,Ime,Prezime,Email,Tip clanstva,Ukupno sati");

            foreach (User k in korisnici)
            {
                double sati = 0;
                if (satiPoKorisniku.ContainsKey(k.Id))
                    sati = satiPoKorisniku[k.Id];

                string tipClanstva = "N/A";
                if (k.MembershipTypeId>0)
                {
                    var clanstvo = clanstvoRepo.GetById(k.MembershipTypeId);
                    if (clanstvo != null)
                        tipClanstva = clanstvo.Name;
                }

                sb.AppendLine($"\"{k.Id}\",\"{k.FirstName}\",\"{k.LastName}\",\"{k.Email}\",\"{tipClanstva}\",\"{sati:F2}\"");
            }

            sb.AppendLine();

            sb.AppendLine("=== ZAUZETOST RESURSA ===");
            sb.AppendLine("ID,Naziv,Tip,Ukupno sati");

            foreach (Resource r in resursi)
            {
                double sati = 0;
                if (satiPoResursu.ContainsKey(r.Id))
                    sati = satiPoResursu[r.Id];

                sb.AppendLine($"\"{r.Id}\",\"{r.Name}\",\"{r.Type}\",\"{sati:F2}\"");
            }

            return sb.ToString();
        }
    }

   
    public abstract class IzvestajTemplate
    {
        
        public string Generisi(int godina, int mesec)
        {
            Dictionary<int, double> satiPoKorisniku = new Dictionary<int, double>();
            Dictionary<int, double> satiPoResursu = new Dictionary<int, double>();

            List<Reservation> rezervacije = PrikupiRezervacije(godina, mesec);
            IzracunajSate(rezervacije, satiPoKorisniku, satiPoResursu);
            string sadrzaj = FormirajSadrzaj(godina, mesec, satiPoKorisniku, satiPoResursu);
            return SnimiIzvestaj(sadrzaj, godina, mesec);
        }

        
        protected abstract List<Reservation> PrikupiRezervacije(int godina, int mesec);
        protected abstract string FormirajSadrzaj(int godina, int mesec,
                                                   Dictionary<int, double> satiPoKorisniku,
                                                   Dictionary<int, double> satiPoResursu);

        
        protected void IzracunajSate(List<Reservation> rezervacije,
                                      Dictionary<int, double> satiPoKorisniku,
                                      Dictionary<int, double> satiPoResursu)
        {
            foreach (Reservation r in rezervacije)
            {
                if (r.Status.ToString().ToLower() == "cancelled") continue;

                TimeSpan trajanje = r.EndTime - r.StartTime;
                double sati = trajanje.TotalHours;

                if (sati <= 0) continue;

                if (!satiPoKorisniku.ContainsKey(r.UserId))
                    satiPoKorisniku[r.UserId] = 0;
                satiPoKorisniku[r.UserId] += sati;

                if (!satiPoResursu.ContainsKey(r.ResourceId))
                    satiPoResursu[r.ResourceId] = 0;
                satiPoResursu[r.ResourceId] += sati;
            }
        }

        protected string SnimiIzvestaj(string sadrzaj, int godina, int mesec)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string imeFajla = "report_" + godina + "_" + mesec.ToString("D2") + "_" + DateTime.Now.ToString("HHmmss") + ".csv";
            string putanja = Path.Combine(folder, imeFajla);

            File.WriteAllText(putanja, sadrzaj, Encoding.UTF8);
            return putanja;
        }
    }

    
    public class MesecniIzvestaj : IzvestajTemplate
    {
        private RezervacijaRepozitorijum rezRepo;
        private KorisnikRepozitorijum korRepo;
        private ResursRepozitorijum resRepo;
        private ClanstvoRepozitorijum clanstvoRepo;
        private IIzvestajFormat format;

        public MesecniIzvestaj(IIzvestajFormat format = null)
        {
            rezRepo = new RezervacijaRepozitorijum();
            korRepo = new KorisnikRepozitorijum();
            resRepo = new ResursRepozitorijum();
            clanstvoRepo = new ClanstvoRepozitorijum();
            this.format = format ?? new CsvFormat();
        }

        protected override List<Reservation> PrikupiRezervacije(int godina, int mesec)
        {
            return rezRepo.GetZaMesec(godina, mesec);
        }

        protected override string FormirajSadrzaj(int godina, int mesec,
                                                    Dictionary<int, double> satiPoKorisniku,
                                                    Dictionary<int, double> satiPoResursu)
        {
            List<User> korisnici = korRepo.GetSve();
            List<Resource> resursi = resRepo.GetSve();

            return format.Generisi(korisnici, resursi, satiPoKorisniku, satiPoResursu, godina, mesec, clanstvoRepo);
        }
    }

    
    public class IzvestajScheduler
    {
        private System.Threading.Timer tajmer;
        private bool aktivan = false;
        private MesecniIzvestaj izvestaj;
        private readonly object _lock = new object();

        public IzvestajScheduler()
        {
            izvestaj = new MesecniIzvestaj(new CsvFormat());
        }

        public void Pokreni(IzvestajInterval interval)
        {
            aktivan = true;
            TimeSpan ts = GetInterval(interval);
            tajmer = new System.Threading.Timer(OnTajmer, null, ts, ts);
        }

        public void Zaustavi()
        {
            aktivan = false;
            if (tajmer != null)
            {
                tajmer.Dispose();
                tajmer = null;
            }
        }

        private void OnTajmer(object state)
        {
            if (!aktivan) return;
            lock (_lock)
            {
                DateTime sad = DateTime.Now;
                izvestaj.Generisi(sad.Year, sad.Month);
            }
        }

        private TimeSpan GetInterval(IzvestajInterval interval)
        {
            if (interval == IzvestajInterval.JedanSat) return TimeSpan.FromHours(1);
            else if (interval == IzvestajInterval.PetSati) return TimeSpan.FromHours(5);
            else if (interval == IzvestajInterval.JedanDan) return TimeSpan.FromDays(1);
            else if (interval == IzvestajInterval.JednaNedelja) return TimeSpan.FromDays(7);
            else if (interval == IzvestajInterval.JedanMesec) return TimeSpan.FromDays(30);
            else return TimeSpan.FromHours(1);
        }
    }

  
    public class IzvestajGenerator
    {
        private MesecniIzvestaj izvestaj;

        public IzvestajGenerator()
        {
            izvestaj = new MesecniIzvestaj(new CsvFormat());
        }

        public string GenerisuMesecniIzvestaj(int godina, int mesec)
        {
            return izvestaj.Generisi(godina, mesec);
        }
    }
}