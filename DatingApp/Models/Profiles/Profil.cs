using DatingApp.Models.Auth;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;


namespace DatingApp.Models.Profiles
{
    internal class Profil
    {
        #region ENUMS
        internal enum INTEREST
        {
            ART,
            HISTORY,
            MATHEMATICS,
            COMPUTERS,
            IT,
            ROBOTICS,
            STREET_ART,
            VIDEO_PRODUCTION,
            ASTRONOMY,
            MEDICINE,
            PHOTOGRAPHY,
            PSYCHOLOGY,
            SPIRITUALITIY,
            SCIENCE,
            ANIMALS,
            FASHION,
            GRAPHIC_DESIGN,
            ALGORITHMS,
            CYBER_SECURITY,
            CARS,
            CULTURE,
            COUNT
        }

        internal enum HOBBY
        {
            CHESS,
            MEDITATION,
            BOARD_GAMES,
            STRATEGY_GAMES,
            RUNNING,
            SWIMMING,
            SURFING,
            YOGA,
            DANCING,
            DRAWING,
            FLYING,
            JOGGING,
            READING,
            SCATEBOARDING,
            TRAVELING,
            TENNIS,
            WRESTLING,
            VOLLEYBALL,
            ICE_HOCKEY,
            FOOTBALL,
            BOWLING,
            BASKETBALL,
            BASEBALL,
            BADMINTON,
            FISHING,
            CLIMBING,
            CAMPING,
            PROGRAMMING,
            BAKING,
            PUZZLES,
            MODEL_BUILDING,
            PRINTING_3D,
            COUNT
        }

        internal enum MUSIC_GENRE
        {
            POP,
            HIP_HOP,
            ROCK,
            ELECTRONIC,
            COUNTRY,
            INDIE,
            METAL,
            JAZZ,
            FUNK,
            SOUL,
            CLASSICAL,
            FOLK,
            PUNK,
            ALTERNATIVE,
            HOUSE,
            TECHNO,
            DISCO,
            PSYCHEDELIC,
            TRAP,
            HARD_ROCK,
            NEW_WAVE,
            DEATH_METAL,
            SPEED_METAL,
            DARK_WAVE,
            NOISE,
            SOUTHERN_ROCK,
            COUNT
        }
        #endregion

        internal string m_username { get; private set; } = string.Empty;
        internal string m_firstname { get; private set; } = string.Empty;
        internal string m_lastname { get; private set; } = string.Empty;
        internal uint m_age { get; private set; } = 0;
        internal string m_favoriteColor { get; private set; } = string.Empty;
        internal List<INTEREST> m_interests { get; private set; } = new();
        internal List<HOBBY> m_hobbies { get; private set; } = new();
        internal List<MUSIC_GENRE> m_musicTaste { get; private set; } = new();
        internal float m_humor
        {
            get;
            private set
            {
                m_humor = setBetween(value);
            }
        } = 0.0f;
        internal bool m_isSmoker { get; private set; } = false;
        internal float m_smokingHate
        {
            get;
            private set
            {
                m_smokingHate = setBetween(value);
            }
        } = 0.0f;
        internal bool m_hasPets { get; private set; } = false;
        internal float m_petsHate
        {
            get;
            private set
            {
                m_petsHate = setBetween(value);
            }
        } = 0.0f;
        internal float m_sporty
        {
            get;
            private set
            {
                m_sporty = setBetween(value);
            }
        } = 0.0f;
        internal float m_partner_sporty_wish
        {
            get;
            private set
            {
                m_partner_sporty_wish = setBetween(value);
            }
        } = 0.0f;
        internal bool m_partner_sporty_not_matters { get; private set; } = false;
        internal double lat = 0;
        internal double lon = 0;

        private bool m_isRegistred = false;
        private string m_email = string.Empty;
        private Password m_password;

        private PublicProfil m_publicProfil;

        #region MATCH_CRITERIA
        // "Wert" der einzelnen Match Kriterien
        const float MATCH_CRITERIA_AGE = 0.25f;
        const float MATCH_CRITERIA_SMOKING = 0.25f;
        const float MATCH_CRITERIA_PLACE_OF_RESIDENCE_DISTANCE = 0.16f;
        const float MATCH_CRITERIA_HUMOR = 0.12f;
        const float MATCH_CRITERIA_INTERESTS = 0.06f;
        const float MATCH_CRITERIA_PETS = 0.06f;
        const float MATCH_CRITERIA_SPORT = 0.05f;
        const float MATCH_CRITERIA_MUSIC_TASTE = 0.03f;
        const float MATCH_CRITERIA_HOBBIES = 0.02f;
        #endregion

