using Microsoft.Data.Sqlite;
using DatingApp.Models.Profiles;
using static DatingApp.Models.Profiles.Profile;
using DatingApp.Models.Auth;


namespace DatingApp.Services
{
    static internal class Sqlite
    {
        private static string m_appDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private static string m_dbPath = appDir("main.db");

        private static SqliteConnection m_dbConnection;

        internal enum DATA
        {
            USERNAME,
            FIRST_NAME,
            LAST_NAME,
            POSTAL_CODE,
            CITY,
            STREET,
            PASSWORD_HASH,
            HOUSE_NUMBER,
        }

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

            var addr1 = new Profile.Address
            {
                postalCode = "51467",
                city = "Bergisch Gladbach",
                street = "Odenthaler Straße",
                houseNumber = "175"
            };

            var pw1 = new Password("kakapopo");
            var p1 = new Profile("markus67", true, "Markus", "Goose", 20, addr1, pw1);
            p1.AddHobby(HOBBY.BASEBALL);
            p1.AddHobby(HOBBY.PROGRAMMING);


            var addr2 = new Profile.Address
            {
                postalCode = "51469",
                city = "Bergisch Gladbach",
                street = "Bensberger Straße",
                houseNumber = "140"
            };

            var pw2 = new Password("kakapodpo");
            var p2 = new Profile("dmarkus67", false, "Marasdfkus", "Gooadsfse", 20, addr2, pw2);
            p2.AddHobby(HOBBY.STRATEGY_GAMES);
            p2.AddHobby(HOBBY.SURFING);
            p2.AddHobby(HOBBY.YOGA);
            SaveProfile(p1);
            SaveProfile(p2);


            var ss = LoadProfile("markus67");
            var s2s = LoadProfile("dmarkus67");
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
            // !!!!!!!!!!!!!!!!!!!!!!! NOCH AENDERN, ALSO DIE VALUE GROESSEN (SHEIKHO HAT EXTRA FUNKTION DAFUER GEMACHT UND ENUM) !!!!!!!!!!!!!!!!!!!!!!!!!!!

            SqliteCommand cmd = NewCommand();

            /*
             Create tables used to store Profiles
             ------------------------------------
            */
            // 1:n relationship for ProfileAddress
            cmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS ProfileAddress (
                    idProfileAddress INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
                    postalCode VARCHAR({GetDataMaxLenght(DATA.POSTAL_CODE)}) NOT NULL,
                    city VARCHAR({GetDataMaxLenght(DATA.CITY)}) NOT NULL,
                    street VARCHAR({GetDataMaxLenght(DATA.STREET)}) NOT NULL,
                    houseNumber VARCHAR({GetDataMaxLenght(DATA.HOUSE_NUMBER)}) NOT NULL,

                    UNIQUE(postalCode, city, street, houseNumber)
                );
            ";
            cmd.ExecuteNonQuery();

            // Main Profiles table
            cmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS Profiles (
                    idUsername VARCHAR({GetDataMaxLenght(DATA.USERNAME)}) PRIMARY KEY NOT NULL,
                    male BOOLEAN,
                    firstName VARCHAR({GetDataMaxLenght(DATA.FIRST_NAME)}),
                    lastName VARCHAR({GetDataMaxLenght(DATA.LAST_NAME)}),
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
                    ProfileAddress_idProfileAddress INT NOT NULL,
                    password_passwordHash VARCHAR({GetDataMaxLenght(DATA.PASSWORD_HASH)}) NOT NULL,
                    lat DOUBLE,
                    lon DOUBLE,

                    FOREIGN KEY (ProfileAddress_idProfileAddress)
                        REFERENCES ProfileAddress(idProfileAddress)
                        ON DELETE RESTRICT
                );
            ";
            cmd.ExecuteNonQuery();


