using System;
using System.Collections.Generic;
using System.Data;
using Projekat.Config;
using Projekat.DAL;
using Projekat.Models;


namespace Projekat.DAL
{
    // =====================================================
    // REPOZITORIJUM ZA KORISNIKE
    // =====================================================
    public class KorisnikRepozitorijum
    {
        private IDbFactory fabrika;

        public KorisnikRepozitorijum()
        {
            fabrika = FabrikaProvajder.GetFabriku();
        }

        // vraca sve korisnike iz baze
        public List<User> GetSve()
        {
            List<User> lista = new List<User>();

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Users";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            User u = CitajKorisnika(reader);
                            lista.Add(u);
                        }
                    }
                }
            }

            return lista;
        }

        public bool PostojiEmail(string email, int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT 1 FROM Users WHERE Email = @email AND Id != @id";

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    var paramEmail = komanda.CreateParameter();
                    paramEmail.ParameterName = "@email";
                    paramEmail.Value = email;
                    komanda.Parameters.Add(paramEmail);

                    var paramId = komanda.CreateParameter();
                    paramId.ParameterName = "@id";
                    paramId.Value = id;
                    komanda.Parameters.Add(paramId);

                    return komanda.ExecuteScalar() != null;
                }
            }
        }

        public User GetById(int id)
        {
            User korisnik = null;

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Users WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    using (var reader = komanda.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            korisnik = CitajKorisnika(reader);
                        }
                    }
                }
            }

            return korisnik;
        }

        public User GetByEmail(string email)
        {
            User korisnik = null;

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Users WHERE Email = @email";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@email", email);
                    using (var reader = komanda.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            korisnik = CitajKorisnika(reader);
                        }
                    }
                }
            }

            return korisnik;
        }

        // filtriranje korisnika po lokaciji, clanstvu i statusu
        public List<User> GetFiltered(int? clanstvoId, string status, int? lokacijaId = null)
        {
            List<User> lista = new List<User>();

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();

                string sql = "SELECT DISTINCT u.* FROM Users u";

                if (lokacijaId.HasValue)
                    sql += @" JOIN Reservations r ON r.UserId = u.Id
                              JOIN Resources res ON res.Id = r.ResourceId
                              WHERE res.LocationId = @lid";
                else
                    sql += " WHERE 1=1";

                if (clanstvoId.HasValue)
                    sql += " AND u.MembershipTypeId = @cid";

                if (!string.IsNullOrEmpty(status) && status != "Svi")
                    sql += " AND u.Status = @status";

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    if (lokacijaId.HasValue)
                        DodajParametar(komanda, "@lid", lokacijaId.Value);

                    if (clanstvoId.HasValue)
                        DodajParametar(komanda, "@cid", clanstvoId.Value);

                    if (!string.IsNullOrEmpty(status) && status != "Svi")
                        DodajParametar(komanda, "@status", status);

                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajKorisnika(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public int Dodaj(User korisnik)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = fabrika.DodajInsertSufiks( @"INSERT INTO Users 
                    (FirstName, LastName, Email, Phone, MembershipTypeId, MembershipStart, MembershipEnd, Status)
                    VALUES (@fn, @ln, @em, @ph, @mt, @ms, @me, @st)");

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@fn", korisnik.FirstName);
                    DodajParametar(komanda, "@ln", korisnik.LastName);
                    DodajParametar(komanda, "@em", korisnik.Email);
                    DodajParametar(komanda, "@ph", korisnik.Phone);
                    DodajParametar(komanda, "@mt", korisnik.MembershipTypeId);
                    DodajParametar(komanda, "@ms", korisnik.MembershipStart);
                    DodajParametar(komanda, "@me", korisnik.MembershipEnd);
                    DodajParametar(komanda, "@st", korisnik.Status.ToString());

                    return Convert.ToInt32(komanda.ExecuteScalar());
                }
            }
        }

        public void Izmeni(User korisnik)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = @"UPDATE Users SET 
                    FirstName = @fn, LastName = @ln, Email = @em, Phone = @ph,
                    MembershipTypeId = @mt, MembershipStart = @ms, MembershipEnd = @me, Status = @st
                    WHERE Id = @id";

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@fn", korisnik.FirstName);
                    DodajParametar(komanda, "@ln", korisnik.LastName);
                    DodajParametar(komanda, "@em", korisnik.Email);
                    DodajParametar(komanda, "@ph", korisnik.Phone);
                    DodajParametar(komanda, "@mt", korisnik.MembershipTypeId);
                    DodajParametar(komanda, "@ms", korisnik.MembershipStart);
                    DodajParametar(komanda, "@me", korisnik.MembershipEnd);
                    DodajParametar(komanda, "@st", korisnik.Status.ToString());
                    DodajParametar(komanda, "@id", korisnik.Id);

                    komanda.ExecuteNonQuery();
                }
            }
        }

        public void Obrisi(int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();

                string proveraSql = "SELECT COUNT(*) FROM reservations WHERE userid = @id";

                using (var proveraKomanda = fabrika.NapraviKomandu(proveraSql, konekcija))
                {
                    DodajParametar(proveraKomanda, "@id", id);
                    int brojRezervacija = Convert.ToInt32(proveraKomanda.ExecuteScalar());

                    if (brojRezervacija > 0)
                    {
                        throw new Exception("Nije moguće obrisati korisnika jer ima postojeće rezervacije u sistemu.");
                    }
                }

                string sql = "DELETE FROM users WHERE id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    komanda.ExecuteNonQuery();
                }
            }
        }

        public double GetKorisceniSatiMesec(int userId)
        {
            string diffSql = fabrika.GetEpochSekundi("StartTime", "EndTime");
            string mesecFilter = fabrika.GetMesecFilter("StartTime");
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();

                string sql = @"SELECT COALESCE(SUM(" + diffSql + @"), 0) / 3600.0 
                               FROM Reservations 
                               WHERE UserId = @uid AND Status = 'Active'
                               AND " + mesecFilter;

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@uid", userId);
                    DodajParametar(komanda, "@mesec", DateTime.Now.Month);
                    DodajParametar(komanda, "@godina", DateTime.Now.Year);

                    return Convert.ToDouble(komanda.ExecuteScalar());
                }
            }
        }

        public double GetKorisceniSatiSalaMesec(int userId)
        {
            string diffSql = fabrika.GetEpochSekundi("r.StartTime", "r.EndTime");
            string mesecFilter = fabrika.GetMesecFilter("r.StartTime");
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();

                string sql = @"SELECT COALESCE(SUM(" + diffSql + @"), 0) / 3600.0
                               FROM Reservations r
                               JOIN Resources res ON res.Id = r.ResourceId
                               WHERE r.UserId = @uid AND r.Status = 'Active' 
                               AND res.Type = 'MeetingRoom'
                               AND " + mesecFilter;

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@uid", userId);
                    DodajParametar(komanda, "@mesec", DateTime.Now.Month);
                    DodajParametar(komanda, "@godina", DateTime.Now.Year);

                    return Convert.ToDouble(komanda.ExecuteScalar());
                }
            }
        }

        //citamo korisnika iz readera
        private User CitajKorisnika(IDataReader reader)
        {
            User u = new User();
            u.Id = Convert.ToInt32(reader["Id"]);
            u.FirstName = reader["FirstName"].ToString();
            u.LastName = reader["LastName"].ToString();
            u.Email = reader["Email"].ToString();
            u.Phone = reader["Phone"].ToString();

            if (reader["MembershipTypeId"] != DBNull.Value)
                u.MembershipTypeId = Convert.ToInt32(reader["MembershipTypeId"]);

            if (reader["MembershipStart"] != DBNull.Value)
                u.MembershipStart = Convert.ToDateTime(reader["MembershipStart"]);

            if (reader["MembershipEnd"] != DBNull.Value)
                u.MembershipEnd = Convert.ToDateTime(reader["MembershipEnd"]);

            u.Status = (AccountStatus)Enum.Parse(typeof(AccountStatus), reader["Status"].ToString());

            return u;
        }

        private void DodajParametar(IDbCommand komanda, string naziv, object vrednost)
        {
            var p = komanda.CreateParameter();
            p.ParameterName = naziv;
            p.Value = vrednost == null ? (object)DBNull.Value : vrednost;
            komanda.Parameters.Add(p);
        }
    }

    // =====================================================
    // REPOZITORIJUM ZA TIPOVE CLANSTVA
    // =====================================================
    public class ClanstvoRepozitorijum
    {
        private IDbFactory fabrika;

        public ClanstvoRepozitorijum()
        {
            fabrika = FabrikaProvajder.GetFabriku();
        }

        public List<MembershipType> GetSve()
        {
            List<MembershipType> lista = new List<MembershipType>();

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM MembershipTypes";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajClanstvo(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public MembershipType GetById(int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM MembershipTypes WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    using (var reader = komanda.ExecuteReader())
                    {
                        if (reader.Read())
                            return CitajClanstvo(reader);
                    }
                }
            }
            return null;
        }

        public int Dodaj(MembershipType ct)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = fabrika.DodajInsertSufiks(@"INSERT INTO MembershipTypes 
                    (Name, Price, DurationDays, MaxMonthlyHours, IncludesMeetingRooms, MeetingRoomHoursPerMonth)
                    VALUES (@n, @p, @d, @mh, @imr, @mrh)");

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@n", ct.Name);
                    DodajParametar(komanda, "@p", ct.Price);
                    DodajParametar(komanda, "@d", ct.DurationDays);
                    DodajParametar(komanda, "@mh", ct.MaxMonthlyHours);
                    DodajParametar(komanda, "@imr", ct.IncludesMeetingRooms);
                    DodajParametar(komanda, "@mrh", ct.MeetingRoomHoursPerMonth);
                    return Convert.ToInt32(komanda.ExecuteScalar());
                }
            }
        }

        public void Izmeni(MembershipType ct)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = @"UPDATE MembershipTypes SET 
                    Name = @n, Price = @p, DurationDays = @d, MaxMonthlyHours = @mh,
                    IncludesMeetingRooms = @imr, MeetingRoomHoursPerMonth = @mrh
                    WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@n", ct.Name);
                    DodajParametar(komanda, "@p", ct.Price);
                    DodajParametar(komanda, "@d", ct.DurationDays);
                    DodajParametar(komanda, "@mh", ct.MaxMonthlyHours);
                    DodajParametar(komanda, "@imr", ct.IncludesMeetingRooms);
                    DodajParametar(komanda, "@mrh", ct.MeetingRoomHoursPerMonth);
                    DodajParametar(komanda, "@id", ct.Id);
                    komanda.ExecuteNonQuery();
                }
            }
        }

        public void Obrisi(int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "DELETE FROM MembershipTypes WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    komanda.ExecuteNonQuery();
                }
            }
        }

        private MembershipType CitajClanstvo(IDataReader reader)
        {
            return new MembershipType
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString(),
                Price = Convert.ToDecimal(reader["Price"]),
                DurationDays = Convert.ToInt32(reader["DurationDays"]),
                MaxMonthlyHours = reader["MaxMonthlyHours"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MaxMonthlyHours"]),
                IncludesMeetingRooms = Convert.ToBoolean(reader["IncludesMeetingRooms"]),
                MeetingRoomHoursPerMonth = reader["MeetingRoomHoursPerMonth"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MeetingRoomHoursPerMonth"])
            };
        }

        private void DodajParametar(IDbCommand komanda, string naziv, object vrednost)
        {
            var p = komanda.CreateParameter();
            p.ParameterName = naziv;
            p.Value = vrednost == null ? (object)DBNull.Value : vrednost;
            komanda.Parameters.Add(p);
        }
    }

    // =====================================================
    // REPOZITORIJUM ZA LOKACIJE
    // =====================================================
    public class LokacijaRepozitorijum
    {
        private IDbFactory fabrika;

        public LokacijaRepozitorijum()
        {
            fabrika = FabrikaProvajder.GetFabriku();
        }

        public List<Location> GetSve()
        {
            List<Location> lista = new List<Location>();

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Locations";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajLokaciju(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public Location GetById(int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Locations WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    using (var reader = komanda.ExecuteReader())
                    {
                        if (reader.Read())
                            return CitajLokaciju(reader);
                    }
                }
            }
            return null;
        }

        public int Dodaj(Location lok)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = fabrika.DodajInsertSufiks( @"INSERT INTO Locations 
                    (Name, Address, City, WorkingHours, OpenTime, CloseTime, MaxCapacity, Description)
                    VALUES (@n, @a, @c, @wh, @ot, @ct, @mc, @d)");

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@n", lok.Name);
                    DodajParametar(komanda, "@a", lok.Address);
                    DodajParametar(komanda, "@c", lok.City);
                    DodajParametar(komanda, "@wh", lok.WorkingHours);
                    DodajParametar(komanda, "@ot", lok.OpenTime);
                    DodajParametar(komanda, "@ct", lok.CloseTime);
                    DodajParametar(komanda, "@mc", lok.MaxCapacity);
                    DodajParametar(komanda, "@d", lok.Description);
                    return Convert.ToInt32(komanda.ExecuteScalar());
                }
            }
        }

        public void Izmeni(Location lok)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = @"UPDATE Locations SET 
                    Name = @n, Address = @a, City = @c, WorkingHours = @wh,
                    OpenTime = @ot, CloseTime = @ct, MaxCapacity = @mc, Description = @d
                    WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@n", lok.Name);
                    DodajParametar(komanda, "@a", lok.Address);
                    DodajParametar(komanda, "@c", lok.City);
                    DodajParametar(komanda, "@wh", lok.WorkingHours);
                    DodajParametar(komanda, "@ot", lok.OpenTime);
                    DodajParametar(komanda, "@ct", lok.CloseTime);
                    DodajParametar(komanda, "@mc", lok.MaxCapacity);
                    DodajParametar(komanda, "@d", lok.Description);
                    DodajParametar(komanda, "@id", lok.Id);
                    komanda.ExecuteNonQuery();
                }
            }
        }

        public void Obrisi(int id)
        {
           using (var konekcija = fabrika.NapraviKonekciju())
           {
              konekcija.Open();
        
            string sqlProvera = "SELECT COUNT(*) FROM Resources WHERE LocationId = @id";
            using (var komandaProvera = fabrika.NapraviKomandu(sqlProvera, konekcija))
            {
               DodajParametar(komandaProvera, "@id", id);
               int broj = Convert.ToInt32(komandaProvera.ExecuteScalar());
                if (broj > 0)
                  throw new Exception("Ne možete obrisati lokaciju jer ima resursa koji je koriste.");
            }

            string sql = "DELETE FROM Locations WHERE Id = @id";
            using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
            {
               DodajParametar(komanda, "@id", id);
               komanda.ExecuteNonQuery();
            }
           }   
        }


        private Location CitajLokaciju(IDataReader reader)
        {
            Location lok = new Location();
            lok.Id = Convert.ToInt32(reader["Id"]);
            lok.Name = reader["Name"].ToString();
            lok.Address = reader["Address"].ToString();
            lok.City = reader["City"].ToString();
            lok.WorkingHours = reader["WorkingHours"].ToString();
            lok.MaxCapacity = Convert.ToInt32(reader["MaxCapacity"]);

            if (reader["Description"] != DBNull.Value)
                lok.Description = reader["Description"].ToString();

            if (reader["OpenTime"] != DBNull.Value)
                lok.OpenTime = TimeSpan.Parse(reader["OpenTime"].ToString());

            if (reader["CloseTime"] != DBNull.Value)
                lok.CloseTime = TimeSpan.Parse(reader["CloseTime"].ToString());
            else
                lok.CloseTime = new TimeSpan(23, 59, 0);

            return lok;
        }

        private void DodajParametar(IDbCommand komanda, string naziv, object vrednost)
        {
            var p = komanda.CreateParameter();
            p.ParameterName = naziv;
            p.Value = vrednost == null ? (object)DBNull.Value : vrednost;
            komanda.Parameters.Add(p);
        }
    }

    // =====================================================
    // REPOZITORIJUM ZA RESURSE
    // =====================================================
    public class ResursRepozitorijum
    {
        private IDbFactory fabrika;

        public ResursRepozitorijum()
        {
            fabrika = FabrikaProvajder.GetFabriku();
        }

        public List<Resource> GetSve()
        {
            List<Resource> lista = new List<Resource>();

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Resources";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajResurs(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public Resource GetById(int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Resources WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    using (var reader = komanda.ExecuteReader())
                    {
                        if (reader.Read())
                            return CitajResurs(reader);
                    }
                }
            }
            return null;
        }

        public List<Resource> GetByLokacija(int lokacijaId)
        {
            List<Resource> lista = new List<Resource>();

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Resources WHERE LocationId = @lid";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@lid", lokacijaId);
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajResurs(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public int Dodaj(Resource resurs)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = fabrika.DodajInsertSufiks( @"INSERT INTO Resources 
                    (LocationId, Name, Type, Description, DeskSubType, Capacity, 
                     HasProjector, HasTV, HasWhiteboard, HasOnlineEquipment)
                    VALUES (@lid, @n, @t, @d, @dst, @cap, @hp, @tv, @wb, @oe)");

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    PostaviParametreResursa(komanda, resurs);
                    return Convert.ToInt32(komanda.ExecuteScalar());
                }
            }
        }

        public void Izmeni(Resource resurs)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = @"UPDATE Resources SET 
                    LocationId = @lid, Name = @n, Type = @t, Description = @d,
                    DeskSubType = @dst, Capacity = @cap, HasProjector = @hp, 
                    HasTV = @tv, HasWhiteboard = @wb, HasOnlineEquipment = @oe
                    WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    PostaviParametreResursa(komanda, resurs);
                    DodajParametar(komanda, "@id", resurs.Id);
                    komanda.ExecuteNonQuery();
                }
            }
        }

        public void Obrisi(int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string provera = "SELECT COUNT(*) FROM Reservations WHERE ResourceId = @id";

                using (var komanda = fabrika.NapraviKomandu(provera, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    int broj = Convert.ToInt32(komanda.ExecuteScalar());
                    if(broj > 0)
                    {
                        throw new Exception($"Resurs se ne može izbrisati zato što postoji {broj} rezervacija vezanih za njega.");
                    }
                }
                string sql = "DELETE FROM Resources WHERE Id = @id";
                using(var komanda = fabrika.NapraviKomandu(sql,konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    komanda.ExecuteNonQuery();

                }
            }
        }

        // proverava da li je resurs slobodan u datom terminu
        public bool JeSlobodan(int resursId, DateTime pocetak, DateTime kraj, int? iskljuciId = null)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = @"SELECT COUNT(*) FROM Reservations 
                       WHERE ResourceId = @rid AND Status = 'Active'
                       AND StartTime < @kraj AND EndTime > @pocetak";

                if (iskljuciId.HasValue)
                    sql += " AND Id != @exId";

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@rid", resursId);
                    DodajParametar(komanda, "@pocetak", pocetak);
                    DodajParametar(komanda, "@kraj", kraj);

                    if (iskljuciId.HasValue)
                        DodajParametar(komanda, "@exId", iskljuciId.Value);

                    int broj = Convert.ToInt32(komanda.ExecuteScalar());
                    return broj == 0;  // 0 - slobodan
                }
            }
        }

        private Resource CitajResurs(IDataReader reader)
        {
            Resource r = new Resource();
            r.Id = Convert.ToInt32(reader["Id"]);
            r.LocationId = Convert.ToInt32(reader["LocationId"]);
            r.Name = reader["Name"].ToString();
            r.Type = (ResourceType)Enum.Parse(typeof(ResourceType), reader["Type"].ToString());
            r.HasProjector = Convert.ToBoolean(reader["HasProjector"]);
            r.HasTV = Convert.ToBoolean(reader["HasTV"]);
            r.HasWhiteboard = Convert.ToBoolean(reader["HasWhiteboard"]);
            r.HasOnlineEquipment = Convert.ToBoolean(reader["HasOnlineEquipment"]);

            if (reader["Description"] != DBNull.Value)
                r.Description = reader["Description"].ToString();

            if (reader["DeskSubType"] != DBNull.Value)
                r.DeskSubType = reader["DeskSubType"].ToString();

            if (reader["Capacity"] != DBNull.Value)
                r.Capacity = Convert.ToInt32(reader["Capacity"]);

            return r;
        }

        private void PostaviParametreResursa(IDbCommand komanda, Resource resurs)
        {
            DodajParametar(komanda, "@lid", resurs.LocationId);
            DodajParametar(komanda, "@n", resurs.Name);
            DodajParametar(komanda, "@t", resurs.Type.ToString());
            DodajParametar(komanda, "@d", resurs.Description);
            DodajParametar(komanda, "@dst", resurs.DeskSubType);
            DodajParametar(komanda, "@cap", resurs.Capacity.HasValue ? (object)resurs.Capacity.Value : DBNull.Value);


            DodajParametar(komanda, "@hp", resurs.HasProjector);
            DodajParametar(komanda, "@tv", resurs.HasTV);
            DodajParametar(komanda, "@wb", resurs.HasWhiteboard);
            DodajParametar(komanda, "@oe", resurs.HasOnlineEquipment);
        }

        private void DodajParametar(IDbCommand komanda, string naziv, object vrednost)
        {
            var p = komanda.CreateParameter();
            p.ParameterName = naziv;
            p.Value = vrednost == null ? (object)DBNull.Value : vrednost;
            komanda.Parameters.Add(p);
        }
    }

    // =====================================================
    // REPOZITORIJUM ZA REZERVACIJE
    // =====================================================
    public class RezervacijaRepozitorijum
    {
        private IDbFactory fabrika;

        public RezervacijaRepozitorijum()
        {
            fabrika = FabrikaProvajder.GetFabriku();
        }

        public List<Reservation> GetSve()
        {
            List<Reservation> lista = new List<Reservation>();

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Reservations ORDER BY StartTime DESC";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajRezervaciju(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public Reservation GetById(int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Reservations WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    using (var reader = komanda.ExecuteReader())
                    {
                        if (reader.Read())
                            return CitajRezervaciju(reader);
                    }
                }
            }
            return null;
        }

        public List<Reservation> GetByKorisnik(int korisnikId)
        {
            List<Reservation> lista = new List<Reservation>();

            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Reservations WHERE UserId = @uid ORDER BY StartTime DESC";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@uid", korisnikId);
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajRezervaciju(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public List<Reservation> GetByLokacijaIDatum(int lokacijaId, DateTime datum)
        {
            List<Reservation> lista = new List<Reservation>();
            string datumFilter = fabrika.GetDatumFilter("r.StartTime");
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT r.* FROM Reservations r " + 
                               "JOIN Resources res ON res.Id = r.ResourceId " + 
                               $"WHERE res.LocationId = @lid AND {datumFilter} ORDER BY r.StartTime";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@lid", lokacijaId);
                    DodajParametar(komanda, "@datum", datum.Date);
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajRezervaciju(reader));
                        }
                    }
                }
            }

            return lista;
        }

        // za mesecni izvestaj
        public List<Reservation> GetZaMesec(int godina, int mesec)
        {
            List<Reservation> lista = new List<Reservation>();
            string mesecFilter = fabrika.GetMesecFilter("StartTime");
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = $"SELECT * FROM Reservations WHERE {mesecFilter}";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@godina", godina);
                    DodajParametar(komanda, "@mesec", mesec);
                    using (var reader = komanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(CitajRezervaciju(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public int Dodaj(Reservation rez)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = fabrika.DodajInsertSufiks( @"INSERT INTO Reservations (UserId, ResourceId, StartTime, EndTime, Status, BrojUcesnika)
                    VALUES (@uid, @rid, @st, @et, @s, @bu)");

                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@uid", rez.UserId);
                    DodajParametar(komanda, "@rid", rez.ResourceId);
                    DodajParametar(komanda, "@st", rez.StartTime);
                    DodajParametar(komanda, "@et", rez.EndTime);
                    DodajParametar(komanda, "@s", rez.Status.ToString());
                    DodajParametar(komanda, "@bu", rez.BrojUcesnika.HasValue ? (object)rez.BrojUcesnika.Value : DBNull.Value);
                    return Convert.ToInt32(komanda.ExecuteScalar());
                }
            }
        }

        public void Izmeni(Reservation rez)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = @"UPDATE Reservations SET 
                    UserId = @uid, ResourceId = @rid, StartTime = @st, EndTime = @et, Status = @s, BrojUcesnika = @bu
                    WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@uid", rez.UserId);
                    DodajParametar(komanda, "@rid", rez.ResourceId);
                    DodajParametar(komanda, "@st", rez.StartTime);
                    DodajParametar(komanda, "@et", rez.EndTime);
                    DodajParametar(komanda, "@s", rez.Status.ToString());
                    DodajParametar(komanda, "@bu", rez.BrojUcesnika.HasValue ? (object)rez.BrojUcesnika.Value : DBNull.Value);
                    DodajParametar(komanda, "@id", rez.Id);
                    komanda.ExecuteNonQuery();
                }
            }
        }

        public void Obrisi(int id)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "DELETE FROM Reservations WHERE Id = @id";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    DodajParametar(komanda, "@id", id);
                    komanda.ExecuteNonQuery();
                }
            }
        }

        private Reservation CitajRezervaciju(IDataReader reader)
        {
            Reservation r = new Reservation();
            r.Id = Convert.ToInt32(reader["Id"]);
            r.UserId = Convert.ToInt32(reader["UserId"]);
            r.ResourceId = Convert.ToInt32(reader["ResourceId"]);
            r.StartTime = Convert.ToDateTime(reader["StartTime"]);
            r.EndTime = Convert.ToDateTime(reader["EndTime"]);
            r.Status = (ReservationStatus)Enum.Parse(typeof(ReservationStatus), reader["Status"].ToString());

            if (reader["BrojUcesnika"] != DBNull.Value)
                r.BrojUcesnika = Convert.ToInt32(reader["BrojUcesnika"]);

            return r;
        }

        private void DodajParametar(IDbCommand komanda, string naziv, object vrednost)
        {
            var p = komanda.CreateParameter();
            p.ParameterName = naziv;
            p.Value = vrednost ?? DBNull.Value;
            komanda.Parameters.Add(p);
        }
    }

    // =====================================================
    // REPOZITORIJUM ZA ADMINE
    // =====================================================
    public class AdminRepozitorijum
    {
        private IDbFactory fabrika;

        public AdminRepozitorijum()
        {
            fabrika = FabrikaProvajder.GetFabriku();
        }

        public Admin GetByUsername(string username)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "SELECT * FROM Admins WHERE Username = @u";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    var p = komanda.CreateParameter();
                    p.ParameterName = "@u";
                    p.Value = username;
                    komanda.Parameters.Add(p);

                    using (var reader = komanda.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Admin
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                PasswordHash = reader["PasswordHash"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void Dodaj(Admin admin)
        {
            using (var konekcija = fabrika.NapraviKonekciju())
            {
                konekcija.Open();
                string sql = "INSERT INTO Admins (Username, PasswordHash) VALUES (@u, @p)";
                using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
                {
                    var p1 = komanda.CreateParameter();
                    p1.ParameterName = "@u";
                    p1.Value = admin.Username;
                    komanda.Parameters.Add(p1);

                    var p2 = komanda.CreateParameter();
                    p2.ParameterName = "@p";
                    p2.Value = admin.PasswordHash;
                    komanda.Parameters.Add(p2);

                    komanda.ExecuteNonQuery();
                }
            }
        }
    }
}