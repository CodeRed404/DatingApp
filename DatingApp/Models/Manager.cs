using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models
{
    internal static class Manager
    {
        private static Profiles.Profile user = null;
        static List<Profiles.PublicProfile> suggestionProfiles = new();

        internal static void Init()
        {
            // Get (random?) suggestion profiles for suggestions
        }

        internal static bool LoadProfil(string username)
        {
            Models.Profiles.Profile? user_ = Services.Sqlite.LoadProfile(username);
            if (user_ == null)
            {
                return false;
            }

            user = user_;
            return true;
        }

        internal static void SaveProfil()
        {
            Services.Sqlite.SaveProfile(user);
        }
    }
}