            // m:n relation list tables
            // Delete relation if Profile gets deleted
            cmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS ProfileInterests (
                    Profiles_idUsername VARCHAR({GetDataMaxLenght(DATA.USERNAME)}) NOT NULL,
                    Interest INT NOT NULL,

                    PRIMARY KEY (Profiles_idUsername, Interest),
                    FOREIGN KEY (Profiles_idUsername) REFERENCES Profiles(idUsername)
                        ON DELETE CASCADE
                        ON UPDATE CASCADE
                );
            ";
            cmd.ExecuteNonQuery();

            // Delete relation if Profile gets deleted
            cmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS ProfileHobbies (
                    Profiles_idUsername VARCHAR({GetDataMaxLenght(DATA.USERNAME)}) NOT NULL,
                    Hobby INT NOT NULL,

                    PRIMARY KEY (Profiles_idUsername, Hobby),
                    FOREIGN KEY (Profiles_idUsername) REFERENCES Profiles(idUsername)
                        ON DELETE CASCADE
                        ON UPDATE CASCADE
                );
            ";
            cmd.ExecuteNonQuery();

            // Delete relation if Profile gets deleted
            cmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS ProfileMusicTastes (
                    Profiles_idUsername VARCHAR({GetDataMaxLenght(DATA.USERNAME)}) NOT NULL,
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
            LoadProfilesAll();
        }

