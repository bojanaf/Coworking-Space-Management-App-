using System.Data;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using Projekat.Config;
using Npgsql;

namespace Projekat.DAL
{
    // Abstract Factory pattern
    public interface IDbFactory
    {
        IDbConnection NapraviKonekciju();
        IDbCommand NapraviKomandu(string sql, IDbConnection konekcija);
        string DodajInsertSufiks(string sql);
        string GetEpochSekundi(string pocetak, string kraj);   // razlika u sekundama
        string GetMesecFilter(string kolona);                   // filter po mesecu/godini
        string GetDatumFilter(string kolona);
    }

    public class PostgreSqlFabrika : IDbFactory
    {
        public IDbConnection NapraviKonekciju()
        {
            return new NpgsqlConnection(AppConfig.Instanca.KonekcioniString);
        }

        public IDbCommand NapraviKomandu(string sql, IDbConnection konekcija)
        {
            return new NpgsqlCommand(sql, (NpgsqlConnection)konekcija);
        }

        public string DodajInsertSufiks(string sql)
        {
            return sql + " RETURNING Id";
        }
        public string GetEpochSekundi(string pocetak, string kraj)
        => $"EXTRACT(EPOCH FROM ({kraj} - {pocetak}))";

        public string GetMesecFilter(string kolona)
            => $"EXTRACT(MONTH FROM {kolona}) = @mesec AND EXTRACT(YEAR FROM {kolona}) = @godina";

        public string GetDatumFilter(string kolona)
            => $"CAST({kolona} AS DATE) = @datum";
    }

    public class MssqlFabrika : IDbFactory
    {
        public IDbConnection NapraviKonekciju()
        {
            return new SqlConnection(AppConfig.Instanca.KonekcioniString);
        }

        public IDbCommand NapraviKomandu(string sql, IDbConnection konekcija)
        {
            return new SqlCommand(sql, (SqlConnection)konekcija);
        }

        public string DodajInsertSufiks(string sql)
        {
            return sql + "; SELECT SCOPE_IDENTITY();";
        }
        public string GetEpochSekundi(string pocetak, string kraj)
        => $"DATEDIFF(SECOND, {pocetak}, {kraj})";

        public string GetMesecFilter(string kolona)
            => $"MONTH({kolona}) = @mesec AND YEAR({kolona}) = @godina";

        public string GetDatumFilter(string kolona)
            => $"CAST({kolona} AS DATE) = @datum";
    }

    public class MySqlFabrika : IDbFactory
    {
        public IDbConnection NapraviKonekciju()
        {
            return new MySqlConnection(AppConfig.Instanca.KonekcioniString);
        }

        public IDbCommand NapraviKomandu(string sql, IDbConnection konekcija)
        {
            return new MySqlCommand(sql, (MySqlConnection)konekcija);
        }

        public string DodajInsertSufiks(string sql)
        {
            return sql + "; SELECT LAST_INSERT_ID();";
        }
        public string GetEpochSekundi(string pocetak, string kraj)
        => $"TIMESTAMPDIFF(SECOND, {pocetak}, {kraj})";

        public string GetMesecFilter(string kolona)
            => $"MONTH({kolona}) = @mesec AND YEAR({kolona}) = @godina";

        public string GetDatumFilter(string kolona)
            => $"CAST({kolona} AS DATE) = @datum";
    }

    public static class FabrikaProvajder
    {
        public static IDbFactory GetFabriku()
        {
            if (AppConfig.Instanca.TipBaze == "mysql")
            {
                return new MySqlFabrika();
            }
            else if (AppConfig.Instanca.TipBaze == "postgresql")
            {
                return new PostgreSqlFabrika();
            }
            else
            {
                return new MssqlFabrika();
            }
        }
    }
}
