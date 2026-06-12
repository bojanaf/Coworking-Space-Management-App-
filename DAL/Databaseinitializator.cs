using Projekat.Config;
using Projekat.DAL;
using System;

namespace Projekat.DAL
{
    public class DatabaseInitializator
    {
        public static void InicijalizujBazu()
        {
            IDbFactory fabrika = FabrikaProvajder.GetFabriku();
            string tip = AppConfig.Instanca.TipBaze;  // "mysql" ili "mssql" ili "postgresql"

            try
            {
                using (var konekcija = fabrika.NapraviKonekciju())
                {
                    konekcija.Open();

                    if(tip == "postgresql")
                    {
                        IzvrsiPostgreSqlTabele(fabrika, konekcija);
                    }
                    else if (tip == "mysql")
                    {
                        IzvrsiMySqlTabele(fabrika, konekcija);
                    }
                    else
                    {
                        IzvrsiMssqlTabele(fabrika, konekcija);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Greska pri inicijalizaciji baze: " + ex.Message);
            }
        }

        private static void IzvrsiPostgreSqlTabele(IDbFactory fabrika, System.Data.IDbConnection konekcija)
        {
            string sqlAdmini = @"CREATE TABLE IF NOT EXISTS Admins (
                Id SERIAL PRIMARY KEY,
                Username VARCHAR(100) NOT NULL UNIQUE,
                PasswordHash VARCHAR(256) NOT NULL
            )";
            IzvrsiSql(fabrika, konekcija, sqlAdmini);

            string sqlClanstva = @"CREATE TABLE IF NOT EXISTS MembershipTypes (
                Id SERIAL PRIMARY KEY,
                Name VARCHAR(100) NOT NULL,
                Price DECIMAL(10,2) NOT NULL,
                DurationDays INT NOT NULL,
                MaxMonthlyHours INT NOT NULL,
                IncludesMeetingRooms BOOLEAN NOT NULL DEFAULT FALSE,
                MeetingRoomHoursPerMonth INT NOT NULL DEFAULT 0
            )";
            IzvrsiSql(fabrika, konekcija, sqlClanstva);

            string sqlLokacije = @"CREATE TABLE IF NOT EXISTS Locations (
                Id SERIAL PRIMARY KEY,
                Name VARCHAR(150) NOT NULL,
                Address VARCHAR(255) NOT NULL,
                City VARCHAR(100) NOT NULL,
                WorkingHours VARCHAR(100),
                OpenTime TIME,
                CloseTime TIME,
                MaxCapacity INT NOT NULL DEFAULT 0,
                Description TEXT
            )";
            IzvrsiSql(fabrika, konekcija, sqlLokacije);

            string sqlKorisnici = @"CREATE TABLE IF NOT EXISTS Users (
                Id SERIAL PRIMARY KEY,
                FirstName VARCHAR(100) NOT NULL,
                LastName VARCHAR(100) NOT NULL,
                Email VARCHAR(150) NOT NULL UNIQUE,
                Phone VARCHAR(30),
                MembershipTypeId INT,
                MembershipStart DATE,
                MembershipEnd DATE,
                Status VARCHAR(20) NOT NULL DEFAULT 'Active',
                CONSTRAINT fk_membership FOREIGN KEY (MembershipTypeId) REFERENCES MembershipTypes(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlKorisnici);

            string sqlResursi = @"CREATE TABLE IF NOT EXISTS Resources (
                Id SERIAL PRIMARY KEY,
                LocationId INT NOT NULL,
                Name VARCHAR(150) NOT NULL,
                Type VARCHAR(50) NOT NULL,
                Description TEXT,
                DeskSubType VARCHAR(50),
                Capacity INT,
                HasProjector BOOLEAN DEFAULT FALSE,
                HasTV BOOLEAN DEFAULT FALSE,
                HasWhiteboard BOOLEAN DEFAULT FALSE,
                HasOnlineEquipment BOOLEAN DEFAULT FALSE,
                CONSTRAINT fk_location FOREIGN KEY (LocationId) REFERENCES Locations(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlResursi);

            string sqlRezervacije = @"CREATE TABLE IF NOT EXISTS Reservations (
                Id SERIAL PRIMARY KEY,
                UserId INT NOT NULL,
                ResourceId INT NOT NULL,
                StartTime TIMESTAMP NOT NULL,
                EndTime TIMESTAMP NOT NULL,
                Status VARCHAR(20) NOT NULL DEFAULT 'Active',
                BrojUcesnika INT,
                CONSTRAINT fk_user FOREIGN KEY (UserId) REFERENCES Users(Id),
                CONSTRAINT fk_resource FOREIGN KEY (ResourceId) REFERENCES Resources(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlRezervacije);
        }

        private static void IzvrsiMySqlTabele(IDbFactory fabrika, System.Data.IDbConnection konekcija)
        {
            string sqlAdmini = @"CREATE TABLE IF NOT EXISTS Admins (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                Username VARCHAR(100) NOT NULL UNIQUE,
                PasswordHash VARCHAR(256) NOT NULL
            )";
            IzvrsiSql(fabrika, konekcija, sqlAdmini);

