using System;

namespace Projekat.Models
{
    // statusi za nalog korisnika
    public enum AccountStatus
    {
        Active,   // aktivan
        Paused,   // pauziran
        Expired   // istekao
    }

    public enum ReservationStatus
    {
        Active,    // aktivna rezervacija
        Completed, // zavrsena
        Cancelled  // otkazana
    }

    // tipovi resursa koje imamo
    public enum ResourceType
    {
        HotDesk,         // hot desk
        DedicatedDesk,   // fiksni sto
        PrivateOffice,   // privatna kancelarija
        MeetingRoom      // sala za sastanke
    }

    // klasa za korisnika
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int MembershipTypeId { get; set; }
        public MembershipType MembershipType { get; set; }
        public DateTime MembershipStart { get; set; }
        public DateTime MembershipEnd { get; set; }
        public AccountStatus Status { get; set; }

        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }

        public override string ToString()
        {
            return FirstName + " " + LastName;
        }
    }

    // tipovi clanstva - dnevna karta, fleksibilni sto...
    public class MembershipType
    {
        public int Id { get; set; }
        public string Name { get; set; }        // naziv paketa
        public decimal Price { get; set; }      // cena
        public int DurationDays { get; set; }   // trajanje u danima
        public int MaxMonthlyHours { get; set; } // max sati mesecno
        public bool IncludesMeetingRooms { get; set; }  // da li ukljucuje sale
        public int MeetingRoomHoursPerMonth { get; set; } // koliko sati sala

        public override string ToString()
        {
            return Name;
        }
    }

    // lokacija - npr Kragujevac, Beograd...
    public class Location
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string WorkingHours { get; set; }  // tekstualno radno vreme
        public int MaxCapacity { get; set; }
        public string Description { get; set; }
        public TimeSpan OpenTime { get; set; }   // vreme otvaranja
        public TimeSpan CloseTime { get; set; }  // vreme zatvaranja

        public override string ToString()
        {
            //return Name + " (" + City + ")";
            return Name;
        }
    }

    // resurs moze biti sto ili sala
    public class Resource
    {
        public int Id { get; set; }
        public int LocationId { get; set; }
        public Location Location { get; set; }
        public string Name { get; set; }
        public ResourceType Type { get; set; }
        public string Description { get; set; }

        // ovo je samo za radna mesta
        public string DeskSubType { get; set; }

        // ovo je samo za sale za sastanke
        public int? Capacity { get; set; }
        public bool HasProjector { get; set; }
        public bool HasTV { get; set; }
        public bool HasWhiteboard { get; set; }
        public bool HasOnlineEquipment { get; set; }

        public override string ToString()
        {
            return Name + " - " + Type.ToString();
        }
    }

    // rezervacija
    public class Reservation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int ResourceId { get; set; }
        public Resource Resource { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public ReservationStatus Status { get; set; }
        public int? BrojUcesnika { get; set; }  // samo za sale za sastanke

        // koliko sati traje rezervacija
        public double DurationHours
        {
            get { return (EndTime - StartTime).TotalHours; }
        }
    }

    // admin koji se loguje
    public class Admin
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }  // cuva se hash
    }
}