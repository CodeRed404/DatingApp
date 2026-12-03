using Microsoft.Data.Sqlite;
using static DatingApp.Models.Profiles.Profil;


namespace DatingApp.Services
{
    static internal class Sqlite
    {
        private static string m_appDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private static string m_dbPath = appDir("main.db");

        private static SqliteConnection m_dbConnection;


        static Sqlite()
        {
            // TODO: Find some way to handle exceptions

            m_dbConnection = new SqliteConnection("Data Source=" + m_dbPath);
            m_dbConnection.Open();

            // Enable foreign key support
            SqliteCommand cmd = NewCommand();
            cmd.CommandText = @"
                PRAGMA foreign_keys = ON;
            ";
            cmd.ExecuteNonQuery();

            CreateTablesIfNotExists();


            var p1 = new Models.Profiles.Profil("leck", "eier", "idiot");
            p1.AddMusicGenre(Models.Profiles.Profil.MUSIC_GENRE.TECHNO);
            p1.AddMusicGenre(Models.Profiles.Profil.MUSIC_GENRE.ELECTRONIC);
            p1.AddMusicGenre(Models.Profiles.Profil.MUSIC_GENRE.HOUSE);

            p1.AddHobby(Models.Profiles.Profil.HOBBY.PROGRAMMING);
            p1.AddHobby(Models.Profiles.Profil.HOBBY.STRATEGY_GAMES);

            p1.AddInterest(Models.Profiles.Profil.INTEREST.COMPUTERS);
            p1.AddInterest(Models.Profiles.Profil.INTEREST.CYBER_SECURITY);


            SaveProfile(p1);
            SaveProfile(new Models.Profiles.Profil("dein", "vater", "lol"));

            var ss = LoadProfile("leck");

        }

        private static string appDir(string childPath)
        {
            return m_appDirectory + "/" + childPath;
        }

        private static SqliteCommand NewCommand()
        {
            return m_dbConnection.CreateCommand();
        }

        private static void CreateTablesIfNotExists()
        {
            SqliteCommand cmd = NewCommand();

            /*
             Create tables used to store Profiles
             ------------------------------------
            */
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Profiles (
                    idUsername VARCHAR(45) PRIMARY KEY NOT NULL,
                    firstName VARCHAR(25),
                    lastName VARCHAR(25),
                    age INT,
                    favouriteColor INT,
                    humor FLOAT,
                    isSmoker BOOLEAN,
                    smokingHate FLOAT,
                    hasPets BOOLEAN,
                    petsHate FLOAT,
                    sporty FLOAT,
                    partnerSportyWish FLOAT,
                    partnerSportyNoMatters BOOLEAN,
                    lat DOUBLE,
                    lon DOUBLE,
                    password_passwordHash VARCHAR(48) NOT NULL
                );
            ";
            cmd.ExecuteNonQuery();


            // m:n relation list tables
            // Delete relation if Profile gets deleted
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS ProfileInterests (
                    Profiles_idUsername VARCHAR(50) NOT NULL,
                    Interest INT NOT NULL,

                    PRIMARY KEY (Profiles_idUsername, Interest),
                    FOREIGN KEY (Profiles_idUsername) REFERENCES Profiles(idUsername)
                        ON DELETE CASCADE
                        ON UPDATE CASCADE
                );
            ";
            cmd.ExecuteNonQuery();

            // Delete relation if Profile gets deleted
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS ProfileHobbies (
                    Profiles_idUsername VARCHAR(50) NOT NULL,
                    Hobby INT NOT NULL,

                    PRIMARY KEY (Profiles_idUsername, Hobby),
                    FOREIGN KEY (Profiles_idUsername) REFERENCES Profiles(idUsername)
                        ON DELETE CASCADE
                        ON UPDATE CASCADE
                );
            ";
            cmd.ExecuteNonQuery();

            // Delete relation if Profile gets deleted
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS ProfileMusicTastes (
                    Profiles_idUsername VARCHAR(50) NOT NULL,
                    MusicTaste INT NOT NULL,

                    PRIMARY KEY (Profiles_idUsername, MusicTaste),
                    FOREIGN KEY (Profiles_idUsername) REFERENCES Profiles(idUsername)
                        ON DELETE CASCADE
                        ON UPDATE CASCADE
                );
            ";
            cmd.ExecuteNonQuery();

            /*
             --------------------------------------
             ~Create tables used to store Profiles~
            */

        }

        public static void temp()
        {
        }


