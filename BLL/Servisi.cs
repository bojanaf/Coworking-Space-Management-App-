using Projekat.DAL;
using Projekat.Models;
using Projekat.Patterns;
using System;
using System.Collections.Generic;

namespace Projekat.BLL
{
    // =====================================================
    // SERVIS ZA REZERVACIJE
    // =====================================================
    public class RezervacijaServis
    {
        private RezervacijaRepozitorijum rezRepo;
        private KorisnikRepozitorijum korRepo;
        private ClanstvoRepozitorijum clanRepo;
        private ResursRepozitorijum resRepo;
        private LokacijaRepozitorijum lokRepo;

        public RezervacijaServis()
        {
            rezRepo = new RezervacijaRepozitorijum();
            korRepo = new KorisnikRepozitorijum();
            clanRepo = new ClanstvoRepozitorijum();
            resRepo = new ResursRepozitorijum();
            lokRepo = new LokacijaRepozitorijum();
        }

        public string KreirajRezervaciju(Reservation rezervacija)
        {
            bool slobodan = resRepo.JeSlobodan(rezervacija.ResourceId, rezervacija.StartTime, rezervacija.EndTime);
            if (!slobodan)
            {
                return "Resurs je vec zauzet u tom terminu!";
            }

            Resource resurs = resRepo.GetById(rezervacija.ResourceId);
            Location lokacija = lokRepo.GetById(resurs.LocationId);
            User korisnik = korRepo.GetById(rezervacija.UserId);
            MembershipType clanstvo = clanRepo.GetById(korisnik.MembershipTypeId);

            if (lokacija.OpenTime != TimeSpan.Zero || lokacija.CloseTime != TimeSpan.Zero)
            {
                bool uRadnomVremenu = rezervacija.StartTime.TimeOfDay >= lokacija.OpenTime
                                  && rezervacija.EndTime.TimeOfDay <= lokacija.CloseTime;

                if (!uRadnomVremenu)
                {
                    return "Rezervacija mora biti unutar radnog vremena lokacije (" + lokacija.WorkingHours + ")";
                }
            }

            double iskorisceniSati = korRepo.GetKorisceniSatiMesec(korisnik.Id);
            double noviSati = (rezervacija.EndTime - rezervacija.StartTime).TotalHours;

            if (iskorisceniSati + noviSati > clanstvo.MaxMonthlyHours)
            {
                double preostalo = clanstvo.MaxMonthlyHours - iskorisceniSati;
                return "Prekoracenje mesecnog limita! Preostalo vam je " + preostalo.ToString("F1") + " sati.";
            }

            if (resurs.Type == ResourceType.MeetingRoom)
            {
                if (!clanstvo.IncludesMeetingRooms)
                {
                    return "Vase clanstvo ne ukljucuje koriscenje sala za sastanke.";
                }

                double iskorisceniSaliSala = korRepo.GetKorisceniSatiSalaMesec(korisnik.Id);
                if (iskorisceniSaliSala + noviSati > clanstvo.MeetingRoomHoursPerMonth)
                {
                    double preostaloSala = clanstvo.MeetingRoomHoursPerMonth - iskorisceniSaliSala;
                    return "Prekoracenje limita za sale! Preostalo: " + preostaloSala.ToString("F1") + " sati.";
                }
            }

            rezervacija.Status = ReservationStatus.Active;
            rezRepo.Dodaj(rezervacija);

            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.RezervacijaKreirana);

            return null;
        }

