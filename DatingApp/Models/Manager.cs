using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models
{
    internal static class Manager
    {
        internal struct ProfileInfo
        {
            internal string shortInfo;
            internal string distance;
            internal string info;
        }
        
        private static Profiles.Profile? m_user = null;
        private static List<Profiles.Profile> m_suggestionProfiles = new();
        private static int m_currentSuggestedProfilIndex = 0;
        private static List<string> m_showedProfiles_usernames = new();
        private static Profiles.Profile.MatchInfo m_currentSuggestedProfilMatchInfo = new();
        internal static ProfileInfo m_currentSuggestedProfilInfo = new();

        internal static bool LoadProfile(string username)
        {
            Profiles.Profile? user_ = Services.Sqlite.LoadProfile(username);
            if (user_ == null)
            {
                return false;
            }

            m_user = user_;

            LoadSuggestionProfiles();
            UpdateSuggestionProfile();

            return true;
        }

        internal static void SaveProfile()
        {
            Services.Sqlite.SaveProfile(m_user);
        }

        internal static void NextSuggestionProfile()
        {
            m_currentSuggestedProfilIndex++;
            if (m_currentSuggestedProfilIndex >= m_suggestionProfiles.Count)
            {
                m_currentSuggestedProfilIndex = 0;
                LoadSuggestionProfiles();
            }

            UpdateSuggestionProfile();
        }

        internal static void LastSeggestionProfil()
        {
            m_currentSuggestedProfilIndex--;
            if (m_currentSuggestedProfilIndex < 0)
            {
                m_currentSuggestedProfilIndex = m_suggestionProfiles.Count - 1;

                if (m_currentSuggestedProfilIndex < 0)
                {
                    m_currentSuggestedProfilIndex = 0;
                }
            }

            UpdateSuggestionProfile();
        }

        private static void UpdateSuggestionProfile()
        {
            Profiles.Profile currSuggProfile = m_suggestionProfiles[m_currentSuggestedProfilIndex];

            m_currentSuggestedProfilMatchInfo = Profiles.Profile.Match(m_user, currSuggProfile);

            // info
            m_currentSuggestedProfilInfo.shortInfo = "@" + currSuggProfile.m_username + "\n" + currSuggProfile.m_firstname + " " + currSuggProfile.m_lastname + "\n" + currSuggProfile.m_age.ToString() + "J\n";
            m_currentSuggestedProfilInfo.distance = m_currentSuggestedProfilMatchInfo.distanceInfo.ToString() + " km weit weg";
            m_currentSuggestedProfilInfo.info = "Matching: " + (m_currentSuggestedProfilMatchInfo.totalMatch * 100).ToString("0.00") + "%";

            // Only for DEBUG
            m_currentSuggestedProfilInfo.info += "\n\nyou: " + m_user.m_address.postalCode + "" + m_user.m_address.city + ", " + m_user.m_address.street + " " + m_user.m_address.houseNumber + "\nshe: " + currSuggProfile.m_address.postalCode + " " + currSuggProfile.m_address.city + ", " + currSuggProfile.m_address.street + " " + currSuggProfile.m_address.houseNumber;

            if (!m_showedProfiles_usernames.Contains(currSuggProfile.m_username))
                m_showedProfiles_usernames.Add(currSuggProfile.m_username);
        }

        private static void LoadSuggestionProfiles()
        {
            List<Profiles.Profile> profiles = Services.Sqlite.LoadProfilesAll();

            // Load

            SelectSuggestionProfiles(profiles);
        }

        private static void SelectSuggestionProfiles(List<Profiles.Profile> profiles)
        {
            // not finished
            // tmp

            if (profiles.Count <= 0)
                return;

            Random r = new Random();
            m_suggestionProfiles.Add(profiles[r.Next(0, profiles.Count)]);

            m_suggestionProfiles.Clear();
            m_suggestionProfiles.Add(profiles[0]);
        }
    }
}
