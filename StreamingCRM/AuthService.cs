using System;
using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;

namespace StreamingCRM
{
    public class AuthService
    {
        // Recomendación: cambia este salt por uno propio y guárdalo en config si quieres.
        private const string Salt = "crm_salt_v1";

        public static string HashPassword(string plain)
        {
            // SHA256( salt + plain )
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(Salt + plain);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash); // .NET 5+ (mayús)
        }

        public bool ValidateLogin(string username, string password)
        {
            var passHash = HashPassword(password);

            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Username=@u AND PasswordHash=@p";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", passHash);

            var count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0;
        }

        public void EnsureAdminHashed()
        {
            // Si al crear la BD dejamos 'admin'/'admin' en texto, aquí lo pasamos a hash la 1ª vez
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            using var tx = con.BeginTransaction();
            using var sel = con.CreateCommand();
            sel.Transaction = tx;
            sel.CommandText = "SELECT PasswordHash FROM Users WHERE Username='admin' LIMIT 1";
            var val = sel.ExecuteScalar()?.ToString();

            if (val == "admin") // del seed
            {
                using var upd = con.CreateCommand();
                upd.Transaction = tx;
                upd.CommandText = "UPDATE Users SET PasswordHash=@h WHERE Username='admin'";
                upd.Parameters.AddWithValue("@h", HashPassword("admin"));
                upd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        public bool CreateUser(string username, string password)
        {
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText = "INSERT INTO Users(Username,PasswordHash) VALUES(@u,@p)";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", HashPassword(password));
            try { return cmd.ExecuteNonQuery() == 1; }
            catch { return false; } // por ejemplo, si el usuario ya existe (UNIQUE)
        }
    }
}