        public string IzmeniRezervaciju(Reservation rezervacija)
        {
            bool slobodan = resRepo.JeSlobodan(
                rezervacija.ResourceId,
                rezervacija.StartTime,
                rezervacija.EndTime,
                rezervacija.Id
            );

            if (!slobodan)
                return "Resurs je vec zauzet u tom terminu!";

            Resource resurs = resRepo.GetById(rezervacija.ResourceId);
            Location lokacija = lokRepo.GetById(resurs.LocationId);

            if (lokacija.OpenTime != TimeSpan.Zero)
            {
                bool uRadnomVremenu = rezervacija.StartTime.TimeOfDay >= lokacija.OpenTime
                                  && rezervacija.EndTime.TimeOfDay <= lokacija.CloseTime;
                if (!uRadnomVremenu)
                    return "Rezervacija nije u radnom vremenu lokacije!";
            }
            if (rezervacija.EndTime < DateTime.Now)
                rezervacija.Status = ReservationStatus.Completed;
            else
                rezervacija.Status = ReservationStatus.Active;
            rezRepo.Izmeni(rezervacija);
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.RezervacijaIzmenjena);
            return null;
        }

        public void OtkaziRezervaciju(int id)
        {
            Reservation rez = rezRepo.GetById(id);
            rez.Status = ReservationStatus.Cancelled;
            rezRepo.Izmeni(rez);
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.RezervacijaOtkazana);
        }
        public void ZatvoriProsleRezervacije()
        {
            DateTime sad = DateTime.Now;
            List<Reservation> sve = rezRepo.GetSve();

            foreach (Reservation r in sve)
            {
                if (r.Status == ReservationStatus.Active && r.EndTime < sad)
                {
                    r.Status = ReservationStatus.Completed;
                    rezRepo.Izmeni(r);
                }
            }
        }
    }

    // =====================================================
    // AUTENTIKACIJA ADMINA
    // =====================================================
    public class AuthServis
    {
        private AdminRepozitorijum adminRepo;

        public AuthServis()
        {
            adminRepo = new AdminRepozitorijum();
        }

        public bool Prijavi(string username, string lozinka)
        {
            Admin admin = adminRepo.GetByUsername(username);

            if (admin == null)
                return false;

            string hash = HashujLozinku(lozinka);
            return hash == admin.PasswordHash;
        }

        public void KreirajAdmina(string username, string lozinka)
        {
            Admin admin = new Admin();
            admin.Username = username;
            admin.PasswordHash = HashujLozinku(lozinka);
            adminRepo.Dodaj(admin);
        }

        private string HashujLozinku(string lozinka)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(lozinka));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}

// =====================================================
// DESIGN PATERNI
// =====================================================
namespace Projekat.Patterns
{
    using Projekat.DAL;
    using Projekat.Models;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    // =====================================================
    // OBSERVER PATTERN
    // =====================================================
    public enum TipDogadjaja
    {
        KorisnikDodat,
        KorisnikIzmenjen,
        KorisnikObrisan,
        LokacijaDodata,
        LokacijaIzmenjena,
        LokacijaObrisana,
        ResursDodat,
        ResursIzmenjen,
        ResursObrisan,
        RezervacijaKreirana,
        RezervacijaIzmenjena,
        RezervacijaOtkazana,
        DodajClanstvo
    }

    public interface IObserver
    {
        void Osvezi(TipDogadjaja tip);
    }

    // Singleton + Observer manager
    public class ObserverManager
    {
        private static ObserverManager _instanca;
        private static object _lock = new object();

        private List<IObserver> posmatraci = new List<IObserver>();

        private ObserverManager() { }

        public static ObserverManager Instanca
        {
            get
            {
                if (_instanca == null)
                {
                    lock (_lock)
                    {
                        if (_instanca == null)
                            _instanca = new ObserverManager();
                    }
                }
                return _instanca;
            }
        }

        public void Prijavi(IObserver posmatrac)
        {
            posmatraci.Add(posmatrac);
        }

        public void Odjavi(IObserver posmatrac)
        {
            posmatraci.Remove(posmatrac);
        }

        public void ObavestiSve(TipDogadjaja tip)
        {
            foreach (var posmatrac in posmatraci)
            {
                posmatrac.Osvezi(tip);
            }
        }
    }

    // =====================================================
    // DECORATOR PATTERN
    // =====================================================
    public class LogovanjeDekorator
    {
        private string logFajl = "app_log.txt";

        public void Zapisi(string poruka)
        {
            string linija = "[" + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "] " + poruka;

            try
            {
                File.AppendAllText(logFajl, linija + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {

            }

            System.Diagnostics.Debug.WriteLine(linija);
        }
    }

    //Decorator 
    public class KorisnikRepozitorijumSaLogovanjem
    {
        private KorisnikRepozitorijum pravi;       // originalni repozitorijum
        private LogovanjeDekorator logger;          // dodat dekorator

        public KorisnikRepozitorijumSaLogovanjem()
        {
            pravi = new KorisnikRepozitorijum();
            logger = new LogovanjeDekorator();
        }

        public List<User> GetSve()
        {
            logger.Zapisi("Ucitavanje svih korisnika");
            return pravi.GetSve();
        }

        public User GetById(int id)
        {
            return pravi.GetById(id);
        }

        public List<User> GetFiltered(int? clanstvoId, string status, int? lokacijaId)
        {
            logger.Zapisi($"Filtriranje - Članstvo: {clanstvoId}, Status: {status}, Lokacija: {lokacijaId}");
            return pravi.GetFiltered(clanstvoId, status,lokacijaId);
        }

        public int Dodaj(User korisnik)
        {
            if (pravi.PostojiEmail(korisnik.Email,korisnik.Id)) 
            {
                throw new Exception("Korisnik sa tim emailom već postoji.");
            }

            int id = pravi.Dodaj(korisnik);
            logger.Zapisi("Dodat korisnik: " + korisnik.FirstName + " " + korisnik.LastName + " (ID: " + id + ")");
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.KorisnikDodat);
            return id;
        }

        public void Izmeni(User korisnik)
        {
            if (pravi.PostojiEmail(korisnik.Email,korisnik.Id)) 
            {
                throw new Exception("Korisnik sa tim emailom već postoji.");
            }

            pravi.Izmeni(korisnik);
            logger.Zapisi("Izmenjen korisnik: " + korisnik.FirstName + " " + korisnik.LastName + " (ID: " + korisnik.Id + ")");
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.KorisnikIzmenjen);
        }