        public static void SaveProfile(Profile prof)
        {
            // TODO: Find some way to handle exceptions
            SqliteCommand insert = NewCommand();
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

            // Try to get id from existing Address
            long addrId = -1;
            object? res = select.ExecuteScalar();

            if (res is long id)
                addrId = id;
            
            if (addrId == -1) {
                // Address does not exist in database and needs to be created
                insert.CommandText = @"
                    INSERT OR REPLACE INTO ProfileAddress(
                        postalCode, city, street, houseNumber
                    ) VALUES (
                        @postalCode, @city, @street, @houseNumber
                    ) RETURNING idProfileAddress;
                ";

                insert.Parameters.AddWithValue("@postalCode", prof.m_address.postalCode);
                insert.Parameters.AddWithValue("@city", prof.m_address.city);
                insert.Parameters.AddWithValue("@street", prof.m_address.street);
                insert.Parameters.AddWithValue("@houseNumber", prof.m_address.houseNumber);
                addrId = (long)insert.ExecuteScalar()!;
            }
            // Address should really exist now!!!


            // Then, insert base Profile
            insert.Parameters.Clear();
            insert.CommandText = @"
                INSERT OR REPLACE INTO Profiles(
                    idUsername, male, firstName, lastName, age, favouriteColor, humor,
                    isSmoker, smokingHate, hasPets, petsHate, sporty, partnerSportyWish,
                    partnerSportyNoMatters, ProfileAddress_idProfileAddress,
                    password_passwordHash, lat, lon
                ) VALUES (
                    @idUsername,@male, @firstName, @lastName, @age, @favouriteColor, @humor,
                    @isSmoker, @smokingHate, @hasPets, @petsHate, @sporty, @partnerSportyWish,
                    @partnerSportyNoMatters, @ProfileAddress_idProfileAddress,
                    @password_passwordHash, @lat, @lon
                );
            ";

            insert.Parameters.AddWithValue("@idUsername", prof.m_username);
            insert.Parameters.AddWithValue("@male", prof.m_male);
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
            insert.Parameters.AddWithValue("@ProfileAddress_idProfileAddress", addrId);
            insert.Parameters.AddWithValue("@password_passwordHash", prof.m_password.m_password_salt_hash);

            insert.Parameters.AddWithValue("@lat", prof.m_lat);
            insert.Parameters.AddWithValue("@lon", prof.m_lon);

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

        public static Profile? LoadProfile(string profileUsername)
        {
            // TODO: Find some way to handle exceptions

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


            // Read & create Profile
            select.Parameters.Clear();
            select.CommandText = @"
                SELECT
                    idUsername, male, firstName, lastName, age, favouriteColor, humor,
                    isSmoker, smokingHate, hasPets, petsHate, sporty, partnerSportyWish,
                    partnerSportyNoMatters, a.postalCode, a.city,
                    a.street, a.houseNumber, password_passwordHash, lat, lon
                FROM
                    Profiles
                JOIN
                    ProfileAddress as a
                        ON ProfileAddress_idProfileAddress = a.idProfileAddress
                WHERE idUsername == @profileUsername;
            ";

            select.Parameters.AddWithValue("@profileUsername", profileUsername);
            select.ExecuteNonQuery();
            reader = select.ExecuteReader();


            Profile? prof = null;

            // Should only read a single entry but this is the recommended way
            while (reader.Read())
            {
                Address profAddress = new()
                {
                    postalCode = reader.GetString(14),
                    city = reader.GetString(15),
                    street = reader.GetString(16),
                    houseNumber = reader.GetString(17)
                };

                prof = new Profile(
                    reader.GetString(0), reader.GetBoolean(1), reader.GetString(2), reader.GetString(3), (uint)reader.GetInt32(4),
                    (COLOR)reader.GetInt32(5), profInterests, profHobbies, profMusicTastes,
                    reader.GetFloat(6), reader.GetBoolean(7), reader.GetFloat(8), reader.GetBoolean(9), reader.GetFloat(10),
                    reader.GetFloat(11), reader.GetFloat(12), reader.GetBoolean(13), profAddress,
                    new (reader.GetString(18), true)
                );

                prof.m_lat = reader.GetDouble(19);
                prof.m_lon = reader.GetDouble(20);
            }
            reader.Close();

            if (prof == null) return null;

            return prof;
        }


        public static void DeleteProfile(string profileUsername)
        {
            SqliteCommand select = NewCommand();
            select.CommandText = @"
                DELETE FROM Profiles
                WHERE idUsername == @profileUsername
            ";

            select.Parameters.AddWithValue("@profileUsername", profileUsername);
            select.ExecuteNonQuery();
        }


        public static List<Profile> LoadProfilesAll()
        {
            SqliteCommand select = NewCommand();
            SqliteDataReader reader;

            List<Profile> profiles = new();

            select.CommandText = @"
                SELECT
                    idUsername
                FROM
                    Profiles;
            ";

            select.ExecuteNonQuery();
            reader = select.ExecuteReader();

            Profile prof;
            // For every profile in db
            while (reader.Read())
            {
                prof = LoadProfile(reader.GetString(0));
                if (prof != null)
                    profiles.Add(prof);
            }


            return profiles;
        }

        public static List<Profile> LoadProfilesAllGender(bool male)
        {
            SqliteCommand select = NewCommand();
            SqliteDataReader reader;

            List<Profile> profiles = new();

            select.CommandText = @"
                SELECT
                    idUsername
                FROM
                    Profiles
                WHERE
                    male = @male;
            ";

            select.Parameters.AddWithValue("@male", male);

            select.ExecuteNonQuery();
            reader = select.ExecuteReader();

            Profile prof;
            // For every profile in db
            while (reader.Read())
            {
                prof = LoadProfile(reader.GetString(0));
                if (prof != null)
                    profiles.Add(prof);
            }


            return profiles;
        }

        public static int GetDataMaxLenght(DATA dataType)
        {
            switch (dataType)
            {
                case DATA.USERNAME:
                    return 45;
                case DATA.FIRST_NAME:
                    return 25;
                case DATA.LAST_NAME:
                    return 25;
                case DATA.POSTAL_CODE:
                    return 45;
                case DATA.CITY:
                    return 45;
                case DATA.STREET:
                    return 45;
                case DATA.HOUSE_NUMBER:
                    return 45;
                case DATA.PASSWORD_HASH:
                    return 48;
                default:
                    return -1;
            }
        }
    }
}
