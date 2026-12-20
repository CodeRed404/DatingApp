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
        
        internal static Profiles.Profile? m_user = null;
        private static List<Profiles.Profile> m_suggestionProfiles = new();
        private static int m_currentSuggestedProfilIndex = 0;
        private static Profiles.Profile.MatchInfo m_currentSuggestedProfilMatchInfo = new();
        internal static ProfileInfo m_currentSuggestedProfilInfo = new();
        private static List<string> m_showedProfiles_usernames = new();

        internal static Profiles.Profile[] m_likedProfiles { get; private set; } = new Profiles.Profile[3];
        private static byte m_lastSavedLikedProfilAt = 2;

        internal static void Logout()
        {
            m_user = null;
            ViewModels.Interfaces.MainPage.ShowLogin();
        }

        internal static async Task<bool> LoadProfile(string username)
        {
            Profiles.Profile? user_ = Services.Sqlite.LoadProfile(username);
            if (user_ == null)
            {
                return false;
            }

            m_user = user_;

            await m_user.SetAddressAsync(m_user.m_address);
            await Task.Delay(1100);

            _ = LoadSuggestionProfiles();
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
                _ = LoadSuggestionProfiles();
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

        internal static void LikeCurrentSuggestionProfil()
        {
            Profiles.Profile currentSuggestedProfil = m_suggestionProfiles[m_currentSuggestedProfilIndex];
            if (!m_likedProfiles.Contains(currentSuggestedProfil))
            {
                m_lastSavedLikedProfilAt++;

                if (m_lastSavedLikedProfilAt > 2)
                    m_lastSavedLikedProfilAt = 0;

                m_likedProfiles[m_lastSavedLikedProfilAt] = currentSuggestedProfil;
            }

            NextSuggestionProfile();
        }

        private static void UpdateSuggestionProfile()
        {
            Profiles.Profile currSuggProfile = m_suggestionProfiles[m_currentSuggestedProfilIndex];

            m_currentSuggestedProfilMatchInfo = Profiles.Profile.Match(m_user, currSuggProfile);

            // info
            m_currentSuggestedProfilInfo.shortInfo = "@" + currSuggProfile.m_username + "\n" + currSuggProfile.m_firstname + " " + currSuggProfile.m_lastname + "\n" + currSuggProfile.m_age.ToString() + "J\n";
            m_currentSuggestedProfilInfo.distance = m_currentSuggestedProfilMatchInfo.distanceInfo.ToString("0.000") + " km weit weg";
            m_currentSuggestedProfilInfo.info = "Matching: " + (m_currentSuggestedProfilMatchInfo.totalMatch * 100).ToString("0.00") + "%";

            // Only for DEBUG
            m_currentSuggestedProfilInfo.info += "\n\nyou: " + m_user.m_address.postalCode + " " + m_user.m_address.city + ", " + m_user.m_address.street + " " + m_user.m_address.houseNumber + "\nshe: " + currSuggProfile.m_address.postalCode + " " + currSuggProfile.m_address.city + ", " + currSuggProfile.m_address.street + " " + currSuggProfile.m_address.houseNumber;

            if (!m_showedProfiles_usernames.Contains(currSuggProfile.m_username))
                m_showedProfiles_usernames.Add(currSuggProfile.m_username);
        }

        private static async Task LoadSuggestionProfiles()
        {
            List<Profiles.Profile> profiles = Services.Sqlite.LoadProfilesAllGender(!m_user.m_male);

            foreach (Profiles.Profile p in profiles)
            {
                await p.SetAddressAsync(p.m_address);
                await Task.Delay(1100);
            }

            m_suggestionProfiles = profiles;
        }
    }
}