        public void Obrisi(int id)
        {
            try
            {
                pravi.Obrisi(id);
                logger.Zapisi("Obrisan korisnik sa ID: " + id);
                ObserverManager.Instanca.ObavestiSve(TipDogadjaja.KorisnikObrisan);
            }
            catch (Exception ex)
            {
                logger.Zapisi("Greška pri brisanju: " + ex.Message);
                throw; // saljemo ka gui
            }
        }

        public double GetKorisceniSatiMesec(int userId) { return pravi.GetKorisceniSatiMesec(userId); }
        public double GetKorisceniSatiSalaMesec(int userId) { return pravi.GetKorisceniSatiSalaMesec(userId); }
        public User GetByEmail(string email) { return pravi.GetByEmail(email); }
    }

    //Decorator 
    public class LokacijaRepozitorijumSaLogovanjem
    {
        private LokacijaRepozitorijum pravi;
        private LogovanjeDekorator logger;

        public LokacijaRepozitorijumSaLogovanjem()
        {
            pravi = new LokacijaRepozitorijum();
            logger = new LogovanjeDekorator();
        }

        public List<Location> GetSve() { return pravi.GetSve(); }
        public Location GetById(int id) { return pravi.GetById(id); }

        public int Dodaj(Location lok)
        {
            int id = pravi.Dodaj(lok);
            logger.Zapisi("Dodata lokacija: " + lok.Name + " (" + lok.City + ") ID: " + id);
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.LokacijaDodata);
            return id;
        }

