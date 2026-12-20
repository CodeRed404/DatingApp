using DatingApp.Models.Auth;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;


namespace DatingApp.Models.Profiles
{
    internal class Profile
    {
        #region ENUMS_AND_STRUCTS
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

        internal enum COLOR
        {
            RED,
            GREEN,
            BLUE,
            ORANGE,
            YELLOW,
            PINK,
            PURPLE,
            BROWN,
            GRAY,
            WHITE,
            BLACK,
            COUNT
        }

        internal struct Address
        {
            internal string postalCode;
            internal string city;
            internal string street;
            internal string houseNumber;
        }
        #endregion


        private static readonly HttpClient m_client = CreateClient();
        private static HttpClient CreateClient()
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("DatingApp/1.0 (mail@mail.de)");
            return client;
        }


        internal string m_username { get; private set; } = string.Empty;
        internal bool m_male { get; private set; } = true;
        internal string m_firstname { get; private set; } = string.Empty;
        internal string m_lastname { get; private set; } = string.Empty;
        internal uint m_age { get; private set; } = 0;
        internal COLOR m_favoriteColor { get; private set; } = COLOR.BLACK;
        internal List<INTEREST> m_interests { get; private set; } = new();
        internal List<HOBBY> m_hobbies { get; private set; } = new();
        internal List<MUSIC_GENRE> m_musicTaste { get; private set; } = new();
        internal float m_humor { get; set; } = 0.0f;
        internal bool m_isSmoker { get; set; } = false;
        internal float m_smokingHate { get; set; } = 0.0f;
        internal bool m_hasPets { get; set; } = false;
        internal float m_petsHate { get; set; } = 0.0f;
        internal float m_sporty { get; set; } = 0.0f;
        internal float m_partner_sporty_wish { get; set; } = 0.0f;
        internal bool m_partner_sporty_not_matters { get; set; } = false;
        internal double m_lat = 0;
        internal double m_lon = 0;
        // address
        internal Address m_address { get; private set; } = new();

        private bool m_isRegistred = false;
        private string m_email = string.Empty;
        internal Password m_password { get; private set; }

        // private PublicProfil m_publicProfil;

        #region MATCH_CRITERIA

        // Values of the match criterias
        const float MATCH_CRITERIA_AGE = 0.25f;
        const float MATCH_CRITERIA_SMOKING = 0.25f;
        const float MATCH_CRITERIA_PLACE_OF_RESIDENCE_DISTANCE = 0.16f;
        const float MATCH_CRITERIA_HUMOR = 0.12f;
        const float MATCH_CRITERIA_INTERESTS = 0.06f;
        const float MATCH_CRITERIA_PETS = 0.06f;
        const float MATCH_CRITERIA_SPORT = 0.05f;
        const float MATCH_CRITERIA_MUSIC_TASTE = 0.03f;
        const float MATCH_CRITERIA_HOBBIES = 0.02f;

        internal struct MatchInfo
        {
            internal float ageMatch;
            internal float smokingMatch;
            internal float addressMatch;
            internal float humorMatch;
            internal float interestsMatch;
            internal float petsMatch;
            internal float sportMatch;
            internal float musicTasteMatch;
            internal float hobbiesMatch;
            internal float totalMatch;


            internal double distanceInfo;
        }
        #endregion

        #region CONSTRUCTORS
        /// <summary>
        /// Loading a profil
        /// </summary>
        internal Profile(string username, bool male, string firstname, string lastname, uint age, COLOR favoriteColor, List<INTEREST> interests, List<HOBBY> hobbies, List<MUSIC_GENRE> musicTaste, float humor, bool isSmoker, float smokingHate, bool hasPets, float petsHate, float sporty, float partner_sporty_wish, bool partner_sporty_not_matters, Address address, Password password)
        {
            m_username = username;
            m_male = male;
            m_firstname = firstname;
            m_lastname = lastname;
            m_age = age;
            m_favoriteColor = favoriteColor;
            m_interests = interests;
            m_hobbies = hobbies;
            m_musicTaste = musicTaste;
            m_humor = humor;
            m_isSmoker = isSmoker;
            m_smokingHate = smokingHate;
            m_hasPets = hasPets;
            m_petsHate = petsHate;
            m_sporty = sporty;
            m_partner_sporty_wish = partner_sporty_wish;
            m_partner_sporty_not_matters = partner_sporty_not_matters;
            m_address = address;
            m_password = password;

            //await SetAddressAsync(address);
        }

        internal Profile(string username, bool male, string firstname, string lastname, uint age, Address address, Password password) : this(username, male, firstname, lastname, age, favoriteColor:COLOR.PINK, interests:new(), hobbies:new(), musicTaste:new(), humor:0.5f, isSmoker: false, smokingHate:0.5f, hasPets:false, petsHate:0.0f, sporty:0.5f, partner_sporty_wish:0.5f, partner_sporty_not_matters:true, address, password)
        {
            //Services.Sqlite.SaveProfile(this);
        }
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