        #region CONSTRUCTORS
        // AM BESTEN NEU MACHEN
        internal Profil(string username, string firstname, string lastname, string favoriteColor, List<HOBBY> hobbies) // Noch public params adden und eventuell bool dass alle einfach public sind
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            m_username = username;
            m_firstname = firstname;
            m_lastname = lastname;
            m_favoriteColor = favoriteColor;
            m_hobbies = hobbies;

            if (m_isSmoker)
                m_smokingHate = 0.0f;

            m_publicProfil = null; // Noch public instanz erstellen mit public params
        }

        internal Profil(string username, string firstname, string lastname) : this(username, firstname, lastname, string.Empty, new()) { }
        #endregion

        #region FUNCTIONS
        internal void AddHobby(HOBBY hobby)
        {
            if (m_hobbies.Contains(hobby))
                return;

            m_hobbies.Add(hobby);
        }

        internal void AddInterest(INTEREST interest)
        {
            if (m_interests.Contains(interest))
                return;

            m_interests.Add(interest);
        }

        internal void AddMusicGenre(MUSIC_GENRE musicGenre)
        {
            if (m_musicTaste.Contains(musicGenre))
                return;

            m_musicTaste.Add(musicGenre);
        }

        internal async void SetAddress(string address)
        {
            try
            {
                using HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("Agent (mail@mail.de)");

                string url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=jsonv2&limit=1";
                JsonNode address_jsonNode = JsonNode.Parse(await client.GetStringAsync(url))[0];

                lat = double.Parse(address_jsonNode["lat"].ToString());
                lon = double.Parse(address_jsonNode["lon"].ToString());
            }
            catch (Exception e)
            {
                // ERROR ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                throw;
            }
        }
        #endregion

        #region STATIC
        #region MATCH_SYSTEM
        internal static float Match(Profil p1, Profil p2)
        {
            float match_percentage = 0.0f;

            // Age
            match_percentage += MATCH_CRITERIA_AGE * GetPartnerAgeMatch(p1.m_age, p2.m_age);

            // Smoking
            match_percentage += MATCH_CRITERIA_SMOKING * GetPartnerSmokingMatch(p1.m_isSmoker, p1.m_smokingHate, p2.m_isSmoker, p2.m_smokingHate);

            // Place of residence distance
            match_percentage += MATCH_CRITERIA_PLACE_OF_RESIDENCE_DISTANCE * GetPartnerAdressMatch(p1.lat, p2.lon, p2.lat, p2.lon);

            // Humor
            match_percentage += MATCH_CRITERIA_HUMOR * GetPartnerHumorMatch(p1.m_humor, p2.m_humor);

            // Interests
            match_percentage += MATCH_CRITERIA_INTERESTS * GetPartnerInterestsMatch(p1.m_interests, p2.m_interests);

            // Pets
            match_percentage += MATCH_CRITERIA_PETS * GetPartnerPetsMatch(p1.m_hasPets, p1.m_petsHate, p2.m_hasPets, p2.m_petsHate);

            // Sport
            match_percentage += MATCH_CRITERIA_SPORT * GetPartnerSportsMatch(p1.m_sporty, p1.m_partner_sporty_wish, p1.m_partner_sporty_not_matters, p2.m_sporty, p2.m_partner_sporty_wish, p2.m_partner_sporty_not_matters);

            // Music taste
            match_percentage += MATCH_CRITERIA_MUSIC_TASTE * GetPartnerMusicTasteMatch(p1.m_musicTaste, p2.m_musicTaste);

            // Hobbies
            match_percentage += MATCH_CRITERIA_HOBBIES * GetPartnerHobbiesMatch(p1.m_hobbies, p2.m_hobbies);

            return setBetween(match_percentage);
        }

        // AGE ------------------------------------------------------------------------------------------------------------------

