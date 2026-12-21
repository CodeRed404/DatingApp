using Microsoft.Data.Sqlite;
using DatingApp.Models.Profiles;
using static DatingApp.Models.Profiles.Profile;
using DatingApp.Models.Auth;
using System.Diagnostics;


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

        /*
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
                postalCode = "xxxxx",
                city = "xxxxxx",
                street = "xxxxxx",
                houseNumber = "xxxx"
            };

            var pw1 = new Password("kakapopo");
            var p1 = new Profile("markus67", true, "Markus", "Goose", 20, addr1, pw1);
            p1.AddHobby(HOBBY.BASEBALL);
            p1.AddMusicGenre
                p1.AddInterest
            p1.AddHobby(HOBBY.PROGRAMMING);


            var addr2 = new Profile.Address
            {
                postalCode = "xxxxx",
                city = "xxxx",
                street = "xxxxxx",
                houseNumber = "xxx"
            };

            var pw2 = new Password("xxxxxx");
            var p2 = new Profile("dmarkus67", false, "Marasdfkus", "Gooadsfse", 20, addr2, pw2);
            p2.AddHobby(HOBBY.STRATEGY_GAMES);
            p2.AddHobby(HOBBY.SURFING);
            p2.AddHobby(HOBBY.YOGA);
            SaveProfile(p1);
            SaveProfile(p2);


            var ss = LoadProfile("markus67");
            var s2s = LoadProfile("dmarkus67");
        }
        */

        static Sqlite()
        {
            try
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

                var addr1 = new Profile.Address { postalCode = "50667", city = "Köln", street = "Rathausplatz", houseNumber = "2" };
                var p1 = new Profile("markus67", true, "Markus", "Goose", 20, addr1, new Password("kakapopo"));
                p1.AddHobby(HOBBY.BASEBALL);
                p1.AddHobby(HOBBY.PROGRAMMING);
                p1.AddInterest(INTEREST.COMPUTERS);
                p1.AddInterest(INTEREST.ALGORITHMS);
                p1.AddMusicGenre(MUSIC_GENRE.ROCK);
                p1.AddMusicGenre(MUSIC_GENRE.ELECTRONIC);

                var addr2 = new Profile.Address { postalCode = "80331", city = "München", street = "Marienplatz", houseNumber = "8" };
                var p2 = new Profile("dmarkus67", false, "Marlene", "Gose", 20, addr2, new Password("test1234"));
                p2.AddHobby(HOBBY.STRATEGY_GAMES);
                p2.AddHobby(HOBBY.SURFING);
                p2.AddHobby(HOBBY.YOGA);
                p2.AddInterest(INTEREST.PSYCHOLOGY);
                p2.AddInterest(INTEREST.SPIRITUALITIY);
                p2.AddMusicGenre(MUSIC_GENRE.INDIE);
                p2.AddMusicGenre(MUSIC_GENRE.FOLK);

                var addr3 = new Profile.Address { postalCode = "01067", city = "Dresden", street = "Dr.-Külz-Ring", houseNumber = "19" };
                var p3 = new Profile("lena_k92", false, "Lena", "Krüger", 33, addr3, new Password("test1234"));
                p3.AddHobby(HOBBY.READING);
                p3.AddHobby(HOBBY.BAKING);
                p3.AddHobby(HOBBY.TRAVELING);
                p3.AddInterest(INTEREST.ART);
                p3.AddInterest(INTEREST.CULTURE);
                p3.AddMusicGenre(MUSIC_GENRE.JAZZ);
                p3.AddMusicGenre(MUSIC_GENRE.SOUL);

                var addr4 = new Profile.Address { postalCode = "99084", city = "Erfurt", street = "Fischmarkt", houseNumber = "1" };
                var p4 = new Profile("maxi.huber", true, "Maximilian", "Huber", 28, addr4, new Password("test1234"));
                p4.AddHobby(HOBBY.CHESS);
                p4.AddHobby(HOBBY.PRINTING_3D);
                p4.AddInterest(INTEREST.ROBOTICS);
                p4.AddInterest(INTEREST.SCIENCE);
                p4.AddMusicGenre(MUSIC_GENRE.TECHNO);
                p4.AddMusicGenre(MUSIC_GENRE.HOUSE);

                var addr5 = new Profile.Address { postalCode = "70173", city = "Stuttgart", street = "Marktplatz", houseNumber = "1" };
                var p5 = new Profile("sophie_w", false, "Sophie", "Weber", 41, addr5, new Password("test1234"));
                p5.AddHobby(HOBBY.DRAWING);
                p5.AddHobby(HOBBY.MEDITATION);
                p5.AddInterest(INTEREST.GRAPHIC_DESIGN);
                p5.AddInterest(INTEREST.PHOTOGRAPHY);
                p5.AddMusicGenre(MUSIC_GENRE.CLASSICAL);
                p5.AddMusicGenre(MUSIC_GENRE.FOLK);

                var addr6 = new Profile.Address { postalCode = "20095", city = "Hamburg", street = "Rathausmarkt", houseNumber = "1" };
                var p6 = new Profile("tbecker77", true, "Thomas", "Becker", 48, addr6, new Password("test1234"));
                p6.AddHobby(HOBBY.FISHING);
                p6.AddHobby(HOBBY.CAMPING);
                p6.AddHobby(HOBBY.FOOTBALL);
                p6.AddInterest(INTEREST.CARS);
                p6.AddInterest(INTEREST.HISTORY);
                p6.AddMusicGenre(MUSIC_GENRE.COUNTRY);
                p6.AddMusicGenre(MUSIC_GENRE.SOUTHERN_ROCK);

                var addr7 = new Profile.Address { postalCode = "48143", city = "Münster", street = "Prinzipalmarkt", houseNumber = "10" };
                var p7 = new Profile("jule.schmitt", false, "Julia", "Schmitt", 25, addr7, new Password("test1234"));
                p7.AddHobby(HOBBY.DANCING);
                p7.AddHobby(HOBBY.RUNNING);
                p7.AddInterest(INTEREST.FASHION);
                p7.AddInterest(INTEREST.PSYCHOLOGY);
                p7.AddMusicGenre(MUSIC_GENRE.POP);
                p7.AddMusicGenre(MUSIC_GENRE.DISCO);

                var addr8 = new Profile.Address { postalCode = "28195", city = "Bremen", street = "Am Markt", houseNumber = "21" };
                var p8 = new Profile("fynn_h", true, "Fynn", "Hoffmann", 19, addr8, new Password("test1234"));
                p8.AddHobby(HOBBY.SCATEBOARDING);
                p8.AddHobby(HOBBY.BASKETBALL);
                p8.AddInterest(INTEREST.STREET_ART);
                p8.AddInterest(INTEREST.VIDEO_PRODUCTION);
                p8.AddMusicGenre(MUSIC_GENRE.HIP_HOP);
                p8.AddMusicGenre(MUSIC_GENRE.TRAP);

                var addr9 = new Profile.Address { postalCode = "60311", city = "Frankfurt am Main", street = "Römerberg", houseNumber = "27" };
                var p9 = new Profile("clara.fischer", false, "Clara", "Fischer", 36, addr9, new Password("test1234"));
                p9.AddHobby(HOBBY.CLIMBING);
                p9.AddHobby(HOBBY.PUZZLES);
                p9.AddInterest(INTEREST.ASTRONOMY);
                p9.AddInterest(INTEREST.SCIENCE);
                p9.AddMusicGenre(MUSIC_GENRE.ALTERNATIVE);
                p9.AddMusicGenre(MUSIC_GENRE.INDIE);

                var addr10 = new Profile.Address { postalCode = "04109", city = "Leipzig", street = "Martin-Luther-Ring", houseNumber = "4" };
                var p10 = new Profile("nico_wagner", true, "Nico", "Wagner", 31, addr10, new Password("test1234"));
                p10.AddHobby(HOBBY.PROGRAMMING);
                p10.AddHobby(HOBBY.BOARD_GAMES);
                p10.AddInterest(INTEREST.CYBER_SECURITY);
                p10.AddInterest(INTEREST.MATHEMATICS);
                p10.AddMusicGenre(MUSIC_GENRE.ELECTRONIC);
                p10.AddMusicGenre(MUSIC_GENRE.DARK_WAVE);

                var addr11 = new Profile.Address { postalCode = "40213", city = "Düsseldorf", street = "Marktplatz", houseNumber = "1" };
                var p11 = new Profile("alex.mueller", true, "Alexander", "Müller", 27, addr11, new Password("test1234"));
                p11.AddHobby(HOBBY.TENNIS);
                p11.AddHobby(HOBBY.JOGGING);
                p11.AddInterest(INTEREST.CARS);
                p11.AddInterest(INTEREST.IT);
                p11.AddMusicGenre(MUSIC_GENRE.POP);
                p11.AddMusicGenre(MUSIC_GENRE.FUNK);

                var addr12 = new Profile.Address { postalCode = "65183", city = "Wiesbaden", street = "Schloßplatz", houseNumber = "6" };
                var p12 = new Profile("hannah_s", false, "Hannah", "Schneider", 52, addr12, new Password("test1234"));
                p12.AddHobby(HOBBY.READING);
                p12.AddHobby(HOBBY.MEDITATION);
                p12.AddInterest(INTEREST.CULTURE);
                p12.AddInterest(INTEREST.SPIRITUALITIY);
                p12.AddMusicGenre(MUSIC_GENRE.CLASSICAL);
                p12.AddMusicGenre(MUSIC_GENRE.JAZZ);

                var addr13 = new Profile.Address { postalCode = "90403", city = "Nürnberg", street = "Hauptmarkt", houseNumber = "18" };
                var p13 = new Profile("leon_b", true, "Leon", "Bauer", 23, addr13, new Password("test1234"));
                p13.AddHobby(HOBBY.VOLLEYBALL);
                p13.AddHobby(HOBBY.SWIMMING);
                p13.AddInterest(INTEREST.MEDICINE);
                p13.AddInterest(INTEREST.ANIMALS);
                p13.AddMusicGenre(MUSIC_GENRE.ROCK);
                p13.AddMusicGenre(MUSIC_GENRE.PUNK);

                var addr14 = new Profile.Address { postalCode = "30159", city = "Hannover", street = "Trammplatz", houseNumber = "2" };
                var p14 = new Profile("mia.richter", false, "Mia", "Richter", 22, addr14, new Password("test1234"));
                p14.AddHobby(HOBBY.DRAWING);
                p14.AddHobby(HOBBY.BADMINTON);
                p14.AddInterest(INTEREST.ART);
                p14.AddInterest(INTEREST.FASHION);
                p14.AddMusicGenre(MUSIC_GENRE.POP);
                p14.AddMusicGenre(MUSIC_GENRE.INDIE);

                var addr15 = new Profile.Address { postalCode = "44135", city = "Dortmund", street = "Friedensplatz", houseNumber = "1" };
                var p15 = new Profile("paul_k", true, "Paul", "Koch", 38, addr15, new Password("test1234"));
                p15.AddHobby(HOBBY.ICE_HOCKEY);
                p15.AddHobby(HOBBY.BOWLING);
                p15.AddInterest(INTEREST.CARS);
                p15.AddInterest(INTEREST.HISTORY);
                p15.AddMusicGenre(MUSIC_GENRE.METAL);
                p15.AddMusicGenre(MUSIC_GENRE.HARD_ROCK);

                var addr16 = new Profile.Address { postalCode = "24103", city = "Kiel", street = "Fleethörn", houseNumber = "9" };
                var p16 = new Profile("emma_l", false, "Emma", "Lange", 29, addr16, new Password("test1234"));
                p16.AddHobby(HOBBY.SURFING);
                p16.AddHobby(HOBBY.TRAVELING);
                p16.AddHobby(HOBBY.CAMPING);
                p16.AddInterest(INTEREST.PHOTOGRAPHY);
                p16.AddInterest(INTEREST.ANIMALS);
                p16.AddMusicGenre(MUSIC_GENRE.FOLK);
                p16.AddMusicGenre(MUSIC_GENRE.ALTERNATIVE);

                var addr17 = new Profile.Address { postalCode = "55116", city = "Mainz", street = "Jockel-Fuchs-Platz", houseNumber = "1" };
                var p17 = new Profile("jonas.wolf", true, "Jonas", "Wolf", 45, addr17, new Password("test1234"));
                p17.AddHobby(HOBBY.MODEL_BUILDING);
                p17.AddHobby(HOBBY.WRESTLING);
                p17.AddInterest(INTEREST.ROBOTICS);
                p17.AddInterest(INTEREST.IT);
                p17.AddMusicGenre(MUSIC_GENRE.DEATH_METAL);
                p17.AddMusicGenre(MUSIC_GENRE.SPEED_METAL);

                var addr18 = new Profile.Address { postalCode = "93047", city = "Regensburg", street = "Rathausplatz", houseNumber = "1" };
                var p18 = new Profile("lisa_n", false, "Lisa", "Neumann", 31, addr18, new Password("test1234"));
                p18.AddHobby(HOBBY.YOGA);
                p18.AddHobby(HOBBY.FLYING);
                p18.AddInterest(INTEREST.SPIRITUALITIY);
                p18.AddInterest(INTEREST.PSYCHOLOGY);
                p18.AddMusicGenre(MUSIC_GENRE.PSYCHEDELIC);
                p18.AddMusicGenre(MUSIC_GENRE.NEW_WAVE);

                var addr19 = new Profile.Address { postalCode = "10178", city = "Berlin", street = "Rathausstraße", houseNumber = "15" };
                var p19 = new Profile("felix_z", true, "Felix", "Zimmermann", 26, addr19, new Password("test1234"));
                p19.AddHobby(HOBBY.PROGRAMMING);
                p19.AddHobby(HOBBY.CLIMBING);
                p19.AddHobby(HOBBY.CHESS);
                p19.AddInterest(INTEREST.CYBER_SECURITY);
                p19.AddInterest(INTEREST.ALGORITHMS);
                p19.AddMusicGenre(MUSIC_GENRE.TECHNO);
                p19.AddMusicGenre(MUSIC_GENRE.NOISE);

                var addr20 = new Profile.Address { postalCode = "79098", city = "Freiburg", street = "Rathausplatz", houseNumber = "2" };
                var p20 = new Profile("anna.vogel", false, "Anna", "Vogel", 57, addr20, new Password("test1234"));
                p20.AddHobby(HOBBY.READING);
                p20.AddHobby(HOBBY.BAKING);
                p20.AddInterest(INTEREST.CULTURE);
                p20.AddInterest(INTEREST.HISTORY);
                p20.AddMusicGenre(MUSIC_GENRE.CLASSICAL);
                p20.AddMusicGenre(MUSIC_GENRE.FOLK);

                p1.m_lat = 50.9387; p1.m_lon = 6.9603;
                p2.m_lat = 48.1374; p2.m_lon = 11.5755;
                p3.m_lat = 51.0494; p3.m_lon = 13.7381;
                p4.m_lat = 50.9786; p4.m_lon = 11.0289;
                p5.m_lat = 48.7758; p5.m_lon = 9.1786;
                p6.m_lat = 53.5503; p6.m_lon = 9.9920;
                p7.m_lat = 51.9625; p7.m_lon = 7.6261;
                p8.m_lat = 53.0758; p8.m_lon = 8.8072;
                p9.m_lat = 50.1106; p9.m_lon = 8.6821;
                p10.m_lat = 51.3333; p10.m_lon = 12.3715;
                p11.m_lat = 51.2255; p11.m_lon = 6.7726;
                p12.m_lat = 50.0827; p12.m_lon = 8.2413;
                p13.m_lat = 49.4543; p13.m_lon = 11.0775;
                p14.m_lat = 52.3687; p14.m_lon = 9.7380;
                p15.m_lat = 51.5139; p15.m_lon = 7.4659;
                p16.m_lat = 54.3213; p16.m_lon = 10.1349;
                p17.m_lat = 50.0016; p17.m_lon = 8.2812;
                p18.m_lat = 49.0195; p18.m_lon = 12.0966;
                p19.m_lat = 52.5186; p19.m_lon = 13.4083;
                p20.m_lat = 47.9961; p20.m_lon = 7.8494;

                SaveProfile(p1); SaveProfile(p2); SaveProfile(p3); SaveProfile(p4); SaveProfile(p5);
                SaveProfile(p6); SaveProfile(p7); SaveProfile(p8); SaveProfile(p9); SaveProfile(p10);
                SaveProfile(p11); SaveProfile(p12); SaveProfile(p13); SaveProfile(p14); SaveProfile(p15);
                SaveProfile(p16); SaveProfile(p17); SaveProfile(p18); SaveProfile(p19); SaveProfile(p20);
            }
            catch (Exception e)
            {
                Debug.WriteLine("ERROR with the Database: " + e.Message);
            }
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
            try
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
            catch (Exception e)
            {
                Debug.WriteLine("ERROR with the Database: " + e.Message);
            }
        }

        public static void temp()
        {
            LoadProfilesAll();
        }

        public static void SaveProfile(Profile prof)
        {
            try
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

                if (addrId == -1)
                {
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

                foreach (int interest in prof.m_interests)
                {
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
            catch (Exception e)
            {
                Debug.WriteLine("ERROR with the Database: " + e.Message);
            }
        }

        public static Profile? LoadProfile(string profileUsername)
        {
            try
            {
                // TODO: Find some way to handle exceptions

                SqliteCommand select = NewCommand();
                SqliteDataReader reader;


                // ------------------------------------------
                // Read Lists
                List<INTEREST> profInterests = new();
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
                        new(reader.GetString(18), true)
                    );

                    prof.m_lat = reader.GetDouble(19);
                    prof.m_lon = reader.GetDouble(20);
                }
                reader.Close();

                if (prof == null) return null;

                return prof;
            }
            catch (Exception e)
            {
                Debug.WriteLine("ERROR with the Database: " + e.Message);
                return null;
            }
        }


        public static void DeleteProfile(string profileUsername)
        {
            try
            {
                SqliteCommand select = NewCommand();
                select.CommandText = @"
                DELETE FROM Profiles
                WHERE idUsername == @profileUsername
            ";

                select.Parameters.AddWithValue("@profileUsername", profileUsername);
                select.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Debug.WriteLine("ERROR with the Database: " + e.Message);
            }
        }


        public static List<Profile> LoadProfilesAll()
        {
            try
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
            catch (Exception e)
            {
                Debug.WriteLine("ERROR with the Database: " + e.Message);
                return new List<Profile>();
            }
        }

        public static List<Profile> LoadProfilesAllGender(bool male)
        {
            try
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
            catch (Exception e)
            {
                Debug.WriteLine("ERROR with the Database: " + e.Message);
                return new List<Profile>();
            }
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