        internal async Task<bool> SetAddressAsync(Address address)
        {
            try
            {
                /*
                using HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("Agent (mail@mail.de)");

                string addressOneString = address.postalCode + " " + address.city + ", " + address.street + " " + address.houseNumber;
                string url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(addressOneString)}&format=jsonv2&limit=1";
                JsonNode address_jsonNode = JsonNode.Parse(await client.GetStringAsync(url))[0];

                if (address_jsonNode == null)
                {
                    Debug.WriteLine("ERROR while checking the address.");
                    return;
                }

                m_lat = double.Parse(address_jsonNode["lat"].ToString());
                m_lon = double.Parse(address_jsonNode["lon"].ToString());
                */


                /*
                string street = $"{address.houseNumber} {address.street}";
                string url = "https://nominatim.openstreetmap.org/search" +
                                $"?street={Uri.EscapeDataString(street)}" +
                                $"&city={Uri.EscapeDataString(address.city)}" +
                                $"postalcode={Uri.EscapeDataString(address.postalCode)}" +
                                "&format=jsonv2&limit=1";
                */
                string addressOneString = address.postalCode + " " + address.city + ", " + address.street + " " + address.houseNumber;
                string url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(addressOneString)}&format=jsonv2&limit=1";

                string json = await m_client.GetStringAsync(url);
                await Task.Delay(1100);

                if (JsonNode.Parse(json) is not JsonArray results || results.Count == 0)
                {
                    Debug.WriteLine("Address not found");
                    return false;
                }

                JsonNode first = results[0];
                m_lat = double.Parse((string)first["lat"]!, CultureInfo.InvariantCulture);
                m_lon = double.Parse((string)first["lon"]!, CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine($"ERROR while checking address: {e.Message}");
                return false;
            }
        }
        #endregion

        #region STATIC
        #region MATCH_SYSTEM
        internal static MatchInfo Match(Profile p1, Profile p2)
        {
            MatchInfo matchFit = new MatchInfo();
            matchFit.totalMatch = 0.0f;

            // Age
            matchFit.ageMatch = GetPartnerAgeMatch(p1.m_age, p2.m_age);
            matchFit.totalMatch += MATCH_CRITERIA_AGE * matchFit.ageMatch;

            // Smoking
            matchFit.smokingMatch = GetPartnerSmokingMatch(p1.m_isSmoker, p1.m_smokingHate, p2.m_isSmoker, p2.m_smokingHate);
            matchFit.totalMatch += MATCH_CRITERIA_SMOKING * matchFit.smokingMatch;

            // Place of residence distance
            matchFit.distanceInfo = GetKm(p1.m_lat, p1.m_lon, p2.m_lat, p2.m_lon);
            matchFit.addressMatch = GetPartnerAdressMatch(matchFit.distanceInfo);
            matchFit.totalMatch += MATCH_CRITERIA_PLACE_OF_RESIDENCE_DISTANCE * matchFit.addressMatch;

            // Humor
            matchFit.humorMatch = GetPartnerHumorMatch(p1.m_humor, p2.m_humor);
            matchFit.totalMatch += MATCH_CRITERIA_HUMOR * matchFit.humorMatch;

            // Interests
            matchFit.interestsMatch = GetPartnerInterestsMatch(p1.m_interests, p2.m_interests);
            matchFit.totalMatch += MATCH_CRITERIA_INTERESTS * matchFit.interestsMatch;

            // Pets
            matchFit.petsMatch = GetPartnerPetsMatch(p1.m_hasPets, p1.m_petsHate, p2.m_hasPets, p2.m_petsHate);
            matchFit.totalMatch += MATCH_CRITERIA_PETS * matchFit.petsMatch;

            // Sport
            matchFit.sportMatch = GetPartnerSportsMatch(p1.m_sporty, p1.m_partner_sporty_wish, p1.m_partner_sporty_not_matters, p2.m_sporty, p2.m_partner_sporty_wish, p2.m_partner_sporty_not_matters);
            matchFit.totalMatch += MATCH_CRITERIA_SPORT * matchFit.sportMatch;

            // Music taste
            matchFit.musicTasteMatch = GetPartnerMusicTasteMatch(p1.m_musicTaste, p2.m_musicTaste);
            matchFit.totalMatch += MATCH_CRITERIA_MUSIC_TASTE * matchFit.musicTasteMatch;

            // Hobbies
            matchFit.hobbiesMatch = GetPartnerHobbiesMatch(p1.m_hobbies, p2.m_hobbies);
            matchFit.totalMatch += MATCH_CRITERIA_HOBBIES * matchFit.hobbiesMatch;

            matchFit.totalMatch = setBetween(matchFit.totalMatch);

            return matchFit;
        }

        // AGE ------------------------------------------------------------------------------------------------------------------

        private static uint MinPartnerAge(uint age) { return (uint)(age / 2) + 7; }
        private static uint MaxPartnerAge(uint age) { return (age - 7) * 2; }
        private static float GetPartnerAgeMatch(uint p1_age, uint p2_age)
        {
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
        private static double GetKm(double p1_lat, double p1_lon, double p2_lat, double p2_lon)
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
        private static float GetPartnerAdressMatch(double distance)
        {
            float adressMatch = 0.0f;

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
            if (p1_interests.Count <= 0 || p2_interests.Count <= 0)
                return 1.0f;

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
            if (p1_musicTaste.Count <= 0 || p2_musicTaste.Count <= 0)
                return 1.0f;

            float musicTasteMatch = 0.0f;

            int sameMusicTastesCounter = 0;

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
            int p1_mT_count = p1_musicTaste.Count();
            int p2_mT_count = p2_musicTaste.Count();

            int smallestMusicTastesCount = (p1_mT_count <= p2_mT_count ? p1_mT_count : p2_mT_count);

            musicTasteMatch = (float)sameMusicTastesCounter / (float)smallestMusicTastesCount;
            
            return setBetween(musicTasteMatch);
        }

        // HOBBIES --------------------------------------------------------------------------------------------------------------
        private static float GetPartnerHobbiesMatch(List<HOBBY> p1_hobbies, List<HOBBY> p2_hobbies)
        {
            if (p1_hobbies.Count <= 0 || p2_hobbies.Count <= 0)
                return 1.0f;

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
