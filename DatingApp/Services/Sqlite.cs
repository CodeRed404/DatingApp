using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml.Controls;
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

            /*
            var p1 = new Models.Profiles.Profil("leck", "eier", "idiot");
            p1.AddMusicGenre(Models.Profiles.Profil.MUSIC_GENRE.TECHNO);
            p1.AddMusicGenre(Models.Profiles.Profil.MUSIC_GENRE.ELECTRONIC);
            p1.AddMusicGenre(Models.Profiles.Profil.MUSIC_GENRE.HOUSE);

            p1.AddHobby(Models.Profiles.Profil.HOBBY.PROGRAMMING);
            p1.AddHobby(Models.Profiles.Profil.HOBBY.STRATEGY_GAMES);

            p1.AddInterest(Models.Profiles.Profil.INTEREST.COMPUTERS);
            p1.AddInterest(Models.Profiles.Profil.INTEREST.CYBER_SECURITY);


            SaveProfile(p1);
            SaveProfile(new Models.Profiles.Profil("dein", "vater", "lol"));*/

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
            // 1:n relationship for ProfileAddress
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS ProfileAddress (
                    idProfileAddress INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
                    postalCode VARCHAR(45) NOT NULL,
                    city VARCHAR(45) NOT NULL,
                    street VARCHAR(45) NOT NULL,
                    houseNumber VARCHAR(45) NOT NULL,

                    UNIQUE(postalCode, city, street, houseNumber)
                );
            ";
            cmd.ExecuteNonQuery();

            // Main Profiles table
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
                    ProfileAddress_idProfileAddress INT NOT NULL,
                    password_passwordHash VARCHAR(48) NOT NULL,

                    FOREIGN KEY (ProfileAddress_idProfileAddress)
                        REFERENCES ProfileAddress(idProfileAddress)
                        ON DELETE RESTRICT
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

        /*
                        CREATE TABLE IF NOT EXISTS ProfileAddress (
                    idProfileAddress INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
                    postalCode VARCHAR(45) NOT NULL,
                    city VARCHAR(45) NOT NULL,
                    street VARCHAR(45) NOT NULL,
                    houseNumber VARCHAR(45) NOT NULL,

                    UNIQUE(postalCode, city, street, houseNumber)

        */

        public static void SaveProfile(Models.Profiles.Profil prof)
        {
            // TODO: Find some way to handle exceptions
            SqliteCommand insert = NewCommand();

            SqliteDataReader reader;
            SqliteCommand select = NewCommand();

            // First, insert Address ... check if it already exists!
            select.CommandText = @"
                SELECT idProfileAddress FROM ProfileAddress
                    WHERE postalCode == @postalCode AND city == @city
                    AND street == @street AND houseNumber == @houseNumber;
            ";

            select.Parameters.AddWithValue("@postalCode", prof.m_address.postalCode);
            select.Parameters.AddWithValue("@city", prof.m_address.city);
            select.Parameters.AddWithValue("@street", prof.m_address.street);
            select.Parameters.AddWithValue("@houseNumber", prof.m_address.houseNumber);

            select.ExecuteNonQuery();
            reader = select.ExecuteReader();

            // Try to get id from existing Address
            int addrId = -1;
            while (reader.Read())
                addrId = reader.GetInt32(0);
            
            if (addrId == -1) {
                // Address does not exist in database and needs to be created
                
            }
            else {
                // Address already exists in database
            }


            /*
             
            reader = select.ExecuteReader();

            // For each found Interest
            while (reader.Read())
                profInterests.Add((INTEREST)reader.GetInt32(1));
            reader.Close();

            */



            insert.CommandText = @"
                INSERT OR REPLACE INTO ProfileAddress(
                    postalCode, city, street, houseNumber
                ) VALUES (
                    @postalCode, @city, @street, @houseNumber
                );
            ";

            insert.Parameters.AddWithValue("@postalCode", prof.m_address.postalCode);
            insert.Parameters.AddWithValue("@city", prof.m_address.city);
            insert.Parameters.AddWithValue("@street", prof.m_address.street);
            insert.Parameters.AddWithValue("@houseNumber", prof.m_address.houseNumber);
            insert.ExecuteNonQuery();








            // Then, insert base Profile
            insert.Parameters.Clear();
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
            insert.Parameters.AddWithValue("@lat", prof.m_lat);
            insert.Parameters.AddWithValue("@lon", prof.m_lon);
            insert.Parameters.AddWithValue("@password_passwordHash", prof.m_password.passwordHash);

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
            SqliteDataReader reader;


            // ------------------------------------------
            // Read Lists
            List <INTEREST> profInterests = new();
            List<HOBBY> profHobbies = new();
            List<MUSIC_GENRE> profMusicTastes = new();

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
                profInterests.Add((INTEREST)reader.GetInt32(1));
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

            // For each found Hobby
            while (reader.Read())
                profHobbies.Add((HOBBY)reader.GetInt32(1));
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

            // For each found MusicTaste
            while (reader.Read())
                profMusicTastes.Add((MUSIC_GENRE)reader.GetInt32(1));
            reader.Close();

            // ~Read Lists~
            // ------------------------------------------


            // Read & create Profile
            select.Parameters.Clear();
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
            reader = select.ExecuteReader();




            // TODO:
            Models.Profiles.Profil.Address profAddress = new();





            Models.Profiles.Profil? prof = null;

            // Should only read a single entry but this is the recommended way
            while (reader.Read())
            {
                prof = new Models.Profiles.Profil(
                    reader.GetString(0), reader.GetString(1), reader.GetString(2), (uint)reader.GetInt32(3),
                    (COLOR)reader.GetInt32(4), profInterests, profHobbies, profMusicTastes,
                    reader.GetFloat(5), reader.GetBoolean(6), reader.GetFloat(7), reader.GetBoolean(8), reader.GetFloat(9),
                    reader.GetFloat(10), reader.GetFloat(11), reader.GetBoolean(12), profAddress,
                    new Models.Auth.Password(reader.GetString(15), true)
                );
            }
            reader.Close();

            if (prof == null) return null;

            return prof;
        }
    }
}