        private static uint MinPartnerAge(uint age) { return (uint)(age / 2) + 7; }
        private static uint MaxPartnerAge(uint age) { return (age - 7) * 2; }
        private static float GetPartnerAgeMatch(uint p1_age, uint p2_age)
        {
            // Ja, wenn ein Junge 18 ist, darf er (nach der Formel (in MinPartnerAge()) eine 16 jaehrige daten oder mit ihr schreiben,
            // obwohl die App ab 18 ist, aber das ist gewollt (fragen Sie mich einfach wenn Sie wollen (schwierig es hier zu erklären)
            // oder Sie erkennen in dem folgendem Code wieso es gewollt ist ( beim Alter))

            float ageMatch = 0.0f; // percent

            uint ageDifference = p1_age > p2_age ? p1_age - p2_age : p2_age - p1_age;

            if (p2_age < MinPartnerAge(p1_age) || p2_age > MaxPartnerAge(p1_age))
                return 0.0f;
            else if (p2_age > p1_age - 2 && p2_age < p1_age + 2 || ageDifference <= 3)
                return 1.0f;

            bool partner_1_is_older = p1_age > p2_age;
            uint minPartnerAgeOfOldest, maxPartnerAgeOfOldest;

            if (partner_1_is_older)
            {
                minPartnerAgeOfOldest = MinPartnerAge(p1_age);
                maxPartnerAgeOfOldest = MaxPartnerAge(p1_age);
            }
            else
            {
                minPartnerAgeOfOldest = MinPartnerAge(p2_age);
                maxPartnerAgeOfOldest = MaxPartnerAge(p2_age);
            }

            ageMatch = 1.0f - (ageDifference / ((minPartnerAgeOfOldest + maxPartnerAgeOfOldest) / 2.0f / 2.0f));

            return setBetween(ageMatch);
        }

        // SMOKING --------------------------------------------------------------------------------------------------------------
        private static float GetPartnerSmokingMatch(bool p1_isSmoking, float p1_smokingHate, bool p2_isSmoking, float p2_smokingHate)
        {
            float smokingMatch = 0.0f; // percent

            if (p1_isSmoking == p2_isSmoking || p1_smokingHate == 0.0f || p2_smokingHate == 0.0f)
                return 1.0f;
            else if ((p1_isSmoking || p2_isSmoking) && (p1_smokingHate == 1.0f || p2_smokingHate == 1.0f))
                return 0.0f;

            smokingMatch = 1.0f - (p1_isSmoking ? p2_smokingHate : p1_smokingHate);

            smokingMatch = setBetween(smokingMatch);

            return smokingMatch;
        }

        // PLACE OF RESIDENCE DISTANCE ------------------------------------------------------------------------------------------
        private static double Km(double p1_lat, double p1_lon, double p2_lat, double p2_lon)
        {
            double km = 0;

            const double r = 6378;
            double dLat = (p2_lat - p1_lat) * Math.PI / 180;
            double dLon = (p2_lon - p1_lon) * Math.PI / 180;
            double a =  Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                        Math.Cos(p1_lat * Math.PI / 180) * Math.Cos(p2_lat * Math.PI / 180) *
                        Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            km = r * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return km;
        }
        private static float GetPartnerAdressMatch(double p1_lat, double p1_lon, double p2_lat, double p2_lon)
        {
            float adressMatch = 0.0f;

            double distance = Km(p1_lat, p1_lon, p2_lat, p2_lon);

            if (distance < 5)
            {
                return 1.0f;
            } else if (distance > 105)
            {
                return 0.0f;
            }

            distance -= 5;

            adressMatch = 1.0f - (float)(distance / 100);

            return setBetween(adressMatch);
        }

        // HUMOR ----------------------------------------------------------------------------------------------------------------
        private static float GetPartnerHumorMatch(float p1_humor, float p2_humor)
        {
            float humorMatch = 0.0f;

            float humorMin, humorMax;

            if (p1_humor > p2_humor)
            {
                humorMin = p2_humor;
                humorMax = p1_humor;
            }
            else
            {
                humorMin = p1_humor;
                humorMax = p2_humor;
            }

            humorMatch = 1.0f - (humorMax - humorMin);

            return setBetween(humorMatch);
        }