        public static void SaveProfile(Models.Profiles.Profil prof)
        {
            // TODO: Find some way to handle exceptions
            SqliteCommand insert = NewCommand();

            // First, insert base Profile
            insert.CommandText = @"
                INSERT OR REPLACE INTO Profiles(
                    idUsername, firstName, lastName, age, favouriteColor, humor,
                    isSmoker, smokingHate, hasPets, petsHate, sporty, partnerSportyWish,
                    partnerSportyNoMatters, lat, lon, password_passwordHash
                ) VALUES (
                    @idUsername, @firstName, @lastName, @age, @favouriteColor, @humor,
                    @isSmoker, @smokingHate, @hasPets, @petsHate, @sporty, @partnerSportyWish,
                    @partnerSportyNoMatters, @lat, @lon, @password_passwordHash
                );
            ";

            insert.Parameters.AddWithValue("@idUsername", prof.m_username);
            insert.Parameters.AddWithValue("@firstName", prof.m_firstname);
            insert.Parameters.AddWithValue("@lastName", prof.m_lastname);
            insert.Parameters.AddWithValue("@age", prof.m_age);
            insert.Parameters.AddWithValue("@favouriteColor", prof.m_favoriteColor);
            insert.Parameters.AddWithValue("@humor", prof.m_humor);

            insert.Parameters.AddWithValue("@isSmoker", prof.m_isSmoker);
            insert.Parameters.AddWithValue("@smokingHate", prof.m_smokingHate);
            insert.Parameters.AddWithValue("@hasPets", prof.m_hasPets);
            insert.Parameters.AddWithValue("@petsHate", prof.m_petsHate);
            insert.Parameters.AddWithValue("@sporty", prof.m_sporty);
            insert.Parameters.AddWithValue("@partnerSportyWish", prof.m_partner_sporty_wish);

            insert.Parameters.AddWithValue("@partnerSportyNoMatters", prof.m_partner_sporty_not_matters);
            insert.Parameters.AddWithValue("@lat", prof.lat);
            insert.Parameters.AddWithValue("@lon", prof.lon);
            // TODO --------------------------------------------------------------------------------------------------------------------
            insert.Parameters.AddWithValue("@password_passwordHash", " ");

            insert.ExecuteNonQuery();


            // Now handle relation stuff like Lists
            insert.Parameters.Clear();
            SqliteParameter param;

            // Handle Interests
            insert.CommandText = @"
                INSERT OR IGNORE INTO ProfileInterests(
                    Profiles_idUsername,
                    Interest
                ) VALUES (
                    @idUsername,
                    @interest
                );
            ";

            insert.Parameters.AddWithValue("@idUsername", prof.m_username);
            param = insert.Parameters.Add("@interest", SqliteType.Integer);

            foreach (int interest in prof.m_interests) {
                param.Value = interest;
                insert.ExecuteNonQuery();
            }

            // Handle Hobbies
            insert.Parameters.Clear();
            insert.CommandText = @"
                INSERT OR IGNORE INTO ProfileHobbies(
                    Profiles_idUsername,
                    Hobby
                ) VALUES (
                    @idUsername,
                    @hobby
                );
            ";

            insert.Parameters.AddWithValue("@idUsername", prof.m_username);
            param = insert.Parameters.Add("@hobby", SqliteType.Integer);

            foreach (int hobby in prof.m_hobbies)
            {
                param.Value = hobby;
                insert.ExecuteNonQuery();
            }

            // Handle MusicTastes
            insert.Parameters.Clear();
            insert.CommandText = @"
                INSERT OR IGNORE INTO ProfileMusicTastes(
                    Profiles_idUsername,
                    MusicTaste
                ) VALUES (
                    @idUsername,
                    @musicTaste
                );
            ";

            insert.Parameters.AddWithValue("@idUsername", prof.m_username);
            param = insert.Parameters.Add("@musicTaste", SqliteType.Integer);

            foreach (int musicTaste in prof.m_musicTaste)
            {
                param.Value = musicTaste;
                insert.ExecuteNonQuery();
            }
        }

        public static Models.Profiles.Profil? LoadProfile(string profileUsername)
        {
            // TODO: Find some way to handle exceptions
            // SELECT * FROM Profiles WHERE idUsername == 'testuser';

            SqliteCommand select = NewCommand();
            select.CommandText = @"
                SELECT
                    idUsername, firstName, lastName, age, favouriteColor, humor,
                    isSmoker, smokingHate, hasPets, petsHate, sporty, partnerSportyWish,
                    partnerSportyNoMatters, lat, lon, password_passwordHash
                FROM
                    Profiles WHERE idUsername == @profileUsername
            ";

            select.Parameters.AddWithValue("@profileUsername", profileUsername);
            select.ExecuteNonQuery();
            SqliteDataReader reader = select.ExecuteReader();

            Models.Profiles.Profil? prof = null;

            // Should only read a single entry but this is the recommended way
            while (reader.Read()) {
                prof = new Models.Profiles.Profil(reader.GetString(0), reader.GetString(1), reader.GetString(2));
            }
            reader.Close();

            if (prof == null) return null;


            // Read Lists
            // Interests
            select.Parameters.Clear();
            select.CommandText = @"
                SELECT
                    Profiles_idUsername,
                    Interest
                FROM
                    ProfileInterests WHERE Profiles_idUsername == @profileUsername
            ";

            select.Parameters.AddWithValue("@profileUsername", profileUsername);
            select.ExecuteNonQuery();
            reader = select.ExecuteReader();

            // For each found Interest
            while (reader.Read())
                prof.AddInterest((INTEREST)reader.GetInt32(1));
            reader.Close();


            // Hobbies
            select.Parameters.Clear();
            select.CommandText = @"
                SELECT
                    Profiles_idUsername,
                    Hobby
                FROM
                    ProfileHobbies WHERE Profiles_idUsername == @profileUsername
            ";

            select.Parameters.AddWithValue("@profileUsername", profileUsername);
            select.ExecuteNonQuery();
            reader = select.ExecuteReader();

            // For each found Interest
            while (reader.Read())
                prof.AddHobby((HOBBY)reader.GetInt32(1));
            reader.Close();


            // MusicTastes
            select.Parameters.Clear();
            select.CommandText = @"
                SELECT
                    Profiles_idUsername,
                    MusicTaste
                FROM
                    ProfileMusicTastes WHERE Profiles_idUsername == @profileUsername
            ";

            select.Parameters.AddWithValue("@profileUsername", profileUsername);
            select.ExecuteNonQuery();
            reader = select.ExecuteReader();

            // For each found Interest
            while (reader.Read())
                prof.AddMusicGenre((MUSIC_GENRE)reader.GetInt32(1));
            reader.Close();

            return prof;
        }
    }
}
