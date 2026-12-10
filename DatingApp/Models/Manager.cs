using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models
{
    internal static class Manager
    {
        private static Profiles.Profile user = null;
        static List<Profiles.Profile> suggestionProfiles = new();
        static uint currentSuggestedProfil = 0;

        internal static void Init()
        {
            // Get (random?) suggestion profiles for suggestions
            LoadSuggestionProfiles();
        }

        internal static bool LoadProfile(string username)
        {
            Models.Profiles.Profile? user_ = Services.Sqlite.LoadProfile(username);
            if (user_ == null)
            {
                return false;
            }

            user = user_;
            return true;
        }

        internal static void SaveProfile()
        {
            Services.Sqlite.SaveProfile(user);
        }

        private static void LoadSuggestionProfiles()
        {
            
        }
    }
}