        // INTERESTS ------------------------------------------------------------------------------------------------------------
        private static float GetPartnerInterestsMatch(List<INTEREST> p1_interests, List<INTEREST> p2_interests)
        {
            float interestsMatch = 0.0f;

            uint sameInterestsCounter = 0;

            List<INTEREST> checkedInterests = new();

            foreach (INTEREST i in p1_interests)
            {
                if (checkedInterests.Contains(i))
                    continue;

                if (p2_interests.Contains(i))
                    sameInterestsCounter++;

                checkedInterests.Add(i);
            }

            // person_x_interest_count
            uint p1_i_count = (uint)p1_interests.Count();
            uint p2_i_count = (uint)p2_interests.Count();

            uint smallestInterestsCount = (p1_i_count <= p2_i_count ? p1_i_count : p2_i_count);

            interestsMatch = (float)sameInterestsCounter / (float)smallestInterestsCount;

            return setBetween(interestsMatch);
        }

        // PETS -----------------------------------------------------------------------------------------------------------------
        private static float GetPartnerPetsMatch(bool p1_hasPets, float p1_petsHate, bool p2_hasPets, float p2_petsHate)
        {
            float petsMatch = 0.0f;

            if (p1_hasPets == p2_hasPets || (p1_petsHate == 0.0f || p2_petsHate == 0.0f))
                return 1.0f;
            else if ((p1_hasPets || p2_hasPets) && (p1_petsHate == 1.0f || p1_petsHate == 1.0f))
                return 0.0f;

            petsMatch = 1.0f - (p1_hasPets ? p2_petsHate : p1_petsHate);

            return setBetween(petsMatch);
        }

        // SPORT ----------------------------------------------------------------------------------------------------------------
        private static float GetPartnerSportsMatch(float p1_sporty, float p1_partner_sporty_wish, bool p1_partner_sporty_not_matters, float p2_sporty, float p2_partner_sporty_wish, bool p2_partner_sporty_not_matters)
        {
            float sportsMatch = 0.0f;

            if (p1_partner_sporty_not_matters && p2_partner_sporty_not_matters)
                return 1.0f;

            float sportyDifference = p1_sporty >= p2_sporty ? p1_sporty - p2_sporty : p2_sporty - p1_sporty;

            sportsMatch = 1.0f - sportyDifference;

            return setBetween(sportsMatch);
        }

        // MUSIC TASTE ----------------------------------------------------------------------------------------------------------
        private static float GetPartnerMusicTasteMatch(List<MUSIC_GENRE> p1_musicTaste, List<MUSIC_GENRE> p2_musicTaste)
        {
            float musicTasteMatch = 0.0f;

            uint sameMusicTastesCounter = 0;

            List<MUSIC_GENRE> checkedMusicTastes = new();

            foreach (MUSIC_GENRE mG in p1_musicTaste)
            {
                if (checkedMusicTastes.Contains(mG))
                    continue;

                if (p2_musicTaste.Contains(mG))
                    sameMusicTastesCounter++;

                checkedMusicTastes.Add(mG);
            }

            // person_x_musicTaste_count
            uint p1_mT_count = (uint)p1_musicTaste.Count();
            uint p2_mT_count = (uint)p2_musicTaste.Count();

            uint smallestMusicTastesCount = (p1_mT_count <= p2_mT_count ? p1_mT_count : p2_mT_count);

            musicTasteMatch = (float)sameMusicTastesCounter / (float)smallestMusicTastesCount;

            return setBetween(musicTasteMatch);
        }

        // HOBBIES --------------------------------------------------------------------------------------------------------------
        private static float GetPartnerHobbiesMatch(List<HOBBY> p1_hobbies, List<HOBBY> p2_hobbies)
        {
            float hobbiesMatch = 0.0f;

            uint sameHobbiesCounter = 0;

            List<HOBBY> checkedHobbies = new();

            foreach (HOBBY h in p1_hobbies)
            {
                if (checkedHobbies.Contains(h))
                    continue;

                if (p2_hobbies.Contains(h))
                    sameHobbiesCounter++;

                checkedHobbies.Add(h);
            }

            // person_x_hobby_count
            uint p1_h_count = (uint)p1_hobbies.Count();
            uint p2_h_count = (uint)p2_hobbies.Count();

            uint smallestHobbiesCount = (p1_h_count <= p2_h_count ? p1_h_count : p2_h_count);

            hobbiesMatch = (float)sameHobbiesCounter / (float)smallestHobbiesCount;

            return setBetween(hobbiesMatch);
        }

        // ----------------------------------------------------------------------------------------------------------------------
        #endregion
        private static float setBetween(float value, float min = 0.0f, float max = 1.0f)
        {
            if (value < min)
                return min;
            else if (value > max)
                return max;

            return value;
        }
        #endregion
    }
}