            string sqlClanstva = @"CREATE TABLE IF NOT EXISTS MembershipTypes (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                Name VARCHAR(100) NOT NULL,
                Price DECIMAL(10,2) NOT NULL,
                DurationDays INT NOT NULL,
                MaxMonthlyHours INT NOT NULL,
                IncludesMeetingRooms TINYINT(1) NOT NULL DEFAULT 0,
                MeetingRoomHoursPerMonth INT NOT NULL DEFAULT 0
            )";
            IzvrsiSql(fabrika, konekcija, sqlClanstva);

            string sqlLokacije = @"CREATE TABLE IF NOT EXISTS Locations (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                Name VARCHAR(150) NOT NULL,
                Address VARCHAR(255) NOT NULL,
                City VARCHAR(100) NOT NULL,
                WorkingHours VARCHAR(100),
                OpenTime TIME,
                CloseTime TIME,
                MaxCapacity INT NOT NULL DEFAULT 0,
                Description TEXT
            )";
            IzvrsiSql(fabrika, konekcija, sqlLokacije);

            string sqlKorisnici = @"CREATE TABLE IF NOT EXISTS Users (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                FirstName VARCHAR(100) NOT NULL,
                LastName VARCHAR(100) NOT NULL,
                Email VARCHAR(150) NOT NULL UNIQUE,
                Phone VARCHAR(30),
                MembershipTypeId INT,
                MembershipStart DATE,
                MembershipEnd DATE,
                Status VARCHAR(20) NOT NULL DEFAULT 'Active',
                FOREIGN KEY (MembershipTypeId) REFERENCES MembershipTypes(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlKorisnici);

            string sqlResursi = @"CREATE TABLE IF NOT EXISTS Resources (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                LocationId INT NOT NULL,
                Name VARCHAR(150) NOT NULL,
                Type VARCHAR(50) NOT NULL,
                Description TEXT,
                DeskSubType VARCHAR(50),
                Capacity INT,
                HasProjector TINYINT(1) DEFAULT 0,
                HasTV TINYINT(1) DEFAULT 0,
                HasWhiteboard TINYINT(1) DEFAULT 0,
                HasOnlineEquipment TINYINT(1) DEFAULT 0,
                FOREIGN KEY (LocationId) REFERENCES Locations(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlResursi);

            string sqlRezervacije = @"CREATE TABLE IF NOT EXISTS Reservations (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                UserId INT NOT NULL,
                ResourceId INT NOT NULL,
                StartTime DATETIME NOT NULL,
                EndTime DATETIME NOT NULL,
                Status VARCHAR(20) NOT NULL DEFAULT 'Active',
                BrojUcesnika INT,
                FOREIGN KEY (UserId) REFERENCES Users(Id),
                FOREIGN KEY (ResourceId) REFERENCES Resources(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlRezervacije);
        }

        private static void IzvrsiMssqlTabele(IDbFactory fabrika, System.Data.IDbConnection konekcija)
        {
            string sqlAdmini = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Admins' AND xtype='U')
            CREATE TABLE Admins (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Username NVARCHAR(100) NOT NULL UNIQUE,
                PasswordHash NVARCHAR(256) NOT NULL
            )";
            IzvrsiSql(fabrika, konekcija, sqlAdmini);

            string sqlClanstva = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MembershipTypes' AND xtype='U')
            CREATE TABLE MembershipTypes (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Name NVARCHAR(100) NOT NULL,
                Price DECIMAL(10,2) NOT NULL,
                DurationDays INT NOT NULL,
                MaxMonthlyHours INT NOT NULL,
                IncludesMeetingRooms BIT NOT NULL DEFAULT 0,
                MeetingRoomHoursPerMonth INT NOT NULL DEFAULT 0
            )";
            IzvrsiSql(fabrika, konekcija, sqlClanstva);

            string sqlLokacije = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Locations' AND xtype='U')
            CREATE TABLE Locations (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Name NVARCHAR(150) NOT NULL,
                Address NVARCHAR(255) NOT NULL,
                City NVARCHAR(100) NOT NULL,
                WorkingHours NVARCHAR(100),
                OpenTime TIME,
                CloseTime TIME,
                MaxCapacity INT NOT NULL DEFAULT 0,
                Description NVARCHAR(MAX)
            )";
            IzvrsiSql(fabrika, konekcija, sqlLokacije);

            string sqlKorisnici = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
            CREATE TABLE Users (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                FirstName NVARCHAR(100) NOT NULL,
                LastName NVARCHAR(100) NOT NULL,
                Email NVARCHAR(150) NOT NULL UNIQUE,
                Phone NVARCHAR(30),
                MembershipTypeId INT,
                MembershipStart DATE,
                MembershipEnd DATE,
                Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
                FOREIGN KEY (MembershipTypeId) REFERENCES MembershipTypes(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlKorisnici);

            string sqlResursi = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Resources' AND xtype='U')
            CREATE TABLE Resources (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                LocationId INT NOT NULL,
                Name NVARCHAR(150) NOT NULL,
                Type NVARCHAR(50) NOT NULL,
                Description NVARCHAR(MAX),
                DeskSubType NVARCHAR(50),
                Capacity INT,
                HasProjector BIT DEFAULT 0,
                HasTV BIT DEFAULT 0,
                HasWhiteboard BIT DEFAULT 0,
                HasOnlineEquipment BIT DEFAULT 0,
                FOREIGN KEY (LocationId) REFERENCES Locations(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlResursi);

            string sqlRezervacije = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Reservations' AND xtype='U')
            CREATE TABLE Reservations (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                UserId INT NOT NULL,
                ResourceId INT NOT NULL,
                StartTime DATETIME NOT NULL,
                EndTime DATETIME NOT NULL,
                Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
                BrojUcesnika INT,
                FOREIGN KEY (UserId) REFERENCES Users(Id),
                FOREIGN KEY (ResourceId) REFERENCES Resources(Id)
            )";
            IzvrsiSql(fabrika, konekcija, sqlRezervacije);
        }

        private static void IzvrsiSql(IDbFactory fabrika, System.Data.IDbConnection konekcija, string sql)
        {
            using (var komanda = fabrika.NapraviKomandu(sql, konekcija))
            {
                komanda.ExecuteNonQuery();
            }
        }
    }
}