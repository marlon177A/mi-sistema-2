using System;
using System.Data.SQLite;
using System.IO;

namespace StreamingCRM
{
    public static class Db
    {
        // BD en: C:\Users\<TU_USUARIO>\AppData\Local\StreamingCRM\app.db
        public static readonly string AppFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StreamingCRM");
        public static readonly string DbPath = Path.Combine(AppFolder, "app.db");
        public static readonly string ConnectionString = $"Data Source={DbPath};Version=3;Foreign Keys=True;";

        public static void Initialize()
        {
            Directory.CreateDirectory(AppFolder);
            if (!File.Exists(DbPath))
                SQLiteConnection.CreateFile(DbPath);

            using var con = new SQLiteConnection(ConnectionString);
            con.Open();

            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"
PRAGMA foreign_keys = ON;

-- Limpieza defensiva (no afecta si no existe)
DROP TABLE IF EXISTS Platforms_old;

-- Catálogo de plataformas
CREATE TABLE IF NOT EXISTS Platforms (
    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
    Name    TEXT NOT NULL UNIQUE
);

-- Precios por plataforma
CREATE TABLE IF NOT EXISTS Prices (
    PlatformId  INTEGER PRIMARY KEY,
    Price       REAL NOT NULL CHECK(Price >= 0),
    FOREIGN KEY (PlatformId) REFERENCES Platforms(Id) ON DELETE CASCADE
);

-- Clientes
CREATE TABLE IF NOT EXISTS Clients (
    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
    Name    TEXT NOT NULL,
    Phone   TEXT NOT NULL UNIQUE,
    Notes   TEXT
);

-- Inventario de cuentas
CREATE TABLE IF NOT EXISTS Accounts (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    PlatformId   INTEGER NOT NULL REFERENCES Platforms(Id) ON DELETE RESTRICT,
    Email        TEXT NOT NULL,
    Password     TEXT NOT NULL,
    Profile      TEXT NOT NULL,
    Pin          TEXT,
    Status       TEXT NOT NULL DEFAULT 'available', -- available | assigned
    UNIQUE(PlatformId, Email, Profile)              -- misma plataforma + mismo correo + mismo perfil
);

-- Suscripciones
CREATE TABLE IF NOT EXISTS Subscriptions (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId    INTEGER NOT NULL REFERENCES Clients(Id)   ON DELETE CASCADE,
    AccountId   INTEGER NOT NULL UNIQUE REFERENCES Accounts(Id) ON DELETE RESTRICT,
    StartDate   TEXT NOT NULL,  -- yyyy-MM-dd
    DueDate     TEXT NOT NULL   -- yyyy-MM-dd
);

-- Usuarios (login)
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL
);";
                cmd.ExecuteNonQuery();
            }

            // Seed mínimo por si la BD está nueva
            Seed(con);

            // 👉 CATÁLOGO EDITABLE POR TI (agrega/cambia aquí)
            SyncMyCatalog(con);
        }

        private static void Seed(SQLiteConnection con)
        {
            // 5 plataformas base
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"
INSERT OR IGNORE INTO Platforms (Name) VALUES ('Netflix');
INSERT OR IGNORE INTO Platforms (Name) VALUES ('Max');
INSERT OR IGNORE INTO Platforms (Name) VALUES ('Disney+');
INSERT OR IGNORE INTO Platforms (Name) VALUES ('Prime Video');
INSERT OR IGNORE INTO Platforms (Name) VALUES ('Crunchyroll');";
                cmd.ExecuteNonQuery();
            }

            // Precios de ejemplo (USD aprox. — serán actualizados por SyncMyCatalog si difieren)
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"
INSERT OR IGNORE INTO Prices (PlatformId, Price)
SELECT Id,
       CASE Name
            WHEN 'Netflix'      THEN 6.99
            WHEN 'Max'          THEN 5.99
            WHEN 'Disney+'      THEN 4.99
            WHEN 'Prime Video'  THEN 4.99
            ELSE 3.99
       END
