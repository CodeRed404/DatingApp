using System;
using System.Collections.Generic;
using System.Text;
using DatingApp.Models.Auth;

namespace DatingApp.Models.Profiles
{
    internal class Profil
    {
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

        internal Str m_username { get; private set; } = Str.Empty;
        internal Str m_firstname { get; private set; } = Str.Empty;
        internal Str m_lastname { get; private set; } = Str.Empty;
        internal uint m_age { get; private set; } = 0;
        internal Str m_favoriteColor { get; private set; } = Str.Empty;
        internal List<INTEREST> m_interests { get; private set; } = new();
        internal List<HOBBY> m_hobbies { get; private set; } = new();
        internal float m_humor { get; private set; } = 0.0f;
        internal bool m_isSmoker { get; private set; } = false;
        internal float m_smokingHate { get; private set; } = 0.0f;
        internal bool m_hasPets { get; private set; } = false;
        internal float m_petsHate { get; private set; } = 0.0f;

        private bool m_isRegistred = false;
        private Str m_email = Str.Empty;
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
        internal Profil(Str username, Str firstname, Str lastname, Str favoriteColor, uInts hobbies) // Noch public params adden und eventuell bool dass alle einfach public sind
        {
            m_username = username;
            m_firstname = firstname;
            m_lastname = lastname;
            m_favoriteColor = favoriteColor;
            m_hobbies = hobbies;

            if (m_isSmoker)
                m_smokingHate = 0.0f;

            m_publicProfil = null; // Noch public instanz erstellen mit public params
        }

        internal Profil(Str username, Str firstname, Str lastname) : this(username, firstname, lastname, Str.Empty, new uInts()) { }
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
        #endregion

        #region STATIC
        #region MATCH_SYSTEM
        internal static float Match(Profil profil_1, Profil profil_2)
        {
            float match_percentage = 0.0f;

            // Wohnort erstmal lassen

            // Age
            match_percentage += MATCH_CRITERIA_AGE * GetPartnerAgeMatch(profil_1.m_age, profil_2.m_age);

            // Smoking
            match_percentage += MATCH_CRITERIA_SMOKING * GetPartnerSmokingMatch(profil_1.m_isSmoker, profil_1.m_smokingHate, profil_2.m_isSmoker, profil_2.m_smokingHate);

            // Place of residence distance

            // Humor
            match_percentage += MATCH_CRITERIA_HUMOR * GetPartnerHumorMatch(profil_1.m_humor, profil_2.m_humor);

            // Interests
            match_percentage += MATCH_CRITERIA_INTERESTS * GetPartnerInterestsMatch(profil_1.m_interests, profil_2.m_interests);

            // Pets
            match_percentage += MATCH_CRITERIA_PETS * GetPartnerPetsMatch(profil_1.m_hasPets, profil_1.m_petsHate, profil_2.m_hasPets, profil_2.m_petsHate);

            // Sport

            // Music taste




            return match_percentage;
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

            // Sicherheit
            if (ageMatch < 0.0f)
                ageMatch = 0.0f;
            else if (ageMatch > 1.0f)
                ageMatch = 1.0f;

            return ageMatch;
        }

        // SMOKING --------------------------------------------------------------------------------------------------------------

        private static float GetPartnerSmokingMatch(bool p1_isSmoking, float p1_smokingHate, bool p2_isSmoking, float p2_smokingHate)
        {
            float smokingMatch = 0.0f; // percent

            if (p1_isSmoking == p2_isSmoking || p1_smokingHate == 0.0f || p2_smokingHate == 0.0f)
                return 1.0f;
            else if ((p1_isSmoking || p2_isSmoking) && (p1_smokingHate == 1.0f || p2_smokingHate == 1.0f))
                return 0.0f;

            // Berechnung
            smokingMatch = 1.0f - (p1_isSmoking ? p2_smokingHate : p1_smokingHate);

            return smokingMatch;
        }

        // PLACE OF RESIDENCE DISTANCE ------------------------------------------------------------------------------------------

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

            return humorMatch;
        }

        // INTERESTS ------------------------------------------------------------------------------------------------------------
        private static float GetPartnerInterestsMatch(List<INTEREST> p1_interests, List<INTEREST> p2_interests)
        {
            float interestsMatch = 0.0f;

            uint sameInterests = 0;

            foreach (INTEREST i_p1 in p1_interests)
            {
                foreach (INTEREST i_p2 in p2_interests)
                {
                    if (i_p1 == i_p2)
                    {
                        sameInterests++;
                        break;
                    }
                }
            }

            // person_x_interest_count
            uint p1_i_count = (uint)p1_interests.Count();
            uint p2_i_count = (uint)p2_interests.Count();

            uint smallestInterestsCount = (p1_i_count <= p2_i_count ? p1_i_count : p2_i_count);

            interestsMatch = (float)sameInterests / (float)smallestInterestsCount;

            return interestsMatch;
        }

        // PETS -----------------------------------------------------------------------------------------------------------------
        private static float GetPartnerPetsMatch(bool p1_hasPets, float p1_petsHate, bool p2_hasPets, float p2_petsHate)
        {
            float petsMatch = 0.0f;

            // calculate

            return petsMatch;
        }

        // SPORT ----------------------------------------------------------------------------------------------------------------
        // MUSIC TASTE ----------------------------------------------------------------------------------------------------------
        // HOBBIES --------------------------------------------------------------------------------------------------------------
        // ----------------------------------------------------------------------------------------------------------------------
        #endregion
        #endregion
    }
}