        public void Izmeni(Location lok)
        {
            pravi.Izmeni(lok);
            logger.Zapisi("Izmenjena lokacija: " + lok.Name + " (ID: " + lok.Id + ")");
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.LokacijaIzmenjena);
        }

        public void Obrisi(int id)
        {
            pravi.Obrisi(id);
            logger.Zapisi("Obrisana lokacija sa ID: " + id);
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.LokacijaObrisana);
        }
    }

    // =====================================================
    // COMMAND PATTERN
    // =====================================================
    public interface IKomanda
    {
        void Izvrsi();
        void Ponisti();
        string Opis { get; }
    }

    public class IstorijaKomandi
    {
        private Stack<IKomanda> istorija = new Stack<IKomanda>();

        public void Izvrsi(IKomanda komanda)
        {
            komanda.Izvrsi();
            istorija.Push(komanda);
        }

        public void PonitiPoslednju()
        {
            if (istorija.Count > 0)
            {
                IKomanda komanda = istorija.Pop();
                komanda.Ponisti();
            }
        }

        public bool MozePonistiti
        {
            get { return istorija.Count > 0; }
        }

        public string OpisPoslednje()
        {
            if (istorija.Count > 0)
                return istorija.Peek().Opis;
            return "";
        }
    }

    public class ObrisiKorisnikaKomanda : IKomanda
    {
        private KorisnikRepozitorijumSaLogovanjem repo;
        private User korisnik; 

        public string Opis
        {
            get { return "Brisanje korisnika: " + korisnik.FirstName + " " + korisnik.LastName; }
        }

        public ObrisiKorisnikaKomanda(KorisnikRepozitorijumSaLogovanjem r, User k)
        {
            repo = r;
            korisnik = k;
        }

        public void Izvrsi()
        {
            repo.Obrisi(korisnik.Id);
        }

        public void Ponisti()
        {
            repo.Dodaj(korisnik);
        }
    }

    public class ObrisiResursKomanda : IKomanda
    {
        private ResursRepozitorijum repo;
        private Resource resurs;

        public string Opis
        {
            get { return "Brisanje resursa: " + resurs.Name; }
        }

        public ObrisiResursKomanda(ResursRepozitorijum r, Resource res)
        {
            repo = r;
            resurs = res;
        }

        public void Izvrsi()
        {
            repo.Obrisi(resurs.Id);
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.ResursObrisan);
        }

        public void Ponisti()
        {
            repo.Dodaj(resurs);
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.ResursDodat);
        }
    }

    public class ObrisiClanstvoKomanda : IKomanda
    {
        private ClanstvoRepozitorijum repo;
        private MembershipType clanstvo;

        public string Opis
        {
            get { return "Brisanje članstva: " + clanstvo.Name; }
        }

        public ObrisiClanstvoKomanda(ClanstvoRepozitorijum r, MembershipType c)
        {
            repo = r;
            clanstvo = c;
        }

        public void Izvrsi()
        {
            repo.Obrisi(clanstvo.Id);
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.DodajClanstvo);
        }

        public void Ponisti()
        {
            repo.Dodaj(clanstvo);
            ObserverManager.Instanca.ObavestiSve(TipDogadjaja.DodajClanstvo);
        }
    }

    // =====================================================
    // PROXY PATTERN
    // =====================================================
    public class LokacijaProxy
    {
        private LokacijaRepozitorijum pravi;
        private List<Location> kes;
        private DateTime vremeKesa;

        public LokacijaProxy()
        {
            pravi = new LokacijaRepozitorijum();
            kes = null;
        }

        public List<Location> GetSve()
        {
            if (kes != null && (DateTime.Now - vremeKesa).TotalSeconds < 30)
            {
                return kes;
            }

            kes = pravi.GetSve();
            vremeKesa = DateTime.Now;
            return kes;
        }

        public void ObrisiKes()
        {
            kes = null;
        }

        public Location GetById(int id) { return pravi.GetById(id); }

        public int Dodaj(Location lok)
        {
            ObrisiKes();
            return pravi.Dodaj(lok);
        }

        public void Izmeni(Location lok)
        {
            ObrisiKes();
            pravi.Izmeni(lok);
        }

        public void Obrisi(int id)
        {
           ObrisiKes();
           try
           {
            pravi.Obrisi(id);
           }
           catch (Exception)
           {
            throw new Exception("Ne možete obrisati lokaciju jer se koristi u resursima.");
           }
        }
    }

    // =====================================================
    // BUILDER PATTERN
    // =====================================================
    public class RezervacijaBuilder
    {
        private Reservation rezervacija;

        public RezervacijaBuilder()
        {
            rezervacija = new Reservation();
        }

        public RezervacijaBuilder ZaKorisnika(int korisnikId)
        {
            rezervacija.UserId = korisnikId;
            return this;
        }

        public RezervacijaBuilder ZaResurs(int resursId)
        {
            rezervacija.ResourceId = resursId;
            return this;
        }

        public RezervacijaBuilder OdVremena(DateTime pocetak)
        {
            rezervacija.StartTime = pocetak;
            return this;
        }

        public RezervacijaBuilder DoVremena(DateTime kraj)
        {
            rezervacija.EndTime = kraj;
            return this;
        }

        public Reservation Napravi()
        {
            if (rezervacija.UserId == 0)
                throw new Exception("Korisnik nije postavljen!");

            if (rezervacija.ResourceId == 0)
                throw new Exception("Resurs nije postavljen!");

            if (rezervacija.StartTime >= rezervacija.EndTime)
                throw new Exception("Kraj mora biti posle pocetka!");

            return rezervacija;
        }
    }

    // =====================================================
    // FACADE PATTERN
    // =====================================================
    public class AppFasada
    {
        private static AppFasada _instanca;
        private static object _lock = new object();

        // koristimo dekorisane repozitorijume koji loguju i pozivaju observer
        public KorisnikRepozitorijumSaLogovanjem Korisnici { get; private set; }
        public LokacijaProxy Lokacije { get; private set; }
        public ResursRepozitorijum Resursi { get; private set; }
        public RezervacijaRepozitorijum Rezervacije { get; private set; }
        public ClanstvoRepozitorijum Clanstva { get; private set; }

        // istorija komandi za undo - jedna za celu aplikaciju
        public IstorijaKomandi Istorija { get; private set; }
        public IstorijaKomandi IstorijaClanstva { get; private set; }

        // servisi
        public BLL.RezervacijaServis RezervacijaServis { get; private set; }
        public BLL.AuthServis AuthServis { get; private set; }

        private AppFasada()
        {
            Korisnici = new KorisnikRepozitorijumSaLogovanjem();
            Lokacije = new LokacijaProxy();
            Resursi = new ResursRepozitorijum();
            Rezervacije = new RezervacijaRepozitorijum();
            Clanstva = new ClanstvoRepozitorijum();
            Istorija = new IstorijaKomandi();
            RezervacijaServis = new BLL.RezervacijaServis();
            AuthServis = new BLL.AuthServis();
            IstorijaClanstva = new IstorijaKomandi();
        }

        public static AppFasada Instanca
        {
            get
            {
                if (_instanca == null)
                {
                    lock (_lock)
                    {
                        if (_instanca == null)
                            _instanca = new AppFasada();
                    }
                }
                return _instanca;
            }
        }
    }
}