FROM Platforms;";
                cmd.ExecuteNonQuery();
            }

            // Usuario admin temporal: 'admin' / 'admin'
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "INSERT OR IGNORE INTO Users (Username, PasswordHash) VALUES ('admin', 'admin');";
                cmd.ExecuteNonQuery();
            }
        }

        // ======= CATÁLOGO EDITABLE POR TI =======
        private static void SyncMyCatalog(SQLiteConnection con)
        {
            // 👇👇👇 EDITA ESTA LISTA: agrega, quita o cambia precios (C$)
            var items = new (string Name, decimal Price)[]
            {
                // Streaming / música
                ("Netflix", 90m),
                ("HBO Max Platino", 60m),
                ("HBO Max Estándar", 30m),
                ("Disney+ Premium", 70m),
                ("Disney+ Estándar", 50m),
                ("Prime Video", 50m),
                ("Crunchyroll", 36m),
                ("Paramount+", 47m),
                ("Spotify", 90m),
                ("Apple TV", 50m),
                ("Viki Rakuten", 60m),

                // YouTube (no renovables)
                ("YouTube Premium 1 mes (no renovable)", 70m),
                ("YouTube Premium 3 meses (no renovable)", 190m),

                // IPTV
                ("IPTV 1 mes / 1 dispositivo", 60m),
                ("IPTV 2 meses / 1 dispositivo", 90m),
                ("IPTV 3 mes / 1 dispositivo", 150m),
                ("IPTV 3 meses / 4 dispositivos", 180m),
                ("IPTV 6 meses / 4 dispositivos", 385m),

                // Software / otros
                ("Adobe Creative Cloud (mes)", 530m),
                ("Wassender 1 año", 230m),
                ("Windows 10 / Windows 11", 290m),
                ("Autodesk / 1 año / 2 dispositivos", 360m),

                // Canva
                ("Canva Pro / 1 mes", 48m),
                ("Canva Pro / 3 meses", 80m),
                ("Canva Pro / 6 meses", 110m),

                // Juegos y GPT
                ("Xbox Game Pass", 320m),
                ("ChatGPT cuenta compartida / mes", 50m),
                ("ChatGPT cuenta privada / 1 mes", 80m),
            };
            // ☝️ SOLO edita esa lista

            UpsertPlatforms(con, items);
        }

        // Inserta la plataforma si falta y asegura/actualiza su precio (idempotente)
        private static void UpsertPlatforms(SQLiteConnection con, (string Name, decimal Price)[] items)
        {
            using var tx = con.BeginTransaction();

            // 1) Insertar plataforma si no existe
            using var cmdIns = con.CreateCommand();
            cmdIns.Transaction = tx;
            cmdIns.CommandText = "INSERT OR IGNORE INTO Platforms(Name) VALUES(@n);";
            var pN = cmdIns.CreateParameter(); pN.ParameterName = "@n"; cmdIns.Parameters.Add(pN);

            // 2) Obtener Id por nombre (exacto)
            using var cmdId = con.CreateCommand();
            cmdId.Transaction = tx;
            cmdId.CommandText = "SELECT Id FROM Platforms WHERE Name=@n LIMIT 1;";
            var pN2 = cmdId.CreateParameter(); pN2.ParameterName = "@n"; cmdId.Parameters.Add(pN2);

            // 3) Upsert del precio por PlatformId
            using var cmdPrice = con.CreateCommand();
            cmdPrice.Transaction = tx;
            cmdPrice.CommandText = @"
                INSERT INTO Prices(PlatformId, Price) VALUES(@id, @p)
                ON CONFLICT(PlatformId) DO UPDATE SET Price = excluded.Price;";
            var pId = cmdPrice.CreateParameter(); pId.ParameterName = "@id"; cmdPrice.Parameters.Add(pId);
            var pP = cmdPrice.CreateParameter(); pP.ParameterName = "@p"; cmdPrice.Parameters.Add(pP);

            foreach (var it in items)
            {
                var name = it.Name.Trim();

                // asegura plataforma
                pN.Value = name;
                cmdIns.ExecuteNonQuery();

                // obtiene Id
                pN2.Value = name;
                var idObj = cmdId.ExecuteScalar();
                if (idObj == null || idObj == DBNull.Value)
                    throw new Exception($"No se encontró/creó la plataforma: {name}");

                long id = Convert.ToInt64(idObj);

                // upsert del precio (conversión a double para SQLite)
                pId.Value = id;
                pP.Value = Convert.ToDouble(it.Price);
                cmdPrice.ExecuteNonQuery();
            }

            tx.Commit();
        }
    }
}
