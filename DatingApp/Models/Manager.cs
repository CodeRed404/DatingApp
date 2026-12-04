using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models
{
    internal static class Manager
    {
        static Profiles.Profil user = null;
        static List<Profiles.PublicProfil> suggestionProfiles = new();

        internal static void Init()
        {
            // Get (random?) suggestion profiles for suggestions
        }

        internal static void LoadProfil(string username)
        {
            var user_ = Services.Sqlite.LoadProfile(username);
            if (user_ != null)
            {
                user = user_;
            } else
            {
                // user_ is null (ERROR?)
            }
        }

        internal static void SaveProfil()
        {
            Services.Sqlite.SaveProfile(user);
        }
    }
}
